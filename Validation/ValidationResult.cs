namespace NovaCoreFramework.Validation;
    public class ValidationResult<T>
    {
        public T? Value { get; set; }

        public bool IsValid => Errors.Count == 0;

        public Dictionary<string, List<string>> Errors { get; set; } = new();

        public void AddError(string field,string message)
        {
            if(!Errors.ContainsKey(field))
                Errors[field] = new List<string>();
            Errors[field].Add(message);
        }
    }
