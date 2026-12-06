using Stratosoft.Measures.Symbols;

namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// Represents a mathematical or scientific symbol.
    /// </summary>
    public class Symbol : ISymbol
    {
        private static readonly NamedCharacters characters = new NamedCharacters(); // A dictionary containing unicode characters indexed by name.

        private readonly ISymbol superscript; // The superscript symbol. Defaults to the empty symbol.

        private readonly ISymbol subscript; // The subscript symbol. Defaults to the empty symbol.

        private readonly ISymbol prefix; // The prefix symbol. Defaults to the empty symbol.

        private readonly string symbol; // The symbol value. This cannot be a null or empty string.

        private readonly bool italic; // A flag that specifies the use of italic text in the string representation of this symbol.

        private readonly bool bold; // A flag that specifies the use of bold text in the string representation of this symbol.

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="prefix">The <see cref="ISymbol"/> to use as the prefix for this symbol.</param>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="subscript">The symbol to use as the subscript for this symbol.</param>
        /// <param name="superscript">The <see cref="ISymbol"/> to use as the superscript for this symbol.</param>
        /// <exception cref="ArgumentException"></exception>
        public Symbol(ISymbol prefix, string symbol, bool bold, bool italic, ISymbol subscript, ISymbol superscript)
        {
            ArgumentException.ThrowIfNullOrEmpty(symbol, nameof(symbol));

            this.symbol = characters.TryGetValue(symbol, out string? value) ? value : symbol;

            this.superscript = superscript ?? new EmptySymbol();
            this.subscript = subscript ?? new EmptySymbol();
            this.prefix = prefix ?? new EmptySymbol();
            this.italic = italic;
            this.bold = bold;
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="prefix">The text to use as the prefix for this symbol.</param>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="subscript">The text to use as the subscript for this symbol.</param>
        /// <param name="superscript">The text to use as the superscript for this symbol.</param>
        /// <exception cref="ArgumentException"></exception>
        public Symbol(string prefix, string symbol, bool bold, bool italic, string subscript, string superscript)
        {
            ArgumentException.ThrowIfNullOrEmpty(symbol, nameof(symbol));

            this.symbol = characters.TryGetValue(symbol, out string? value) ? value : symbol;

            this.superscript = string.IsNullOrEmpty(superscript) ? new EmptySymbol() : new Symbol(superscript);

            this.subscript = string.IsNullOrEmpty(subscript) ? new EmptySymbol() : new Symbol(subscript);

            this.prefix = string.IsNullOrEmpty(prefix) ? new EmptySymbol() : new Symbol(prefix);

            this.italic = italic;
            this.bold = bold;
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="prefix">The text to use as the prefix for this symbol.</param>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="subscript">The numeric value to use as the subscript for this symbol.</param>
        /// <param name="superscript">The numeric value to use as the superscript for this symbol.</param>
        public Symbol(string prefix, string symbol, bool bold, bool italic, int subscript, int superscript)
            : this(prefix, symbol, bold, italic, subscript.ToString(), superscript.ToString()) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="subscript">The text to use as the subscript for this symbol.</param>
        /// <param name="superscript">The text to use as the superscript for this symbol.</param>
        public Symbol(string symbol, bool bold, bool italic, string subscript, string superscript)
            : this(string.Empty, symbol, bold, italic, subscript, superscript) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="subscript">The numeric value to use as the subscript for this symbol.</param>
        /// <param name="superscript">The numeric value to use as the superscript for this symbol.</param>
        public Symbol(string symbol, bool bold, bool italic, int subscript, int superscript)
            : this(string.Empty, symbol, bold, italic, subscript.ToString(), superscript.ToString()) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="prefix">The text to use as the prefix for this symbol.</param>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        public Symbol(string prefix, string symbol, bool bold, bool italic)
            : this(prefix, symbol, bold, italic, string.Empty, string.Empty) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="symbol">The symbol value.</param>
        /// <param name="bold">A flag that specifies the use of bold text in the <see cref="string"/> representation of this symbol.</param>
        /// <param name="italic">A flag that specifies the use of italic text in the <see cref="string"/> representation of this symbol.</param>
        public Symbol(string symbol, bool bold, bool italic)
            : this(string.Empty, symbol, bold, italic) { }

        /// <summary>
        /// Initialises a new instance of the <see cref="Symbol"/> class.
        /// </summary>
        /// <param name="symbol">The symbol value.</param>
        public Symbol(string symbol)
            : this(symbol, false, false) { }

        /// <summary>
        /// Initialises the static <see cref="Symbol"/> property.
        /// </summary>
        static Symbol()
        {
            Empty = new EmptySymbol();
        }

        /// <summary>
        /// Gets the static empty symbol.
        /// </summary>
        public static ISymbol Empty { get; }

        /// <summary>
        /// Gets the HTML representation of this symbol.
        /// </summary>
        /// <returns>The HTML representation of this symbol.</returns>
        public string ToHtml()
        {
            var symbol = this.symbol;

            if (bold)
            {
                symbol = $"<b>{symbol}</b>";
            }

            if (italic)
            {
                symbol = $"<i>{symbol}</i>";
            }

            var html = subscript.ToHtml();

            if (!string.IsNullOrEmpty(html))
            {
                symbol = $"{symbol}<sub>{html}</sub>";
            }

            html = superscript.ToHtml();

            if (!string.IsNullOrEmpty(html))
            {
                symbol = $"{symbol}<sup>{html}</sup>";
            }

            return $"{prefix.ToHtml()}{symbol}";
        }
    }
}
