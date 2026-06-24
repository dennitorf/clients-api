using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Contoso.Clients.Application.Common.Attributes.AI;
using Contoso.Clients.Application.Common.Interfaces.AI;
using Contoso.Clients.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Contoso.Clients.WebApi.Helpers
{
    public sealed class AiMetadataScanner : IAiMetadataScanner
    {
        public IReadOnlyList<AiEndpointCatalogItem> Scan(params Assembly[] assemblies)
        {
            var result = new List<AiEndpointCatalogItem>();

            var controllerTypes = assemblies
                .SelectMany(a => a.GetTypes())
                .Where(t =>
                    !t.IsAbstract &&
                    typeof(ControllerBase).IsAssignableFrom(t));

            foreach (var controllerType in controllerTypes)
            {
                var controllerRoute = controllerType
                    .GetCustomAttribute<RouteAttribute>()?
                    .Template;

                foreach (var method in controllerType.GetMethods(BindingFlags.Instance | BindingFlags.Public))
                {

                    var endpointAttr = method.GetCustomAttribute<AiQueryableEndpointAttribute>();

                    if (endpointAttr is null)

                        continue;

                    var httpAttr = method

                        .GetCustomAttributes()

                        .FirstOrDefault(a =>

                            a.GetType().IsAssignableTo(typeof(HttpMethodAttribute)))

                        as HttpMethodAttribute;

                    var route = CombineRoutes(controllerRoute, httpAttr?.Template);

                    var fields = new List<AiFieldCatalogItem>();

                    if (endpointAttr.ResponseDto is not null)

                    {

                        fields.AddRange(ScanDtoFields(endpointAttr.ResponseDto));

                    }

                    result.Add(new AiEndpointCatalogItem

                    {

                        Resource = endpointAttr.Resource,

                        Intent = endpointAttr.Intent,

                        Controller = controllerType.Name,

                        Action = method.Name,

                        Route = route,

                        AllowedOperations = endpointAttr.AllowedOperations,

                        RequestDto = endpointAttr.RequestDto?.Name,

                        ResponseDto = endpointAttr.ResponseDto?.Name,

                        Fields = fields

                    });

                }

            }

            return result;

        }

        private static IEnumerable<AiFieldCatalogItem> ScanDtoFields(Type dtoType)

        {

            return dtoType

                .GetProperties(BindingFlags.Instance | BindingFlags.Public)

                .Select(p => new

                {

                    Property = p,

                    Attribute = p.GetCustomAttribute<AiQueryableFieldAttribute>()

                })

                .Where(x => x.Attribute is not null)

                .Select(x => new AiFieldCatalogItem

                {

                    Name = x.Attribute!.Name ?? ToCamelCase(x.Property.Name),

                    PropertyName = x.Property.Name,

                    Type = GetFriendlyTypeName(x.Property.PropertyType),

                    Description = x.Attribute.Description,

                    Aliases = x.Attribute.Aliases,

                    SupportsFiltering = x.Attribute.SupportsFiltering,

                    SupportsSorting = x.Attribute.SupportsSorting

                });

        }

        private static string? CombineRoutes(string? controllerRoute, string? actionRoute)

        {

            var route = string.Join("/",

                new[] { controllerRoute, actionRoute }

                    .Where(x => !string.IsNullOrWhiteSpace(x))

                    .Select(x => x!.Trim('/')));

            return string.IsNullOrWhiteSpace(route) ? null : "/" + route;

        }

        private static string ToCamelCase(string value)

        {

            if (string.IsNullOrWhiteSpace(value))

                return value;

            return char.ToLowerInvariant(value[0]) + value[1..];

        }

        private static string GetFriendlyTypeName(Type type)

        {

            var nullableType = Nullable.GetUnderlyingType(type);

            if (nullableType is not null)

                return $"{GetFriendlyTypeName(nullableType)}?";

            if (type == typeof(string)) return "string";

            if (type == typeof(int)) return "int";

            if (type == typeof(long)) return "long";

            if (type == typeof(decimal)) return "decimal";

            if (type == typeof(double)) return "double";

            if (type == typeof(bool)) return "bool";

            if (type == typeof(DateTime)) return "datetime";

            if (type.IsEnum) return "enum";

            return type.Name;

        }
        }
}