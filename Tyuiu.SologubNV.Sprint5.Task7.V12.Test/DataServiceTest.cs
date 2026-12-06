using Tyuiu.SologubNV.Sprint5.Task7.V12.Lib;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task7.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\Yumi\source\repos\Tyuiu.SologubNV.Sprint5\Tyuiu.SologubNV.Sprint5.Task6.V28\bin\Debug\InPutFileTask6.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}