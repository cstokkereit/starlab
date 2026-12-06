namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// A class for performing unit tests on the <see cref="Symbol"/> class.
    /// </summary>
    public class SymbolTests
    {
        /// <summary>
        /// Test that an exception is thrown when the <see cref="Symbol(string, string, bool, bool, string, string)"/> constructor is called with an empty symbol argument.
        /// </summary>
        [Test]
        public void TestConstructorWithStringArgumentsAndEmptySymbol()
        {
            Assert.Throws<ArgumentException>(() => new Symbol(string.Empty, string.Empty, false, false, string.Empty, string.Empty));
        }

        /// <summary>
        /// Test that an exception is thrown when the <see cref="Symbol(ISymbol, string, bool, bool, ISymbol, ISymbol)"/> constructor is called with an empty symbol argument.
        /// </summary>
        [Test]
        public void TestConstructorWithSymbolArgumentsAndEmptySymbol()
        {
            Assert.Throws<ArgumentException>(() => new Symbol(Symbol.Empty, string.Empty, false, false, Symbol.Empty, Symbol.Empty));
        }

        /// <summary>
        /// Test that the <see cref="Symbol(string)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithStringArgument()
        {
            var symbol = new Symbol("T");

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol(string, bool, bool)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithStringAndTwoBooleanArguments()
        {
            var symbol = new Symbol("T", false, false);

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol(string, bool, bool, int, int)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithStringTwoBooleanAndTwoIntegerArguments()
        {
            var symbol = new Symbol("T", false, false, 1, 2);

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol(string, bool, bool, string, string)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithStringTwoBooleanAndTwoStringArguments()
        {
            var symbol = new Symbol("T", false, false, "1", "2");

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol(Symbol, string, bool, bool, Symbol, Symbol)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithStringTwoBooleanAndThreeSymbolArguments()
        {
            var symbol = new Symbol(Symbol.Empty, "T", false, false, Symbol.Empty, Symbol.Empty);

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol(string, string, bool, bool, int, int)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithTwoStringTwoBooleanAndTwoIntegerArguments()
        {
            var symbol = new Symbol("Δ", "T", false, false, 1, 2);

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol(string, string, bool, bool, string, string)"/> constructor works correctly.
        /// </summary>
        [Test]
        public void TestConstructorWithFourStringAndTwoBooleanArguments()
        {
            var symbol = new Symbol("Δ", "T", false, false, "1", "2");

            Assert.That(symbol, Is.Not.Null);
        }

        /// <summary>
        /// Test that the <see cref="Symbol.Empty"/> property works correctly.
        /// </summary>
        [Test]
        public void TestEmptySymbolPropertyIsNotNull()
        {
            Assert.That(Symbol.Empty, Is.Not.Null);

            Assert.That(Symbol.Empty.ToHtml(), Is.EqualTo(string.Empty));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the bold flag is set.
        /// </summary>
        [Test]
        public void TestToHtmlForBoldSymbol()
        {
            var symbol = new Symbol("Delta", "F", true, false, "1", string.Empty);

            Assert.That(symbol.ToHtml(), Is.EqualTo("Δ<b>F</b><sub>1</sub>"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the italic flag is set.
        /// </summary>
        [Test]
        public void TestToHtmlForItalicSymbol()
        {
            var symbol = new Symbol("Delta", "T", false, true, "1", string.Empty);

            Assert.That(symbol.ToHtml(), Is.EqualTo("Δ<i>T</i><sub>1</sub>"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the symbol is lower case.
        /// </summary>
        [Test]
        public void TestToHtmlForLowerCaseTheta()
        {
            var symbol = new Symbol("theta");

            Assert.That(symbol.ToHtml(), Is.EqualTo("θ"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the symbol is upper case.
        /// </summary>
        [Test]
        public void TestToHtmlForUpperCaseTheta()
        {
            var symbol = new Symbol("Theta");

            Assert.That(symbol.ToHtml(), Is.EqualTo("Θ"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the symbol has a prefix.
        /// </summary>
        [Test]
        public void TestToHtmlForDeltaTheta()
        {
            var symbol = new Symbol("Delta", "theta", false, false);

            Assert.That(symbol.ToHtml(), Is.EqualTo("Δθ"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the symbol has a subscript.
        /// </summary>
        [Test]
        public void TestToHtmlForThetaSubscriptOne()
        {
            var symbol = new Symbol(string.Empty, "theta", false, false, "1", string.Empty);

            Assert.That(symbol.ToHtml(), Is.EqualTo("θ<sub>1</sub>"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the symbol has a subscript and a superscript.
        /// </summary>
        [Test]
        public void TestToHtmlForThetaSubscriptOneSuperscriptTwo()
        {
            var symbol = new Symbol(string.Empty, "theta", false, false, 1, 2);

            Assert.That(symbol.ToHtml(), Is.EqualTo("θ<sub>1</sub><sup>2</sup>"));
        }

        /// <summary>
        /// Test that the <see cref="Symbol.ToString()"/> function works correctly when the symbol has a superscript.
        /// </summary>
        [Test]
        public void TestToHtmlForThetaSuperscriptTwo()
        {
            var symbol = new Symbol(string.Empty, "theta", false, false, string.Empty, "2");

            Assert.That(symbol.ToHtml(), Is.EqualTo("θ<sup>2</sup>"));
        }
    }
}
