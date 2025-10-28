public class Solution
{
    public bool CanConstruct(string ransomNote, string magazine)
    {

        // LOOP SOLUTION
        // List<char> magazineChar = new List<char>();

        // for (int i = 0; i < magazine.Length; i++)
        // {
        //     magazineChar.Add(magazine[i]);
        // }

        // for (int i = 0; i < ransomNote.Length; i++)
        // {
        //     if (!magazineChar.Contains(ransomNote[i]))
        //     {
        //         return false;
        //     }
        //     else
        //     {
        //         magazineChar.Remove(ransomNote[i]);
        //     }
        // }

        // return true;

        // DICITONARY SOLUTION
        Dictionary<char, int> dictionaryMagazine = new Dictionary<char, int>();

        foreach (char c in magazine)
        {
            if (dictionaryMagazine.ContainsKey(c))
                dictionaryMagazine[c]++;
            else
                dictionaryMagazine[c] = 1;

        }

        foreach (char c in ransomNote)
        {
            if (!dictionaryMagazine.ContainsKey(c) || dictionaryMagazine[c] == 0)
                return false;
            else
                dictionaryMagazine[c]--;
        }

        return true;
    }

    static void Main(string[] args)
    {
        Solution s = new Solution();

        string ransomNote1 = "a";
        string magazine1 = "b";
        Console.WriteLine("Should be False -> " + s.CanConstruct(ransomNote1, magazine1));

        string ransomNote2 = "aa";
        string magazine2 = "ab";
        Console.WriteLine("Should be False -> " + s.CanConstruct(ransomNote2, magazine2));

        string ransomNote3 = "aa";
        string magazine3 = "aab";
        Console.WriteLine("Should be True -> " + s.CanConstruct(ransomNote3, magazine3));

    }
}