using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text;
namespace Tyuiu.SologubNV.Sprint5.Task7.V12.Lib
{
    public class DataService : ISprint5Task7V12
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V12.txt");
            FileInfo fileinfo = new FileInfo(pathSaveFile);
            bool fileExists = fileinfo.Exists;
            if (fileExists)
            {
                File.Delete(pathSaveFile);
            }
            string strline = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        if ((line[i] >= 'а' && line[i] <= 'я') || line[i] == 'ё')
                        {
                            strline += char.ToUpperInvariant(line[i]);
                        }
                        else 
                        {
                            strline += line[i];
                        }
                    }
                    File.AppendAllText(pathSaveFile, strline + Environment.NewLine);
                    strline += "";
                }
            }
            return pathSaveFile;
        }
    }
}