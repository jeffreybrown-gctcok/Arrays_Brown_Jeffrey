namespace Arrays_Brown_Jeffrey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ask for elements
            Console.WriteLine("Enter the number of elements in the array");
            //capture number of elements
            int elements = Convert.ToInt32(Console.ReadLine());
            //create array with number of elements
            int[] elementsArray = new int[ elements ];
            //ask to fill the array
            Console.WriteLine($"Input {elements} whole numbers. ");
            //input elements
            for (int i = 0; i < elementsArray.Length; i++)
            {
                //ask for array numbers
                Console.WriteLine($"Enter a number");
                //assign input to array index
                elementsArray[i] = Convert.ToInt32(Console.ReadLine()); 
            }
            //Write sum to the console
            Console.WriteLine($"The sum of the array elements is: {elementsArray.Sum()}");
            //sort array
            elementsArray.Sort();
            //declare printing
            Console.WriteLine("The sorted array in ascending order:");
            //print ascending order
            for (int i = 0; i < elementsArray.Length; i++)
            {
                Console.WriteLine(elementsArray[i]);
            }

        }
    }
}
