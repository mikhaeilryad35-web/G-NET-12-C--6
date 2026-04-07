namespace ConsoleApp16
{
    #region Part 1
    //enum DayOfWeek
    //{
    //    Saturday = 1, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday
    //}
    #endregion

    #region Mini Project

    //enum Grade { A, B, C, D, F }
    #endregion
    internal class Program
    {
        #region Part 3
        #region Q1
        //static double Add(double a, double b) => a + b;
        //static double Subtract(double a, double b) => a - b;
        //static double Multiply(double a, double b) => a * b;

        //static double Divide(double a, double b)
        //{
        //    if (b == 0)
        //    {
        //        Console.WriteLine("Error: Division by zero");
        //        return 0;
        //    }
        //    return a / b;
        //}
        #endregion

        #region Q2
        //static void CalculateCircle(double radius, out double area, out double circumference)
        //{
        //    area = Math.PI * radius * radius;
        //    circumference = 2 * Math.PI * radius;
        //}
        #endregion
        #endregion

        #region Mini Project
        //static Grade GetGrade(int score)
        //{
        //    if (score >= 90) return Grade.A;
        //    else if (score >= 80) return Grade.B;
        //    else if (score >= 70) return Grade.C;
        //    else if (score >= 60) return Grade.D;
        //    else return Grade.F;
        //}

        //static double CalculateAverage(int[] arr)
        //{
        //    int sum = 0;
        //    foreach (int x in arr)
        //        sum += x;

        //    return (double)sum / arr.Length;
        //}

        //static void GetMinMax(int[] arr, out int min, out int max)
        //{
        //    min = arr[0];
        //    max = arr[0];

        //    foreach (int x in arr)
        //    {
        //        if (x < min) min = x;
        //        if (x > max) max = x;
        //    }
        //}

        #endregion
        static void Main(string[] args)
        {
            #region Part 1
            //Console.Write("Enter a day number (1-7): ");
            //int num = int.Parse(Console.ReadLine());

            //DayOfWeek day = (DayOfWeek)num;
            //Console.WriteLine($"Day: {day}");

            //switch (day)
            //{
            //    case DayOfWeek.Saturday:
            //    case DayOfWeek.Sunday:
            //        Console.WriteLine("It's the Weekend");
            //        break;

            //    default:
            //        Console.WriteLine("It's a Workday");
            //        break;
            //}
            #endregion

            #region Part 2
            #region Q1
            //Console.Write("Enter array size: ");
            //int size = int.Parse(Console.ReadLine());

            //int[] arr = new int[size];

            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter element [{i}]: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //int sum = 0;
            //int max = arr[0];
            //int min = arr[0];

            //for (int i = 0; i < size; i++)
            //{
            //    sum += arr[i];

            //    if (arr[i] > max)
            //        max = arr[i];

            //    if (arr[i] < min)
            //        min = arr[i];
            //}

            //double avg = (double)sum / size;

            //Console.WriteLine($"Sum = {sum}");
            //Console.WriteLine($"Average = {avg}");
            //Console.WriteLine($"Max = {max}");
            //Console.WriteLine($"Min = {min}");

            //Console.Write("Reverse = ");
            //for (int i = size - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}
            #endregion

            #region Q2
            //int[,] grades = new int[3, 4];

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Student {i + 1}:");

            //    for (int j = 0; j < 4; j++)
            //    {
            //        Console.Write($"Enter subject {j + 1}: ");
            //        grades[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}

            //double total = 0;

            //for (int i = 0; i < 3; i++)
            //{
            //    int sum = 0;

            //    for (int j = 0; j < 4; j++)
            //    {
            //        sum += grades[i, j];
            //    }

            //    double avg = (double)sum / 4;
            //    Console.WriteLine($"Student {i + 1} Average = {avg}");

            //    total += avg;
            //}

            //Console.WriteLine($"Class Average = {total / 3}");
            #endregion
            #endregion

            #region Part 3

            #region Q1
            //Console.Write("Enter first number: ");
            //double x = double.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //double y = double.Parse(Console.ReadLine());

            //Console.Write("Enter operation (+, -, *, /): ");
            //char op = Console.ReadKey().KeyChar;
            //Console.WriteLine();

            //double result = 0;

            //switch (op)
            //{
            //    case '+': result = Add(x, y); break;
            //    case '-': result = Subtract(x, y); break;
            //    case '*': result = Multiply(x, y); break;
            //    case '/': result = Divide(x, y); break;
            //}

            //Console.WriteLine($"Result = {result}");
            #endregion

            #region Q2
            //Console.Write("Enter radius: ");
            //double r = double.Parse(Console.ReadLine());

            //double area, circumference;
            //CalculateCircle(r, out area, out circumference);

            //Console.WriteLine($"Area = {area}");
            //Console.WriteLine($"Circumference = {circumference}");
            #endregion
            #endregion

            #region Mini Project
            //int[] scores = new int[5];

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.Write($"Enter score for Student {i + 1}: ");
            //    scores[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("\n--- Report ---");

            //for (int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {GetGrade(scores[i])}");
            //}

            //double avg = CalculateAverage(scores);

            //int min, max;
            //GetMinMax(scores, out min, out max);

            //Console.WriteLine($"\nAverage: {avg}");
            //Console.WriteLine($"Highest Score: {max}");
            //Console.WriteLine($"Lowest Score: {min}");

            #endregion
        }
    }
}
