namespace ConsultantWebPage.Application.UseCases.Notifications.Commands.MarkNotificationAsRead;

public sealed record MarkNotificationAsReadCommand(
    int NotificationId
);