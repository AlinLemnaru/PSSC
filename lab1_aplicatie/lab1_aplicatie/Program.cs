using System.Globalization;

namespace lab1_aplicatie;

// --- INTERFACE ---

public interface IQuantity { }

public record UnitQuantity(int Units) : IQuantity
{
    public override string ToString() => $"{Units} buc";
}

public record KilogramQuantity(decimal Kilograms) : IQuantity
{
    public override string ToString() => $"{Kilograms} kg";
}

public record Product(string Name, decimal PriceUnit, decimal PriceKg);

public record CartItem(Product Product, IQuantity Quantity)
{
    public decimal LineTotal =>
        Quantity switch
        {
            UnitQuantity u      => u.Units * Product.PriceUnit,
            KilogramQuantity k  => k.Kilograms * Product.PriceKg,
            _                   => 0m
        };

    public override string ToString()
    {
        var priceInfo = Quantity switch
        {
            UnitQuantity => $"{Product.PriceUnit} lei/buc",
            KilogramQuantity => $"{Product.PriceKg} lei/kg",
            _ => ""
        };
        return $"{Product.Name} | {Quantity} | {priceInfo} | Total linie: {LineTotal:0.##} lei";
    }
}

public record class ShoppingCart
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;

    public void AddItem(CartItem item) => _items.Add(item);

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Count) return false;
        _items.RemoveAt(index);
        return true;
    }

    public decimal TotalPrice()
    {
        decimal sum = 0m;
        foreach (var it in _items)
            sum += it.LineTotal;
        return sum;
    }

    public void Clear() => _items.Clear();
}

// --- MAIN ---

class Program
{
    private static readonly CultureInfo ro = CultureInfo.GetCultureInfo("ro-RO");
    
    static void Main(string[] args)
    {
        var cart = new ShoppingCart();
        Console.WriteLine("=== COS DE CUMPARATURI ===");
        
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Meniu:");
            Console.WriteLine("1) Adauga produs");
            Console.WriteLine("2) Elimina produs");
            Console.WriteLine("3) Afiseaza cosul");
            Console.WriteLine("4) Afiseaza totalul");
            Console.WriteLine("5) Goleste cosul");
            Console.WriteLine("0) Iesire");
            Console.Write("Alege Optiunea: ");
            var opt = Console.ReadLine();

            switch (opt)
            {
                case "1":
                    AddProductFlow(cart);
                    break;
                case "2":
                    RemoveProductFlow(cart);
                    break;
                case "3":
                    ShowCart(cart);
                    break;
                case "4":
                    Console.WriteLine($"💰 Total: {cart.TotalPrice():0.##} lei");
                    break;
                case "5":
                    cart.Clear();
                    Console.WriteLine("Cos golit.");
                    break;
                case "0":
                    Console.WriteLine("La revedere!");
                    return;
                default:
                    Console.WriteLine("Optiune invalida.");
                    break;
            }
        }
    }
    
    private static void AddProductFlow(ShoppingCart cart)
    {
        Console.Write("Nume produs: ");
        var name = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Nume invalid."); return; }

        Console.Write("Pret/buc (lei): ");
        if (!TryReadDecimal(out var pricePerUnit)) { Console.WriteLine("Invalid."); return; }

        Console.Write("Pret/kg (lei): ");
        if (!TryReadDecimal(out var pricePerKg)) { Console.WriteLine("Invalid."); return; }

        var product = new Product(name, pricePerUnit, pricePerKg);

        Console.Write("Tip cantitate [1=buc, 2=kg]: ");
        var tip = Console.ReadLine();

        IQuantity qty = tip switch
        {
            "1" => ReadUnits(),
            "2" => ReadKilograms(),
            _   => null
        } ?? (IQuantity)null!;

        if (qty is null) { Console.WriteLine("Cantitate invalida."); return; }

        var item = new CartItem(product, qty);
        cart.AddItem(item);
        Console.WriteLine($"Adaugat: {item}");
    }

    private static IQuantity? ReadUnits()
    {
        Console.Write("Numar bucati: ");
        if (int.TryParse(Console.ReadLine(), out var u) && u > 0) return new UnitQuantity(u);
        return null;
    }

    private static IQuantity? ReadKilograms()
    {
        Console.Write("Kilograme: ");
        if (TryReadDecimal(out var kg) && kg > 0) return new KilogramQuantity(kg);
        return null;
    }

    private static void RemoveProductFlow(ShoppingCart cart)
    {
        if (cart.Items.Count == 0) { Console.WriteLine("Cosul este gol."); return; }
        ShowCart(cart);
        Console.Write("Index de eliminat: ");
        if (int.TryParse(Console.ReadLine(), out var idx) && cart.RemoveAt(idx))
            Console.WriteLine("Eliminat.");
        else
            Console.WriteLine("Index invalid.");
    }

    private static void ShowCart(ShoppingCart cart)
    {
        if (cart.Items.Count == 0) { Console.WriteLine("Cosul este gol."); return; }
        Console.WriteLine("Continut cos:");
        for (int i = 0; i < cart.Items.Count; i++)
            Console.WriteLine($"{i + 1}. {cart.Items[i]}");
    }

    private static bool TryReadDecimal(out decimal value)
    {
        var s = Console.ReadLine();
        if (decimal.TryParse(s, NumberStyles.Number, ro, out value)) return true;
        if (decimal.TryParse(s?.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value)) return true;
        return false;
    }
}

