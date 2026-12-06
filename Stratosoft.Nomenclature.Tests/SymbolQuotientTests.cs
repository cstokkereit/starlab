#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.

namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// A class for performing unit tests on the <see cref="SymbolQuotient"/> class.
    /// </summary>
    public class SymbolQuotientTests
    {
        /// <summary>
        /// Test that the <see cref="SymbolQuotient(IEnumerable{ISymbol}, IEnumerable{ISymbol})"/> constructor throws an exception when the denominator is constructed from an empty collection.
        /// </summary>
        [Test]
        public void TestConstructorThrowsArgumentExceptionWhenDenominatorIsEmptyCollection()
        {
            var numerator = new Symbol("kg");

            Assert.Throws<ArgumentException>(() => new SymbolQuotient([numerator], []));
        }
        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor throws an exception when the denominator is the Empty symbol.
        /// </summary>
        [Test]
        public void TestConstructorThrowsArgumentExceptionWhenDenominatorIsEmpty()
        {
            var numerator = new Symbol("kg");

            Assert.Throws<ArgumentException>(() => new SymbolQuotient(numerator, Symbol.Empty));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor throws an exception when the denominator is null.
        /// </summary>
        [Test]
        public void TestConstructorThrowsArgumentNullExceptionWhenDenominatorIsNull()
        {
            var numerator = new Symbol("kg");

            Assert.Throws<ArgumentNullException>(() => new SymbolQuotient(numerator, null));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(IEnumerable{ISymbol}, IEnumerable{ISymbol})"/> constructor throws an exception when the numerator is constructed from an empty collection.
        /// </summary>
        [Test]
        public void TestConstructorThrowsArgumentExceptionWhenNumeratorIsEmptyCollection()
        {
            var denominator = new Symbol("s");

            Assert.Throws<ArgumentException>(() => new SymbolQuotient([], [denominator]));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor throws an exception when the numerator is the Empty symbol.
        /// </summary>
        [Test]
        public void TestConstructorThrowsArgumentExceptionWhenNumeratorIsEmpty()
        {
            var denominator = new Symbol("s");

            Assert.Throws<ArgumentException>(() => new SymbolQuotient(Symbol.Empty, denominator));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor throws an exception when the numerator is null.
        /// </summary>
        [Test]
        public void TestConstructorThrowsArgumentNullExceptionWhenNumeratorIsNull()
        {
            var denominator = new Symbol("s");

            Assert.Throws<ArgumentNullException>(() => new SymbolQuotient(null, denominator));
        }



        /// <summary>
        /// Test that the <see cref="SymbolQuotient(IEnumerable{ISymbol}, IEnumerable{ISymbol})"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithIEnumerables()
        {
            var numerator = new ISymbol[] { new Symbol("kg"), new Symbol("m", false, false, string.Empty, "2") };
            var denominator = new ISymbol[] { new Symbol("s", false, false, string.Empty, "3"), new Symbol("A") };

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(IEnumerable{ISymbol}, IEnumerable{ISymbol}, ISymbol)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithIEnumerablesAndSymbol()
        {
            var numerator = new ISymbol[] { new Symbol("kg"), new Symbol("m", false, false, string.Empty, "2") };
            var denominator = new ISymbol[] { new Symbol("s", false, false, string.Empty, "3"), new Symbol("A") };

            var quotient = new SymbolQuotient(numerator, denominator, new Symbol("·"));

            Assert.That(quotient, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithSymbolProducts()
        {
            var numerator = new SymbolProduct([new Symbol("kg"), new Symbol("m", false, false, string.Empty, "2")]);
            var denominator = new SymbolProduct([new Symbol("s", false, false, string.Empty, "3"), new Symbol("A")]);

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithSymbolProductAndSymbol()
        {
            var numerator = new SymbolProduct([new Symbol("kg"), new Symbol("m")]);
            var denominator = new Symbol("s");

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithSymbolAndSymbolProduct()
        {
            var numerator = new Symbol("kg");
            var denominator = new SymbolProduct([new Symbol("m"), new Symbol("s", false, false, string.Empty, "2")]);

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient(ISymbol, ISymbol)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithSymbols()
        {
            var numerator = new Symbol("m");
            var denominator = new Symbol("s");

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient.ToHtml()"/> function works correctly when there are multiple terms in the denominator.
        /// </summary>
        [Test]
        public void TestToHtmlWithMultipleTermsInTheDenominator()
        {
            var numerator = new Symbol("kg");
            var denominator = new SymbolProduct([new Symbol("m"), new Symbol("s", false, false, string.Empty, "2")]);

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient.ToHtml(), Is.EqualTo("kg/(m s<sup>2</sup>)"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient.ToHtml()"/> function works correctly when there are multiple terms in the numerator.
        /// </summary>
        [Test]
        public void TestToHtmlWithMultipleTermsInTheNumerator()
        {
            var numerator = new SymbolProduct([new Symbol("kg"), new Symbol("m")]);
            var denominator = new Symbol("s");

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient.ToHtml(), Is.EqualTo("kg m/s"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient.ToHtml()"/> function works correctly when there are multiple terms in both the numerator and the denominator.
        /// </summary>
        [Test]
        public void TestToHtmlWithMultipleTermsInBothNumeratorAndDenominator()
        {
            var numerator = new SymbolProduct([new Symbol("kg"), new Symbol("m", false, false, string.Empty, "2")]);
            var denominator = new SymbolProduct([new Symbol("s", false, false, string.Empty, "3"), new Symbol("A")]);

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient.ToHtml(), Is.EqualTo("kg m<sup>2</sup>/(s<sup>3</sup> A)"));
        }

        /// <summary>
        /// Test that the <see cref="SymbolQuotient.ToHtml()"/> function works correctly when there is a single term in both the numerator and the denominator.
        /// </summary>
        [Test]
        public void TestToHtmlWithASingleTermInBothNumeratorAndDenominator()
        {
            var numerator = new Symbol("m");
            var denominator = new Symbol("s");

            var quotient = new SymbolQuotient(numerator, denominator);

            Assert.That(quotient.ToHtml(), Is.EqualTo("m/s"));
        }
    }
}
