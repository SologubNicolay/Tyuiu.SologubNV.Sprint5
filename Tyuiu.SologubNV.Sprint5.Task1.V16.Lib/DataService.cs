using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task1.V16.Lib
{
    public class DataService : ISprint5Task1V16
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            FileInfo fileInfo = new FileInfo(path);
            bool fileexists = fileInfo.Exists;
            if (fileexists) {File.Delete(path); }
            double y;
            string sy;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == 0) { y = 0; }
                else {
                    y = Math.Round(Math.Sin(x) + (2.0 * x) / 3.0 - Math.Cos(x) * 4 * x, 2);
                }
                sy = y.ToString("F2").Replace('.', ',');
                if (x!=stopValue) { File.AppendAllText(path, sy + Environment.NewLine); }
                else { File.AppendAllText(path, sy); }
            }
            return path;
        }
    }
}
