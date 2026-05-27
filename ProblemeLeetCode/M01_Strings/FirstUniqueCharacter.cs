namespace ProblemeLeetCode.M01_Strings;

public class FirstUniqueCharacter
{
    // ===================================================================
    // LeetCode #387 — First Unique Character in a String
    //
    // Cerinta:
    // Returneaza indexul primului caracter care apare exact o data in string.
    // Daca nu exista niciun caracter unic, returneaza -1.
    //
    // Input:  s = "leetcode"        Output: 0  ('l' apare o singura data, primul)
    // Input:  s = "loveleetcode"    Output: 2  ('v' este primul cu count = 1)
    // Input:  s = "aabb"            Output: -1
    //
    // Constrangeri: s contine doar litere mici (a-z), 1 <= s.Length <= 100000
    //
    // Hint: foloseste un array int[26] pentru a numara aparitiile fiecarei litere.
    //       Indexul literei: s[i] - 'a' (a=0, b=1, ..., z=25).
    //       Apoi parcurge inca o data string-ul si returneaza primul index cu count = 1.
    // ===================================================================
    public static int Solve(string s)
    {
        //0-nu e gasit
        //1-unic
        //2-se repeta

        char[] chars = new char[s.Length];
        int[] count = new int[s.Length];
        int ind = 0;

        for (int i = 0; i < s.Length; i++) {
            bool ok = false;

            for (int j = 0; j < ind; j++) {
                if (chars[j] == s[i]) {
                    count[j]++;
                    ok = true;
                }
            }

            if (!ok)
            {
                count[ind] = 1;
                chars[ind++] = s[i];
            }
        }

        for(int i = 0; i < count.Length; i++)
        {
            if(count[i] == 1)
            {
                return i;
            }
        }

        return -1;
    }
}
