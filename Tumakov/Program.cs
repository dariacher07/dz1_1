// See https://aka.ms/new-console-template for more information
using System;

class Homework1
{
    static void Main()
    {
        // заглавные буквы
        // ошибка cs 1002 - это нет точки с запятой
        Console.WriteLine("№2.1");
        // пользователь вводит имя
        Console.WriteLine("Введите ваше имя: ");
        // считывает строку и сохраняет в name
        string name = Console.ReadLine();
        //вывод на экран
        Console.WriteLine($"Привет,{name}!");


        Console.WriteLine("№2.2");
        try
        {
            Console.WriteLine("Введите первое число: ");
            int chislo1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число: ");
            int chislo2 = int.Parse(Console.ReadLine());
            int del = chislo1 / chislo2;
            Console.WriteLine($"Ответ: {del}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Ошибка, нельзя делить на ноль");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка, нужно целое число");
        }
        Console.WriteLine("№2.3");
        Console.WriteLine("Введите букву: ");
        char bykva = char.Parse(Console.ReadLine());
        if (bykva == 'z')
        {
            bykva = 'a';
            Console.WriteLine(bykva);
        }
        else if (bykva == 'Z')
        {
            bykva = 'A';
            Console.WriteLine(bykva);
        }
        else
        {
            int asq = Convert.ToInt32(bykva);
            asq += 1;
            Console.WriteLine(Convert.ToInt32(asq));
        }

        Console.WriteLine("№2.4");
        Console.Write("Введите коэффициент а:");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите коэффициент b: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Введите коэффициент с: ");
        int c = int.Parse(Console.ReadLine());
        float dis = b * b - 4 * a * c;
        if (dis >= 0)
        {
            int x1 = ((int)(-b - Math.Sqrt(dis))) / 2 * a;
            int x2 = ((int)(-b + Math.Sqrt(dis))) / 2 * a;
            Console.WriteLine($"Корни: {x1}, {x2}");
              }
        else
        {
            Console.WriteLine("Дискриминант отрицательный");
        }








    }
}

