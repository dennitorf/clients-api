using System.Linq;

namespace Contoso.Clients.Common.Helpers.Data
{
    public class DataResponse<T>
    {
        public int Total { set; get; }
        public IQueryable<T> Data { set; get; }
    }
}