using System;

int InputAge()
{
    while (true)
    {
        Console.Write("Введите ваш возраст (от 0 до 120): ");
        string input = Console.ReadLine() ?? "";

        int age;
        if (int.TryParse(input, out age))
        {
            if (age >= 0 && age <= 120)
            {
                return age;
            }
            else
            {
                Console.WriteLine("Ошибка: допустимый возраст — от 0 до 120 лет");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: нужно ввести целое число");
        }
    }
}

string DetermineGroup(int age)
{
    if (age < 3)
    {
        return "малыш";
    }
    if (age < 12)
    {
        return "школьник";
    }
    if (age < 18)
    {
        return "подросток";
    }
    if (age < 60)
    {
        return "взрослый";
    }
    return "пенсионер";
}

void ShowOpportunities(int age)
{
    Console.WriteLine("Доступные возможности:");

    if (age >= 7)
    {
        Console.WriteLine("- учиться в школе");
    }
    if (age >= 14)
    {
        Console.WriteLine("- получить паспорт");
    }
    if (age >= 16)
    {
        Console.WriteLine("- устроиться на работу");
    }
    if (age >= 18)
    {
        Console.WriteLine("- управлять автомобилем");
        Console.WriteLine("- участвовать в голосовании");
    }
    if (age >= 60)
    {
        Console.WriteLine("- получать пенсию");
    }
    if (age < 7)
    {
        Console.WriteLine("- ходить в детский сад и играть");
    }
}

Console.WriteLine("=== Анализ возраста ===");
int age = InputAge();

Console.WriteLine();
Console.WriteLine($">>> Ваш возраст: {age} <<<");
Console.WriteLine($"Возрастная группа: {DetermineGroup(age)}");
Console.WriteLine();
ShowOpportunities(age);
Console.WriteLine();
Console.WriteLine("Анализ успешно завершён.");





