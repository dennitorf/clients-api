using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Contoso.Clients.Application.Common.Models
{
    public class AiFieldCatalogItem
    {
        public string Name { get; set; } = default!;

        public string PropertyName { get; set; } = default!;

        public string Type { get; set; } = default!;

        public string? Description { get; set; }

        public string[] Aliases { get; set; } = [];

        public bool SupportsFiltering { get; set; }

        public bool SupportsSorting { get; set; }
    }
}