using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.KashinaVE.Sprint6.Task7.V4.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task7.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            // Укажи свой путь к файлу
            string path = @"C:\DataSprint6\InPutDataFileTask7V4.csv";
            FileInfo info = new FileInfo(path);
            bool res = info.Exists;
            bool wait = true;
            Assert.AreEqual(wait, res);
        }
    }
}

