using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ConsultantWebPage.Infrastructure.Email;

/// <summary>
/// Processa mensagens pendentes de convites.
///
/// Cada mensagem é reservada antes de ser enviada.
/// A reserva tem validade limitada para permitir
/// recuperação após falhas inesperadas.
///
/// Utiliza serviços Scoped através de
/// IServiceScopeFactory.
/// </summary>
public sealed class InvitationOutboxWorker : BackgroundService
{
    private static readonly TimeSpan PollInterval =
        TimeSpan.FromSeconds(30);

    private static readonly TimeSpan LeaseDuration =
        TimeSpan.FromMinutes(5);

    private static readonly TimeSpan RetryInterval =
        TimeSpan.FromMinutes(2);

    private const int BatchSize = 10;

    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<InvitationOutboxWorker> _logger;

    private readonly string _acceptUrl;

    public InvitationOutboxWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<InvitationOutboxWorker> logger,
        string acceptUrl)
    {
        _scopeFactory = scopeFactory
            ?? throw new ArgumentNullException(
                nameof(scopeFactory));

        _logger = logger
            ?? throw new ArgumentNullException(
                nameof(logger));

        if (string.IsNullOrWhiteSpace(acceptUrl))
        {
            throw new ArgumentException(
                "O endereço de aceitação é obrigatório.",
                nameof(acceptUrl));
        }

        _acceptUrl = acceptUrl;
    }

    // ==========================================
    // EXECUÇÃO DO BACKGROUND SERVICE
    // ==========================================

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Processador de convites iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Não registamos mensagens de exceção
                // que possam conter tokens ou URLs.
                _logger.LogError(
                    "Falha no ciclo da Outbox: {ErrorType}",
                    ex.GetType().Name);
            }

            try
            {
                await Task.Delay(
                    PollInterval,
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "Processador de convites terminado.");
    }

    // ==========================================
    // CONSULTAR MENSAGENS PENDENTES
    // ==========================================

    private async Task ProcessPendingAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var unitOfWork =
            scope.ServiceProvider
                .GetRequiredService<IUnitOfWork>();

        var pendingResult =
            await unitOfWork.InvitationOutbox
                .GetPendingAsync(
                    DateTime.UtcNow,
                    BatchSize,
                    cancellationToken);

        if (!pendingResult.IsSuccessful)
        {
            _logger.LogWarning(
                "Não foi possível consultar a Outbox.");

            return;
        }

        foreach (var pendingMessage in pendingResult.Value!)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await ProcessMessageAsync(
                pendingMessage.OutboxMessageId,
                cancellationToken);
        }
    }

    // ==========================================
    // PROCESSAR UMA MENSAGEM
    // ==========================================

    private async Task ProcessMessageAsync(
        int messageId,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var unitOfWork =
            scope.ServiceProvider
                .GetRequiredService<IUnitOfWork>();

        // ==========================================
        // 1. RESERVAR A MENSAGEM
        // ==========================================

        Guid leaseId = Guid.NewGuid();

        DateTime nowUtc = DateTime.UtcNow;

        bool claimed =
            await unitOfWork.InvitationOutbox
                .TryClaimAsync(
                    messageId,
                    leaseId,
                    nowUtc,
                    nowUtc.Add(LeaseDuration),
                    cancellationToken);

        if (!claimed)
        {
            // Outra instância pode ter reservado
            // ou processado esta mensagem.
            return;
        }

        try
        {
            // ==========================================
            // 2. CONSULTAR A MENSAGEM PELO ID
            // ==========================================

            var messageResult =
                await unitOfWork.InvitationOutbox
                    .GetByIdAsync(messageId);

            if (!messageResult.IsSuccessful)
            {
                await RegisterFailureAsync(
                    unitOfWork,
                    messageId,
                    leaseId,
                    "DeliveryFailed",
                    terminal: false,
                    cancellationToken);

                return;
            }

            var message = messageResult.Value!;

            // ==========================================
            // 3. CONSULTAR O CONVITE
            // ==========================================

            var invitationResult =
                await unitOfWork.ConsultantInvitations
                    .GetByTokenHashAsync(
                        message.InvitationTokenHash,
                        cancellationToken);

            if (!invitationResult.IsSuccessful)
            {
                // Não presumimos que uma falha
                // de consulta significa um convite
                // definitivamente inválido.
                await RegisterFailureAsync(
                    unitOfWork,
                    messageId,
                    leaseId,
                    "DeliveryFailed",
                    terminal: false,
                    cancellationToken);

                return;
            }

            var invitation = invitationResult.Value!;

            // ==========================================
            // 4. VALIDAR ESTADO DO CONVITE
            // ==========================================

            if (!invitation.IsPending(DateTime.UtcNow))
            {
                await RegisterFailureAsync(
                    unitOfWork,
                    messageId,
                    leaseId,
                    "InvitationUnavailable",
                    terminal: true,
                    cancellationToken);

                return;
            }

            // ==========================================
            // 5. RECUPERAR TOKEN PROTEGIDO
            // ==========================================

            // O token é recuperado apenas em memória.
            // Nunca deve ser escrito em logs.

            string token =
                scope.ServiceProvider
                    .GetRequiredService<IInvitationTokenProtector>()
                    .Unprotect(message.ProtectedToken);

            // ==========================================
            // 6. CONSTRUIR LINK DE ACEITAÇÃO
            // ==========================================

            string separator =
                _acceptUrl.Contains('?') ? "&" : "?";

            string invitationUrl =
                _acceptUrl +
                separator +
                "token=" +
                Uri.EscapeDataString(token);

            // ==========================================
            // 7. ENVIAR EMAIL
            // ==========================================

            var emailSender =
                scope.ServiceProvider
                    .GetRequiredService<
                        IConsultantInvitationEmailSender>();

            await emailSender.SendInvitationAsync(
                message.RecipientEmail,
                message.RecipientName,
                invitationUrl,
                cancellationToken);

            // ==========================================
            // 8. CONFIRMAR ENVIO
            // ==========================================

            bool updated =
                await unitOfWork.InvitationOutbox
                    .MarkSentAsync(
                        messageId,
                        leaseId,
                        DateTime.UtcNow,
                        cancellationToken);

            if (updated)
            {
                _logger.LogInformation(
                    "Mensagem {MessageId} entregue ao SMTP.",
                    messageId);
            }
            else
            {
                _logger.LogWarning(
                    "A mensagem {MessageId} foi entregue " +
                    "ao SMTP, mas o estado não foi confirmado.",
                    messageId);
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // A reserva expira automaticamente
            // se o serviço for interrompido.
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "Falha ao processar mensagem {MessageId}. " +
                "Tipo: {ErrorType}",
                messageId,
                ex.GetType().Name);

            await RegisterFailureAsync(
                unitOfWork,
                messageId,
                leaseId,
                "DeliveryFailed",
                terminal: false,
                cancellationToken);
        }
    }

    // ==========================================
    // REGISTAR FALHA OU CANCELAR ENVIO
    // ==========================================

    private static async Task RegisterFailureAsync(
        IUnitOfWork unitOfWork,
        int messageId,
        Guid leaseId,
        string errorCode,
        bool terminal,
        CancellationToken cancellationToken)
    {
        DateTime nowUtc = DateTime.UtcNow;

        DateTime? nextAttemptAtUtc =
            terminal
                ? null
                : nowUtc.Add(RetryInterval);

        await unitOfWork.InvitationOutbox
            .MarkFailedAsync(
                messageId,
                leaseId,
                nowUtc,
                nextAttemptAtUtc,
                errorCode,
                cancellationToken);
    }
}