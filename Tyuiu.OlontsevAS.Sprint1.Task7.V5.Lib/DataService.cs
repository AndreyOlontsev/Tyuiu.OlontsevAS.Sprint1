using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.OlontsevAS.Sprint1.Task7.V5.Lib
{
    public class DataService : ISprint1Task7V5
    {
        public double Calculate(double x)
        {
            double z = Math.Round(Math.Log(Math.Abs(Math.Cos(x))) / Math.Log(1 + Math.Pow(x, 2)), 3);
            return z;
        }
    }
}
