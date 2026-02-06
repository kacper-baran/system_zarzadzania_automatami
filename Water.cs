namespace VendingManagementSystem
{
    public class Water : Drink
    {
        public Water(string name, decimal price, int quantity, string type)
            : base(name, price, quantity, type)
        {
        }
    }
}