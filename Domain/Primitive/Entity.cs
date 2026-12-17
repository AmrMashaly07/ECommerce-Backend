using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Primitive
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; }
    }
}
