using Tyuiu.SologubNV.Sprint5.Task5.V11.Lib;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task5.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\Yumi\source\repos\Tyuiu.SologubNV.Sprint5\Tyuiu.SologubNV.Sprint5.Task5.V11\bin\Debug\InPutFileTask5.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}