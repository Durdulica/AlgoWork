namespace ProblemeLeetCode.M01_Strings;

public class StringToInteger
{
    // ===================================================================
    // LeetCode #8 — String to Integer (atoi)  [MEDIUM]
    //
    // Cerinta:
    // Converteste un string in numar intreg, urmand acesti pasi:
    //   1. Ignora spatiile de la inceput.
    //   2. Citeste un eventual semn '+' sau '-' (optional).
    //   3. Citeste cifrele consecutive (0-9) si construieste numarul.
    //   4. Daca numarul depaseste int range, clamp la int.MinValue / int.MaxValue.
    //   5. Daca dupa spatii nu urmeaza cifra/semn, returneaza 0.
    //
    // Input:  s = "42"              Output: 42
    // Input:  s = "   -42"          Output: -42
    // Input:  s = "4193 with words" Output: 4193
    // Input:  s = "words and 987"   Output: 0
    // Input:  s = "-91283472332"    Output: -2147483648 (clamped la int.MinValue)
    //
    // Constrangeri: 0 <= s.Length <= 200
    //
    // Hint: foloseste un index i si avanseaza prin string in pasi clari:
    //       skip spatii -> citeste semn -> acumuleaza cifre (atentie la overflow!).
    //       Pentru overflow: verifica inainte de inmultire daca rezultatul ar depasi.
    // ===================================================================
    public static int Solve(string s)
    {
        s = s.Trim();
        int rez, dim = 0, semn = 1;
        if (s[dim] == '-')
        {
            semn = -1;
        }

        while (s[dim] == '0' && dim < s.Length)
        {
            dim++;
        }
        rez = 0;
        if (!char.IsDigit(s[dim]))
        {
            return rez;
        }

        int start = dim;
        while (char.IsDigit(s[dim]) && dim < s.Length - 1)
        {
            dim++;
        }
        for (int i = start; i <= dim; i++)
        {
            if (!char.IsDigit(s[i]))
            {
                return rez * semn;
                 
            }
            rez = rez * 10 + (s[i] - '0');
        }

        if(rez > Int32.MaxValue)
        {
            return Int32.MaxValue * semn;
        }

        return rez * semn;
    }
}
