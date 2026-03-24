using System;

class Program
{
    static void Main()
    {
        bool dzialaj = true;
        while (dzialaj)
        {
            Console.WriteLine("\n=== MENU ZADAŃ (C#) ===");
            Console.WriteLine("1. Kalkulator");
            Console.WriteLine("2. Konwerter temperatur");
            Console.WriteLine("3. Średnia ocen");
            Console.WriteLine("0. Wyjście");
            Console.Write("Wybierz zadanie: ");

            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1": Zadanie1(); break;
                case "2": Zadanie2(); break;
                case "3": Zadanie3(); break;
                case "0": dzialaj = false; break;
                default: Console.WriteLine("Nieprawidłowy wybór."); break;
            }
        }
    }

    static void Zadanie1()
    {
        Console.WriteLine("\n--- Zadanie 1: Kalkulator ---");
        Console.Write("Podaj pierwszą liczbę: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Podaj drugą liczbę: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Wybierz operację (+, -, *, /): ");
        string op = Console.ReadLine();

        if (op == "+") Console.WriteLine($"Wynik: {a + b}");
        else if (op == "-") Console.WriteLine($"Wynik: {a - b}");
        else if (op == "*") Console.WriteLine($"Wynik: {a * b}");
        else if (op == "/") 
        {
            if (b != 0) Console.WriteLine($"Wynik: {a / b}");
            else Console.WriteLine("Błąd: Dzielenie przez zero!");
        }
    }

    static void Zadanie2()
    {
        Console.WriteLine("\n--- Zadanie 2: Konwerter ---");
        Console.Write("Wybierz (C - na Fahrenheit, F - na Celsjusz): ");
        char wybor = char.ToUpper(Console.ReadKey().KeyChar);
        Console.WriteLine(); // Nowa linia po ReadKey
        
        Console.Write("Podaj temperaturę: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        if (wybor == 'C')
            Console.WriteLine($"{temp}°C = {temp * 1.8 + 32:F1}°F");
        else if (wybor == 'F')
            Console.WriteLine($"{temp}°F = {(temp - 32) / 1.8:F1}°C");
    }

    static void Zadanie3()
    {
        Console.WriteLine("\n--- Zadanie 3: Średnia ocen ---");
        Console.Write("Ile ocen chcesz wprowadzić? ");
        int n = Convert.ToInt32(Console.ReadLine());
        double suma = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Podaj ocenę {i + 1}: ");
            suma += Convert.ToDouble(Console.ReadLine());
        }

        double srednia = suma / n;
        Console.WriteLine($"Średnia: {srednia:F2}");
        Console.WriteLine(srednia >= 3.0 ? "Uczeń zdał." : "Uczeń nie zdał.");
    }
}