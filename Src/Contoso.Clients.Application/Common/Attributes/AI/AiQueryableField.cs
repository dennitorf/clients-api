using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Contoso.Clients.Application.Common.Attributes.AI
{
    public class AiQueryableField : Attribute
    {
        public string Name { set; get; }
        public List<string> Aliases { set; get; }
        public string Description { set; get; }
    }
}