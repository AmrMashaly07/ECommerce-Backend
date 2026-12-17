namespace Domain.Shared
{
    public interface IValidationResult
    {
        public static readonly Error validationerror = new("ValidationError", "The value is not valid.");
        Error[] errors { get; }

    }
}
