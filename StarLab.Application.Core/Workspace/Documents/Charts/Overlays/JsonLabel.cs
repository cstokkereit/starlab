using System.Text.Json.Serialization;

namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A POCO representation of an overlay label used for JSON deserialisation.
    /// </summary>
    public class JsonLabel
    {
        [JsonPropertyName("coordinates")]
        public List<JsonCoordinate>? Coordinates { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
