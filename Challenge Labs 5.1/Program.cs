namespace Challenge_Labs_5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 2, 3,1, 8 };
             Console.WriteLine(FindTheSingleNum(arr));

        }

        static int FindTheSingleNum(int[] arr)
        {
            Dictionary<int, int> Count = new Dictionary<int, int>();
            foreach (int num in arr)
            {
                if (Count.ContainsKey(num))
                {
                    Count[num]++;
                }
                else
                {
                    Count[num] = 1;
                }
            }
            if (Count.ContainsValue(1))
            {
                return Count.FirstOrDefault(x => x.Value == 1).Key;
            }

            return 1;
        }
    }
}
