namespace StarLab.Presentation.Workspace.Documents.Charts
{
    /// <summary>
    /// 
    /// </summary>
    internal class ColourMagnitudeChartTickLabelGenerator
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static IEnumerable<ITickLabel> CreateTickLabels(IAxis axis, double span)
        {
            switch (axis.Data)
            {
                case "Spectral Class":
                    return CreateSpectralClassTickLabels(span);

                default:
                    return new List<ITickLabel>();
            }
        }

        /// <summary>
        /// Generates a sequence of tick labels for the spectral classes from O2 to M9.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{ITickLabel}"/> containing the tick labels.</returns>
        private static IEnumerable<ITickLabel> CreateSpectralClassTickLabels(double span)
        {
            var labels = new List<ITickLabel>();

            int step = 5;

            if (span < 20)
            {
                for (int n = 2; n < 10; n++)
                {
                    labels.Add(new TickLabel(n, $"O{n}"));
                }

                step = 1;
            }
            else
            {
                labels.Add(new TickLabel(2, "O2"));
                labels.Add(new TickLabel(5, "O5"));
            }

            for (var n = 10; n < 70; n += step)
            {
                switch (n)
                {
                    //case < 10:
                    //    labels.Add(new TickLabel(n, $"O{n}"));
                    //    break;

                    case > 9 and < 20:
                        labels.Add(new TickLabel(n, $"B{n - 10}"));
                        break;

                    case > 19 and < 30:
                        labels.Add(new TickLabel(n, $"A{n - 20}"));
                        break;

                    case > 29 and < 40:
                        labels.Add(new TickLabel(n, $"F{n - 30}"));
                        break;

                    case > 39 and < 50:
                        labels.Add(new TickLabel(n, $"G{n - 40}"));
                        break;

                    case > 49 and < 60:
                        labels.Add(new TickLabel(n, $"K{n - 50}"));
                        break;

                    case > 59 and < 70:
                        labels.Add(new TickLabel(n, $"M{n - 60}"));
                        break;
                }
            }

            return labels;
        }
    }
}
