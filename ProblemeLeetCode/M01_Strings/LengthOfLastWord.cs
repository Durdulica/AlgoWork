namespace ProblemeLeetCode.M01_Strings;

public class LengthOfLastWord
{
    // ===================================================================
    // LeetCode #58 — Length of Last Word
    //
    // Cerinta:
    // Returneaza lungimea ULTIMULUI cuvant din string-ul s.
    // Un cuvant = secventa maximala de caractere non-spatiu.
    //
    // Input:  s = "Hello World"                    Output: 5  (lungimea lui "World")
    // Input:  s = "   fly me   to   the moon  "    Output: 4  ("moon")
    //
    // Constrangeri: s contine doar litere si spatii. Exista cel putin un cuvant.
    //
    // Hint: parcurge string-ul de la coada spre cap. Sari peste spatiile finale,
    //       apoi numara caracterele pana intalnesti un spatiu.
    // ===================================================================
    public static int Solve(string s)
    {
        s = s.Trim();
        int i = s.Length - 1;
        while(i >= 0 && s[i] != ' ') {
            i--;
        }

        return s.Length - i - 1;
    }
}
