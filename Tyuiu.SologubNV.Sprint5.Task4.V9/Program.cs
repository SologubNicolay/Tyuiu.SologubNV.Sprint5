using Tyuiu.SologubNV.Sprint5.Task4.V9.Lib;
using static System.Console;
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();
        Title = "Спринт #5 | Выполнил: Сологуб Н.В | ИБКСб-26-1";
        WriteLine("***************************************************************************");
        WriteLine("* Спринт #5                                                               *");
        WriteLine("* Тема: Чтение данных из текстового файла                                 *");
        WriteLine("* Задание #4                                                              *");
        WriteLine("* Вариант #9                                                              *");
        WriteLine("* Выполнил: Сологуб Николай Витальевич | ИБКСб-26-1                       *");
        WriteLine("***************************************************************************");
        WriteLine("* УСЛОВИЕ;                                                                *");
        WriteLine("* Дан файл InPutDataFileTask4V9.txt, в котором есть вещественное          *");
        WriteLine("* значение. Прочитать значение из файла и подставить вместо X             *");
        WriteLine("* в формулу y = 1 / sin(x) + x^2. Вычислить значение по формуле,          *");
        WriteLine("* округлить до трёх знаков после запятой и вернуть результат.             *");
        WriteLine("***************************************************************************");
        WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                         ");
        WriteLine("***************************************************************************");
        string path = Path.Combine(Directory.GetCurrentDirectory(), "InPutFileTask4.txt");
        WriteLine("***************************************************************************");
        WriteLine("* РЕЗУЛЬТАТ                                                               *");
        WriteLine("***************************************************************************");
        double res = ds.LoadFromDataFile(path);
        WriteLine(res);
        ReadLine();
    }
}