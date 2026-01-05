using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace church.Api.OpenApi
{
    public class EnumSchemaFilter : ISchemaFilter
    {
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (!context.Type.IsEnum) return;

            var array = new OpenApiArray();
            array.AddRange(Enum.GetNames(context.Type).Select(n => new OpenApiString(n)));
            schema.Extensions.Add("x-enumNames", array);
            schema.Extensions.Add("x-enum-varnames", array);
        }
    }
}