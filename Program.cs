// This program will use expression body methods to shorten code
// Austen Hernandez
// 6.22.26
using System.Security.Cryptography;

public class Program
{
    public static void Main()
    {
        Console.WriteLine(Double(2));
        Console.WriteLine(Triple(5));
        Console.WriteLine(IsOdd(19));
        Console.WriteLine(SumNumbers(1, 2, 3));
    }
    public static int Double(int x) => x * 2;
    public static int Triple(int x) => x * 3;
    public static bool IsOdd(int x) => x % 2 == 1;
    public static int SumNumbers(int x, int xx, int xxx) => x + xx + xxx;
}