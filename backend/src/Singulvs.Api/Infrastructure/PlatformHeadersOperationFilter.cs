using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Singulvs.Domain.Conversations;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Singulvs.Api.Infrastructure;

/// <summary>Exibe no Swagger os cabeçalhos de usuário e plataforma usados pela POC.</summary>
public sealed class PlatformHeadersOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Parameters ??= [];

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = HttpCurrentUser.UserHeader,
            In = ParameterLocation.Header,
            Required = false,
            Description = "Identificador do usuário (padrão: usuario.demo)",
            Schema = new OpenApiSchema { Type = "string", Default = new OpenApiString("usuario.demo") }
        });

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = HttpCurrentUser.PlatformHeader,
            In = ParameterLocation.Header,
            Required = false,
            Description = "Plataforma hospedeira",
            Schema = new OpenApiSchema
            {
                Type = "string",
                Default = new OpenApiString(nameof(Platform.MinhasOperacoes)),
                Enum = Enum.GetNames<Platform>().Select(n => (IOpenApiAny)new OpenApiString(n)).ToList()
            }
        });
    }
}
