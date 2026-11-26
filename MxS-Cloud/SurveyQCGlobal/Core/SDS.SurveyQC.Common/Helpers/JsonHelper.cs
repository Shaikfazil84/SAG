using System.Text.Json;

namespace SDS.SurveyQC.Common.Helpers
{
    /// <summary>
    /// Provides helper methods for JSON serialization and conversion.
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// Converts a value to a JsonElement.
        /// </summary>
        /// <typeparam name="T">The type of the value to convert.</typeparam>
        /// <param name="value">The value to convert to JsonElement.</param>
        /// <returns>A JsonElement representing the serialized value.</returns>
        public static JsonElement ConvertToJsonElement<T>(T value)
        {
            string jsonString = JsonSerializer.Serialize(value);
            using JsonDocument document = JsonDocument.Parse(jsonString);
            return document.RootElement.Clone();
        }
    }
}
