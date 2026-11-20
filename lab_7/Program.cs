using System;

Console.Write("Введите количество компьютеров:");
int n = int.Parse(Console.ReadLine()!);

Comp[] comps = new Comp[n];

for (int i = 0; i < comps.Length; i++)
{
    Console.Write("Введите название компьютера:");
    comps[i].name = Console.ReadLine()!;
    Console.Write("Введите частоту:");
    comps[i].frequency = int.Parse(Console.ReadLine()!);
    Console.Write("Введите память:");
    comps[i].memory = int.Parse(Console.ReadLine()!);
    Console.Write("Введите наличие DVD: Да/Нет?");
    string dvd = Console.ReadLine()!;
    if (dvd == "Да") comps[i].DVD = true;
    else comps[i].DVD = false;
    Console.Write("Введите цену:");
    comps[i].price = decimal.Parse(Console.ReadLine()!);
    Console.Write("Введите дату:");
    comps[i].db = DateTime.Parse(Console.ReadLine()!);
}

int count = 0;

for (int i = 0; i < comps.Length; i++)
{
    if (comps[i].memory > 10) comps[i].Print();
    else Console.WriteLine(comps[i].name + " - память <= 10");
    count++;
}

Console.WriteLine("Количество: " + count);

struct Comp
{
    public string name;
    public int frequency;
    public int memory;
    public bool DVD;
    public decimal price;
    public DateTime db;

    public void Print()
    {
        Console.WriteLine("Название: " + name);
        Console.WriteLine("Частота: " + frequency);
        Console.WriteLine("ОЗУ: " + memory);
        Console.WriteLine("DVD ROM: " + (DVD ? "Да" : "Нет"));
        Console.WriteLine("Стоимость: " + price);
        Console.WriteLine("Дата: " + db.ToString("dd.MM.yyyy"));
    }
}