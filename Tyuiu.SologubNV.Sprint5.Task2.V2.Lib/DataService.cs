using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task2.V2.Lib
{
    public class DataService : ISprint5Task2V2
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string[] lines = new string[rows];
            for (int i = 0; i < rows; i++)
            {
                string[] cells = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    cells[j] = matrix[i, j] > 0 ? "1" : "0";
                }
                lines[i] = string.Join(";", cells);
            }
            File.WriteAllText(path, string.Join(Environment.NewLine, lines));
            return path;
        }
    }
}