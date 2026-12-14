using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;


for (int i = 1; i<=100; i++)
{
    if (i % 3 == 0 && i % 5 == 0) 
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (i % 5 == 0) 
    {
        Console.WriteLine("Buzz");
    }
    else if (i % 3 == 0 )
    {
        Console.WriteLine("Fizz");
    }
    else
    {
        Console.WriteLine(i);
    }

}

int secret = Random.Shared.Next(1, 101);
int attemps = 0;

while(true)
{
    Console.Write("texminin : ");
    if(!int.TryParse(Console.ReadLine(), out int guess))
    {
        Console.WriteLine("Ədəd yaz ");
        continue;
    }

    if(guess is <1 or > 100)
    {
        Console.WriteLine("Ədəd 1 ilə 100 arasında olmalıdır.");
        continue;
    }
    attemps++;
    if(guess< secret)
    {
        Console.WriteLine("Daha böyük ↑");
    }
    else if (guess > secret)
    {
        Console.WriteLine("Daha kicik ↑");
    }
    else
    {
        Console.WriteLine($"trebrikler {attemps} cehde tapdin");
        break;
    }
}

while (true)
{
    Console.Write("Operator (+, -, *, /) və ya çıxmaq üçün q: ");
    string symbol = (Console.ReadLine() ?? "").Trim().ToLower();

    if(symbol == "q")
    {
        Console.WriteLine("Sağ ol!");
        break;
    }
    if(symbol is not ("+" or "-" or "*" or "/"))
    {
        Console.WriteLine($"\"{symbol}\" — naməlum operator.");
        continue;
    }

    Console.Write("1-ci ədəd: ");
    if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double first))
    {
        Console.WriteLine("Ədəd düzgün deyil, yenidən başlayaq.");
        continue;
    }

    Console.Write("2-ci ədəd: ");
    if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double second))
    {
        Console.WriteLine("Ədəd düzgün deyil, yenidən başlayaq.");
        continue;
    }

    string result = symbol switch
    {
        "+" => $"{first} + {second} = {first + second}",
        "-" => $"{first} - {second} = {first - second}",
        "*" => $"{first} * {second} = {first * second}",
        "/" when second == 0 => "Sıfıra bölmək olmaz.",
        "/" => $"{first} / {second} = {first / second}",
        _ => "Gözlənilməz hal."   // bura heç vaxt çatmamalıdır, amma _ yazmaq qaydadır
    };
    Console.WriteLine(result);
    Console.WriteLine("-------------------------");

}

