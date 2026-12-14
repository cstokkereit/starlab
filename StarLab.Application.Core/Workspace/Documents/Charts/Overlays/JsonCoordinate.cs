using System.Text.Json.Serialization;

namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A POCO representation of a named coordinate used for JSON deserialisation.
    /// </summary>
    public class JsonCoordinate
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }
    }
}
