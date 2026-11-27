using Tyuiu.OlontsevAS.Sprint1.Task5.V2.Lib;
internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #1 | Выполнил: Олонцев А. С. | ПИНб-26-1";

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #1                                                               *");
        Console.WriteLine("* Тема: Базовые навыки работы в C#                                        *");
        Console.WriteLine("* Задание #5                                                              *");
        Console.WriteLine("* Вариант #2                                                              *");
        Console.WriteLine("* Выполнил: Олонцев Андрей Сергеевич | ПИНб-26-1                          *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Дано значение температуры в градусах Фаренгейта. Определить значение    *");
        Console.WriteLine("* этой же температуры в градусах Цельсия. Ответ привести к целому с       *");
        Console.WriteLine("* помощью класса Convert.                                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        double temp;

        Console.WriteLine("Введите значение temp:");

        temp = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("*                                                                         *");
        Console.WriteLine("***************************************************************************");

        double res = Convert.ToInt32((temp - 32) * 5 / 9);
        

        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine(temp + " градусов Фаренгейта = " + res + " градусов Цельсия");
        Console.ReadKey();
    }
}