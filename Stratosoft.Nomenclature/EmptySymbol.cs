namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// Represents an empty symbol.
    /// </summary>
    internal class EmptySymbol : ISymbol
    {
        /// <summary>
        /// Gets the HTML representation of this symbol.
        /// </summary>
        /// <returns>The HTML representation of this symbol.</returns>
        public string ToHtml()
        {
            return string.Empty;
        }
    }
}
