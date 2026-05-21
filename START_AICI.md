# Start aici — Ștefan

Ghidul tău de pornire. Citește **o dată**, apoi îl ții deschis până rezolvi prima problemă.

## 0. Ce ai în folder

- `ProblemeLeetCode/M01_Strings/` — 10 fișiere `.cs`, fiecare cu o problemă. Aici scrii cod.
- `ProblemeLeetCode.Tests/M01_Strings/` — testele care îți spun dacă soluția e corectă. **Nu le modifica.**
- `README.md` — regulile (ce ai voie / ce nu ai voie să folosești).
- `START_AICI.md` — fișierul ăsta.

## 1. Verifică că ai .NET 8 instalat

```bash
dotnet --version
```

Trebuie să vezi `8.x.x`. Dacă nu, instalează SDK-ul de aici: https://dotnet.microsoft.com/download/dotnet/8.0

## 2. Verifică că proiectul compilează

```bash
dotnet build
```

Vezi `Build succeeded` la final. Dacă pică, oprește-te și anunță-mă — nu are sens să mergi mai departe.

## 3. Rulează toate testele (ca să vezi că pică — e normal!)

```bash
dotnet test
```

Toate testele pică pentru că soluțiile nu sunt scrise — fișierele aruncă `NotImplementedException()`. **Asta e starting point-ul tău.** Treaba ta e să le faci să treacă, una câte una.

## 4. Citește regulile

Deschide `README.md` și citește secțiunea **Reguli**. E important să înțelegi:
- Ce **ai voie** să folosești (arrays, indexare, `char.IsDigit`, etc.)
- Ce **nu ai voie** (LINQ, Dictionary, `Array.Sort`, `string.Split`, etc.)

Scopul nu e să rezolvi rapid — e să gândești algoritmul **de la zero**, fără să te bazezi pe librării gata făcute.

## 5. Prima problemă: `CountVowels`

E cea mai simplă. Începe de aici.

### Pasul 5.1 — Citește cerinta

```bash
code ProblemeLeetCode/M01_Strings/CountVowels.cs
```

(sau deschide-l cu IDE-ul tău preferat — Rider / Visual Studio / VS Code)

Comentariul de la început îți spune ce trebuie să facă funcția, cu exemple de input și output.

### Pasul 5.2 — Gândește pe hârtie 5-10 minute

**Nu sări la cod.** Scrie pe hârtie:
1. Cum aș rezolva eu manual, dacă mi-ai da string-ul `"hello"`?
2. Ce pași concreți fac?
3. De ce variabile am nevoie?

### Pasul 5.3 — Scrie codul

Înlocuiește `throw new NotImplementedException();` cu soluția ta. Folosește un `for` clasic, indexează cu `s[i]`, verifică dacă e vocală cu un `if`.

### Pasul 5.4 — Rulează DOAR testele pentru CountVowels

```bash
dotnet test --filter "FullyQualifiedName~CountVowels"
```

De ce doar acestea? Ca să vezi rapid feedback pe problema la care lucrezi, fără zgomot de la celelalte 9 care încă pică.

### Pasul 5.5 — Dacă pică un test

Citește **numele testului** și **ce aștepta vs ce a primit**. Mesajul îți spune exact ce input și ce output greșit. Corectează și rulează din nou.

### Pasul 5.6 — Toate testele trec ✅

Felicitări. Ai rezolvat prima problemă. Trec mai departe la următoarea (`ReverseString` e o alegere bună după `CountVowels`).

## 6. Salvează progresul cu git

După fiecare problemă rezolvată, fă un commit:

```bash
git add ProblemeLeetCode/M01_Strings/CountVowels.cs
git commit -m "solve: CountVowels"
```

Așa ai un istoric clar al progresului tău și poți reveni dacă strici ceva.

## 7. Ordinea recomandată

În ordinea asta cresc în dificultate:

1. `CountVowels` — for loop + if (cel mai simplu)
2. `ReverseString` — two pointers
3. `LengthOfLastWord` — parcurgere de la coadă la cap
4. `ValidPalindrome` — two pointers + skip caractere
5. `IsSubsequence` — two pointers pe două string-uri
6. `ReverseVowels` — two pointers + swap doar pe vocale
7. `LongestCommonPrefix` — vertical scan
8. `ValidAnagram` — counting array (26 litere)
9. `FirstUniqueCharacter` — counting array + a doua trecere
10. `StringToInteger` — parser de mână (cel mai greu)

## 8. Când să ceri ajutor

- ✅ După ce ai gândit **minim 15 minute** pe hârtie și nu vezi pattern-ul.
- ✅ Când nu înțelegi ce zice un test failure.
- ❌ Înainte să încerci tu o soluție (chiar dacă e brute force / urâtă — încearcă!).

## 9. Comenzi pe care le vei folosi des

```bash
# build întregul proiect
dotnet build

# rulează toate testele
dotnet test

# rulează doar testele unei probleme
dotnet test --filter "FullyQualifiedName~NumeleProblemei"

# vezi ce ai modificat
git status
git diff
```

Succes — algoritmica se învață **scriind cod**, nu citind teorie.
