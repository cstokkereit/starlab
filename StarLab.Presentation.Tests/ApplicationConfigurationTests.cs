using StarLab.Presentation.Configuration;

namespace StarLab.Presentation
{
    /// <summary>
    /// A class for performing unit tests on the <see cref="ApplicationConfiguration"/> class.
    /// </summary>
    public class ApplicationConfigurationTests
    {
        /// <summary>
        /// Test that the <see cref="ApplicationConfiguration()"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstruction()
        {
            var config = new ApplicationConfiguration();

            Assert.That(config, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="ApplicationConfiguration.DocumentDefinitions"/> property returns the correct values.
        /// </summary>
        [Test]
        public void TestGetDocumentDefinitions()
        {
            Assert.Fail();
        }

        /// <summary>
        /// Test that the <see cref="ApplicationConfiguration.Overlays"/> property returns the correct values.
        /// </summary>
        [Test]
        public void TestGetOverlays()
        {
            var config = new ApplicationConfiguration();

            var overlays = new List<string>(config.Overlays);

            Assert.That(overlays, Is.Not.Null);
            Assert.That(overlays, Has.Count.EqualTo(2));

            Assert.That(overlays, Contains.Item("NamedStarsOverlay"));
            Assert.That(overlays, Contains.Item("SunOverlay"));
        }
    }
}
