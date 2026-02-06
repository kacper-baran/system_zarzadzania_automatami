using System;

namespace VendingManagementSystem
{
    public class Admin : User, IManageable
    {
        public Admin(string username) : base(username)
        {
        }

        public void AddItem(VendingMachine machine, Product product)
        {
            machine.AddProduct(product);
            Console.WriteLine("Produkt dodany.");
        }

        public void RemoveItem(VendingMachine machine, string productId)
        {
            machine.RemoveProduct(productId);
            Console.WriteLine("Produkt usunięty.");
        }

        public void UpdateItem(VendingMachine machine, string productId, int newQuantity)
        {
            machine.UpdateProduct(productId, newQuantity);
            Console.WriteLine("Produkt zaktualizowany.");
        }

        public void Add() => throw new NotImplementedException();
        public void Remove() => throw new NotImplementedException();
        public void Update(int newQuantity) => throw new NotImplementedException();
    }
}