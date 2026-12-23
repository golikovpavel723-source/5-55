//DrawSquare(5, '*');

//void DrawSquare(int size, char symbol)
//{
//    for (int i = 0; i < size; i++)
//    {
//        for (int j = 0; j < size; j++)
//        {
//            Console.Write(symbol + " ");
//        }
//        Console.WriteLine();
//    }
//}
//Console.WriteLine("Hello, World!");




//bool IsPalindrome(int number)
//{
//    if (number < 0) return false;

//    int original = number;
//    int reversed = 0;

//    while (number > 0)
//    {
//        reversed = reversed * 10 + number % 10;
//        number /= 10;
//    }

//    return original == reversed;
//}



//int[] original = { 1, 2, 6, -1, 88, 7, 6 };
//int[] filter = { 6, 88, 7 };

//int[] result = FilterArray(original, filter);
//Console.WriteLine(string.Join(" ", result));

//int[] FilterArray(int[] arr, int[] filterArr)
//{
//    List<int> list = new List<int>();

//    foreach (int item in arr)
//    {
//        if (Array.IndexOf(filterArr, item) == -1)
//        {
//            list.Add(item);
//        }
//    }

//    return list.ToArray();
//}






//Website site = new Website();
//site.Input();
//site.Print();

//site.SetName("Google");
//Console.WriteLine(site.GetName());

//class Website
//{
//    private string name = "";
//    private string path = "";
//    private string description = "";
//    private string ip = "";

//    public void Input()
//    {
//        Console.Write("Назва сайту: ");
//        name = Console.ReadLine() ?? "";
//        Console.Write("Шлях до сайту: ");
//        path = Console.ReadLine() ?? "";
//        Console.Write("Опис сайту: ");
//        description = Console.ReadLine() ?? "";
//        Console.Write("IP-адреса: ");
//        ip = Console.ReadLine() ?? "";
//    }

//    public void Print()
//    {
//        Console.WriteLine($"Назва: {name}");
//        Console.WriteLine($"Шлях: {path}");
//        Console.WriteLine($"Опис: {description}");
//        Console.WriteLine($"IP: {ip}");
//    }

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public string GetPath() => path;
//    public void SetPath(string value) => path = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetIp() => ip;
//    public void SetIp(string value) => ip = value;
//}




//Journal journal = new Journal();
//journal.Input();
//journal.Print();

//journal.SetYear(2020);
//Console.WriteLine(journal.GetYear());

//class Journal
//{
//    private string name = "";
//    private int year;
//    private string description = "";
//    private string phone = "";
//    private string email = "";

//    public void Input()
//    {
//        Console.Write("Назва журналу: ");
//        name = Console.ReadLine() ?? "";
//        Console.Write("Рік заснування: ");
//        year = int.Parse(Console.ReadLine() ?? "0");
//        Console.Write("Опис журналу: ");
//        description = Console.ReadLine() ?? "";
//        Console.Write("Контактний телефон: ");
//        phone = Console.ReadLine() ?? "";
//        Console.Write("Контактний email: ");
//        email = Console.ReadLine() ?? "";
//    }

//    public void Print()
//    {
//        Console.WriteLine($"Назва: {name}");
//        Console.WriteLine($"Рік заснування: {year}");
//        Console.WriteLine($"Опис: {description}");
//        Console.WriteLine($"Телефон: {phone}");
//        Console.WriteLine($"Email: {email}");
//    }

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public int GetYear() => year;
//    public void SetYear(int value) => year = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;
//}





//Shop shop = new Shop();
//shop.Input();
//shop.Print();

//shop.SetAddress("Одеса");
//Console.WriteLine(shop.GetAddress());

//class Shop
//{
//    private string name = "";
//    private string address = "";
//    private string description = "";
//    private string phone = "";
//    private string email = "";

//    public void Input()
//    {
//        Console.Write("Назва магазину: ");
//        name = Console.ReadLine() ?? "";
//        Console.Write("Адреса: ");
//        address = Console.ReadLine() ?? "";
//        Console.Write("Опис профілю: ");
//        description = Console.ReadLine() ?? "";
//        Console.Write("Контактний телефон: ");
//        phone = Console.ReadLine() ?? "";
//        Console.Write("Контактний email: ");
//        email = Console.ReadLine() ?? "";
//    }

//    public void Print()
//    {
//        Console.WriteLine($"Назва: {name}");
//        Console.WriteLine($"Адреса: {address}");
//        Console.WriteLine($"Опис профілю: {description}");
//        Console.WriteLine($"Телефон: {phone}");
//        Console.WriteLine($"Email: {email}");
//    }

//    public string GetName() => name;
//    public void SetName(string value) => name = value;

//    public string GetAddress() => address;
//    public void SetAddress(string value) => address = value;

//    public string GetDescription() => description;
//    public void SetDescription(string value) => description = value;

//    public string GetPhone() => phone;
//    public void SetPhone(string value) => phone = value;

//    public string GetEmail() => email;
//    public void SetEmail(string value) => email = value;
//}





//Reservoir r1 = new Reservoir(100);
//Reservoir r2 = new Reservoir(200, "Сталь");
//Reservoir r3 = new Reservoir(50, "Пластик", true);

//try
//{
//    r1.Fill(60);
//    r1.Print();
//    r1.Fill(50);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//r3.Empty(20);
//r3.Print();
//r3.Empty();
//r3.Print();

//class Reservoir
//{
//    private double volume;
//    private double currentVolume;
//    private string material;
//    private bool isFull;

//    public Reservoir(double volume) : this(volume, "Невідомо", false) { }

//    public Reservoir(double volume, string material) : this(volume, material, false) { }

//    public Reservoir(double volume, string material, bool isFull)
//    {
//        this.volume = volume;
//        this.material = material;
//        this.isFull = isFull;
//        currentVolume = isFull ? volume : 0;
//    }

//    public void Fill(double amount)
//    {
//        if (amount < 0)
//            throw new Exception("Об'єм не може бути від'ємним.");

//        if (currentVolume + amount > volume)
//            throw new Exception("Переповнення резервуара!");

//        currentVolume += amount;
//        isFull = currentVolume == volume;
//    }

//    public void Empty(double amount)
//    {
//        if (amount < 0)
//            throw new Exception("Об'єм не може бути від'ємним.");

//        currentVolume -= amount;
//        if (currentVolume < 0)
//            currentVolume = 0;

//        isFull = false;
//    }

//    public void Empty()
//    {
//        currentVolume = 0;
//        isFull = false;
//    }

//    public void Print()
//    {
//        Console.WriteLine($"Матеріал: {material}, Об'єм: {currentVolume}/{volume}, Заповнений: {isFull}");
//    }
//}






