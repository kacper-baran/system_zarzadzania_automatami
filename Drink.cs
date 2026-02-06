namespace VendingManagementSystem
{
    public abstract class Drink : Product
    {
        public string Type { get; set; } 

        protected Drink(string name, decimal price, int quantity, string type)
            : base(name, price, quantity)
        {
            Type = type;
        }

        public override string GetDescription()
        {
            return $"{Name} ({Type}), Cena: {Price:C}, Ilość: {Quantity}";
        }
    }
}