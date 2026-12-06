using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Shared.ResultModels
{
    public enum ErrorType
    {
        ValidationError,
        ApplicationError,
        NotFound,
        DatabaseError,
        Conflict,
    }
}