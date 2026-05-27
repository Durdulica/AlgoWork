namespace ProblemeLeetCode.M01_Strings;

public class IsSubsequence
{
    // ===================================================================
    // LeetCode #392 — Is Subsequence
    //
    // Cerinta:
    // Returneaza true daca s este subsecventa a lui t (caracterele lui s apar
    // in t in aceeasi ordine, nu neaparat consecutiv).
    //
    // Input:  s = "abc", t = "ahbgdc"      Output: true
    // Input:  s = "axc", t = "ahbgdc"      Output: false
    //
    // Constrangeri: 0 <= s.Length <= 100, 0 <= t.Length <= 10000, litere mici.
    //
    // Hint: doi pointeri (i pentru s, j pentru t). Avansezi mereu j; cand
    //       s[i] == t[j], avansezi si i. Daca i ajunge la s.Length, s e subsecventa.
    // ===================================================================
    public static bool Solve(string s, string t)
    {
        int indS = 0;

        for (int indT = 0; indT < t.Length; indT++) {
            if (indS >= s.Length - 1)
            {
                return true;
            }
            if (t[indT] == s[indS])
            {
                indS++;
            }
        }

        return false;
    }
}
