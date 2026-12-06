namespace Stratosoft.Nomenclature
{
    public class Quantity
    {
        

        public Quantity(string name, Symbol symbol)
        {
            Symbol = symbol;
            Name = name;
        }

        public string Name { get; }

        public Symbol Symbol { get; }
    }
}
