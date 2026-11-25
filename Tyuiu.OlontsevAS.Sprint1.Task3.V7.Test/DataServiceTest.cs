using Tyuiu.OlontsevAS.Sprint1.Task3.V7.Lib;
namespace Tyuiu.OlontsevAS.Sprint1.Task3.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double verst = 1;
            double wait = Math.Round(verst * 1.0668, 3);
            var res = ds.VerstsToKilometers(verst);
            Assert.AreEqual(wait, res);
             

        }
    }
}
