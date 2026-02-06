using System;
using System.Collections.Generic;
using System.Globalization;



namespace VendingManagementSystem
{

  class Program
  {
    static void Main(string[] args)
    {
      DataManager dataManager = new DataManager();
      List<VendingMachine> machines = dataManager.LoadMachines();

      if (machines.Count == 0)
      {
        // Initialize sample data if no file exists
        machines.Add(new VendingMachine("Machine1"));
        machines[0].AddProduct(new Soda("Coke", 2.5m, 10, "Carbonated"));
        machines[0].AddProduct(new Water("Spring Water", 1.0m, 15, "Still"));
        dataManager.SaveMachines(machines);
      }
      if (machines.Count == 0)
      {
        // Initialize sample data if no file exists
        machines.Add(new VendingMachine("Machine1"));
        machines[0].AddProduct(new Soda("Coke", 2.5m, 10, "Carbonated"));
        machines[0].AddProduct(new Water("Spring Water", 1.0m, 15, "Still"));
        dataManager.SaveMachines(machines);
      }

      bool running = true;
      while (running)
      {
        Console.WriteLine("Witamy w systemie Zarządzania Automatami z Napojami");
        Console.WriteLine("1. Tryb Uzytkownika (Kup napoje)");
        Console.WriteLine("2. Tryb Administratora (Zarządzanie systemem)");
        Console.WriteLine("3. Wyjście");
        string choice = Console.ReadLine();

        switch (choice)
        {
          case "1":
            UserMode(machines, dataManager);
            break;
          case "2":
            AdminMode(machines, dataManager);
            break;
          case "3":
            running = false;
            break;
          default:
            Console.WriteLine("Niepoprawny wybór.");
            break;
        }
      }
    }

    static void UserMode(List<VendingMachine> machines, DataManager dataManager)
    {
      if (machines.Count == 0)
      {
        Console.WriteLine("Brak maszyn w systemie. Poproś administratora o dodanie maszyny.");
        return;
      }

      Console.WriteLine("\nDostępne automaty:");
      for (int i = 0; i < machines.Count; i++)
      {
        int prodCount = machines[i].Products?.Count ?? 0;
        Console.WriteLine($"{i + 1,2}. {machines[i].MachineId,-20}  (produktów: {prodCount})");
      }

      Console.Write("\nWybierz numer maszyny: ");
      string input = Console.ReadLine()?.Trim() ?? "";

      if (!int.TryParse(input, out int choice) || choice < 1 || choice > machines.Count)
      {
        Console.WriteLine("Nieprawidłowy wybór maszyny.");
        return;
      }

      VendingMachine selectedMachine = machines[choice - 1];

      Console.WriteLine($"\n=== Maszyna: {selectedMachine.MachineId} ===");

      if (selectedMachine.Products == null || selectedMachine.Products.Count == 0)
      {
        Console.WriteLine("W tej maszynie aktualnie nie ma żadnych produktów.");
        return;
      }

      selectedMachine.DisplayProducts();

      Console.Write("\nPodaj ID produktu do zakupu: ");
      string productId = Console.ReadLine()?.Trim() ?? "";

      Console.Write("Wrzuć kwotę (np. 5,00 lub 5.00): ");
      string paymentStr = Console.ReadLine()?.Trim() ?? "";

      decimal payment;
      string cleaned = (paymentStr ?? "").Trim()
          .Replace(" ", "")
          .Replace("zł", "")
          .Replace("PLN", "");

      if (!decimal.TryParse(cleaned, NumberStyles.Any, new CultureInfo("pl-PL"), out payment) &&
          !decimal.TryParse(cleaned.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out payment))
      {
        Console.WriteLine("Nieprawidłowy format kwoty. Użyj np. 5,00 lub 5.00");
        return;
      }

      try
      {
        var transaction = selectedMachine.BuyProduct(productId, payment);
        dataManager.SaveTransaction(transaction);
        dataManager.SaveMachines(machines);  // zapisujemy stan po zakupie (zmniejszona ilość)

        Console.WriteLine("\nZakup udany!");
        Console.WriteLine($"Wydano: {transaction.Product.Name} za {transaction.Product.Price:C}");
        Console.WriteLine($"Wrzucono: {transaction.Payment:C}");
        if (transaction.Change > 0)
          Console.WriteLine($"Reszta: {transaction.Change:C}");
        else
          Console.WriteLine("Dokładna kwota bez reszty.");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Błąd podczas zakupu: {ex.Message}");
      }
    }

    static void AdminMode(List<VendingMachine> machines, DataManager dataManager)
    {
      Admin admin = new Admin("AdminUser");
      bool adminRunning = true;
      while (adminRunning)
      {
        Console.WriteLine("\n=== Tryb administratora ===");
        Console.WriteLine("1. Dodaj nową maszynę");
        Console.WriteLine("2. Dodaj produkt do maszyny");
        Console.WriteLine("3. Usuń produkt z maszyny");
        Console.WriteLine("4. Aktualizuj produkt (ilość i/lub cena)");
        Console.WriteLine("5. Wyświetl transakcje");
        Console.WriteLine("6. Wyświetl stan wszystkich maszyn");
        Console.WriteLine("7. Wyjdź z trybu admina");
        Console.Write("Wybierz opcję: ");
        string adminChoice = Console.ReadLine()?.Trim() ?? "";

        switch (adminChoice)
        {
          case "1":
            AddNewMachine(machines, dataManager);
            break;
          case "2":
            AddProductToMachine(machines, admin, dataManager);
            break;
          case "3":
            RemoveProductFromMachine(machines, admin, dataManager);
            break;
          case "4":
            UpdateProductInMachine(machines, admin, dataManager);
            break;
          case "5":
            var transactions = dataManager.LoadTransactions();
            if (transactions.Count == 0)
              Console.WriteLine("Brak transakcji.");
            else
              foreach (var t in transactions) Console.WriteLine(t);
            break;
          case "6":
            DisplayAllMachines(machines);
            break;
          case "7":
            adminRunning = false;
            break;
          default:
            Console.WriteLine("Nieprawidłowa opcja.");
            break;
        }
      }
      dataManager.SaveMachines(machines);  // zapisujemy na wszelki wypadek przy wyjściu
    }
    static void AddProductToMachine(List<VendingMachine> machines, Admin admin, DataManager dataManager)
    {
      Console.WriteLine("Select Machine:");
      for (int i = 0; i < machines.Count; i++)
      {
        Console.WriteLine($"{i + 1}. {machines[i].MachineId}");
      }
      int machineIndex = int.Parse(Console.ReadLine()) - 1;
      VendingMachine machine = machines[machineIndex];

      Console.WriteLine("Wybierz typ napoju (Soda/Water):");
      string type = Console.ReadLine();
      Console.WriteLine("Wpisz nazwę:");
      string name = Console.ReadLine();
      Console.WriteLine("Wpisz cenę:");
      decimal price = decimal.Parse(Console.ReadLine());
      Console.WriteLine("Wpisz ilość:");
      int quantity = int.Parse(Console.ReadLine());
      Console.WriteLine("Podaj typ (np, Carbonated/Still):");
      string subtype = Console.ReadLine();

      try
      {
        Product product;
        if (type.Equals("Soda", StringComparison.OrdinalIgnoreCase))
        {
          product = new Soda(name, price, quantity, subtype);
        }
        else if (type.Equals("Water", StringComparison.OrdinalIgnoreCase))
        {
          product = new Water(name, price, quantity, subtype);
        }
        else
        {
          Console.WriteLine("Nieznany typ produktu. Dozwolone: Soda lub Water.");
          return;
        }

        admin.AddItem(machine, product);
        Console.WriteLine("Produkt dodany pomyślnie.");
        dataManager.SaveMachines(machines);
      }
      catch (ArgumentException ex)
      {
        Console.WriteLine($"Błąd walidacji: {ex.Message}");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Nieoczekiwany błąd: {ex.Message}");
      }
    }

    static void RemoveProductFromMachine(List<VendingMachine> machines, Admin admin, DataManager dataManager)
    {
      Console.WriteLine("Select Machine:");
      for (int i = 0; i < machines.Count; i++)
      {
        Console.WriteLine($"{i + 1}. {machines[i].MachineId}");
      }
      int machineIndex = int.Parse(Console.ReadLine()) - 1;
      VendingMachine machine = machines[machineIndex];

      machine.DisplayProducts();
      Console.WriteLine("Podaj Id produktu do usunięcia:");
      string productId = Console.ReadLine();
      admin.RemoveItem(machine, productId);
      dataManager.SaveMachines(machines);
    }

    static void UpdateProductInMachine(List<VendingMachine> machines, Admin admin, DataManager dataManager)
    {
      Console.WriteLine("Wybierz automat:");
      for (int i = 0; i < machines.Count; i++)
      {
        Console.WriteLine($"{i + 1}. {machines[i].MachineId}");
      }
      if (!int.TryParse(Console.ReadLine(), out int machineIndex) || machineIndex < 1 || machineIndex > machines.Count)
      {
        Console.WriteLine("Nieprawidłowy numer maszyny.");
        return;
      }
      machineIndex--;
      VendingMachine machine = machines[machineIndex];

      machine.DisplayProducts();
      if (machine.Products.Count == 0)
      {
        Console.WriteLine("Brak produktów w tej maszynie.");
        return;
      }

      Console.WriteLine("Podaj ID produktu do aktualizacji:");
      string productId = Console.ReadLine()?.Trim();

      Console.WriteLine("Nowa ilość (pozostaw puste = bez zmiany):");
      string qtyInput = Console.ReadLine()?.Trim();
      int? newQuantity = string.IsNullOrWhiteSpace(qtyInput) ? null : int.Parse(qtyInput);

      Console.WriteLine("Nowa cena (pozostaw puste = bez zmiany):");
      string priceInput = Console.ReadLine()?.Trim();
      decimal? newPrice = string.IsNullOrWhiteSpace(priceInput) ? null : decimal.Parse(priceInput);

      try
      {
        var product = machine.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
          Console.WriteLine("Nie znaleziono produktu o podanym ID.");
          return;
        }

        if (newQuantity.HasValue)
        {
          product.Update(newQuantity.Value);
        }

        if (newPrice.HasValue)
        {
          product.Price = newPrice.Value;   // tu uruchamia się walidacja z settera
        }

        Console.WriteLine("Produkt zaktualizowany pomyślnie.");
        dataManager.SaveMachines(machines);
      }
      catch (ArgumentException ex)
      {
        Console.WriteLine($"Błąd walidacji: {ex.Message}");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Błąd: {ex.Message}");
      }
    }
    static void AddNewMachine(List<VendingMachine> machines, DataManager dataManager)
    {
      Console.Write("Podaj unikalny identyfikator nowej maszyny (np. Automat01, ParterA, WejscieGlowne): ");
      string newId = Console.ReadLine()?.Trim() ?? "";

      if (string.IsNullOrWhiteSpace(newId))
      {
        Console.WriteLine("Identyfikator nie może być pusty.");
        return;
      }

      if (machines.Any(m => m.MachineId.Equals(newId, StringComparison.OrdinalIgnoreCase)))
      {
        Console.WriteLine("Maszyna o takiej nazwie już istnieje.");
        return;
      }

      var newMachine = new VendingMachine(newId);
      machines.Add(newMachine);

      dataManager.SaveMachines(machines);
      Console.WriteLine($"Maszyna '{newId}' została dodana pomyślnie.");
    }
    static void DisplayAllMachines(List<VendingMachine> machines)
    {
      if (machines.Count == 0)
      {
        Console.WriteLine("Brak maszyn w systemie.");
        return;
      }

      Console.WriteLine("\nLista maszyn:");
      for (int i = 0; i < machines.Count; i++)
      {
        var m = machines[i];
        int prodCount = m.Products?.Count ?? 0;
        Console.WriteLine($"{i + 1,2}. {m.MachineId,-20}  produktów: {prodCount,3}");
      }
      Console.WriteLine();
    }
  }

}