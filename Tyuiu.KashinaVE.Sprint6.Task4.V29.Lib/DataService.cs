using tyuiu.cources.programming.interfaces.Sprint6;


namespace Tyuiu.KashinaVE.Sprint6.Task4.V29.Lib
{
    public class DataService : ISprint6Task4V29
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2 * x;
                double y;
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = ((2.0 * x - 3) / denominator) + 5 * x - 6;
                }

                valueArray[count] = Math.Round(y, 2);
                count++;
            }
            return valueArray;
        }
    }
}