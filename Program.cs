//1
Console.WriteLine("It's easy to win forgiveness for being wrong;");
Console.WriteLine("    being right is what gets you into real trouble.");
Console.WriteLine("Bjarne Stroustrup");

//2

int[] numbers = new int[5]; 

Console.WriteLine("Enter 5 numbers:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.Write($"Number {i + 1}: ");
    numbers[i] = Convert.ToInt32(Console.ReadLine());
}

int min = 0;
int max = 0;
int sum = 0;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] < numbers[min])
    {
        min = i;
    }
    if (numbers[i] > numbers[max])
    {
        max = i;
    }
    sum += numbers[i];
}

Console.WriteLine($"The smallest number is {numbers[min]} at index {min}.");
Console.WriteLine($"The largest number is {numbers[max]} at index {max}.");
Console.WriteLine($"The sum of the numbers is {sum}.");

//3

int [] array = new int[6];

for (int i = 0; i < array.Length; i++)
{
    Console.Write($"Enter number {i + 1}: ");
    array[i] = Convert.ToInt32(Console.ReadLine());
}

Array.Reverse(array);
Console.WriteLine("The reversed array is:");
for (int i = 0; i < array.Length; i++)
{
    Console.Write(array[i]);
}

//4

Console.WriteLine(" ");
Console.Write("Enter min range num: ");
int min2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter max range num: ");
int max2 = Convert.ToInt32(Console.ReadLine());
int a = 0;
int b = 1;

Console.WriteLine("F nums in range: ");

while (a <= max)
{
    if (a >= min)
    {
        Console.Write(a);  
    }
    int temp = a + b;
    a = b;
    b = temp;
}

//5
Console.WriteLine(" ");
Console.Write("Enter A: ");
int a2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter B (A < B): ");
int b2 = Convert.ToInt32(Console.ReadLine());

if (a2 >= b2)
{
    Console.WriteLine("A should be less than B.");
}
else
{
    Console.WriteLine($"Numbers between {a2} and {b2}:");
    for (int i = a2 + 0; i < b2 + 1; i++)
    {
        Console.WriteLine(" ");
        for (int j = 0; j < i; j++)
        {
                Console.Write(i);
        }
    }
}

//6

Console.WriteLine(" ");
Console.WriteLine("Enter direction( 1)vert; 2)hor ): ");
int a6 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter range: ");
int b6 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter symbol: ");
char c6 = Console.ReadKey().KeyChar;

Console.WriteLine(" ");
Console.WriteLine(" ");
for (int i = 0; i < b6 + 0; i++)
{
    if (a6 == 1)
    {
        for (int j = 0; j < i; j++)
        {
            Console.WriteLine(c6);
        }
    }
    else if (a6 == 2)
    {
        for (int j = 0; j < i; j++)
        {
                Console.Write(c6);
        }
    }
}

//7

Console.Write("Enter N: ");
int N = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Palindroms from 1 to {N}: ");
if (N < 1)
{
    Console.WriteLine("N should be greater than or equal to 1.");
}
else
{
    for (int i = 1; i <= N; i++)
    {
        int temp2 = i;
        int reversed = 0;

        while (temp2 > 0)
        {
            reversed = reversed * 10 + temp2 % 10;
            temp2 /= 10;
        }

        if (i == reversed)
        {
            Console.Write(i + " ");
        }
    }
}

//8

Console.WriteLine(" ");
Console.Write("Enter N: ");
int N2 = Convert.ToInt32(Console.ReadLine());

if (N2 < 1)
{
    Console.WriteLine("N <= 0");
}
else
{
    for (int row = 1; row <= N2; row++)
    {
        for (int col = 1; col <= row; col++)
        {
            Console.Write(col);
            if (col < row)
            {
                Console.Write(" ");
            }
        }
        Console.WriteLine();
    }
}