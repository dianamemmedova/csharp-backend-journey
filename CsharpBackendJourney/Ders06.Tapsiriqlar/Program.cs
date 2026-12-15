using System.Security.Authentication;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

List<int> qiymet = [];

//Console.Write("qiymeti daxil edin cixmaq isdesez q ye basin");



while (true)
{
    Console.Write("qiymeti daxil edin 0-100 cixmaq isdesez q ye basin");
    string input = (Console.ReadLine() ?? "").Trim();

    if(input.ToLower() == "q")
    {
        break;
    }
    if (!int.TryParse(input, out int score) || score < 0 || score > 100)
    {
        Console.WriteLine("Yanlış bal. 0 ilə 100 arasında tam ədəd yaz.");
        continue;
    }

    qiymet.Add(score);
}

if(qiymet.Count ==0 )
{
    Console.WriteLine("bal filan yoxdur");
}
else
{
    int total = 0;
    int highest = qiymet[0];
    int lovest = qiymet[0];

    foreach(int s in qiymet)
    {
        total += s;
        if (s > highest)
        {
            highest = s;
        }
        if(s< lovest)
        {
            lovest = s;
        }
    }

    double average = (double)total / qiymet.Count;

    Console.WriteLine($"say : {qiymet.Count} {average}");
    Console.WriteLine($"Orta bal: {average:F2}");
    Console.WriteLine($"Ən yüksək bal: {highest}");
    Console.WriteLine($"Ən aşağı bal: {lovest}");
}


Console.WriteLine("-----------------------------");

Console.WriteLine("===== Tapşırıq 2: Söz sayğacı =====");

Console.Write("Cumle yaz : ");
string sentence = Console.ReadLine() ?? "";

string[] words = sentence.Split(' ');

if(words.Length == 0)
{
    Console.WriteLine("cumle bosdu");
}
else
{
    Dictionary<string, int> wordCounts = new(StringComparer.OrdinalIgnoreCase);
    foreach( string word in words)
    {
        if(wordCounts.ContainsKey(word))
        {
            wordCounts[word]++;
        }
        else
        {
            wordCounts[word] = 1;
        }
    }

    foreach(var (word , count) in wordCounts)
    {
        Console.WriteLine($"{word.ToLower()}: {count}");
    }
 }