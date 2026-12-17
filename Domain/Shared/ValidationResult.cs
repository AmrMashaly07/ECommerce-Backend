using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Shared
{
    public class ValidationResult : Result, IValidationResult
    {
        private ValidationResult(Error[] errors) : base(false,IValidationResult.validationerror)
        {
            this.errors = errors;

        }
        public Error[] errors { get; }
        public static ValidationResult WithErrors(Error[] errors) => new(errors);

    }
}
