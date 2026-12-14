using StarLab.Shared;
using System.Reflection;
using System.Text.Json;

namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// Provides access to the data used to generate the chart overlays.
    /// </summary>
    public class OverlayDataProvider : IOverlayDataProvider
    {
        private readonly Dictionary<string, IOverlayData> data = new Dictionary<string, IOverlayData>(); // A dictionary containing the cached overlay data indexed by overlay name.

        /// <summary>
        /// Gets the data for the specified overlay.
        /// </summary>
        /// <param name="name">The name of the overlay.</param>param>
        /// <returns>An <see cref="IOverlayData"/> that contains the overlay data.</returns>
        public IOverlayData GetOverlayData(string name)
        {
            if (!data.TryGetValue(name, out IOverlayData? overlayData))
            {
                overlayData = LoadData(name);
                data.Add(name, overlayData);
            }

            return overlayData;
        }

        /// <summary>
        /// Loads the data for the specified overlay.
        /// </summary>
        /// <param name="name">The name of the overlay.</param>
        /// <returns>An <see cref="IOverlayData"/> that contains the overlay data.</returns>
        /// <exception cref="Exception"></exception>
        private static IOverlayData LoadData(string name)
        {
            var json = GetEmbeddedResource(name);

            JsonOverlay? overlay = JsonSerializer.Deserialize<JsonOverlay>(json);

            if (overlay != null)
            {
                OverlayData overlayData = new OverlayData();

                if (overlay.Labels != null && overlay.Labels.Count != 0)
                {
                    overlayData.SetData(LoadLabelData(overlay.Labels));
                }

                // TODO : Do the same for lines, curves and shapes

                return overlayData;
            }

            throw new Exception(ExceptionMessages.OverlayDataCouldNotBeLoaded(name));
        }

        /// <summary>
        /// Loads the data contained within an embedded resource file.
        /// </summary>
        /// <param name="resource">The name of the embedded resource.</param>
        /// <returns>A string representation of the data in the embedded resource file.</returns>
        /// <exception cref="Exception"></exception>
        private static string GetEmbeddedResource(string resource)
        {
            var assembly = Assembly.GetExecutingAssembly();

            using Stream? stream = assembly.GetManifestResourceStream($"StarLab.Application.Resources.{resource}.json") ?? throw new Exception(ExceptionMessages.EmbeddedResourceNotFound(resource));

            using StreamReader reader = new StreamReader(stream);

            return reader.ReadToEnd();
        }

        /// <summary>
        /// Loads the label data.
        /// </summary>
        /// <param name="jsonLabels">An <see cref="IEnumerable{JsonLabel}"/> containing the deserialized JSON data.</param>
        /// <returns>An <see cref="IEnumerable{ILabelData}"/> containing the label data.</returns>
        private static IEnumerable<ILabelData> LoadLabelData(IEnumerable<JsonLabel> jsonLabels)
        {
            var labels = new List<ILabelData>();

            foreach (var jsonLabel in jsonLabels)
            {
                if (!string.IsNullOrEmpty(jsonLabel.Text) && jsonLabel.Coordinates != null)
                {
                    labels.Add(new LabelData(jsonLabel.Coordinates, jsonLabel.Text));
                }
            }

            return labels;
        }
    }
}
