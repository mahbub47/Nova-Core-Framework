namespace NovaCoreFramework.Validation.Attributes
{
    public class MaxLengthAttribute : ValidationAttribute
    {
        private readonly int _max;

        public MaxLengthAttribute(int max) => _max = max;
        public override string GetErrormessage(string fieldName) => ErrorMessage ?? $"{fieldName} must be at most {_max} characters";

        public override bool IsValid(object? value)
        {
            if (value == null) return true;

            if(value is string str)
            {
                return str.Length <= _max;
            }

            return false;
        }
    }
}
