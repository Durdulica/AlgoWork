# Probleme LeetCode — dezvoltare algoritmică

Colecție de probleme de pe LeetCode grupate pe module, cu starter (stub-uri) și final (soluții). Scopul nu e să le rezolvi rapid — e să **gândești algoritmic** și să implementezi **fără să te bazezi pe librării**.

## Reguli

### ✅ Permis

- Tipuri built-in: `int`, `string`, `char`, `bool`, `double`
- Array-uri brute: `int[]`, `char[]`, `string[]`
- Indexare (`s[i]`, `arr[i]`) și `.Length`
- Inspecții pe char: `char.IsDigit()`, `char.IsLetter()`, `char.IsLower()`, `char.ToLower()`, `char.ToUpper()`
- Conversii: `int.Parse()`, `i.ToString()`, `s.ToCharArray()`, `new string(charArray)`

### ❌ Interzis (până le predăm formal)

- Colecții generice: `List<T>`, `Dictionary<,>`, `HashSet<>`, `Stack<>`, `Queue<>`, `LinkedList<>`
- Helpere care fac algoritmul în locul tău: `Array.Sort()`, `Array.Reverse()`, `Array.IndexOf()`, `Array.Find()`, `Array.Copy()`
- Helpere pe string: `string.Split()`, `string.Replace()`, `string.Reverse()`, `string.Contains()`, `string.IndexOf()`, `string.Substring()`, `string.Join()`
- LINQ: `.Where()`, `.Select()`, `.OrderBy()`, `.Sum()`, `.Count()`, etc.

**Excepție:** în testele unitare ai voie să folosești ce vrei pentru construirea inputului (ex. `new int[] { 1, 2, 3 }` e clar). Limitarea e doar în soluție.

## Workflow

1. Citește cerința din comentariul de la începutul fișierului `.cs` din `starter/`.
2. Gândește **10 minute pe hârtie** înainte să scrii cod. Notează strategia în 2-3 propoziții.
3. Implementează soluția în `starter/`. Înlocuiește `throw new NotImplementedException();`.
4. Rulează testele:
   ```bash
   cd starter
   dotnet test --filter "FullyQualifiedName~NumeleProblemei"
   ```
5. **Doar după ce ai trecut testele** compară cu `final/` — vezi soluția referință + notele Big-O.

## Module

| # | Modul | Probleme | Concepte |
|---|---|---|---|
| 01 | [Strings](starter/ProblemeLeetCode/M01_Strings/) | 10 | indexare, char counting, two pointers |
| 02 | Arrays | 10 (TBD) | parcurgere, in-place, XOR trick |
| 03 | Linked Lists | 10 (TBD) | pointer manipulation, slow/fast |

(Mai multe module după ce înveți Dictionary, Stack, recursivitate, trees, DP.)

## Comenzi utile

```bash
# Build întreaga soluție
cd starter && dotnet build

# Rulează toate testele
dotnet test

# Rulează testele unui modul
dotnet test --filter "FullyQualifiedName~M01_Strings"

# Rulează testele unei singure probleme
dotnet test --filter "FullyQualifiedName~ReverseString"
```

## Sfaturi pentru gândirea algoritmică

- **Întâi brute force**, apoi optimizat. Două soluții în paralel sunt mai didactice decât una singură „perfectă".
- **Big-O** la finalul fiecărei soluții: `// Time: O(n), Space: O(1)`.
- **Edge cases:** array gol, string cu un singur caracter, linked list cu un singur nod, valori negative, null.
- **Desenează:** linked list-urile pe hârtie cu săgeți, array-urile cu indici sub fiecare element.
