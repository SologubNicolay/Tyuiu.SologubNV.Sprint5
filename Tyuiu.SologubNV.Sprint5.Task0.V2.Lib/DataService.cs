using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task0.V2.Lib
{
    public class DataService : ISprint5Task0V2
    {
        public string SaveToFileTextData(int x)
        {
            string path = $@"{ Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
            double y = Math.Round(Math.Exp(x) / x,3);
            File.WriteAllText(path, Convert.ToString(y));
            return path;
        }
    }
}
