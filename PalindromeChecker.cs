using System;
using System.Linq;

namespace PalindromeApp
{
    public class PalindromeChecker
    {
        public string CleanInput(string input)
        {
            return new string(input.Where(char.IsLetterOrDigit).Select(char.ToLower).ToArray());
        }

        public bool IsPalindrome(string input)
        {
            string cleanedInput = CleanInput(input);
            string reversedInput = new string(cleanedInput.Reverse().ToArray());
            
            return cleanedInput == reversedInput;
        }
    }
}