using System;

namespace VendingManagementSystem
{
    public abstract class Product : IManageable
    {
        public string Id { get; set; }         
        public string Name { get; set; }
        
        private decimal _price;
        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0) 
                    throw new ArgumentException("Cena nie może być ujemna.");
                
                if (value == 0) 
                    throw new ArgumentException("Cena musi być większa od zera.");  
                

                _price = value;
            }
        }

        public int Quantity { get; set; }

        protected Product(string name, decimal price, int quantity)
        {
            Id = Guid.NewGuid().ToString().Substring(0, 8);
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Price = price;          
            Quantity = quantity;
            Validate();             
        }

        public virtual void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Nazwa produktu nie może być pusta.");

            if (Quantity < 0)
                throw new ArgumentException("Ilość nie może być ujemna.");
        }

        public abstract string GetDescription();

        public void Add() => Quantity++;
        public void Remove() => Quantity--;
        public void Update(int newQuantity)
        {
            if (newQuantity < 0)
                throw new ArgumentException("Nowa ilość nie może być ujemna.");
            Quantity = newQuantity;
        }
    }
}