using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Contoso.Clients.Application.Common.Models
{
    public class AiEndpointCatalogItem
    {
        public string Resource { get; set; } = default!;

        public string Intent { get; set; } = default!;

        public string Controller { get; set; } = default!;

        public string Action { get; set; } = default!;

        public string? Route { get; set; }

        public string[] AllowedOperations { get; set; } = [];

        public string? RequestDto { get; set; }

        public string? ResponseDto { get; set; }

        public List<AiFieldCatalogItem> Fields { get; set; } = [];
    }
}