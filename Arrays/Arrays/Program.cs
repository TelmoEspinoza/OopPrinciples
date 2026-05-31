using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
namespace Arrays
{
    public class Program
    {
        private static int retunBestNumber(int[] valuesPerDay)
        {

            int bestNumber = valuesPerDay[0];
            for (int i = 1; i < valuesPerDay.Length; i++)
            {
                if (valuesPerDay[i] > bestNumber)
                {
                    bestNumber = valuesPerDay[i];
                }
            }
            return bestNumber;
        }
        private static List<int> ReturnTargetIndex(int[] valuesPerDay, int target)
        {
            var indexes = new List<int>();
            int val1 = Array.IndexOf(valuesPerDay, target);
            if (val1 != -1)
            {
                indexes.Add(valuesPerDay[val1]);
                return indexes;
            }

            for (int i = 0; i < valuesPerDay.Length; i++)
            {
                if (valuesPerDay[i] == target)
                {
                    indexes.Add(i);
                }
                else
                {
                    for(int j = i + 1; j < valuesPerDay.Length; j++)
                    {
                        if (valuesPerDay[j] + valuesPerDay[i] == target)
                        {
                            indexes.Add(valuesPerDay[i]);
                            indexes.Add(valuesPerDay[j] );
                            return indexes; 
                        }
                    }
                }
            }
            return indexes;
        }
        public static void Main()
        {
            int previousBestNumber = 12;
            int min = 0;
            int max = 10;
            int[] valuesPerDay = new int[6];
            Random random = new();
            for (int i = 0; i < valuesPerDay.Length; i++)
            {
                valuesPerDay[i] = random.Next(min, max);
            }
            Console.WriteLine("Values per day: " + string.Join(", ", valuesPerDay));
            // Console.WriteLine(Clase2.ReturnString());
            int bestNumber = retunBestNumber(valuesPerDay);

            if (bestNumber > previousBestNumber)
            {
                Console.WriteLine(" It is best to sell now cus " + bestNumber + " is greater than " + previousBestNumber);

            }
            else
            {
                Console.WriteLine("It is best to buy now, because " + previousBestNumber + " is greater than " + bestNumber);
            }

            int target = 19;

            List<int> index = ReturnTargetIndex(valuesPerDay, target);

            if (index.Count > 0)
            {
                Console.WriteLine("The target " + target + " is found at index: "+ string.Join(", ", index));
            }
            else
            {
                Console.WriteLine("The target " + target + " is not found in the array.");

            }


        }


    }
}