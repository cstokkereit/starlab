namespace Stratosoft.Nomenclature
{
    /// <summary>
    /// Represents a mathematical or scientific symbol.
    /// </summary>
    public interface ISymbol
    {
        /// <summary>
        /// Gets the HTML representation of this symbol.
        /// </summary>
        /// <returns>The HTML representation of this symbol.</returns>
        string ToHtml();
    }
}
