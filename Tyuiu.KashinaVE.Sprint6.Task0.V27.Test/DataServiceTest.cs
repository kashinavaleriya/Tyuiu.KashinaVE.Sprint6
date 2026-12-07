using Tyuiu.KashinaVE.Sprint6.Task0.V27.Lib;
namespace Tyuiu.KashinaVE.Sprint6.Task0.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int x = 4;



            double expected = -6.0;


            double actual = ds.Calculate(x);


            Assert.AreEqual(expected, actual);
        }
    }
}

