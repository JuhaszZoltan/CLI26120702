using System.Globalization;

class Product
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int Price { get; set; }
    public double WeightKg { get; set; }
    public bool InStock { get; set; }
    public DateOnly Added { get; set; }
    public double Rating { get; set; }

    public override string ToString() =>
        $"[{Code}] {Name} ({Category}) {Price:N0} Ft, " +
        $"{WeightKg:0.00} Kg, {(InStock ? "van" : "nincs")} készleten, " +
        $"felvéve: {Added}, értékelés: {Rating}";

    public Product(string row)
    {
        string[] parts = row.Split(',');

        Code = parts[0];
        Name = parts[1];
        Category = parts[2];
        Price = int.Parse(parts[3]);
        WeightKg = double.Parse(parts[4], CultureInfo.InvariantCulture);
        InStock = parts[5] == "igen";
        Added = DateOnly.Parse(parts[6], CultureInfo.InvariantCulture);
        Rating = double.Parse(parts[7], CultureInfo.InvariantCulture);
    }
}
