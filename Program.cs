using System;

namespace PalindromeApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            PalindromeChecker checker = new PalindromeChecker();

            Console.WriteLine("Masukkan kata atau kalimat: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (checker.IsPalindrome(input))
            {
                Console.WriteLine($"\"{input}\" adalah palindrome.");
            }
            else
            {
                Console.WriteLine($"\"{input}\" bukan palindrome.");
            }

            // Console.WriteLine("Tekan sembarang tombol untuk keluar...");
        }
    }
}