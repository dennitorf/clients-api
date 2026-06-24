using Contoso.Clients.Domain.Common;
using System.Collections.Generic;

namespace Contoso.Clients.Domain.Entities.Sample
{
    public class Todo : BaseEntity
    {
        public string Name { set; get; }        
        public virtual ICollection<TodoItem> TodoItems { get; set; }
    }
}
