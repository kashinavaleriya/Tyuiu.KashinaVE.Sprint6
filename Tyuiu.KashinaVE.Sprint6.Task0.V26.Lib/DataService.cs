using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KashinaVE.Sprint6.Task0.V26.Lib
{
    public class DataService : ISprint6Task0V26
    {
        public double Calculate(int x)
        {
            
            double result = -Math.Pow(x, 3) + 4 * Math.Pow(x, 2) - 1.5 * x;
            return Math.Round(result, 3);
        }
    }
}
