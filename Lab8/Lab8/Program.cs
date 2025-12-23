using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;
//Работа с датами и временем Базовый уровень 1 задание
//Console.WriteLine("Введите дату в формате ДД.ММ.ГГГГ:");
//DateTime date = DateTime.Parse(Console.ReadLine());
//int day = date.Day;
//int month = date.Month;
//int year = date.Year;

//Console.WriteLine("Результат разбиения даты:");
//Console.WriteLine($"День: {day}");
//Console.WriteLine($"Месяц: {month}");
//Console.WriteLine($"Год: {year}");
//2 Задание
Console.Write("Введите дату и время производства (ДД.ММ.ГГГГ ВВ:ММ): ");
DateTime productionTime = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
Console.Write("Введите срок годности в часах: ");
int LifeHours = int.Parse(Console.ReadLine());

DateTime expiryDate = productionTime.AddHours(LifeHours);
DateTime currentTime = DateTime.Now;

TimeSpan remainingTime = expiryDate - currentTime;

Console.WriteLine($"\nТекущее время: {currentTime:dd.MM.yyyy HH:mm}");
Console.WriteLine($"Срок годности до: {expiryDate:dd.MM.yyyy HH:mm}");

if (remainingTime.TotalHours > 0)
{
    Console.WriteLine($"Продукт годен. Осталось часов: {remainingTime.TotalHours:F1}");
}
else
{
    Console.WriteLine($"Срок годности истек! Просрочка составляет: {Math.Abs(remainingTime.TotalHours):F1} ч.");
}