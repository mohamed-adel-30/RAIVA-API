using Raiva.Domain.Common;

namespace Raiva.Domain.Orders;

public sealed record ShippingAddress
{
    public string RecipientName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Governorate { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;
    public string? Building { get; private set; }
    public string? Apartment { get; private set; }
    public string? Landmark { get; private set; }

    private ShippingAddress()
    {
    }

    public static ShippingAddress Create(
        string recipientName,
        string phone,
        string governorate,
        string city,
        string street,
        string? building = null,
        string? apartment = null,
        string? landmark = null)
    {
        if (string.IsNullOrWhiteSpace(recipientName))
        {
            throw new DomainException("Recipient name must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new DomainException("Shipping phone must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            throw new DomainException("Shipping city must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(street))
        {
            throw new DomainException("Shipping street must not be empty.");
        }

        return new ShippingAddress
        {
            RecipientName = recipientName.Trim(),
            Phone = phone.Trim(),
            Governorate = governorate?.Trim() ?? string.Empty,
            City = city.Trim(),
            Street = street.Trim(),
            Building = string.IsNullOrWhiteSpace(building) ? null : building.Trim(),
            Apartment = string.IsNullOrWhiteSpace(apartment) ? null : apartment.Trim(),
            Landmark = string.IsNullOrWhiteSpace(landmark) ? null : landmark.Trim()
        };
    }
}
