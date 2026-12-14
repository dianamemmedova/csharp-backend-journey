using System.Text;
using System.Globalization;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("Tapsiriq 1");

Console.Write("Hava temputraturunu daxil edin C ile : ");
 if(double.TryParse(Console.ReadLine(), NumberStyles.Float , CultureInfo.InvariantCulture, out double temperature))
{
    string weather;

    if(temperature<0)
    {
        weather = "saxda";
    }
    else if(temperature <= 15)
    {
        weather = "soyuq";
    }
    else if (temperature <= 25)
    {
        weather = "xos";
    }
    else
    {
        weather = " isti";
    }

    Console.WriteLine($"{temperature}@C -> {weather}");
}
else
{
    Console.WriteLine("temperatur nokde ile yaz meselen 18.5");
}

Console.WriteLine("tapsiriq 2");
Console.WriteLine("Hesablamaq isdediyiniz 2 ededi daxil edin");
Console.WriteLine("birinci ededi daxil edin");
Console.Write("eded 1");
string eded1 = Console.ReadLine() ?? "";
int n1 = int.Parse(eded1);
Console.WriteLine("birinci ededi daxil edin");
Console.Write("eded 2");
string eded2 = Console.ReadLine() ?? "";
int n2 = int.Parse(eded2);

Console.Write("hesablamaq isdediyiniz islemi daxil edin - (+ , - , * , /)");
string symbolOperator = (Console.ReadLine() ?? "").Trim();

switch (symbolOperator)
{
    case "+":
        Console.WriteLine($"{n1} + {n2} = {n1 + n2}");
        break;
    case "-":
        Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
        break;
    case "*":
        Console.WriteLine($"{n1} * {n2} = {n1 * n2}");
        break;
    case "/":
        if(n2 == 0)
        {
            Console.WriteLine("sifira bolmek olmaz");
        }
        else
        {
            Console.WriteLine($"{n1} / {n2} = {n1 / n2}");
        }
        break;
    default:
        Console.WriteLine("bele bir islem yoxdu");
        break;
};

Console.WriteLine("=====================================");


Console.WriteLine("TAPŞIRIQ 3 — Login");

const string userName = "diana";
const string password = "Csharp2026!";

Console.Write("isdifadeci adini daxil edin: ");
string user = (Console.ReadLine() ?? "").Trim();

Console.Write("parolu daxil edin: ");
string passw = Console.ReadLine() ?? "";
// trim etmirik bosluq parolun bir hissesi ola biler

bool isUserCororect = string.Equals(user, userName, StringComparison.OrdinalIgnoreCase);
bool isPaswordCorrect = password == passw;

if (!isUserCororect)
{
    Console.WriteLine("bele isdifadeci yoxdur");
}
else if (!isPaswordCorrect)
{
    Console.WriteLine("Parol yanlisdir");
}
else
{
    Console.WriteLine($"xos geldin , {userName}");
}

Console.WriteLine("==============================");

Console.WriteLine("tapsiriq 4 ");

Console.Write("status kodunu daxil et: ");

if (int.TryParse(Console.ReadLine(), out int statusCode))
{
    string catagory = statusCode switch
    {
        >= 100 and < 200 => "Informational",
        >= 200 and < 300 => "Success",
        >= 300 and < 400 => "Redirection",
        >= 400 and < 500 => "client error",
        >= 500 and < 600 => "server error",
        _    => "yanlis status code"
    };

    Console.WriteLine($"{statusCode} -> {catagory}");
}
else
{
    Console.WriteLine("status codu eded olmalidir");
}

Console.WriteLine("=============================================");

Console.WriteLine("tapsiriq 5");

Console.Write(" ili daxil et: ");



do
{
    Console.WriteLine("bir seyler yaz : ");
} while (Console.ReadLine() != "ok");


string[] languages = { "c#", "Ts", "SQL" };

foreach(string language in languages)
{
    Console.WriteLine(languages);
}