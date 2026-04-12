namespace IamService.Domain.Aggregates.Consent;

public sealed record ConsentId(Guid Value)
{
    public static ConsentId New() => new(Guid.NewGuid());
    public static ConsentId From(Guid value) => new(value);
    public override string ToString() => Value.ToString();
}
