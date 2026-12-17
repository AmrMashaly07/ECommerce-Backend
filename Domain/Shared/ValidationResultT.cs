using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Shared
{
    public class ValidationResultT<TValue> : Result<TValue>, IValidationResult
    {
        private ValidationResultT(Error[] errors) : base(false, IValidationResult.validationerror, default!)
        {
            this.errors = errors;
        }

        public Error[] errors { get; }
        public static ValidationResultT<TValue> withErrors(Error[] errors) => new(errors);
    }
}
