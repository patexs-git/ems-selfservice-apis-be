using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Entities
{
    public interface ITranslation
    {
        Guid Id { get; set; }
        string Language { get; set; }
        string Name { get; set; }
        bool IsActive { get; set; }
    }
}
