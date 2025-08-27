// Write a program in C# to read n number of values in an array and display it in reverse order.

static string[] CreateArray()
{
    int arrayLength;
    bool validInput = false;

    do
    {
        Console.Write("Please enter a non zero number for the number of elements in the array: ");

        if (int.TryParse(Console.ReadLine(), out arrayLength) && arrayLength > 0)
        {
            validInput = true;
            string[] arr = new string[arrayLength];
            Console.WriteLine($"Please enter element values for array:");
            for (int i = 0; i < arrayLength; i++)
            {
                Console.Write($"Enter value of element {i}: ");
                arr[i] = Console.ReadLine();
            }
            return arr;
        }
        else
        {
            Console.WriteLine("INVALID INPUT! MUST BE A NUMBER GREATER THAN ZERO!");
        }
    } while (!validInput);
    return null;
}

static void DisplayArrays(string[] arr) {

    Console.WriteLine("The values stored in the array are:");
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write($"{arr[i]} ");
    }
    Console.WriteLine("\nThe values stored in the array in reverse order are:");
    for (int i = arr.Length - 1; i >= 0; i--)
    {
        Console.Write($"{arr[i]} ");
    }

}

DisplayArrays(CreateArray());