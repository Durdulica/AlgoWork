namespace ProblemeLeetCode.M01_Strings;

public class ReverseVowels
{
    // ===================================================================
    // LeetCode #345 — Reverse Vowels of a String
    //
    // Cerinta:
    // Inverseaza POZITIILE vocalelor din string. Consoanele raman la locul lor.
    // Vocale: a, e, i, o, u (atat mari cat si mici).
    //
    // Input:  s = "IceCreAm"     Output: "AceCreIm"
    //         (vocalele I,e,e,A devin A,e,e,I)
    // Input:  s = "hello"        Output: "holle"
    //
    // Constrangeri: 1 <= s.Length <= 300000
    //
    // Hint: foloseste doi pointeri (left/right). Avanseaza-i pana intalnesc
    //       vocale, apoi swap. Construieste rezultatul intr-un char[].
    //       String-urile in C# sunt imutabile, deci converteste cu s.ToCharArray()
    //       si la final cu new string(array).
    // ===================================================================
    public static string Solve(string s)
    {
        char[] str = s.ToCharArray();
        bool oki = false, okj = false;
        for (int i = 0, j = str.Length - 1; i <= j;)
        {
            if (!oki && str[i] == 'a' || str[i] == 'e' || str[i] == 'i' || str[i] == 'o' || str[i] == 'u'
                || str[i] == 'A' || str[i] == 'E' || str[i] == 'I' || str[i] == 'O' || str[i] == 'U')
            {
                oki = true;
            }
            if (!okj && str[j] == 'a' || str[j] == 'e' || str[j] == 'i' || str[j] == 'o' || str[j] == 'u'
                || str[j] == 'A' || str[j] == 'E' || str[j] == 'I' || str[j] == 'O' || str[j] == 'U')
            {
                okj = true;
            }

            if (oki && okj) {
                char c = str[i];
                str[i] = str[j];
                str[j] = c;

                oki = false;
                okj = false;
                i++;
                j--;
            }

            if (!oki) i++;
            if (!okj) j--;
        }
        
        string result = string.Empty;

        for(int i =  0; i < str.Length; i++)
        {
            result += str[i];
        }
        return result;
    }
}
