namespace ProblemeLeetCode.M01_Strings;

public class CountVowels
{
    // ===================================================================
    // CountVowels  [WARMUP]
    //
    // Cerinta:
    // Numara cate vocale (a, e, i, o, u — atat mari cat si mici) sunt in string.
    //
    // Input:  s = "Hello World"      Output: 3  (e, o, o)
    // Input:  s = "AEIOU"            Output: 5
    // Input:  s = "bcdfg"            Output: 0
    //
    // Hint: parcurge string-ul, pentru fiecare caracter verifica daca e vocala.
    //       Atentie: A si a sunt ambele vocale, foloseste char.ToLower() pentru
    //       comparare uniforma sau verifica ambele direct.
    // ===================================================================
    public static int Solve(string s)
    {
        int cnt = 0;
        s = s.ToLower();
        foreach (char ch in s)
        {
            if(ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            {
                cnt++;
            }
        }

        return cnt;
    }
}
