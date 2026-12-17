using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstraction
{
    public interface IUserContext
    {
        Guid UserId { get; }
    }
}
