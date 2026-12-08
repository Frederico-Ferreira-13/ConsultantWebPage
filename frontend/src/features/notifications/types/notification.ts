export enum NotificationType {
  LeadReceived = 1,
  VisitRequested = 2,
  PropertyEvaluationRequested = 3,
  DiscProfileSubmitted = 4,
  AssignmentReceived = 5,
}

export interface Notification {
  notificationId: number;
  title: string;
  message: string;
  type: NotificationType;
  relatedEntityId: number | null;
  createdAtUtc: string;
  readAtUtc: string | null;
  isRead: boolean;
}

export interface UnreadNotificationCount {
  count: number;
}