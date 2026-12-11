using System.Text;

// Azərbaycan hərfləri (ə, ş, ç, ğ, ı, ö, ü) konsolda düzgün görünsün deyə
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("Salam, C#!"); // konsola bu yazini çıxarırq
Console.WriteLine("--------------------");

Console.Write("Adını yaz: ");
string name = Console.ReadLine() ?? "";

Console.Write("Doğum ilini yaz: ");
string yearText = Console.ReadLine() ?? "0";
// niyə string isdifadə edirik ?
// çünki readline() daxil edilen melumati mətn formasinda qaytarir
 
int birthYear = int.Parse(yearText);
// int.Parse() - mətni uyğun ədəd tipinə çevirməyə çalışır

int currentYear = DateTime.Now.Year;
int age = currentYear - birthYear;

Console.WriteLine($"Salam, {name}! Sən bu il {age} yaşına çatırsan.");
Console.WriteLine($"Salam, {name}, Sən bu il {age} yaşına çatırsan.");

