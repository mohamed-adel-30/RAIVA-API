using Raiva.Domain.Common;

namespace Raiva.Domain.Customers;

public class Customer : AggregateRoot
{
    public string FullName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string? AlternatePhone { get; private set; }
    public string? Email { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Customer()
    {
    }

    public static Customer Create(
        string fullName,
        string phone,
        string? alternatePhone = null,
        string? email = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("Customer full name must not be empty.");
        }

        var normalisedPhone = NormalisePhone(phone);
        var normalisedAlt = string.IsNullOrWhiteSpace(alternatePhone)
            ? null
            : NormalisePhone(alternatePhone);
        var now = DateTimeOffset.UtcNow;

        return new Customer
        {
            FullName = fullName.Trim(),
            Phone = normalisedPhone,
            AlternatePhone = normalisedAlt,
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void UpdateContactDetails(
        string fullName,
        string? alternatePhone = null,
        string? email = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("Customer full name must not be empty.");
        }

        FullName = fullName.Trim();
        AlternatePhone = string.IsNullOrWhiteSpace(alternatePhone)
            ? null
            : NormalisePhone(alternatePhone);
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static string NormalisePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new DomainException("Phone number must not be empty.");
        }

        var cleaned = new string(phone
            .Where(c => !char.IsWhiteSpace(c) && c != '-' && c != '(' && c != ')' && c != '.')
            .ToArray());

        if (cleaned.StartsWith("+20", StringComparison.Ordinal))
        {
            cleaned = "0" + cleaned[3..];
        }
        else if (cleaned.StartsWith("0020", StringComparison.Ordinal))
        {
            cleaned = "0" + cleaned[4..];
        }
        else if (cleaned.Length == 12 && cleaned.StartsWith("20", StringComparison.Ordinal))
        {
            cleaned = "0" + cleaned[2..];
        }

        if (cleaned.Length != 11
            || !cleaned.All(char.IsAsciiDigit)
            || !cleaned.StartsWith("01", StringComparison.Ordinal)
            || cleaned[2] is not ('0' or '1' or '2' or '5'))
        {
            throw new DomainException($"'{phone}' is not a valid Egyptian mobile phone number.");
        }

        return cleaned;
    }
}
