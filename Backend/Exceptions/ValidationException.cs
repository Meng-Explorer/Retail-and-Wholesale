namespace Retail_and_Wholscale.Exceptions
{
    public class ValidationException : Exception
    {
        public List<string> Errors { get; set; }

        public ValidationException(List<string> errors) : base("Validation fail")
        {
            Errors = errors;
        }
    }
}
