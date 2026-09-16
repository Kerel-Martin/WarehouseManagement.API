using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WarehouseManagement.API.Swagger;

public class CultureHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Parameters ??= new List<IOpenApiParameter>();

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "culture",
            In = ParameterLocation.Query,
            Description = "Request culture (en or fr)",
            Required = false,
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String
            }
        });
    }
}