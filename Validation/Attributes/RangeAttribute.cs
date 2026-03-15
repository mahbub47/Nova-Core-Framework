namespace NovaCoreFramework.Validation.Attributes
{
    public class RangeAttribute : ValidationAttribute
    {
        private readonly int _min;
        private readonly int _max;

        public RangeAttribute(int min, int max)
        {
            _min = min;
            _max = max;
        }

        public override string GetErrormessage(string fieldName) => ErrorMessage ?? $"{fieldName} must be in between {_min} and {_max}";

        public override bool IsValid(object? value)
        {
            if(value == null) return true;

            try
            {
                double num = Convert.ToDouble(value);
                return num >= _min && num <= _max;
            }
            catch { return false; }
        }
    }
}
