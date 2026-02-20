using Microsoft.Extensions.Options;

namespace DataManagement.Desktop.Helpers
{
    public class SimpleOptions<T> : IOptions<T> where T : class, new()
    {
        public T Value { get; }

        public SimpleOptions(T value)
        {
            Value = value;
        }

        public SimpleOptions()
        {
            Value = new T();
        }
    }
}