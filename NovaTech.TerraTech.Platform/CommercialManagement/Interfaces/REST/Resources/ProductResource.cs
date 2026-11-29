using Swashbuckle.AspNetCore.Annotations;

namespace NovaTech.TerraTech.Platform.CommercialManagement.Interfaces.REST.Resources;
[SwaggerSchema(Description = "Product resource")]
public record ProductResource([SwaggerParameter(Description = "Product identifier")] int Id, [SwaggerParameter(Description = "Product name")] string Name, [SwaggerParameter(Description = "Product description")] string Description, [SwaggerParameter(Description = "Product price")] decimal Price, [SwaggerParameter(Description = "Product type")] string Type, [SwaggerParameter(Description = "Product image URL")] string? ImageUrl, [SwaggerParameter(Description = "User id of the producer who owns the product; null for catalog products without inventory")] int? OwnerUserId = null, [SwaggerParameter(Description = "Profile id of the producer who owns the product; null for catalog products without inventory")] int? OwnerProfileId = null);
