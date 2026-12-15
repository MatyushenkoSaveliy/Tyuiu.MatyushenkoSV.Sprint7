namespace Project.V4.Lib
{
    public class DataService
    {
        public int CountBooks(string[] books)
        {
            return books.Length;
        }

        public int SumYears(int[] years)
        {
            int sum = 0;

            for (int i = 0; i < years.Length; i++)
            {
                sum += years[i];
            }

            return sum;
        }
    }
}