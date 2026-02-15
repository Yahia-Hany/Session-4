using System.Reflection;
using System.Text;

namespace Session_4
{
    
    internal class Program
    {
        //3-
        //static int[] SumAndSub(int a, int b, int c, int d )
        //{
        //    int sum = a + b ;
        //    int sub= c - d;
        //    return new int[] { sum , sub };
        //}


        //4-
        //static int sumOfDigits(int a)
        //{
        //    int sum = 0;
        //    while (a > 0)
        //    {
        //        sum += a % 10;
        //        a= a / 10;
        //    }
        //    return sum;
        //}


        //5-
        //static bool isPrime(int num)
        //{

        //    for (int i = 2; i < num; i++)
        //    {
        //        if (num % i == 0)
        //        {
        //            return  false;
        //        } 
        //    }
        //    return true;
        //    }


        //6-
        //static void minMaxArray(int[] array,ref int min,ref int max)
        //{
        //    min=array[0];
        //    max=array[0];
        //    for (int i = 0; i < array.Length; i++)
        //    {
        //        if (array[i] < min)
        //            min=array[i];
        //        if (array[i] > max)
        //            max=array[i];
        //    }   
        //}


        //7-
        //static long factorial(int n)
        //{
        //    long sum = 1;
        //    for (int i = 1; i <= n; i++)
        //    {
        //        sum *= i;
        //    }
        //    return sum;
        //}


        //8-
        //static string ChangeChar(string str, int index, char newChar)
        //{
        //if (index< 0 || index >= str.Length)
        //{
        //    return "Invalid position!";
        //}

        //StringBuilder sb = new StringBuilder(str);
        //sb[index] = newChar;

        //return sb.ToString();
        //}
static void Main(string[] args)
        {
            //1- Passing Value Type By Value: أي تعديل جوه الدالة لا يؤثر على المتغير الأصلي , بيتم إرسال نسخة من القيمة
            //Passing Value Type By Reference: أي تعديل يغير القيمة الأصلية , بنبعت نفس المتغير نفسه


            //2- Passing Reference Type By Value : بيتم إرسال نسخة من المرجع (العنوان) و نقدر نعدل محتوى الكائن لكن لو غيرنا المرجع نفسه مش هيأثر على الأصل
            //Passing Reference Type By Reference : هنا نقدر نغير المرجع نفسه

            //3-
            //Console.WriteLine("Enter 4 numbers : ");
            //int a = int.Parse(Console.ReadLine());
            //int b = int.Parse(Console.ReadLine());
            //int c = int.Parse(Console.ReadLine());
            //int d = int.Parse(Console.ReadLine());
            //int[] result = SumAndSub(a, b, c, d);
            //Console.WriteLine("The result of sum is : " + result[0]);
            //Console.WriteLine("The result of sub is : " + result[1]);

            //4-
            //Console.WriteLine("enter the number");
            //int a = int.Parse(Console.ReadLine());
            //int result = sumOfDigits(a);
            //Console.WriteLine($"the sum of digits of number {a} is {result}");


            //5-
            //Console.WriteLine("enter a number");
            //int a = int.Parse(Console.ReadLine());
            //bool result = isPrime(a);
            //Console.WriteLine($"the number {a} is prime ? = {result}");


            //6-
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9};
            //int min = 0;
            //int max = 0;
            //minMaxArray(arr,ref min,ref max);
            //Console.WriteLine($"the min of array = {min}");
            //Console.WriteLine($"the max of array = {max}");


            //7-
            //Console.WriteLine("enter a number");
            //int x = int.Parse(Console.ReadLine());
            //long result = factorial(x);
            //Console.WriteLine($"the factorial of {x} is {result}");


            //8-
            //Console.Write("Enter a string: ");
            //string text = Console.ReadLine();

            //Console.Write("Enter position (0-based): ");
            //int position = int.Parse(Console.ReadLine());

            //Console.Write("Enter new character: ");
            //char newChar = char.Parse(Console.ReadLine());

            //string result = ChangeChar(text, position, newChar);

            //Console.WriteLine("Modified string: " + result);
        }
    }
}
