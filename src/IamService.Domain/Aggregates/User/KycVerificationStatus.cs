namespace IamService.Domain.Aggregates.User;

public enum KycVerificationStatus
{
    NotStarted = 0,
    InProgress = 1,
    Approved = 2,
    Rejected = 3
}
