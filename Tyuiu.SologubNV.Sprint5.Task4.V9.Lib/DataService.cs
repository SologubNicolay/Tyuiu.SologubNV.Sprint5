using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task4.V9.Lib
{
    public class DataService : ISprint5Task4V9
    {
        public double LoadFromDataFile(string path)
        {
            string sx = File.ReadAllText(path).Trim().Replace('.', ','); ;
            double y = 1.0 / Math.Sin(Convert.ToDouble(sx)) + Math.Pow(Convert.ToDouble(sx), 2);
            return Math.Round(y, 3);
        }
    }
}