using Raiva.Domain.Common;

namespace Raiva.Domain.Settings;

public class StoreSetting
{
    public string Key { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private StoreSetting()
    {
    }

    public static StoreSetting Create(string key, string value, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new DomainException("Setting key must not be empty.");
        }

        return new StoreSetting
        {
            Key = key.Trim(),
            Value = value ?? string.Empty,
            Description = description?.Trim(),
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }

    public void SetValue(string value)
    {
        Value = value ?? string.Empty;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
