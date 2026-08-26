namespace Warehouse.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public int QuantityDelta { get; private set; }
    public string Reason { get; private set; }
    public DateTime EffectiveAtUtc { get; private set; }

    public StockMovement(
        Guid productId,
        int quantityDelta,
        string reason,
        DateTime effectiveAtUtc)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        QuantityDelta = quantityDelta;
        Reason = reason;
        EffectiveAtUtc = effectiveAtUtc;
    }
}