using System;

namespace VendingManagementSystem
{
    public class Transaction
    {
        public string TransactionId { get;  set; }
        public Product Product { get; private set; }
        public decimal Payment { get; private set; }
        public decimal Change { get; private set; }
        public DateTime Date { get;  set; }
        public string MachineId { get; private set; }

        public Transaction(Product product, decimal payment, decimal change, string machineId)
        {
            TransactionId = Guid.NewGuid().ToString().Substring(0, 8);
            Product = product;
            Payment = payment;
            Change = change;
            Date = DateTime.Now;
            MachineId = machineId;
        }

        public override string ToString()
{
    return $"Transakcja {TransactionId}: {Product.Name} (cena {Product.Price:C}) z {MachineId} " +
           $"({Date:dd/MM/yyyy HH:mm}) - Zapłacono: {Payment:C}, Reszta: {Change:C}";
}
    }
}
