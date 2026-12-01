using BloodBank.Domain.Common;

namespace BloodBank.Domain.Products;

public class Product : AggregateRoot
{
    public ProductStatus Status { get; private set; }

    public ProductType Type { get; private set; }

    protected override void Apply(DomainEvent domainEvent)
    {
        switch (domainEvent)
        {
            default: throw new InvalidOperationException($"Unhandled event {domainEvent.GetType().Name}");
        }
    }
}
