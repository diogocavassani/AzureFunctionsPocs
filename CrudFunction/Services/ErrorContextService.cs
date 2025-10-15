using System.Collections.Concurrent;

namespace CrudFunction.Services
{
    public class ErrorContextService
    {
        private readonly ConcurrentDictionary<string, object> _contextData = new();

        public void SetInputData(string invocationId, object input)
        {
            _contextData.TryAdd(invocationId, input);
        }

        public object? GetInputData(string invocationId)
        {
            _contextData.TryGetValue(invocationId, out var input);
            return input;
        }

        public void RemoveInputData(string invocationId)
        {
            _contextData.TryRemove(invocationId, out _);
        }
    }
}
