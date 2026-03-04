

namespace ConsoleApp1;

internal abstract class Program
{
  public static void Main(string[] args)
  {
      {
          Random random = new Random();
          int num1 = random.Next(1, 7);
          int num2 = random.Next(1, 7);
          int num3 = random.Next(1, 7);
            Console.WriteLine("Your numbers are: " + num1 + ", " + num2 + ", " + num3);

      }
  }
}
