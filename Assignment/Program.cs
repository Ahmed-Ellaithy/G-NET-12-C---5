namespace Assignment
{
    //enum Day { friday, saturday, sunday, monday, tuesday, wednesday, thursday }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Console.WriteLine("Hello, World!");

            //Part 1: Enums
            #region Question 1
            //Console.Write("Enter day number (0-6): ");
            //int number = int.Parse(Console.ReadLine());
            //if (number < 0 || number > 6)
            //{
            //    Console.WriteLine("Invalid number");
            //    return;
            //}
            //Day day = (Day)number;
            //Console.WriteLine("Day is: " + day);
            //switch (day)
            //{
            //    case Day.saturday:
            //    case Day.friday:
            //        Console.WriteLine("Weekend");
            //        break;
            //    default:
            //        Console.WriteLine("Workday");
            //        break;
            //}

            #endregion




            //Part 2: Arrays
            #region Question 1
            //Console.Write("Enter array size: ");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int sum = 0;
            //int max, min;
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write("Enter element [" + (i) + "]: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //max = arr[0];
            //min = arr[0];
            //for (int i = 0; i < size; i++)
            //{
            //    sum += arr[i];
            //    if (arr[i] > max)
            //        max = arr[i];
            //    if (arr[i] < min)
            //        min = arr[i];
            //}
            //double average = (double)sum / size;
            //Console.WriteLine("Sum = " + sum);
            //Console.WriteLine("Average = " + average);
            //Console.WriteLine("Max = " + max);
            //Console.WriteLine("Min = " + min);
            //Console.Write("Reverse = ");
            //for (int i = size - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i]);
            //    if (i != 0)
            //        Console.Write(" , ");
            //}
            #endregion


            #region Question 2
            //int[,] grades = new int[3, 4];
            //double totalSum = 0;
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("Enter grades for Student " + (i + 1));
            //    int studentSum = 0;
            //    for (int j = 0; j < 4; j++)
            //    {
            //        Console.Write("Subject " + (j + 1) + ": ");
            //        grades[i, j] = int.Parse(Console.ReadLine());

            //        studentSum += grades[i, j];
            //        totalSum += grades[i, j];
            //    }
            //    double studentAverage = (double)studentSum / 4;
            //    Console.WriteLine("Student " + (i + 1) + " Average = " + studentAverage);
            //    Console.WriteLine();
            //}
            //double classAverage = totalSum / (3 * 4);
            //Console.WriteLine("Overall Class Average = " + classAverage);
            #endregion

            #region Question 3
            //int attempts = 0;
            //bool isValid = false;
            //do
            //{
            //    Console.Write("Enter password: ");
            //    string password = Console.ReadLine();
            //    bool hasUpper = false;
            //    bool hasDigit = false;
            //    bool hasSpace = false;
            //    if (password.Length < 8)
            //        Console.WriteLine("Must be at least 8 characters");
            //    foreach (char c in password)
            //    {
            //        if (char.IsUpper(c))
            //            hasUpper = true;
            //        if (char.IsDigit(c))
            //            hasDigit = true;
            //        if (c == ' ')
            //            hasSpace = true;
            //    }
            //    if (!hasUpper)
            //        Console.WriteLine("Must contain at least one uppercase letter");
            //    if (!hasDigit)
            //        Console.WriteLine("Must contain at least one digit");
            //    if (hasSpace)
            //        Console.WriteLine("Must NOT contain spaces");
            //    if (password.Length >= 8 && hasUpper && hasDigit && !hasSpace)
            //    {
            //        isValid = true;
            //        Console.WriteLine("Password accepted");
            //        break;
            //    }
            //    attempts++;
            //} while (attempts < 5);
            //if (!isValid)
            //{
            //    Console.WriteLine("Account locked");
            //}
            #endregion
        }
    }
}
