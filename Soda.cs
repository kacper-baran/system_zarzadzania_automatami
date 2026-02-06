namespace VendingManagementSystem
{
    public class Soda : Drink
    {
        public Soda(string name, decimal price, int quantity, string type)
            : base(name, price, quantity, type)
        {
        }
    }
}