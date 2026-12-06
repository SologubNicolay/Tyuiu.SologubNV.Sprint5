using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.SologubNV.Sprint5.Task6.V28.Lib
{
    public class DataService : ISprint5Task6V28
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int d = 0; 

                    for (int i = 0; i < line.Length; i++)
                    {
                        if (char.IsDigit(line[i]))
                        {
                            d++;
                        }
                        else
                        {
                            if (d == 4)
                            {
                                count++;
                            }
                            d = 0;
                        }
                    }
                    if (d == 4)
                    {
                        count++;
                    }
                }
            }
            return count;
        }
    }
}