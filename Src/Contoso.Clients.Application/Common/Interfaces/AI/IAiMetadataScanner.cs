using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Contoso.Clients.Application.Common.Models;

namespace Contoso.Clients.Application.Common.Interfaces.AI
{
    public interface IAiMetadataScanner
    {
         IReadOnlyList<AiEndpointCatalogItem> Scan(params Assembly[] assemblies);
    }
}