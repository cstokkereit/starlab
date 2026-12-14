using System.Text.Json.Serialization;

namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A POCO representation of a chart overlay used for JSON deserialisation.
    /// </summary>
    public class JsonOverlay
    {
        [JsonPropertyName("labels")]
        public List<JsonLabel>? Labels { get; set; }
    }
}
