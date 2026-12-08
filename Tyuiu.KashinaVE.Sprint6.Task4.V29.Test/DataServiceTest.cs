
using Tyuiu.KashinaVE.Sprint6.Task4.V29.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task4.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(0, 0);

            double wait = -9;

            Assert.AreEqual(wait, res[0]);
        }
    }
}
