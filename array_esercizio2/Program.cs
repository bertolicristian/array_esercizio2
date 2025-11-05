namespace esercizio2_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("quanti numeri vuoi inserire?");
            int N = Convert.ToInt32(Console.ReadLine());

            int[] num = new int[N];

            Console.WriteLine();

            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine("valore del numero " + i + "?");
                num[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine();

            for (int i = 0; i < num.Length; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine($"[{num[i]}]");
                }
            }
        }
    }
}
