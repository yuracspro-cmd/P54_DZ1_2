//1
Console.Write("Enter num from 1 to 100: ");
int number = Convert.ToInt32(Console.ReadLine());

if (number < 1 || number > 100)
{
    Console.WriteLine("Must be a number from 1 to 100");
    return;
}

if (number % 3 == 0 && number % 5 == 0)
{
    Console.WriteLine("Fizz Buzz");
}
else if (number % 3 == 0)
{
    Console.WriteLine("Fizz");
}
else if (number % 5 == 0)
{
    Console.WriteLine("Buzz");
}
else
{
    Console.WriteLine(number);
}

//2
Console.Write("Enter num 1: ");
int num2_1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter num 2: ");
int num2_2 = Convert.ToInt32(Console.ReadLine());

double result = (num2_1 * num2_2) / 100.0;
Console.WriteLine($"{num2_2}% of {num2_1} is {result}");

//3 Користувач вводить із клавіатури чотири цифри. Необхідно створити число, що містить ці цифри. Наприклад, якщо з клавіатури введено 1, 5, 7, 8, тоді потрібно сформувати число 1578.

Console.Write("Enter num 1: ");
int num3_1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter num 1: ");
int num3_2 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter num 1: ");
int num3_3 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter num 1: ");
int num3_4 = Convert.ToInt32(Console.ReadLine());

int result3 = num3_1 * 1000 + num3_2 * 100 + num3_3 * 10 + num3_4;
Console.WriteLine($"Result: {result3}");