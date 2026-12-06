using Tyuiu.SologubNV.Sprint5.Task3.V23.Lib;
using System.IO;
namespace Tyuiu.SologubNV.Sprint5.Task3.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = @"C:\Users\Yumi\source\repos\Tyuiu.SologubNV.Sprint5\Tyuiu.SologubNV.Sprint5.Task1.V16\bin\Debug\OutPutFileTask3.bin";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}