using System.Text;

namespace Stratosoft.Nomenclature
{
    public class SymbolProduct : ISymbol
    {
        private readonly IList<ISymbol> symbols = new List<ISymbol>(); // A list containing the symbols that comprise this symbol product.

        private readonly ISymbol separator; // The symbol used to separate the symbols in the string representation of this symbol product.

        /// <summary>
        /// Initialises a new instance of the <see cref="SymbolProduct"/> class.
        /// </summary>
        /// <param name="symbols">A collection containing the symbols that comprise this symbol product.</param>
        /// <param name="separator">The <see cref="ISymbol"/> to be used as a separator in the string representation of this symbol product.</param>
        public SymbolProduct(IEnumerable<ISymbol> symbols, ISymbol separator)
        {
            foreach (var symbol in symbols)
            {
                if (symbol != null && symbol is not EmptySymbol)
                {
                    this.symbols.Add(symbol);
                }
            }

            this.separator = separator;
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="SymbolProduct"/> class.
        /// </summary>
        /// <param name="symbols">An <see cref="IEnumerable{ISymbol}"/> containing the symbols that comprise this symbol product.</param>
        /// <param name="separator">The symbol to be used as a separator in the string representation of this symbol product.</param>
        public SymbolProduct(IEnumerable<ISymbol> symbols, string separator)
            : this(symbols, new Symbol(separator)) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="SymbolProduct"/> class.
        /// </summary>
        /// <param name="symbols">An <see cref="IEnumerable{ISymbol}"/> containing the symbols that comprise this symbol product.</param>
        public SymbolProduct(IEnumerable<ISymbol> symbols)
            : this(symbols, " ") { }

        /// <summary>
        /// Gets the number of terms in the product.
        /// </summary>
        public int Terms => symbols.Count;

        /// <summary>
        /// Gets the HTML representation of this symbol.
        /// </summary>
        /// <returns>The HTML representation of this symbol.</returns>
        public string ToHtml()
        {
            var buffer = new StringBuilder();
            var first = true;

            foreach (var symbol in symbols)
            {
                if (!first) buffer.Append(separator.ToHtml());
                buffer.Append(symbol.ToHtml());
                first = false;
            }

            return buffer.ToString();
        }
    }
}
