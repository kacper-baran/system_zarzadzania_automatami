using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;   

namespace VendingManagementSystem
{
    public class VendingMachine
    {
        public string MachineId { get; private set; }

        public List<Product> Products { get; set; } = new List<Product>();

        public VendingMachine(string machineId)
        {
            MachineId = machineId;
        }

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }

        public void RemoveProduct(string productId)
        {
            var product = Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                Products.Remove(product);
            }
            else
            {
                throw new KeyNotFoundException("Produkt nie znaleziony");
            }
        }

        public void UpdateProduct(string productId, int newQuantity)
        {
            var product = Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                product.Update(newQuantity);
            }
            else
            {
                throw new KeyNotFoundException("Produkt nie znaleziony");
            }
        }

        public void DisplayProducts()
        {
            Console.WriteLine($"Produkty w {MachineId}:");
            foreach (var product in Products)
            {
                Console.WriteLine($"{product.Id}: {product.GetDescription()}");
            }
        }

        public Transaction BuyProduct(string productId, decimal payment)
        {
            var product = Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
                throw new KeyNotFoundException("Produkt nie znaleziony.");
            if (product.Quantity <= 0)
                throw new InvalidOperationException("Brak.");
            if (payment < product.Price)
                throw new ArgumentException("Niepoprawna płatność.");

            product.Remove();
            decimal change = payment - product.Price;
            return new Transaction(product, payment, change, MachineId);
        }
    }
}