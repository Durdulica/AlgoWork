namespace ProblemeLeetCode.M01_Strings;

public class ValidAnagram
{
    // ===================================================================
    // LeetCode #242 — Valid Anagram
    //
    // Cerinta:
    // Returneaza true daca t este o anagrama a lui s (acelasi set de litere,
    // posibil in alta ordine).
    //
    // Input:  s = "anagram", t = "nagaram"    Output: true
    // Input:  s = "rat",     t = "car"        Output: false
    //
    // Constrangeri: 1 <= s.Length, t.Length <= 50000, doar litere mici.
    //
    // Hint: daca lungimile difera, raspunsul e false direct.
    //       Altfel foloseste int[26]: incrementezi pentru s, decrementezi pentru t.
    //       La final, daca toate sunt 0, e anagrama.
    // ===================================================================
    public static bool Solve(string s, string t)
    {
        if(s.Length != t.Length) return false;

        int[] chars = new int[26];

        for(int i = 0; i < 26; i++)
        {
            chars[i] = 0;
        }

        for(int i = 0; i < s.Length; i++)
        {
            chars[s[i] - 'a']++;
        }

        for (int i = 0; i < t.Length; i++) {
            chars[s[i] - 'a']--;
        }

        for(int i = 0; i < 26; i++)
        {
            if (chars[i] != 0) return false;
        }

        return true;
    }
}
