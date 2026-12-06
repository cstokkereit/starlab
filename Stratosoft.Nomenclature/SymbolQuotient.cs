namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// Represents the quotient of two mathematical or scientific symbols or products thereof.
    /// </summary>
    public class SymbolQuotient : ISymbol
    {
        private readonly ISymbol denominator; // The denominator of this symbol quotient.

        private readonly ISymbol numerator; // The numerator of this symbol quotient.

        /// <summary>
        /// Initialises a new instance of the <see cref="SymbolQuotient"/> class.
        /// </summary>
        /// <param name="numerator">The <see cref="ISymbol"/> to be used as the numerator of this symbol quotient.</param>
        /// <param name="denominator">The <see cref="ISymbol"/> to be used as the denominator of this symbol quotient.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public SymbolQuotient(ISymbol numerator, ISymbol denominator)
        {
            this.denominator = denominator ?? throw new ArgumentNullException(nameof(denominator));
            this.numerator = numerator ?? throw new ArgumentNullException(nameof(numerator));

            if (denominator is SymbolProduct d && d.Terms == 0) throw new ArgumentException(nameof(denominator));
            if (numerator is SymbolProduct n && n.Terms == 0) throw new ArgumentException(nameof(numerator));

            if (denominator is EmptySymbol) throw new ArgumentException(nameof(denominator));
            if (numerator is EmptySymbol) throw new ArgumentException(nameof(numerator));
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="SymbolQuotient"/> class.
        /// </summary>
        /// <param name="numerator">An <see cref="IEnumerable{ISymbol}"/> containing the symbols that comprise the numerator of this symbol quotient.</param>
        /// <param name="denominator">A collection containing the symbols that comprise the denominator of this symbol quotient.</param>
        /// <param name="separator">The <see cref="ISymbol"/> to be used as a separator in the string representations of the numerator and denominator of this symbol quotient.</param>
        public SymbolQuotient(IEnumerable<ISymbol> numerator, IEnumerable<ISymbol> denominator, ISymbol separator)
            : this(new SymbolProduct(numerator, separator), new SymbolProduct(denominator, separator)) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="SymbolQuotient"/> class.
        /// </summary>
        /// <param name="numerator">An <see cref="IEnumerable{ISymbol}"/> containing the symbols that comprise the numerator of this symbol quotient.</param>
        /// <param name="denominator">An <see cref="IEnumerable{ISymbol}"/> containing the symbols that comprise the denominator of this symbol quotient.</param>
        public SymbolQuotient(IEnumerable<ISymbol> numerator, IEnumerable<ISymbol> denominator)
            : this(new SymbolProduct(numerator), new SymbolProduct(denominator)) { }

        public string ToHtml()
        {
            if (denominator is SymbolProduct product && product.Terms > 1)
            {
                return $"{numerator.ToHtml()}/({denominator.ToHtml()})";
            }

            return $"{numerator.ToHtml()}/{denominator.ToHtml()}";
        }
    }
}
