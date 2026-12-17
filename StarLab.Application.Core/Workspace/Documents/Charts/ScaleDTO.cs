namespace StarLab.Application.Workspace.Documents.Charts
{
    /// <summary>
    /// A data transfer object that represents a chart axis scale.
    /// </summary>
    public class ScaleDTO
    {
        public ScaleDTO()
        {
            MajorTickMarks = new TickMarksDTO();
            MinorTickMarks = new TickMarksDTO();
            TickLabels = new TickLabelsDTO();

            Colour = string.Empty;
        }

        public bool Autoscale;

        public string Colour;

        public TickMarksDTO MajorTickMarks;

        public double Maximum;

        public double Minimum;

        public TickMarksDTO MinorTickMarks;

        public bool Reversed;

        public TickLabelsDTO TickLabels;

        public bool Visible;
    }
}
