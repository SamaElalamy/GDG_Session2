using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Tracing;

class Program
{
    static void Main(string[] args)
    {

        //Console.WriteLine(Task1());
        //Task2_1();
        //Console.WriteLine();
        //Task2_2();
        //Task3();

        //Task4();
        //Task5();
        //Console.WriteLine();
        //Calculate(4, 5, '+');
        //Console.WriteLine(IsEven(8));
        //Console.WriteLine();
        //Console.WriteLine(Max(5, 8));
        //Console.WriteLine();

        //PrintLine("hello");

        //PrintInvoice("Sama", 1000);
        //PrintInvoice("Sama", 1000, 0.10);
        //PrintInvoice("Sama", 1000, showTax: false);
        //PrintInvoice("Sama", 1000, showTax: false, taxRate: 0.10);

        //Area(3,10);
        //Area(5);
        //Area(3, 4, 5);

        //Task7();

        //Console.WriteLine(Sum(5));
        
        Guess_the_number();
        Console.WriteLine();
        FizzBuzz();

    }

    static string Task1()
{
    Console.WriteLine("Enter score: ");
    int score=int.Parse(Console.ReadLine());
    string grade = " ";
    if (score < 0 || score>100)
    {
        Console.WriteLine("Invalid Score Value");
    }
    else if (score>=90)
    {
        grade = "A";
    }
    else if (score >= 80 && score<=89)
    {
        grade = "B";
    }
    else if (score >= 70 && score<=79)
    {
        grade = "C";
    }
    else if (score < 70)
    {
        grade = "Try again";
    }
    
    return $"Grade: {grade} ";
}

static void Task2_1()
{
    Console.WriteLine("Enter day number: ");
    int day_of_the_week=int.Parse(Console.ReadLine());
    switch (day_of_the_week)
    {
        case 1:
            Console.WriteLine("Saturday (Weekend)");
            break;
        case 2:
            Console.WriteLine("Sunday");
            break;
        case 3:
            Console.WriteLine("Monday");
            break;
        case 4:
            Console.WriteLine("Tuesday");
            break;
        case 5:
            Console.WriteLine("Wednesday");
            break;
        case 6:
            Console.WriteLine("Thursday");
            break;
        case 7:
            Console.WriteLine("Friday (Weekend)");
            break;
        default:
            Console.WriteLine("Invalid day number");
            break;
    }   
}
    static void Task2_2()
    {
        Console.Write("Enter day number (1-7): ");
        int day_number = int.Parse(Console.ReadLine() ?? "0");
        string day_of_the_week = day_number switch
        {
            1 => "Saturday(Weekend)",
            2 => "Sunday",
            3 => "Monday",
            4 => "Tuesday",
            5 => "Wednesday",
            6 => "Thursday",
            7 => "Friday(Weekend)",
            _ => "Invalid day number"
        };
        Console.WriteLine($"Day: {day_of_the_week}");

    }


static void Task3()
{
    Console.WriteLine("Enter a number: ");
    int number = int.Parse(Console.ReadLine());
    for (int i=1; i <= 10; i++)
    {
        int result = number * i;
        Console.WriteLine($"{number} x {i} = {result}");
    }
}
static void Task4()
{
        int sum = 0;
        int counter = 0;

        while (true)
        {
        Console.WriteLine("Enter a number: ");
        int number = int.Parse(Console.ReadLine());
        if (number>0 || number<0)
        {
            sum += number;
                counter += 1;
        }
        else if (number == 0)
        {
            break;
        }
        
        }
        Console.WriteLine($"Sum: {sum}, Counter: {counter}");
}

static void Task5()
{
    string[] students = { "Ali", "Sara", "Omar", "Laila", "Mona" };
    foreach (string student in students)
    {
        if (student == "Sara")
        {
            continue;
        }
        else if (student == "Laila")
        {
            break;
        }
        else
        {
            Console.WriteLine(student);
        }
    }
}

    //Task 6: Helper Methods
    static bool IsEven(int n)
    {
        if (n%2==0)
        {
            return true;
        }
        else
        {
            return false;
        }
}

    static int Max(int a,int b)
    {
        if(a>b)
        {
            return a;
        }
        else if(b>a)
        {
            return b;
        }
        else
        {
            return a;
        }
    }

    static void PrintLine(string text)
    {
        Console.WriteLine(text);
        int dashes_number = text.Length;
        for (int i=0;i<dashes_number;i++)
        {
            Console.Write("-");
        }
        Console.WriteLine();
    }

    static double Add(double a, double b)
    {
        return a + b;
    }

    static double Sub(double a, double b)
    {
        return a - b;
    }

    static double Mul(double a, double b)
    {
        return a * b;
    }
    
    static double Div(double a, double b)
    {
        if (b != 0)
        {
            return a / b;
        }
        else
        {
            Console.WriteLine("Division by zero is undefined");
            return double.NaN;
        }
    }

//task7
    static void Calculate(double a,double b,char op)
    {
        double result;

        switch(op)
        {
            case '+':
                result = Add(a, b);
                Console.WriteLine(result);
                break;
            case '-':
                result = Sub(a, b);
                Console.WriteLine(result);
                break;
            case '*':
                result = Mul(a, b);
                Console.WriteLine(result);
                break;
            case '/':
                result = Div(a, b);
                Console.WriteLine(result);
                break;
            default:
                Console.WriteLine("Invalid operator");
                break;

        }

    }

    static void Task7()
    {
        Console.Write("Enter first number: ");
        double firstNum = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        double secondNum = double.Parse(Console.ReadLine());

        Console.Write("Enter operator (+ - * /): ");
        char op = char.Parse(Console.ReadLine());

        Calculate(firstNum, secondNum, op);
    }
//task8
static void PrintInvoice(string customeer,double amount,double taxRate=0.14,bool showTax=true)
    {
        Console.WriteLine($"Customer: {customeer} | Amount: {amount:F2} | Tax (14%): {taxRate * amount:F2} | Total: {amount + amount * taxRate:F2}");
    }


//task9

static void Area(double length, double width)
{
    double area = length * width;
    Console.WriteLine($"Area of Rectangle: {area:F2}");
}

static void Area(double radius)
{
    double area = Math.PI * radius * radius;
    Console.WriteLine($"Area of Circle: {area:F2}");
}

static void Area(double side1, double side2, double side3)
{
    double half_parameters = (side1 + side2 + side3) / 2;
    double area = Math.Sqrt(half_parameters * (half_parameters - side1) * (half_parameters - side2) * (half_parameters - side3));
    Console.WriteLine($"Area of Triangle: {area:F2}");
}

//task10
static int Sum(int max)
{
    int total = 0;
    for (int i = 1; i <= max; i++)
    {
        total += i;
    }
    //adding a return value
    return total;
}



//bonus

//B1

static int read_num_from_user()
{
    while (true)
    {
        Console.WriteLine("Guess a number from 1 to 100: ");
        string input = Console.ReadLine();
        if (int.TryParse(input, out int num))
        {
            return num;
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
    }                               
    
}

static void Guess_the_number()
{
    Random random = new Random();
    int secret_number = random.Next(1, 101);
    int num_of_trails = 0;
    while (true)
    {
        int user_num = read_num_from_user();
        num_of_trails++;
        if (user_num == secret_number)
        {
            Console.WriteLine($"True",$"Number of Attempts:{num_of_trails} ");
            break;
        }
        else if (user_num < secret_number)
        {
            Console.WriteLine("Too low","Number of Attempts:" + num_of_trails);

        }
        else
        {
            Console.WriteLine("Too high","Number of Attempts:" + num_of_trails);
        }
    }

}
    //B2
    static void FizzBuzz()
{
    for(int i=1; i<=100; i++)
    {
        if( i % 3 == 0 && i % 5 == 0)
        {
                Console.WriteLine(i);
                Console.WriteLine("FizzBuzz");
        }
            
        else if(i % 5 == 0)
        {
            Console.WriteLine(i);
            Console.WriteLine("Buzz");
        }
        else if (i % 3 == 0)
        {
                Console.WriteLine(i);
                Console.WriteLine("Fizz");
        }
    }
}
}
