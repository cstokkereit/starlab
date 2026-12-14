using StarLab.Presentation.Workspace.Documents;
using System.Reflection;

namespace StarLab.Presentation.Configuration
{
    /// <summary>
    /// Provides access to the application configuration.
    /// </summary>
    public class ApplicationConfiguration : IApplicationConfiguration
    {
        private const string ASSEMBLY = "StarLab.Application";

        private const string OVERLAY = "Overlay.json";

        private readonly List<IDocumentDefinition> documentDefinitions = new List<IDocumentDefinition>(); // A list containing the available document definitions.

        private readonly List<string> overlays = new List<string>(); // A list containing the names of the available chart overlays.

        /// <summary>
        /// Initialises a new instance of the <see cref="ApplicationConfiguration"/> class.
        /// </summary>
        public ApplicationConfiguration()
        {
            LoadDocumentTypes();
            LoadOverlays();
        }

        /// <summary>
        /// Gets the available document definitions.
        /// </summary>
        public IEnumerable<IDocumentDefinition> DocumentDefinitions => documentDefinitions;

        /// <summary>
        /// Gets the names of the available chart overlays.
        /// </summary>
        public IEnumerable<string> Overlays => overlays;

        /// <summary>
        /// Loads the available document definitions.
        /// </summary>
        private void LoadDocumentTypes()
        {
            documentDefinitions.Add(new DocumentDefinition("ColourMagnitudeDiagram", "Colour-Magnitude Diagram", "", DocumentTypes.Chart, "ColourMagnitudeDiagram32X32", "ColourMagnitudeDiagram"));
            documentDefinitions.Add(new DocumentDefinition("ColourColourDiagram", "Colour-Colour Diagram", "", DocumentTypes.Chart, "ColourColourDiagram32X32", "ColourColourDiagram"));
            documentDefinitions.Add(new DocumentDefinition("AstrometricDataTable", "Astrometric Data Table", "", DocumentTypes.Table, "Table32X32", "Table"));
            documentDefinitions.Add(new DocumentDefinition("PhotometricDataTable", "Photometric Data Table", "", DocumentTypes.Table, "Table32X32", "Table"));
            documentDefinitions.Add(new DocumentDefinition("SpectroscopicDataTable", "Spectroscopic Data Table", "", DocumentTypes.Table, "Table32X32", "Table"));
            documentDefinitions.Add(new DocumentDefinition("CustomTable", "Custom Table", "", DocumentTypes.Table, "Table32X32", "Table"));
        }

        /// <summary>
        /// Loads the names of the available chart overlays.
        /// </summary>
        private void LoadOverlays()
        {
            var assembly = Assembly.Load(ASSEMBLY);

            foreach (var resource in assembly.GetManifestResourceNames())
            {
                if (resource.EndsWith(OVERLAY))
                {
                    var parts = resource.Split('.');
                    overlays.Add(parts[3]);
                }
            }
        }
    }
}
