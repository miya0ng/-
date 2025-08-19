Console.WriteLine(Palindrome.CheckPalindrome("토마토"));
Console.WriteLine(Palindrome.CheckPalindrome("Never odd or even"));
Console.WriteLine(Palindrome.CheckPalindrome("A man, a plan, a canal: Panama"));
Console.WriteLine(Palindrome.CheckPalindrome("가나다"));
Console.WriteLine(Palindrome.CheckPalindrome(""));

var numbers = new List<int> { 1, 2, 3, 4, 5 };
numbers.Shuffle();
Console.WriteLine(string.Join(", ", numbers));

var cards = new[] { "♠A", "♥K", "♦Q", "♣J" };
cards.Shuffle();
Console.WriteLine("섞인 카드: " + string.Join(", ", cards));

var students = new List<string> { "김철수", "이영희", "박민수" };
students.Shuffle();
Console.WriteLine(string.Join(", ", students));
public static class Palindrome
{
    public static bool CheckPalindrome(this string s)
    {
        if (string.IsNullOrEmpty(s)||s == "")
        {
            return false;
        }
        s = s.ToUpper();
        int head = 0;
        int tail = s.Length - 1;
        while (head <= tail)
        {
            if (!char.IsLetterOrDigit(s[head])) head++;
            if (!char.IsLetterOrDigit(s[tail])) tail--;
            if (char.IsLetterOrDigit(s[head]) && char.IsLetterOrDigit(s[tail]))
            {
                if (s[head] !=s[tail])
                {
                    return false;
                }
                head++;
                tail--;
            }
        }
        return true;
    }
}

//char.IsLetterOrDigit
//char.IsLetter
//char.IsDigit

public static class ListExtension
{
    public static void Shuffle<T>(this IList<T> list)
    {
        int random = 0;
        int oldIndex= 0;
        if (list == null)
        {
            throw new ArgumentNullException("list");
        }

        Random rng = new Random();

        for (int i = 0; i < list.Count; i++)
        {
            random = rng.Next(0, list.Count);
            if (oldIndex == random)
            {
                continue;
            }
            T temp = list[i];
            list[i] = list[random];
            list[random] = temp;
            oldIndex = random;
        }
    }
}