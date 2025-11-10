namespace Assignment_3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Input number of elements
            Console.Write("Enter the number of elements you wish to add to the array (between 1 and 30): ");
            
            Console.WriteLine();

            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n < 1 || n > 30)
            {
                Console.WriteLine("Invalid input. Please enter a number between 1 and 30.");
                return;
            }

            int[] arr = new int[n];

            // Input array elements
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter integer #{i + 1} (between -10,000 and 10,000): "); 
                
                Console.WriteLine();

                if (!int.TryParse(Console.ReadLine(), out arr[i]) || arr[i] < -10000 || arr[i] > 10000)
                {
                    Console.WriteLine("Invalid input. Please enter an integer between -10,000 and 10,000.");
                    return;

                    Console.WriteLine();
                }
            }

            // Display entered array
            Console.WriteLine("Entered array:");
            Console.WriteLine(string.Join(" ", arr));

            // Reverse and display array
            Console.WriteLine("Reversed array:");
            Console.WriteLine(string.Join(" ", arr.Reverse()));

            // Calculate average
            double averageOfArray = arr.Average();

            // Calculate standard deviation
            double variance = arr.Select(x => Math.Pow(x - averageOfArray, 2)).Average();
            double stdDeviationArray = Math.Sqrt(variance);

            // Calculate median
            double medianOfArray;
            int[] sortedArr = arr.OrderBy(x => x).ToArray();
            if (n % 2 == 0)
                medianOfArray = (sortedArr[n / 2 - 1] + sortedArr[n / 2]) / 2.0;
            else
                medianOfArray = sortedArr[n / 2];

            // Calculate mode
            var modeGroup = arr.GroupBy(x => x)
                               .OrderByDescending(g => g.Count())
                               .ThenBy(g => g.Key)
                               .First();
            int modeOfArray = modeGroup.Key;

            // Display results with exact formatting
            Console.WriteLine($"Average of the array elements is: {averageOfArray:F2}");
            Console.WriteLine($"The Standard Deviation of the array elements is: {stdDeviationArray:F2}");
            Console.WriteLine($"The Median of the array elements is: {medianOfArray:F2}");
            Console.WriteLine($"The Mode of the array elements is: {modeOfArray:F2}");


        }
    }
}
