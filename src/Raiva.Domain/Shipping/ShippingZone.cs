using Raiva.Domain.Common;

namespace Raiva.Domain.Shipping;

public class ShippingZone : AggregateRoot
{
    public string GovernorateCode { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? NameAr { get; private set; }
    public decimal Fee { get; private set; }
    public int EstimatedMinDays { get; private set; }
    public int EstimatedMaxDays { get; private set; }
    public string? BostaCityCode { get; private set; }
    public bool IsActive { get; private set; }
    public int DisplayOrder { get; private set; }

    private ShippingZone()
    {
    }

    public static ShippingZone Create(
        string governorateCode,
        string name,
        string? nameAr = null,
        int displayOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(governorateCode))
        {
            throw new DomainException("Governorate code must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Shipping zone name must not be empty.");
        }

        return new ShippingZone
        {
            GovernorateCode = governorateCode.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            NameAr = nameAr?.Trim(),
            Fee = 0m,
            EstimatedMinDays = 0,
            EstimatedMaxDays = 0,
            IsActive = false,
            DisplayOrder = displayOrder
        };
    }

    public void SetTariff(decimal fee, int estimatedMinDays, int estimatedMaxDays)
    {
        if (fee <= 0m)
        {
            throw new DomainException("Shipping fee must be greater than zero.");
        }

        if (estimatedMinDays <= 0)
        {
            throw new DomainException("Estimated minimum delivery days must be positive.");
        }

        if (estimatedMaxDays < estimatedMinDays)
        {
            throw new DomainException("Estimated maximum delivery days cannot be less than minimum days.");
        }

        Fee = fee;
        EstimatedMinDays = estimatedMinDays;
        EstimatedMaxDays = estimatedMaxDays;
    }

    public void Activate()
    {
        if (Fee <= 0m)
        {
            throw new DomainException("Cannot activate a shipping zone with a zero fee.");
        }

        IsActive = true;
    }

    public void Deactivate() => IsActive = false;

    public void MapBostaCity(string? code)
    {
        BostaCityCode = string.IsNullOrWhiteSpace(code) ? null : code.Trim();
    }
}
