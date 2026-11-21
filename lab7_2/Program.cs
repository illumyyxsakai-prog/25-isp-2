
Console.Write("Введите время: ");
DateTime t = DateTime.Parse(Console.ReadLine()!);

int h = t.Hour % 12;
if (h == 0) h = 12;
string ap = t.Hour < 12 ? "am" : "pm";

Console.WriteLine(h + ":" + t.Minute + ":" + t.Second + " " + ap);

Console.Write("Введите дату запуска: ");
DateTime launch = DateTime.Parse(Console.ReadLine()!);

DateTime dateNow = DateTime.Now;
TimeSpan a = launch - dateNow;

Console.WriteLine("Месяцев: " + a.Days / 30);
Console.WriteLine("Дней: " + a.Days % 30);
Console.WriteLine("Часов: " + a.Hours);
Console.WriteLine("Минут: " + a.Minutes);
Console.WriteLine("Секунд: " + a.Seconds);

Console.WriteLine(dateNow.Date);
Console.WriteLine(dateNow.Year);
Console.WriteLine(dateNow.Month);
Console.WriteLine(dateNow.Day);
Console.WriteLine(dateNow.Hour);
Console.WriteLine(dateNow.Minute);
Console.WriteLine(dateNow.Second);