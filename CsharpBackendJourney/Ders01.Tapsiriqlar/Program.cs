using System.Text;

//Console.OutputEncoding = System.Text.Encoding.UTF8;
//Console.InputEncoding = System.Text.Encoding.UTF8;
// bu formada yazmiriq çünki zatən using yazdığımız üçün kısa yaza bilərik

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("TAPŞIRIQ 1");

Console.WriteLine("=====================");
Console.WriteLine("Diana Memmedova");
Console.WriteLine("FullStcak developer");
Console.WriteLine("Baku");
Console.WriteLine("Angular | JavaScript | TypeScript");
Console.WriteLine("=====================");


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
int bolme = birinci / ikinci;
// ikinci ədədə 0 verdiyimiz zaman bölmə əməliyatına görə
// exceptiion unhandled eroru yaranir 
// System.DivideByZeroException: 'Attempted to divide by zero.'



Console.WriteLine($"iki ededin cemi : {birinci} + {ikinci} = {sum}");
Console.WriteLine($"iki ededin ferqi : {birinci} - {ikinci} = {ferq}");
Console.WriteLine($"iki ededin hasili : {birinci} * {ikinci} = {hasil}");
Console.WriteLine($"iki ededin qismeti : {birinci} / {ikinci} = {bolme}");
// intiger bir ededi intiger bir edede boldukde cavab intiger olur

// tapsiriq 3 
// ededi deyisib 100 eledim yenede hasil deyismedi 
// tapsiriq 4 - de ne danisirsan hec bir fikrim yoxdu

// Syntax error, ',' expected
