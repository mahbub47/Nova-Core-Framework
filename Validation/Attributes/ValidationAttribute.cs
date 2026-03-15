namespace NovaCoreFramework.Validation.Attributes
{
    public abstract class ValidationAttribute : Attribute
    {
        public string? ErrorMessage { get; set; }

        public abstract bool IsValid(object? value);
        public abstract string GetErrormessage(string fieldName);
    }
}
