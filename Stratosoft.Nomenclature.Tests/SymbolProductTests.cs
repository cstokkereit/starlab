#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.

namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// A class for performing unit tests on the <see cref="SymbolProduct"/> class.
    /// </summary>
    public class SymbolProductTests
    {
        private readonly IEnumerable<ISymbol> symbols = [new Symbol("kg"), new Symbol("m"), new Symbol("s", false, false, string.Empty, "-2")]; // An array containing the symbols that comprise the symbol product used in the unit tests.

        /// <summary>
        /// Test that the <see cref="SymbolProduct(IEnumerable{ISymbol}"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestIEnumerableConstructor()
        {
            var product = new SymbolProduct(symbols);

            Assert.That(product, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct(IEnumerable{ISymbol}, string"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestIEnumerableAndStringConstructor()
        {
            var product = new SymbolProduct(symbols, "x");

            Assert.That(product, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct(IEnumerable{ISymbol}, ISymbol"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestIEnumerableAndISymbolConstructor()
        {
            var product = new SymbolProduct(symbols, new Symbol("·"));

            Assert.That(product, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct.Terms"/> property works correctly.
        /// </summary>
        [Test]
        public void TestGetTerms()
        {
            var product = new SymbolProduct(symbols);

            Assert.That(product.Terms, Is.EqualTo(3));
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct.ToHtml()"/> function works correctly when the symbol product contains a single term.
        /// </summary>
        [Test]
        public void TestToHtmlForSingleTerm()
        {
            var product = new SymbolProduct([new Symbol("N")]);

            Assert.That(product.ToHtml(), Is.EqualTo("N"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct.ToHtml()"/> function works correctly when the symbol product contains multiple terms.
        /// </summary>
        [Test]
        public void TestToHtmlForMultipleTerms()
        {
            var product = new SymbolProduct(symbols);

            Assert.That(product.ToHtml(), Is.EqualTo("kg m s<sup>-2</sup>"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct.ToHtml()"/> function works correctly when the symbol product contains multiple terms and the separator has been specified.
        /// </summary>
        [Test]
        public void TestToHtmlForMultipleTermsWithCrossSeparator()
        {
            var product = new SymbolProduct(symbols, "×");

            Assert.That(product.ToHtml(), Is.EqualTo("kg×m×s<sup>-2</sup>"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct.ToHtml()"/> function works correctly when the symbol product contains multiple terms and the separator has been specified.
        /// </summary>
        [Test]
        public void TestToHtmlForMultipleTermsWithDotSeparator()
        {
            var product = new SymbolProduct(symbols, "·");

            Assert.That(product.ToHtml(), Is.EqualTo("kg·m·s<sup>-2</sup>"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct(IEnumerable{ISymbol}"/> constructor works correctly when empty terms are included in the collection.
        /// </summary>
        [Test]
        public void TestToHtmlWithEmptyTerms()
        {
            var product = new SymbolProduct([new Symbol("kg"), new Symbol("m"), Symbol.Empty, new Symbol("s", false, false, string.Empty, "-2")]);

            Assert.That(product.ToHtml(), Is.EqualTo("kg m s<sup>-2</sup>"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolProduct(IEnumerable{ISymbol}"/> constructor works correctly when null terms are included in the collection.
        /// </summary>
        [Test]
        public void TestToHtmlWithNullTerms()
        {
            var product = new SymbolProduct([new Symbol("kg"), new Symbol("m"), null, new Symbol("s", false, false, string.Empty, "-2")]);

            Assert.That(product.ToHtml(), Is.EqualTo("kg m s<sup>-2</sup>"));
        }
    }
}
