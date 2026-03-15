namespace NovaCoreFramework.Validation.Attributes
{
    public class MinLengthAttribute : ValidationAttribute
    {
        private readonly int _min;

        public MinLengthAttribute(int min) => _min = min;
        public override string GetErrormessage(string fieldName) => ErrorMessage ?? $"{fieldName} must be at least {_min} characters";

        public override bool IsValid(object? value)
        {
            if (value == null) return true;

            if (value is string str)
            {
                if (string.IsNullOrEmpty(str))
                    return true;

                return str.Length >= _min;
            }

            return false;
        }
    }
}
