using Raiva.Domain.Common;

namespace Raiva.Domain.Catalog;

public class ProductImage : Entity
{
    public Guid ProductId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string? AltText { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsPrimary { get; private set; }

    private ProductImage()
    {
    }

    internal ProductImage(Guid productId, string url, string? altText, int sortOrder, bool isPrimary)
    {
        ProductId = productId;
        Url = url;
        AltText = altText;
        SortOrder = sortOrder;
        IsPrimary = isPrimary;
    }

    internal void SetPrimary(bool isPrimary)
    {
        IsPrimary = isPrimary;
    }
}
