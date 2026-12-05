namespace delegates
{

    delegate bool CheckChar(char value);
    delegate int CountLetters(string text, CheckChar check);
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int, long> factorial = Factorial;

            Console.WriteLine($"5! = {factorial.Invoke(5)}");  
            Console.WriteLine($"7! = {factorial?.Invoke(7)}");  
            Console.WriteLine($"0! = {factorial(0)}");          


            string text = "Hello World. ";
            Console.WriteLine($"Text: {text}");

            CountLetters count = CountChars;

            int vowels = count.Invoke(text, IsVowel);
            Console.WriteLine($"Vowels: {vowels}");

            int dots = count.Invoke(text, (c) => c == '.');
            Console.WriteLine($"Dots: {dots}");

            int upper = count.Invoke(text, delegate (char c) { return char.IsUpper(c); });
            Console.WriteLine($"Uppercase letters: {upper}");
        }

        static long Factorial(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("це неможливо!");
                return 0;
            }

            long result = 1;
            int i = 2;
            while (i <= n)
            {
                result *= i;
                i++;
            }
            return result;
        }

        static int CountChars(string text, CheckChar check)
        {
            int count = 0;
            foreach (var item in text)
            {
                if (check(item))
                    count++;
            }
            return count;
        }
        static bool IsVowel(char value)
        {
            string vowels = "aeiouAEIOUаеєиіїоуюяАЕЄИІЇОУЮЯ";
            foreach (var item in vowels)
            {
                if (item == value)
                    return true;
            }
            return false;
        }
    }
}