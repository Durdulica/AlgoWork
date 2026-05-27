namespace ProblemeLeetCode.M01_Strings;

public class ValidPalindrome
{
    // ===================================================================
    // LeetCode #125 — Valid Palindrome
    //
    // Cerinta:
    // Returneaza true daca string-ul s este palindrom, considerand:
    // - doar caractere alfanumerice (litere si cifre)
    // - litere mari si mici tratate la fel (case-insensitive)
    //
    // Input:  s = "A man, a plan, a canal: Panama"   Output: true
    // Input:  s = "race a car"                       Output: false
    // Input:  s = " "                                Output: true (string gol e palindrom)
    //
    // Constrangeri: 1 <= s.Length <= 200000
    //
    // Hint: foloseste doi pointeri (left/right). Sari peste caractere ne-alfanumerice
    //       (cu char.IsLetterOrDigit). Compara dupa char.ToLower().
    // ===================================================================
    public static bool Solve(string s)
    {
        s = s.ToLower().Trim();

        if (s == null)
        {
            return true;
        }

        int left = 0, right = s.Length - 1;

        while (left <= right)
        {
            char currFirst = s[left];
            char currLast = s[right];

            if (!char.IsLetterOrDigit(currFirst))
            {
                left++;
            }
            else if (!char.IsLetterOrDigit(currLast))
            {
                right--;
            }
            else if (currFirst.CompareTo(currLast) != 0)
            {
                return false;
            }
            else
            {
                left++;
                right--;
            }
        }

        return true;
    }
}
