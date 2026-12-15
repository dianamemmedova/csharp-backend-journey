using System.Security.Authentication;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// backendde bazadan gelen setirler List<T> 
// id ile tez axdarış və keş isə Directionary ilə işlənir

// massiv t[] - ölçüsü sabit siyahı 

int[] scores = [85, 92, 78 ,64,99];
// yaradilanda 5 elemet var idi olcusu deyismir 
int total = 0;
for(int i= 0; i< scores.Length; i++)
{
    total += scores[i];
}
double avaerage = (double)total / scores.Length;
Console.WriteLine($"orta bal : {avaerage:F1}");

Console.WriteLine("-----------------------------");

List<string> todos = ["C# oyren", "git push et"];
todos.Add("FizzBuzz yaz");
todos.Insert(0, "qehve ic");
todos.Remove("git push et");

Console.WriteLine($"Tapsiriq sayi: {todos.Count}");
for (int i = 0; i < todos.Count; i++)
{
    Console.WriteLine($"{i + 1}. {todos[i]}");
}

Console.WriteLine($"FizzBuzz var? {todos.Contains("FizzBuzz yaz")}");
Console.WriteLine("-----------------------------");

int[] empty = new int[5];
// 5 element hamisi 0 

// scores[0] - 85 -> birinci reqem
//scores[^1] - 99 -> axirinci reqem 
// scores.Length - 5

scores[1] = 95; // deyeri deyismek olar
scores[5] = 100; // IndexOutOfRangeException 3 cu indeks yoxdur 

// massive element elave etmek olmaz 
// olcusu evvelceden melumdursa massiv islenilir

// List<T> - boyuyre bilen siyahi 
// t- siyahidaki elemetlerin tipidir 
// List<int> , List<string> 

List<string> names = ["Aysel", "Murad"];

names.Add("Diana"); // sona elave et 
names.Insert(0, "Elvin"); // 0 ci yere elave et
names.Remove("Murad"); //deyere gore sil (true/false qaytarir)
names.RemoveAt(0); // indekse gore sil

// Dictionary<TKey,TValue>  acar ,deyer

// her deyerin unikal acari var , acarla axdaris daha suretlidir

Dictionary<string, decimal> prices = new()
{
    ["cay"] = 1.50m, // cay acar , 1.50 deyer
    ["qehve"] = 3.20m
};
prices["su"] = 0.80m; // su deye acar varsa deyeri yenileyir yoxdusa elave edir
prices["qehve"] = 3.5m; // deyeri yenileyir
prices.Remove("cay");

bool hasTea = prices.ContainsKey("cay"); // false olacaq cunki cayi sildik

// oxumaqin duzgun yolu - TryGetValue 

decimal p = prices["sire"]; // eror yaranacaq 
// sire deye bir acar olmadiqi ucun valusu da yoxdu ve eror atacaq
// KeyNotFoundException

if(prices.TryGetValue("sire" , out decimal price))
{
    Console.WriteLine(price);
}
else
{
    Console.WriteLine("tapilmadi");
}

Console.Write("Mehsul adi yaz axdar: ");
string product = (Console.ReadLine() ?? "").Trim();

if(prices.TryGetValue(product , out decimal findPrice))
{
    Console.WriteLine($"{product} - {findPrice:F1} AZN");
}
else
{
    Console.WriteLine($"\"{product}\" tapılmadı.");
}


// TryGetValue isdifade edirik eror olmur , true/false ile hell edir

// cay ve Cay ferqli acarlardir 
// eger boyuk kicik herife ferq etmesin isdeyirsense -StringComparer.OrdinalIgnoreCase

Dictionary<string, string> phoneBook = new(StringComparer.OrdinalIgnoreCase);

// --- doovur 

foreach ( var (product2, value) in prices)
{
    Console.WriteLine($"{product2}: {value} AZN");
}

// string[] - ts de 
// List<string> - c# da 
// arr.push(x)  -> list.Add(x)
// arr.length -> list.Count
// arr.includes(x) -> list.Contains(x)
//arr.splice(i,1) -> list.RemoveAt(i)
// arr.at(-1) -> list[^1]

// js de olmayan element undefined qaytarir ve program davam edir 
// c# da exception atir , proqram cokur 