namespace NovaCoreFramework.Validation.Attributes
{
    public class RequiredAttribute : ValidationAttribute
    {
        public override string GetErrormessage(string fieldName) => ErrorMessage ?? $"{fieldName} is required";

        public override bool IsValid(object? value)
        {
            if(value == null) return false;

            if(value is string str)
                return !string.IsNullOrWhiteSpace(str);

            return true;
        }
    }
}
