namespace NovaCoreFramework.Validation.Attributes
{
    public class EmailAddressAttribute : ValidationAttribute
    {
        public override string GetErrormessage(string fieldName) => ErrorMessage ?? $"{fieldName} must be a valid email";

        public override bool IsValid(object? value)
        {
            if(value is string str)
                return str.Contains("@") && str.Contains(".");
            return false;
        }
    }
}
