using System.Collections.Generic;

namespace Youxel.Pagination
{
    public class QueryResult<T>
    {
        public int Totalcount { get; set; }
        public int PaginationCount { get; set; }
        public IEnumerable<T> Items { get; set; }
    }
}
