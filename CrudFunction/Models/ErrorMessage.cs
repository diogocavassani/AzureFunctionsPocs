using System.Text.Json.Serialization;

namespace CrudFunction.Models
{
    public class ErrorMessage
    {
        [JsonPropertyName("functionName")]
        public string FunctionName { get; set; } = string.Empty;

        [JsonPropertyName("methodName")]
        public string MethodName { get; set; } = string.Empty;

        [JsonPropertyName("errorMessage")]
        public string ErrorMessages { get; set; } = string.Empty;

        [JsonPropertyName("errorType")]
        public string ErrorType { get; set; } = string.Empty;

        [JsonPropertyName("input")]
        public object? Input { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("correlationId")]
        public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
    }
}
