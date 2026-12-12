using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// 1. Tam ədədlər
int studentCount = 25;
// hem müsbet hem menfi ededleri saxlaya bilerik
// yaddaş ölçüsü 4 byte (32 bit) dir
// minumum = -2
long worldPopulation = 8_100_000_000L;
// longda tam ədəd saxlayir ancaq intdən daha böyük aralığı əhatə edir
// sondaki L - long olaraq qebul edilmesini bildirir
Console.WriteLine($"Tələbə sayı: {studentCount}");
// yaddaş ölçüsü 8 byte (64 bit) dir
Console.WriteLine($"Dünya əhalisi: {worldPopulation}");

// 2. Kəsr ədədlər
double height = 1.68;
decimal price = 19.99m;
// m - decimal olduğunu bildirir
// decimal kesir ededlerin - maliye hesablamari filan hissesine daha uyğundur 
Console.WriteLine($"Boy: {height} m");
Console.WriteLine($"Qiymət: {price} AZN");

// 3. bool, char, string
bool isStudent = true;
char grade = 'A';
string city = "Bakı";
Console.WriteLine($"Tələbədir: {isStudent}, Qiymət: {grade}, Şəhər: {city}");

// 4. var və const
var course = "C# Backend";   // kompilyator: string
var lessonNumber = 2;        // kompilyator: int
const int MaxStudents = 30;
Console.WriteLine($"{course} — Dərs {lessonNumber}, maksimum {MaxStudents} tələbə");

// 5. Tipin həddləri
Console.WriteLine($"int ən böyük: {int.MaxValue}");
Console.WriteLine($"int ən kiçik: {int.MinValue}");

// 6. double vs decimal
double doubleSum = 0.1 + 0.2;
decimal decimalSum = 0.1m + 0.2m;
Console.WriteLine($"double:  0.1 + 0.2 = {doubleSum}");
Console.WriteLine($"decimal: 0.1 + 0.2 = {decimalSum}");

// 7. string ilə kiçik əməliyyatlar
string fullName = "Diana Memmedova";
Console.WriteLine($"Ad: {fullName}, uzunluğu: {fullName.Length}");
Console.WriteLine(fullName.ToUpper());