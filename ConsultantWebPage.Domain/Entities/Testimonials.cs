
using System;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os testemunhos
/// deixados pelos clientes dos consultores imobiliários.
///
/// O objetivo é permitir guardar opiniões de clientes,
/// incluindo uma classificação de 1 a 5 estrelas.
///
/// Cada testemunho pertence a um consultor e pode
/// ser apresentado publicamente no seu website.
///
/// Centralizei as validações e o controlo da
/// visibilidade para proteger as regras de negócio.
/// </summary>
public class Testimonials : Entity
{
    private const int MaxClientNameLength = 255;

    private const int MinTestimonialLength = 10;

    public int TestimonialId => Id;

    /// <summary>
    /// Identifica o consultor imobiliário
    /// ao qual o testemunho está associado.
    /// </summary>
    public int ConsultantId { get; private set; }

    /// <summary>
    /// Representa o nome do cliente
    /// que deixou o testemunho.
    /// </summary>
    public string ClientName { get; private set; }
        = string.Empty;

    /// <summary>
    /// Guarda o texto do testemunho
    /// submetido pelo cliente.
    /// </summary>
    public string TestimonialText { get; private set; }
        = string.Empty;


    public int Rating { get; private set; }

    public bool IsVisible { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Representa a relação com o consultor
    /// responsável pelo testemunho.
    ///
    /// O mapeamento será definido
    /// na camada Infrastructure.
    /// </summary>
    public virtual Users? Consultant { get; private set; }

    private Testimonials()
    {
    }

    private Testimonials(
        int consultantId,
        string clientName,
        string testimonialText,
        int rating,
        bool isVisible)
    {
        ConsultantId = consultantId;
        ClientName = clientName;
        TestimonialText = testimonialText;

        Rating = rating;
        IsVisible = isVisible;

        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Testimonials> Create(
        int consultantId,
        string? clientName,
        string? testimonialText,
        int rating,
        bool isVisible = false)
    {
        // Valido o identificador do consultor.
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        // Normalizo o nome do cliente.
        string normalizedName =
            clientName?.Trim() ?? string.Empty;

        // Normalizo o texto do testemunho.
        string normalizedText =
            testimonialText?.Trim() ?? string.Empty;

        // Verifico as regras dos campos de texto.
        Error? validationError = Validate(
            normalizedName,
            normalizedText
        );

        if (validationError is not null)
        {
            return Result<Testimonials>.Failure(
                validationError.Value
            );
        }

        // Reutilizo o Value Object para validar
        // a classificação entre 1 e 5 estrelas.
        Result<StarRating> ratingResult =
            StarRating.Create(rating);

        if (ratingResult.IsFailure)
        {
            return Result<Testimonials>.Failure(
                ratingResult.Error
            );
        }

        // Crio o testemunho depois
        // de validar todos os dados recebidos.
        var testimonial = new Testimonials(
            consultantId,
            normalizedName,
            normalizedText,
            ratingResult.Value!.Value,
            isVisible
        );

        return Result<Testimonials>.Success(
            testimonial
        );
    }

    public Result UpdateVisibility(bool isVisible)
    {
        // Evito modificar a entidade quando
        // a visibilidade já possui o valor indicado.
        if (IsVisible == isVisible)
        {
            return Result.Success();
        }

        // Atualizo a visibilidade do testemunho.
        IsVisible = isVisible;

        return Result.Success();
    }

    private static Error? Validate(
        string clientName,
        string testimonialText)
    {
        // Verifico se foi indicado o nome do cliente.
        if (string.IsNullOrWhiteSpace(clientName))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do cliente é obrigatório."
            );
        }

        // Verifico o comprimento máximo do nome.
        if (clientName.Length > MaxClientNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do cliente não pode exceder {MaxClientNameLength} caracteres."
            );
        }

        // Verifico se foi escrito um testemunho.
        if (string.IsNullOrWhiteSpace(testimonialText))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O testemunho é obrigatório."
            );
        }

        // Verifico se o testemunho possui
        // o comprimento mínimo necessário.
        if (testimonialText.Length < MinTestimonialLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O testemunho deve conter pelo menos {MinTestimonialLength} caracteres."
            );
        }

        // Todos os campos respeitam as regras definidas.
        return null;
    }


    public bool GetIsActive()
    {
        return IsVisible;
    }
}
