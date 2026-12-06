using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text;
namespace Tyuiu.SologubNV.Sprint5.Task5.V11.Lib
{
    public class DataService : ISprint5Task5V11
    {
        public double LoadFromDataFile(string path)
        {
            double res = 1;
            string sx = File.ReadAllText(path);
            string[] st = sx.Split(new char[] { ',', ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> oddn = new List<string>();
            foreach (string s in st)
            {
                double s1 = double.Parse(s);
                if (s1 % 2 != 0)
                {
                    res = Math.Round(res * s1,3);
                }
            }
            return res;
        }
    }
}