namespace StarLab.Application.Workspace.Documents.Charts.Overlays
{
    /// <summary>
    /// A class for performing unit tests on the <see cref="OverlayDataProvider"/> class.
    /// </summary>
    public class OverlayDataProviderTests
    {
        /// <summary>
        /// Test that the <see cref="OverlayDataProvider()"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstruction()
        {
            var provider = new OverlayDataProvider();

            Assert.That(provider, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="OverlayDataProvider.GetNamedStarsOverlayData()"/> method works correctly.
        /// </summary>
        [Test]
        public void TestGetNamedStarsOverlayData()
        {
            var provider = new OverlayDataProvider();

            var data = provider.GetOverlayData("NamedStarsOverlay");

            Assert.That(data, Is.Not.Null);

            Assert.That(data.Labels, Is.Not.Null);

            var labels = new List<ILabelData>(data.Labels);

            Assert.That(labels, Has.Count.EqualTo(159));

            var first = labels[0];

            Assert.That(first.Text, Is.EqualTo("Acamar"));

            Assert.That(first.Point, Is.Not.Null);

            Assert.That(first.Point.GetCoordinate("EffectiveTemperature"), Is.EqualTo(7600));
            Assert.That(first.Point.GetCoordinate("AbsoluteMagnitude"), Is.EqualTo(-0.59));
            Assert.That(first.Point.GetCoordinate("ColourIndex(B-V)"), Is.EqualTo(0.128));
            Assert.That(first.Point.GetCoordinate("ColourIndex(U-B)"), Is.EqualTo(0.14));
            Assert.That(first.Point.GetCoordinate("SpectralClass"), Is.EqualTo(23));
            Assert.That(first.Point.GetCoordinate("Luminosity"), Is.EqualTo(56));

            var last = labels[156];

            Assert.That(last.Text, Is.EqualTo("Zubeneschamali"));

            Assert.That(last.Point, Is.Not.Null);

            Assert.That(last.Point.GetCoordinate("EffectiveTemperature"), Is.EqualTo(11900));
            Assert.That(last.Point.GetCoordinate("AbsoluteMagnitude"), Is.EqualTo(-1.16));
            Assert.That(last.Point.GetCoordinate("ColourIndex(B-V)"), Is.EqualTo(-0.106));
            Assert.That(last.Point.GetCoordinate("ColourIndex(U-B)"), Is.EqualTo(-0.359));
            Assert.That(last.Point.GetCoordinate("SpectralClass"), Is.EqualTo(18));
            Assert.That(last.Point.GetCoordinate("Luminosity"), Is.EqualTo(413));
        }

        /// <summary>
        /// Test that the <see cref="OverlayDataProvider.GetMagnitudeClassesOverlayData()"/> method works correctly.
        /// </summary>
        [Test]
        public void TestGetMagnitudeClassesOverlayData()
        {
            //var provider = new OverlayDataProvider();

            //var data = provider.GetMagnitudeClassesOverlayData();

            //Assert.That(data, Is.Not.Null);
        }

        /// <summary>
        /// 
        /// </summary>
        [Test]
        public void TestGetSunOverlayData()
        {
            var provider = new OverlayDataProvider();

            var data = provider.GetOverlayData("SunOverlay");

            Assert.That(data, Is.Not.Null);

            Assert.That(data.Labels, Is.Not.Null);

            var labels = new List<ILabelData>(data.Labels);

            Assert.That(labels, Has.Count.EqualTo(1));

            var label = labels[0];

            Assert.That(label.Text, Is.EqualTo("Sun"));

            var point = label.Point;

            Assert.That(point, Is.Not.Null);

            Assert.That(point.GetCoordinate("EffectiveTemperature"), Is.EqualTo(5778));
            Assert.That(point.GetCoordinate("AbsoluteMagnitude"), Is.EqualTo(4.83));
            Assert.That(point.GetCoordinate("ColourIndex(B-V)"), Is.EqualTo(0.626));
            Assert.That(point.GetCoordinate("ColourIndex(U-B)"), Is.EqualTo(0.15));
            Assert.That(point.GetCoordinate("SpectralClass"), Is.EqualTo(45));
            Assert.That(point.GetCoordinate("Luminosity"), Is.EqualTo(1));
        }
    }
}
