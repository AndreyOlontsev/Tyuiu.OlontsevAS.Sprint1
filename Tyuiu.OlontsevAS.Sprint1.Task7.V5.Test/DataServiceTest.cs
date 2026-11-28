using Tyuiu.OlontsevAS.Sprint1.Task7.V5.Lib;
namespace Tyuiu.OlontsevAS.Sprint1.Task7.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 5;
            double wait = -0.387;
            var z = ds.Calculate(x);
            Assert.AreEqual(wait, z);

        }
    }
}
