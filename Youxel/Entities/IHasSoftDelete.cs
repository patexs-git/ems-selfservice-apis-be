using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Entities
{
    public interface IHasSoftDelete
    {
        public bool? IsDeleted { get; set; }
    }
}
