using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;


int a = 17;
int b = 5;

// Arifmetik operatorlar 
Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
Console.WriteLine($"{a} / {b} = {a / b}");
Console.WriteLine($"{a} % {b} = {a % b}");


// qisa yazilislar 
int counter = 0;
counter++;
counter += 10;
counter -= 3;
counter *= 2;
Console.WriteLine($"counter = {counter}");

// muqaiseler ve mentiq 

int age = 21;
bool isAdult = age >= 18;
bool hasTicket = false;
bool canEnter = isAdult && hasTicket;

Console.WriteLine($"yetiskindir: {isAdult} , bileti var: {hasTicket} , gire biler: {canEnter}");
Console.WriteLine($"yetiskindir ve ya bileti var: {isAdult || hasTicket}");
Console.WriteLine($"bileti yoxdur: {hasTicket}");


int age2 = 21;
string status = age2 >= 18 ? "Yetkin" : "Yetkin deyil";
// ternary operatoru ts le eynidir 

string input = Console.ReadLine() ?? "";

if (int.TryParse(input, out int number))
    // out int number -> bu deyiseni sen doldur demekdir
    // method deyeri goturub number e yazir
{
    Console.WriteLine($"eded: {number}");
}
else
{
    Console.WriteLine($"Bu eded deyil");
}


// formatlama 
decimal price = 1234567.891m;

Console.WriteLine($"F2: {price:F2}");
Console.WriteLine($"N2: {price:N2}");
Console.WriteLine($"N0: {price:N0}");
Console.WriteLine($"P1: {0.234:P1}");


// komputer regionlarinin ferqi 
Console.WriteLine($"Culture: {CultureInfo.CurrentCulture.Name}");
Console.WriteLine($"Kesir ayiricisi : {NumberFormatInfo.CurrentInfo.NumberDecimalSeparator}");


// 7. TryParse — səhv input-da çökməyən proqram
Console.Write("Yaşını yaz: ");
string ageInput = Console.ReadLine() ?? "";

if (int.TryParse(ageInput, out int parsedAge))
{
    Console.WriteLine($"Gələn il {parsedAge + 1} yaşın olacaq.");
}
else
{
    Console.WriteLine($"\"{ageInput}\" ədəd deyil. Zəhmət olmasa rəqəm yaz.");
}

// 8. Kəsr ədəd input — həmişə nöqtə ilə
Console.Write("Məsafə (km, məsələn 12.5): ");
string distanceInput = Console.ReadLine() ?? "";

if (double.TryParse(distanceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double distance))
{
    Console.WriteLine($"Məsafə: {distance} km, yarısı: {distance / 2} km");
}
else
{
    Console.WriteLine("Məsafəni nöqtə ilə yaz, məsələn 12.5");
}