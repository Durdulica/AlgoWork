# Code Review — M01_Strings

Status testare: **28/31 verzi**, 3 picate.

```
Failed: 3
  - ValidAnagramTests.Solve_RatVsCar_ReturneazaFalse
  - StringToIntegerTests.Solve_CuSpatiiSiSemnMinus_ReturneazaMinus42
  - StringToIntegerTests.Solve_OverflowNegativ_ReturneazaIntMinValue
```

Mai jos sunt grupate pe categorii: **bug-uri care pică testele**, **bug-uri ascunse** (testele actuale nu le prind, dar soluția e greșită), și **observații de stil / reguli**.

---

## 🔴 Bug-uri care PICĂ testele

### 1. `ValidAnagram.cs` — decrementezi cu `s` în loc de `t`

`ProblemeLeetCode/M01_Strings/ValidAnagram.cs:38`

```csharp
for (int i = 0; i < t.Length; i++) {
    chars[s[i] - 'a']--;   // ❌ folosești s[i], dar trebuie t[i]
}
```

**De ce trec totuși 2 din 3 teste:** dacă incrementezi și decrementezi cu același string `s`, contorul ajunge mereu la 0, deci returnezi mereu `true` pentru orice pereche de aceeași lungime. „anagram"/„nagaram" se așteaptă `true` → trece din întâmplare. „rat"/„car" se așteaptă `false` → pică.

**Fix:** schimbă `s[i]` în `t[i]` pe linia 38.

**Observație minoră:** loop-ul de pe liniile 27-30 care pune `chars[i] = 0` e redundant — `new int[26]` deja inițializează cu 0 în C#.

---

### 2. `StringToInteger.cs` — multiple probleme cu semnul și overflow-ul

`ProblemeLeetCode/M01_Strings/StringToInteger.cs`

Două teste pică: `"   -42"` returnează `0`, și `"-91283472332"` returnează `0` în loc de `int.MinValue`.

**Bug 1 — nu avansezi după ce citești semnul (linia 32-35):**
```csharp
if (s[dim] == '-') {
    semn = -1;
}
// dim rămâne 0, deci în continuare s[dim] == '-'
```
Apoi pe linia 42 `if (!char.IsDigit(s[dim]))` vede `'-'` → returnează 0. De-aia toate input-urile cu semn pică.

**Bug 2 — nu detectezi `+` deloc.**

**Bug 3 — overflow-ul nu poate fi prins după ce `rez` a depășit `int`:**
```csharp
rez = rez * 10 + (s[i] - '0');   // aici DEJA overflow → rez devine negativ random
...
if (rez > Int32.MaxValue) { ... } // niciodată true, rez e deja int
```
Verifică **înainte** de înmulțire: dacă `rez > (int.MaxValue - cifra) / 10`, ai depășit → clamp la `int.MaxValue` sau `int.MinValue` în funcție de semn.

**Bug 4 — `while (s[dim] == '0' && dim < s.Length)` (linia 37):**
Ordinea condiției e inversată — accesezi `s[dim]` înainte să verifici `dim < s.Length`. Pentru un input gol sau care se termină în `0`, ai `IndexOutOfRangeException`. Pune `dim < s.Length` **primul**.

**Bug 5 — `dim < s.Length - 1` (linia 48):** oprești loop-ul cu o poziție prea devreme; funcționează doar pentru că reverificăm cu `char.IsDigit` în loop-ul următor.

**Observație de reguli:** `s.Trim()` nu e interzis explicit, dar **spiritul** problemei (vezi comentariul: „1. Ignora spatiile de la inceput") e să sari peste spații manual cu un `while`. La fel, soluția ta nu păstrează linearitatea unui parser: face 2-3 treceri când o singură trecere ar fi suficientă.

**Sugestie de refactor:** un singur index `i`, în 4 pași clari:
```
1. while i<len && s[i]==' '   i++;
2. if i<len && s[i]==-/+     setează semn, i++;
3. while i<len && IsDigit(s[i])  acumulează cu check de overflow înainte de înmulțire;
4. return rez * semn;
```

---

## 🟡 Bug-uri ASCUNSE (testele actuale nu le prind, dar soluția e greșită)

Sunt mai periculoase decât cele de sus, fiindcă par „rezolvate". Le-am verificat manual cu input-uri pe care testele nu le acoperă.

### 3. `LongestCommonPrefix.cs` — iterezi peste numărul de string-uri, nu peste lungimea primului

`ProblemeLeetCode/M01_Strings/LongestCommonPrefix.cs:32`

```csharp
for (int i = 0; i < strs.Length; i++)   // ❌ strs.Length = nr de string-uri
{
    for (int j = 1; j < strs.Length; j++)
    {
        if (strs[0][i] != strs[j][i]) { ... }
    }
    prefix += strs[0][i];
}
```

Outer-ul ar trebui să fie `i < strs[0].Length` (parcurgi caracterele primului string, nu lista de string-uri).

**Counter-example:**
- Input: `["abcd", "abcd"]` → `strs.Length = 2`, deci iterezi doar i=0,1 → returnezi `"ab"` în loc de `"abcd"`.
- Input: `["aaaaa", "aaaaa", "aaaaa"]` → iterezi i=0,1,2 → returnezi `"aaa"` în loc de `"aaaaa"`.

De ce trec testele actuale: în „flower/flow/flight", mismatch-ul apare la i=2, înainte ca outer-ul să se oprească din cauza limitei greșite. Coincidență.

**Fix:** `for (int i = 0; i < strs[0].Length; i++)` — și gândește-te ce faci dacă un string mai scurt din listă termină înainte (`i >= strs[j].Length`).

---

### 4. `FirstUniqueCharacter.cs` — returnezi indexul în array-ul de unice, nu în string

`ProblemeLeetCode/M01_Strings/FirstUniqueCharacter.cs`

Logica:
- ții un array `chars[]` cu literele în ordinea **primei** apariții și `count[]` cu numărul de apariții
- la final returnezi `i` unde `count[i] == 1`

Problema: `i` e indexul în array-ul `chars` (poziția în ordinea primelor apariții), nu poziția în `s`.

**Counter-example:**
- Input: `"aabcb"` → unique = 'c', la index 3 în string. Soluția ta returnează **2** (poziția lui 'c' în array-ul de unice, după 'a' și 'b').

De ce trec testele: în „leetcode" și „loveleetcode" primul unic e și primul caracter din ordinea aparițiilor, deci coincide.

**Plus:** algoritmul e O(n²) — pentru fiecare literă scanezi tot array-ul `chars`. Hint-ul din enunț îți spune să folosești `int[26]` și să indexezi cu `s[i] - 'a'` (litere mici doar). Atunci e O(n) și nu mai e nevoie să cauți liniar.

**Fix:**
```csharp
int[] count = new int[26];
for (int i = 0; i < s.Length; i++) count[s[i] - 'a']++;
for (int i = 0; i < s.Length; i++) if (count[s[i] - 'a'] == 1) return i;
return -1;
```
Două treceri liniare, indexezi pe caracter. La final returnezi `i` care e poziția **în string**, nu în array de unice.

---

### 5. `IsSubsequence.cs` — off-by-one în condiția de „găsit tot"

`ProblemeLeetCode/M01_Strings/IsSubsequence.cs:25`

```csharp
if (indS >= s.Length - 1) return true;   // ❌ -1 e prea devreme
```

Returnezi `true` când ai matchuit `s.Length - 1` caractere, dar mai ai unul de matchuit.

**Counter-example:** `s="ab", t="aXY"`. Ar trebui `false` (n-ai un 'b' în t), dar:
- indT=0: indS=0, (0 >= 1)? nu, 'a'='a' → indS=1
- indT=1: indS=1, (1 >= 1)? **da → return true**

Ar trebui `if (indS >= s.Length) return true;`. Tot funcționează cu cazul `s=""` (atunci `0 >= 0` e true imediat).

---

## 🔵 Observații de STIL / REGULI

Astea nu sunt bug-uri funcționale, dar te ajută să respecți regulile din `README.md` și să scrii cod mai curat.

### Folosirea `s.Trim()` și `s.ToLower()`

- `s.Trim()` apare în `LengthOfLastWord`, `ValidPalindrome`, `StringToInteger`. Nu e interzis explicit, dar e în spiritul „helpere pe string care fac algoritmul în locul tău". La `LengthOfLastWord` ideea e să sari peste spațiile finale **manual** cu `while (i >= 0 && s[i] == ' ') i--;`.
- `s.ToLower()` pe tot string-ul construiește un string nou (O(n) memorie). Preferă `char.ToLower(s[i])` în interiorul loop-ului — e O(1) memorie și e exact ce permite README-ul.

### `foreach` vs `for` indexat

`CountVowels.cs:23` folosește `foreach (char ch in s)`. Funcționează, dar README-ul și ghidul (`START_AICI.md` punctul 5.3) insistă pe `for` clasic cu `s[i]`, ca să te obișnuiești cu indexarea — fundamentală pentru two-pointers și majoritatea algoritmilor care urmează.

### `string +=` în loop — O(n²)

`ReverseVowels.cs:55-60` și `LongestCommonPrefix.cs:42`:
```csharp
string result = string.Empty;
for (int i = 0; i < str.Length; i++) {
    result += str[i];   // ❌ alocă string nou la fiecare iterație
}
```
String-urile sunt imutabile în C#, deci `result +=` construiește un string nou de fiecare dată. La 300.000 de caractere (limita din `ReverseVowels`) devine extrem de lent.

**Fix:** ai deja `char[]`, întoarce direct `new string(str)` — exact ce-ți spune comentariul din enunț.

În `LongestCommonPrefix` poți să construiești un `char[]` de dimensiunea `strs[0].Length` și să-i tai cu `new string(arr, 0, count)`.

### `ReverseVowels.cs` — paranteze lipsă pe `||`

Liniile 29-30:
```csharp
if (!oki && str[i] == 'a' || str[i] == 'e' || str[i] == 'i' || ...)
```
Precedența operatorilor în C#: `&&` leagă mai strâns decât `||`, deci asta se citește:
```
(!oki && str[i]=='a') || str[i]=='e' || str[i]=='i' || ...
```
Adică verificarea `!oki` se aplică **doar** pentru 'a', nu pentru celelalte vocale. Soluția merge din întâmplare (rescrii `oki = true` peste true, e idempotent), dar e fragil.

**Fix:** pune paranteze în jurul tuturor comparațiilor și combină cu `&&`:
```csharp
bool esteVocala = (str[i] == 'a' || str[i] == 'e' || ...);
if (!oki && esteVocala) { oki = true; }
```

### `ReverseString.cs` — `i <= j` în loc de `i < j`

`ReverseString.cs:21`: `for (int i = 0, j = s.Length - 1; i <= j; ...)`.

Când `i == j` (mijlocul array-ului impar), faci swap cu el însuși — inutil. Folosește `i < j`. Nu e bug, dar e o iterație în plus și e un semnal pentru gândire algoritmică curată.

### `ValidPalindrome.cs` — `if (s == null)` după `s.ToLower()`

`ValidPalindrome.cs:24-29`:
```csharp
s = s.ToLower().Trim();
if (s == null) { return true; }
```
Dacă `s` ar fi `null`, `s.ToLower()` ar arunca `NullReferenceException` înainte. Check-ul e mort. Șterge-l sau mută-l înainte de `.ToLower()`.

De asemenea, `currFirst.CompareTo(currLast) != 0` e echivalent cu `currFirst != currLast` — mai simplu, mai clar.

### Comentariile „enum" în `FirstUniqueCharacter`

```csharp
//0-nu e gasit
//1-unic
//2-se repeta
```
Comentariile descriu o logică care nu se vede în cod (count nu e niciodată 0/1/2 ca enum — e contor numeric). Ori scrii efectiv un enum, ori scoți comentariul. Un comentariu care nu reflectă codul derutează.

---

## 📝 Prioritizare la rezolvat

În ordinea asta:

1. **`ValidAnagram`** — un caracter de schimbat (`s` → `t`). 30 secunde.
2. **`StringToInteger`** — rescriere de la zero cu cei 4 pași enumerați mai sus. 30-60 min.
3. **`LongestCommonPrefix`** — schimbă `strs.Length` → `strs[0].Length` în outer și adaugă check că nu depășești lungimea celorlalte. 10 min.
4. **`FirstUniqueCharacter`** — refactor la `int[26]` (vezi snippet-ul de mai sus). 15 min.
5. **`IsSubsequence`** — `s.Length - 1` → `s.Length`. 1 minut.
6. **Stil:** elimină `s.Trim()` / `s.ToLower()` global, scoate `foreach` din `CountVowels`, înlocuiește `string +=` cu `new string(arr)`, fixează parantezele din `ReverseVowels`.

După ce treci cele 3 teste roșii, scrie tu **input-uri suplimentare** care prind bug-urile ascunse (3, 4, 5 de mai sus), demonstrează-mi că le-ai înțeles, și abia apoi treci la M02_Arrays.
