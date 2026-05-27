namespace ProblemeLeetCode.M01_Strings;

public class LongestCommonPrefix
{
    // ===================================================================
    // LeetCode #14 — Longest Common Prefix
    //
    // Cerinta:
    // Returneaza cel mai lung prefix comun pentru toate string-urile din array.
    // Daca nu exista prefix comun, returneaza string-ul gol "".
    //
    // Input:  strs = ["flower","flow","flight"]     Output: "fl"
    // Input:  strs = ["dog","racecar","car"]        Output: ""
    //
    // Constrangeri: 1 <= strs.Length <= 200; 0 <= strs[i].Length <= 200
    //
    // Hint: parcurge coloana cu coloana (caracter la pozitia i in toate string-urile).
    //       Foloseste primul string ca referinta; daca un alt string e mai scurt
    //       sau are alt caracter la pozitia i, opreste-te si returneaza prefix-ul
    //       acumulat pana acolo. Construieste rezultatul intr-un char[].
    // ===================================================================
    public static string Solve(string[] strs)
    {
        string prefix = "";

        if(strs.Length == 1)
        {
            prefix = strs[0];
            return prefix;
        }

        for (int i = 0; i < strs.Length; i++)
        {
            for (int j = 1; j < strs.Length; j++)
            {
                if (strs[0][i] != strs[j][i])
                {
                    return prefix;
                }
            }
            
            prefix += strs[0][i];
        }

        return prefix;
    }
}
