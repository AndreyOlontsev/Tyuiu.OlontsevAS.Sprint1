using Tyuiu.OlontsevAS.Sprint1.Task4.V28.Lib;

namespace Tyuiu.OlontsevAS.Sprint1.Task4.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 0;
            double y = 1;
            double wait = 0.368;
            var res = ds.Calculate(x, y);
            Assert.AreEqual(wait, res);
        }
    }
}
