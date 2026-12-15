using System;
using ConsultantWebPage.Domain.Enums;

namespace ConsultantWebPage.Application.UseCases.Notifications.DTOs;

public sealed record NotificationDto(
    int NotificationId,
    string Title,
    string Message,
    NotificationType Type,
    int? RelatedEntityId,
    DateTime CreatedAtUtc,
    DateTime? ReadAtUtc,
    bool IsRead
);
