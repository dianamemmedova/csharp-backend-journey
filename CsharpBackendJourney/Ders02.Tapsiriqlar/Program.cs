using System.Text;

Console.OutputEncoding = Encoding.UTF8;



Console.WriteLine("Tapsiriq 1");

string fullname = "Diana M'mm'dova";
int age = 21;
double heightInMeters = 1.67;
bool isWorking = true;
char firstLetter = 'D';
decimal monthlyTrancportCost = 20.50m;

Console.WriteLine($"Salam men {fullname} . menim {age} yasim var . boyum ise {heightInMeters} - dir . is statusum ise : {isWorking} adimin ilk herifi - {firstLetter} ve ayliq transport xercim ise - {monthlyTrancportCost} manatdir");

Console.WriteLine("=========================================");

Console.WriteLine("TAPŞIRIQ 2");

Console.WriteLine("Kalkulyator");
Console.WriteLine("1ci ədədi daxil edin");

Console.Write("1 ci ədəd: ");
string eded1 = Console.ReadLine() ?? "0";

Console.WriteLine("2ci ədədi daxil edin");
Console.Write("2 ci ədəd: ");
string eded2 = Console.ReadLine() ?? "0";

int birinci = int.Parse(eded1);
int ikinci = int.Parse(eded2);

int sum = birinci + ikinci;
int ferq = birinci - ikinci;
int hasil = birinci * ikinci;
double bolme = (double)birinci / ikinci;
// ikinci ədədə 0 verdiyimiz zaman bölmə əməliyatına görə
// exceptiion unhandled eroru yaranir 
// System.DivideByZeroException: 'Attempted to divide by zero.'



Console.WriteLine($"iki ededin cemi : {birinci} + {ikinci} = {sum}");
Console.WriteLine($"iki ededin ferqi : {birinci} - {ikinci} = {ferq}");
Console.WriteLine($"iki ededin hasili : {birinci} * {ikinci} = {hasil}");
Console.WriteLine($"iki ededin qismeti : {birinci} / {ikinci} = {bolme}");
// intiger bir ededi intiger bir edede boldukde cavab intiger olur


Console.WriteLine("=======================================");

Console.WriteLine("Tapsiriq 3");

string mehsul1 = "Telefon";
string mehsul2 = "Qulaqciq";
string mehsul3 = "Saat";

int sayTelefon = 1;
int saySaat = 2;
int sayQulaqciq = 5;

decimal qiymetTelefon = 200.00m;
decimal qiymetSaat = 120.40m;
decimal qiymetQulaqciq = 50.50m;

const decimal vatRate = 1.18m;

decimal sumCart = (sayTelefon *  qiymetTelefon) + (saySaat * qiymetSaat) + (sayQulaqciq * qiymetQulaqciq);
decimal total = sumCart * vatRate;

Console.WriteLine($"total mebleq = {total:F2}");


Console.WriteLine("Tappsiriq 4");

int max = int.MaxValue;
int result = max + 1;

Console.WriteLine(result);
// neticede -2147483648 oldu ama niye bilmirem mence musbet deyeri goturse cavab intigere siqmazdi ona gore menfi deyeri gotuurdu ve + 1 ile 1 vahid azlatdi

Console.WriteLine("tapsiriq 5");

// (int)3.99 - 3 olacaq cunki kesir hissesi atiilir 
// (int)-3.99 - da -3 olacaq 

//Math.Round(3.5) - 4 olacaq cunki yuvarlaqlasdirilacaq 

// Math.Round(2.5) - 3 olacaq cunki yuxari yuvarlaqlasdiririliq

Console.WriteLine((int)3.99);
Console.WriteLine((int)-3.99);
Console.WriteLine(Math.Round(3.5));
Console.WriteLine(Math.Round(2.5));

// aaaa cavabi 2 oldu be sniye ? 

