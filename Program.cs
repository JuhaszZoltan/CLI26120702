const string FilePath = @"..\..\..\data\products.csv";

List<Product> products = [];

using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream) products.Add(new(sr.ReadLine()!));

//foreach (var product in products) Console.WriteLine(product);

Console.WriteLine($"1. feladat: termékek száma: {products.Count} db");

int f2 = products.Count(p => p.InStock);
Console.WriteLine($"2. feladat: {f2} db termék van készleten");

Product f3 = products.MaxBy(p => p.WeightKg)!;
Console.WriteLine($"3. feladat: legnehezebb termék: {f3}");

Product f4 = products.Single(p => p.Code == "00731");
Console.WriteLine($"4. feladat: 00731-es termék: {f4}");

var f5 = products.MaxBy(p => p.Added);
Console.WriteLine($"5. feladat: legutóbb hozzáadott termék: {f5}");