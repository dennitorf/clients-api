using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Contoso.Clients.Application.Common.Attributes.AI
{
    public class AiQueryableEndpointAttribute : Attribute
    {
        public string Intent  { set; get; }
        public string Resource { set; get; }
        public Type ResponseDto { set; get; }
        public List<AllowedEndpointOperation> AllowedOperations { set; get; }
    }
}