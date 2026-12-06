using Tyuiu.SologubNV.Sprint5.Task6.V28.Lib;
using static System.Console;
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();
        Title = "Спринт #5 | Выполнил: Сологуб Н.В | ИБКСб-26-1";
        WriteLine("***************************************************************************");
        WriteLine("* Спринт #5                                                               *");
        WriteLine("* Тема: Обработка текстовых файлов                                        *");
        WriteLine("* Задание #6                                                              *");
        WriteLine("* Вариант #28                                                             *");
        WriteLine("* Выполнил: Сологуб Николай Витальевич | ИБКСб-26-1                       *");
        WriteLine("***************************************************************************");
        WriteLine("* УСЛОВИЕ;                                                                *");
        WriteLine("* Дан файл InPutDataFileTask6V28.txt, в котором есть набор символьных     *");
        WriteLine("* данных. Найти количество четырёхзначных чисел в заданной строке.        *");
        WriteLine("***************************************************************************");
        WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                         ");
        WriteLine("***************************************************************************");
        string path = Path.Combine(Directory.GetCurrentDirectory(), "InPutDataFileTask6V28.txt");
        WriteLine("***************************************************************************");
        WriteLine("* РЕЗУЛЬТАТ                                                               *");
        WriteLine("***************************************************************************");
        int res = ds.LoadFromDataFile(path);
        WriteLine(res);
        ReadLine();
    }
}