using NovaTech.TerraTech.Platform.CommercialManagement.Domain.Model.Aggregates;
using NovaTech.TerraTech.Platform.CommercialManagement.Interfaces.REST.Resources;
using NovaTech.TerraTech.Platform.StockManagement.Domain.Model.Aggregates;

namespace NovaTech.TerraTech.Platform.CommercialManagement.Interfaces.REST.Transform;
public static class ProductResourceFromEntityAssembler
{
    public static ProductResource ToResourceFromEntity(Product product, Inventory? ownerInventory = null)
    {
        return new ProductResource(product.Id, product.Name, product.Description, product.Price, product.Type, product.ImageUrl ?? string.Empty, ownerInventory?.OwnerUserId, ownerInventory?.ProfileId);
    }
}
