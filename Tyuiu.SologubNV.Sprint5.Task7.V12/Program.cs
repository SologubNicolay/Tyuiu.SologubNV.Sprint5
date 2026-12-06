using Tyuiu.SologubNV.Sprint5.Task7.V12.Lib;
using static System.Console;
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();
        Title = "Спринт #5 | Выполнил: Сологуб Н.В | ИБКСб-26-1";
        WriteLine("***************************************************************************");
        WriteLine("* Спринт #5                                                               *");
        WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
        WriteLine("* Задание #7                                                              *");
        WriteLine("* Вариант #12                                                             *");
        WriteLine("* Выполнил: Сологуб Николай Витальевич | ИБКСб-26-1                       *");
        WriteLine("***************************************************************************");
        WriteLine("* УСЛОВИЕ;                                                                *");
        WriteLine("* Дан файл InPutDataFileTask7V12.txt, в котором есть набор символьных     *");
        WriteLine("* данных. Заменить все строчные русские буквы на заглавные.               *");
        WriteLine("* Полученный результат сохранить в файл OutPutDataFileTask7V12.txt.       *");
        WriteLine("***************************************************************************");
        WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                         ");
        WriteLine("***************************************************************************");
        string path = Path.Combine(Directory.GetCurrentDirectory(), "InPutDataFileTask7V12.txt");
        WriteLine("***************************************************************************");
        WriteLine("* РЕЗУЛЬТАТ                                                               *");
        WriteLine("***************************************************************************");
        string res = ds.LoadDataAndSave(path);
        WriteLine($"Файл: {res}");
        WriteLine($"Файл Создан!");
        ReadLine();
    }
}