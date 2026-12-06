using Tyuiu.SologubNV.Sprint5.Task1.V16.Lib;
namespace Tyuiu.SologubNV.Sprint5.Task1.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {

            string path = @"C:\Users\Yumi\source\repos\Tyuiu.SologubNV.Sprint5\Tyuiu.SologubNV.Sprint5.Task1.V16\bin\Debug\OutPutFileTask1.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
