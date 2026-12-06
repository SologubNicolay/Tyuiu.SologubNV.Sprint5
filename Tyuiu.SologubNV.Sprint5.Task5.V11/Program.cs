using Tyuiu.SologubNV.Sprint5.Task5.V11.Lib;
using static System.Console;
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();
        Title = "Спринт #5 | Выполнил: Сологуб Н.В | ИБКСб-26-1";
        WriteLine("***************************************************************************");
        WriteLine("* Спринт #5                                                               *");
        WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
        WriteLine("* Задание #5                                                              *");
        WriteLine("* Вариант #11                                                             *");
        WriteLine("* Выполнил: Сологуб Николай Витальевич | ИБКСб-26-1                       *");
        WriteLine("***************************************************************************");
        WriteLine("* УСЛОВИЕ;                                                                *");
        WriteLine("* Дан файл InPutDataFileTask5V11.txt, в котором есть набор значений.      *");
        WriteLine("* Найти произведение всех нечётных целых чисел в файле. Полученный        *");
        WriteLine("* результат вывести на консоль. У вещественных значений округлить до      *");
        WriteLine("* трёх знаков после запятой.                                              *");
        WriteLine("***************************************************************************");
        WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                         ");
        WriteLine("***************************************************************************");
        string path = Path.Combine(Directory.GetCurrentDirectory(), "InPutDataFileTask5V11.txt");
        WriteLine("***************************************************************************");
        WriteLine("* РЕЗУЛЬТАТ                                                               *");
        WriteLine("***************************************************************************");
        double res = ds.LoadFromDataFile(path);
        WriteLine(res);
        ReadLine();
    }
}