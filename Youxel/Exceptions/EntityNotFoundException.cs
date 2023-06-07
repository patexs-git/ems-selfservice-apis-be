using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Exceptions
{
    public class EntityNotFoundException : YouxelException
    {
        public EntityNotFoundException() : base("Entity not found")
        {

        }
        public EntityNotFoundException(string entityId) : base($"Entity with Id: {entityId} is not found ")
        {

        }
        public EntityNotFoundException(string entityId, Exception innerException) : base($"Entity with Id: {entityId} is not found ", innerException)
        {

        }

    }
}
