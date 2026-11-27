using Tyuiu.OlontsevAS.Sprint1.Task5.V2.Lib;
namespace Tyuiu.OlontsevAS.Sprint1.Task5.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double temp = 50;
            double res = ds.FahrenheitToСelsius(temp);
            int result = Convert.ToInt32(res);
            int wait = 10;
            Assert.AreEqual(wait, result);
            
        }
    }
}
