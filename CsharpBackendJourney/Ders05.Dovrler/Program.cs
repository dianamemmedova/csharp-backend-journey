using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// 1, for - 1 den 100 e qeder cem 

int sum = 0;

for(int i = 1; i<=100; i++)
{
    sum += i;
};

Console.WriteLine($"1-dən 100-ə qədər cəm: {sum}");

// 2. while geri sayim 
int countdown = 3;
while (countdown >0)
{
    Console.WriteLine($"{countdown}...");
    countdown--;
}
Console.WriteLine("Start!");

// 3 foreach - massiv ve string

foreach (char letter in "diana")
{
    Console.WriteLine($"[{letter}]");
}
Console.WriteLine();

// 4 countinue ve break 

for (int i=1;1<=10;i++)
{
    if(i%2 == 0)
    {
        continue;
    }
    if (i > 7)
    {
        break;
    }
    Console.WriteLine($"{i} ");
}
Console.WriteLine();

// do-while duzgun input gelene qeder sorus

int age;
bool isValid;

do
{
    Console.Write("Yasinizi yazin (1-90) : ");
    isValid = int.TryParse(Console.ReadLine(), out age) && age is >= 1 and <= 90;

    if (!isValid)
    {
        Console.WriteLine("yanlis deyer yeniden daxil edin: ");
    }

} while (!isValid);
Console.WriteLine($"tesekkurler yasin : {age}");

while (true)
{
    Console.Write("Komanda yaz (salam / saat / q): ");
    string command = (Console.ReadLine() ?? "").Trim().ToLower();

    if (command == "q")
    {
        Console.WriteLine("Sağ ol!");
        break;
    }

    string response = command switch
    {
        "salam" => "Salam, Diana!",
        "saat" => $"İndi saat {DateTime.Now:HH:mm}",
        _ => "Belə komanda yoxdur."
    };
    Console.WriteLine(response);
}