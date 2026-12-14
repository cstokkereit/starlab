using AutoMapper;

namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A use case that adds an overlay to a chart.
    /// </summary>
    internal class AddChartOverlayUseCase : UseCase<IChartOutputPort>, IUseCase<AddChartOverlayUseCaseArgs>
    {
        private readonly IOverlayDataProvider overlayData; // A data provider that imports and caches the overlay data.

        /// <summary>
        /// Initialises a new instance of the <see cref="AddChartOverlayUseCase"/> class.
        /// </summary>
        /// <param name="outputPort">Updates the UI in response to the execution of the use case.</param>
        /// <param name="mapper">Maps model objects to data transfer objects and vice versa.</param>
        /// <param name="overlayData">An <see cref="IOverlayDataProvider"/> that imports and caches the overlay data.</param>
        /// <param name="factory">An <see cref="IUseCaseFactory"/> that will be used to create use cases.</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AddChartOverlayUseCase(IChartOutputPort outputPort, IMapper mapper, IOverlayDataProvider overlayData, IUseCaseFactory factory)
            : base(outputPort, mapper)
        {
            ArgumentNullException.ThrowIfNull(factory, nameof(factory));

            this.overlayData = overlayData ?? throw new ArgumentNullException(nameof(overlayData));
        }

        /// <summary>
        /// Executes the use case.
        /// </summary>
        /// <param name="args">The <see cref="AddChartOverlayUseCaseArgs"/> that provide all of the information required to execute the use case.</param>
        public void Execute(AddChartOverlayUseCaseArgs args)
        {
            var chart = new Chart(args.Chart);

            var dto = CreateOverlay(args);

            OutputPort.AddOverlay(dto);

            chart.AddOverlay(dto);

            OutputPort.ApplyChanges(Mapper.Map<ChartDTO>(chart));
        }

        /// <summary>
        /// Creates an <see cref="OverlayDTO"/> that includes the data required to plot the overlay elements.
        /// </summary>
        /// <param name="args">An <see cref="AddChartOverlayUseCaseArgs"/> that specifies the content and format of the overlay.</param>
        private OverlayDTO CreateOverlay(AddChartOverlayUseCaseArgs args)
        {
            var overlay = new OverlayDTO
            {
                Colour = args.Colour,
                Font = new FontDTO
                {
                    Family = args.Font,
                    Size = args.FontSize
                },
                Name = args.Overlay,
                Visible = true
            };

            var data = overlayData.GetOverlayData(args.Overlay);

            var dtos = new List<OverlayLabelDTO>();

            foreach (var label in data.Labels)
            {
                try
                {
                    dtos.Add(new OverlayLabelDTO
                    {
                        X = label.Point.GetCoordinate(args.Chart.X1.Data),
                        Y = label.Point.GetCoordinate(args.Chart.Y1.Data),
                        Text = label.Text
                    });
                }
                catch (KeyNotFoundException)
                {
                    // Do Nothing
                }
            }

            overlay.Labels = dtos;

            return overlay;
        }
    }
}
