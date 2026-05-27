namespace ProblemeLeetCode.M01_Strings;

public class ReverseString
{
    // ===================================================================
    // LeetCode #344 — Reverse String
    //
    // Cerinta:
    // Inverseaza un array de caractere IN-PLACE (nu construi un array nou).
    //
    // Input:  s = ['h','e','l','l','o']
    // Output: s = ['o','l','l','e','h']
    //
    // Constrangeri: 1 <= s.Length <= 10000
    //
    // Hint: foloseste doi pointeri (left/right) care converg spre mijloc,
    //       facand swap intre elemente.
    // ===================================================================
    public static void Solve(char[] s)
    {
        for (int i = 0, j = s.Length - 1; i <= j; i++, j--) {
            char c = s[i];
            s[i] = s[j];
            s[j] = c;
        }
    }
}
