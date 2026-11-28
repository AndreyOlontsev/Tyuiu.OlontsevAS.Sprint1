using Newtonsoft.Json.Linq;
using Tyuiu.OlontsevAS.Sprint1.Task6.V4.Lib;
namespace Tyuiu.OlontsevAS.Sprint1.Task6.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidString()
        {
            DataService ds = new DataService();
            string value = "правильно длинный сонный самый странный";
            string wait = "длинный сонный странный";
            string res = ds.CheckDoubleN( value );
            Assert.AreEqual(wait, res);
        }
    }
}
