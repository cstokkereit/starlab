namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A data transfer object that represents a chart overlay.
    /// </summary>
    public class OverlayDTO
    {
        public OverlayDTO()
        {
            Labels = new List<OverlayLabelDTO>();

            Colour = string.Empty;
            Font = new FontDTO();
            Name = string.Empty;
        }

        public string Colour;

        public FontDTO Font;

        public IEnumerable<OverlayLabelDTO> Labels;

        public string Name;

        public bool Visible;
    }
}
