namespace WebApplication1.Services
{
    public class SumService : ISumService
    {
        public int CalculateWithFor(int n)
        {
            int sum = 0;
            for (int i = 0; i <= n; i++)
            {
                sum += i;
            }
            return sum;
        }
        public int CalculateWithWhile(int n)
        {
            int sum = 0;
            int i = 0;
            while(i <= n)
            {
                sum += i;
                i++;
            }
            return sum;
        }
        public int CalculateWithLinq(int n)
        {
            return Enumerable.Range(1, n).Sum();
        }
    }
}
