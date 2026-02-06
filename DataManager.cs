using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;



namespace VendingManagementSystem
{


  public class DataManager
  {
    private const string MachinesFile = "machines.txt";
    private const string TransactionsFile = "transactions.txt";

    public void SaveMachines(List<VendingMachine> machines)
    {
      using var writer = new StreamWriter(MachinesFile);

      foreach (var machine in machines)
      {
        writer.WriteLine($"MACHINE|{machine.MachineId}");

        foreach (var p in machine.Products)
        {
          string productType = p switch
          {
            Soda s => "Soda",
            Water w => "Water",
            _ => "Unknown"
          };

          string subType = (p as Drink)?.Type ?? "";

          writer.WriteLine(
              $"{p.Id}|" +
              $"{productType}|" +
              $"{Escape(p.Name)}|" +                     
              $"{p.Price.ToString(CultureInfo.InvariantCulture)}|" +
              $"{p.Quantity}|" +
              $"{Escape(subType)}"
          );
        }

        writer.WriteLine("END_MACHINE");
      }
    }

    private static string Escape(string value)
    {
      return value.Replace("|", "\\|");
    }

    public List<VendingMachine> LoadMachines()
    {
      var machines = new List<VendingMachine>();

      if (!File.Exists(MachinesFile))
        return machines;

      using var reader = new StreamReader(MachinesFile);
      VendingMachine? currentMachine = null;

      string? line;
      while ((line = reader.ReadLine()) != null)
      {
        line = line.Trim();
        if (string.IsNullOrEmpty(line)) continue;

        if (line.StartsWith("MACHINE|"))
        {
          string machineId = line.Substring("MACHINE|".Length);
          currentMachine = new VendingMachine(machineId);
          machines.Add(currentMachine);
          continue;
        }

        if (line == "END_MACHINE")
        {
          currentMachine = null;
          continue;
        }

        if (currentMachine == null) continue;

        // Rozdzielamy po |
        var parts = line.Split('|');
        if (parts.Length < 6) continue;

        string id = parts[0];
        string type = parts[1];
        string name = Unescape(parts[2]);
        string priceStr = parts[3];
        string qtyStr = parts[4];
        string subType = Unescape(parts[5]);

        if (!decimal.TryParse(priceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
          continue;

        if (!int.TryParse(qtyStr, out int quantity))
          continue;

        Product? product = type switch
        {
          "Soda" => new Soda(name, price, quantity, subType),
          "Water" => new Water(name, price, quantity, subType),
          _ => null
        };

        if (product == null) continue;

        product.Id = id;  

        currentMachine.AddProduct(product);
      }

      return machines;
    }

    // Pomocnicza funkcja do odczytu uciekniętych znaków
    private static string Unescape(string value)
    {
      return value.Replace("\\|", "|");
    }

    public void SaveTransaction(Transaction transaction)
    {
      using var writer = new StreamWriter(TransactionsFile, true);

      string[] fields = new[]
      {
        transaction.TransactionId,
        transaction.Product.Id,
        transaction.Product.Price.ToString(CultureInfo.InvariantCulture),
        transaction.Payment.ToString(CultureInfo.InvariantCulture),
        transaction.Change.ToString(CultureInfo.InvariantCulture),
        transaction.Date.ToString("yyyy-MM-dd HH:mm:ss"),
        transaction.MachineId
    };

      writer.WriteLine(string.Join(",", fields));
    }

    public List<Transaction> LoadTransactions()
    {
      var transactions = new List<Transaction>();
      if (!File.Exists(TransactionsFile)) return transactions;

      using var reader = new StreamReader(TransactionsFile);
      string? line;
      int lineNumber = 0;

      while ((line = reader.ReadLine()) != null)
      {
        lineNumber++;
        if (string.IsNullOrWhiteSpace(line)) continue;

        var parts = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 7)
        {
          Console.WriteLine($"[Warning] Linia {lineNumber} pominięta – ma {parts.Length} pól zamiast 7: {line}");
          continue;
        }

        try
        {
          string transId = parts[0];
          string prodId = parts[1];


          if (!decimal.TryParse(parts[2], NumberStyles.Any, new CultureInfo("pl-PL"), out decimal prodPrice) &&
              !decimal.TryParse(parts[2].Replace('.', ','), out prodPrice))
          {
            Console.WriteLine($"[Warning] Linia {lineNumber} – zła cena produktu: {parts[2]}");
            continue;
          }

          if (!decimal.TryParse(parts[3], NumberStyles.Any, new CultureInfo("pl-PL"), out decimal payment) &&
              !decimal.TryParse(parts[3].Replace('.', ','), out payment))
          {
            Console.WriteLine($"[Warning] Linia {lineNumber} – zła kwota zapłacona: {parts[3]}");
            continue;
          }

          if (!decimal.TryParse(parts[4], NumberStyles.Any, new CultureInfo("pl-PL"), out decimal change) &&
              !decimal.TryParse(parts[4].Replace('.', ','), out change))
          {
            Console.WriteLine($"[Warning] Linia {lineNumber} – zła reszta: {parts[4]}");
            continue;
          }

          if (!DateTime.TryParseExact(parts[5], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
          {
            Console.WriteLine($"[Warning] Linia {lineNumber} – zła data: {parts[5]} → używam bieżącej");
            date = DateTime.Now;
          }

          string machineId = parts[6];

          var dummyProduct = new Soda("Dummy", prodPrice, 0, "");
          dummyProduct.Id = prodId;

          var transaction = new Transaction(dummyProduct, payment, change, machineId)
          {
            TransactionId = transId,
            Date = date
          };

          transactions.Add(transaction);
        }
        catch (Exception ex)
        {
          Console.WriteLine($"[Error] Linia {lineNumber} – błąd parsowania: {ex.Message} → {line}");
        }
      }

      return transactions;
    }
  }
}