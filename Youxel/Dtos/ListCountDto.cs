using System.Collections.Generic;

namespace Youxel.Dtos
{
    public class ListCountDto<T>
    {
        public int Count { get; set; }
        public int GroupCount { get; set; }
        public List<T> Data { get; set; }
    }
}
