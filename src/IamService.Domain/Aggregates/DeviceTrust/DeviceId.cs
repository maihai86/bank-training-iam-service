namespace IamService.Domain.Aggregates.DeviceTrust;

public sealed record DeviceId(Guid Value)
{
    public static DeviceId New() => new(Guid.NewGuid());
    public static DeviceId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
