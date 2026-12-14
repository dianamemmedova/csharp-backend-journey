using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

int score = 78;

if(score >= 90)
{
    Console.WriteLine("Ela");
}
else if(score >= 70)
{
    Console.WriteLine("Yaxsi");
}
else
{
    Console.WriteLine("Kafi deyil");
}

// {} - blokunun içində yaradılan dəyişən yanlız o blokda mövcuddur 
// əgər dəyəri başqa yerdədə isdifadə etmək isdəyirsənsə , onu blokdan əvvəl yarat 
// və blokdada başqa yerdədə isdifadə et 

// if (age >= 18 && hasTicket) {...} ->  ikisi də olmalıdır
// if (isAdmin || isOwner) {...} ->  iksinden biri kifayetdir
// if (!isBlocked) {} -> bloklanmayibsa ...

// String müqaisəsi -> == 
// böyük kiçik həriflərə həssasdır "Admin" == "admin" -> false 

// input.Trim() -> əvvəlki və sondaki boşluqları silir 

// switch statement - klassik forma 

string command = "start";

switch (command)
{
    case "start":
        Console.WriteLine("basladi");
        break;
    case "stop":
        Console.WriteLine("dayandi");
        break;
    case "cixis": // iki case eyni kodu paylasir
    case "exit":
        Console.WriteLine("cixis");
        break;
    default:
        Console.WriteLine("Namelum komanda");
        break;
}

// break-i unutsaq kod novbeti case-e kecmir - kompilyator xeta verir

// switch expression - muasir forma 
// məqsəd bir dəyər qaytarmaqdırsa(mətn, ədəd) bu forma daha qısa və təmizdir
// müasir .net kodunda ən çox bunu görəcəksən 

int statusCode = 404;

string description = statusCode switch
{
    200 => "OK",
    201 => "Created",
    400 => "Bad Request",
    401 => "Unauthorized",
    404 => "Not Found",
    500 => "Internal Server Error",
     _  => "Namelum status" // default kimi
};

// _ yazmasaq və heç bir hal uyğun gəlməsə , proqram exception attir
// visual studio bunu xəbərdalıqla gösdərəcək

// case də yalnız konkret dəyər yoz aralıq və şərtdə yazmaq olar

int score2 = 85;

string grade = score2 switch
{
    >= 90 and <= 100 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    >= 50 => "F",
    _     => "Yanlis bal"
};

int day = 7;

if(score2 is >= 0 and <=100)
{
    Console.WriteLine("bal duzgundur");
}
if( day is 6 or 7 )
{
    Console.WriteLine("Heftesonu");
}

// if(items.Count > 0 ) = yeni ts de -> if(items.length)

// stting.Equals(str, "admin" , StringComparison.OrdinalIgnoreCase) 
// str.ToLowerCase() === "admin" ts de bu formada yazilirdi 

//c# da ToLower() də işləyir ama Equals daha düzgün və surətlidir


Console.WriteLine("Imtahan balini yaz (0-100) : ");
string scoreInput = Console.ReadLine() ?? "";

if(!int.TryParse(scoreInput, out int score3))
{
    Console.WriteLine(" bu eded deyildir ");
}
else if ( score3 is < 0 or > 100)
{
    Console.WriteLine(" bal 0 ile 100 arasinda olamlidir");
}
else
{
    string grade2 = score3 switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        _     => "F"

    };

    string result = score >= 50 ? "Kecdi" : "kesildi";
    Console.WriteLine($"bal : {score3} , qiymet : {grade2} , netice : {result}");
}

Console.WriteLine("=======================================");

// 3. switch statement - menyu 

Console.WriteLine("1 - Profile bax");
Console.WriteLine("2 - Parolu deyis");
Console.WriteLine("3 - cixis");
Console.Write("Secim: ");
string choice = (Console.ReadLine() ?? "").Trim();

switch (choice)
{
    case "1":
        Console.WriteLine("Profil acilir..");
        break;
    case "2":
        Console.WriteLine("Parol deyisdirme seyifesi...");
        break;
    case "3":
    case "q":
        Console.WriteLine("Saq ol !");
        break;
    default:
        Console.WriteLine("Bele secim yoxdur.");
        break;
}

Console.WriteLine("------------------------------------------------");

// rol yoxlanilmasi 

Console.Write("Rolunu yaz (admin/teacher/student) : ");
string role = (Console.ReadLine() ?? "").Trim();

bool isAdmin = string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase);

Console.WriteLine(isAdmin ? " admin panele giris aciqdir " : "admin panelei baqlidir.");
