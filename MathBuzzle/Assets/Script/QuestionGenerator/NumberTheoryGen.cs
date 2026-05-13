using System;
using System.Collections.Generic;
using Script;

public class NumberTheoryGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public NumberTheoryGen() : this(QuestionDifficulty.Easy) { }
    public NumberTheoryGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive); // int max exclusive [web:3]
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);
    static string Fmt(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    struct Template
    {
        public string id;
        public QuestionDifficulty minDiff;
        public int weight;
        public Func<MathQuestion> build;
    }

    static int PickIndexByWeight(List<Template> list)
    {
        int total = 0;
        for (int i = 0; i < list.Count; i++) total += Math.Max(1, list[i].weight);
        int roll = R(0, total);
        int acc = 0;
        for (int i = 0; i < list.Count; i++)
        {
            acc += Math.Max(1, list[i].weight);
            if (roll < acc) return i;
        }
        return Math.Max(0, list.Count - 1);
    }

    MathQuestion Base(string title, string qText, string kidQ, string story, string ans,
        string[] hints, string[] steps, string final, string[] mistakes,
        bool needsDiagram = false, string diagramHint = "None")
    {
        return new MathQuestion
        {
            topic = "Number Theory",
            shortTitle = title,
            questionText = qText,
            kidFriendlyQuestion = kidQ,
            story = story,
            answer = ans,
            difficulty = _diff,
            hints = hints,
            steps = steps,
            finalExplanation = final,
            commonMistakes = mistakes,
            needsDiagram = needsDiagram,
            diagramHint = diagramHint,
            diagram = DiagramData.None,
            graphPoints = null,
            auxPoints = null
        };
    }

    public MathQuestion Generate()
    {
        var bank = BuildBank();
        var allowed = new List<Template>();
        for (int i = 0; i < bank.Count; i++)
            if (_diff >= bank[i].minDiff) allowed.Add(bank[i]);
        if (allowed.Count == 0) allowed.AddRange(bank);

        int idx = PickIndexByWeight(allowed);
        return allowed[idx].build();
    }

    // ---------- Number theory helpers ----------
    static int Gcd(int a, int b)
    {
        a = Math.Abs(a); b = Math.Abs(b);
        while (b != 0) { int t = a % b; a = b; b = t; }
        return a == 0 ? 0 : a;
    }

    static int Lcm(int a, int b)
    {
        // lcm(a,b) = a/gcd(a,b) * b [web:104]
        int g = Gcd(a, b);
        if (g == 0) return 0;
        return Math.Abs(a / g * b);
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n % 2 == 0) return n == 2;
        for (int i = 3; i * i <= n; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    static List<int> PrimeFactors(int n)
    {
        n = Math.Abs(n);
        var f = new List<int>();
        while (n % 2 == 0) { f.Add(2); n /= 2; }
        for (int p = 3; p * p <= n; p += 2)
        {
            while (n % p == 0) { f.Add(p); n /= p; }
        }
        if (n > 1) f.Add(n);
        return f;
    }

    static string FactorsToString(List<int> f)
    {
        if (f.Count == 0) return "1";
        f.Sort();
        string s = "";
        for (int i = 0; i < f.Count; i++)
        {
            if (i > 0) s += "×";
            s += f[i].ToString();
        }
        return s;
    }

    static int Mod(int a, int m)
    {
        int r = a % m;
        if (r < 0) r += m;
        return r;
    }

    static int ModPow(int a, int e, int m)
    {
        long res = 1;
        long x = Mod(a, m);
        while (e > 0)
        {
            if ((e & 1) == 1) res = (res * x) % m;
            x = (x * x) % m;
            e >>= 1;
        }
        return (int)res;
    }

    static int Totient(int n)
    {
        // φ(n) counts 1..n coprime to n; compute from prime factors formula [web:100]
        if (n <= 0) return 0;
        int result = n;
        int x = n;
        for (int p = 2; p * p <= x; p++)
        {
            if (x % p == 0)
            {
                while (x % p == 0) x /= p;
                result -= result / p;
            }
        }
        if (x > 1) result -= result / x;
        return result;
    }

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): divisibility, primes, factors, gcd/lcm basics
        // ============================================================

        // 1 Divisibility by 2
        t.Add(new Template{
            id="E_DIV_BY_2", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int n = R(10, 200);
                string ans = (n % 2 == 0) ? "Yes" : "No";
                return Base(
                    "Divisible by 2",
                    $"Is {n} divisible by 2?",
                    $"Does 2 divide {n}?",
                    "Even numbers are divisible by 2.",
                    ans,
                    H("Divisible by 2 ⇔ last digit is even"),
                    S($"Last digit is {n%10} ⇒ {ans}"),
                    ans + ".",
                    TextUtil.Mistakes("Checking sum of digits", "Thinking all even digits mean divisible"),
                    false, "None"
                );
            }
        });

        // 2 Divisibility by 3
        t.Add(new Template{
            id="E_DIV_BY_3", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int n = R(10, 300);
                int sum = 0; int x = n;
                while (x > 0) { sum += x % 10; x /= 10; }
                string ans = (sum % 3 == 0) ? "Yes" : "No";
                return Base(
                    "Divisible by 3",
                    $"Is {n} divisible by 3?",
                    "Add digits and check multiple of 3.",
                    "A number is divisible by 3 if digit sum is divisible by 3.",
                    ans,
                    H("Divisible by 3 ⇔ sum of digits divisible by 3"),
                    S($"Digit sum = {sum}", $"{sum} mod 3 = {sum%3} ⇒ {ans}"),
                    ans + ".",
                    TextUtil.Mistakes("Using last digit only", "Adding digits wrong"),
                    false, "None"
                );
            }
        });

        // 3 Prime or composite
        t.Add(new Template{
            id="E_PRIME_CHECK", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int n = R(2, 80);
                string ans = IsPrime(n) ? "Prime" : "Composite";
                return Base(
                    "Prime check",
                    $"Is {n} prime or composite?",
                    "Prime has exactly 2 factors.",
                    "Check divisibility by small primes up to √n.",
                    ans,
                    H("Prime: only 1 and itself", "Check divisors up to √n"),
                    S(IsPrime(n) ? $"{n} has no divisors besides 1 and {n}." : $"{n} has a divisor besides 1 and itself."),
                    ans + ".",
                    TextUtil.Mistakes("Calling 1 prime", "Only checking divisibility by 2"),
                    false, "None"
                );
            }
        });

        // 4 Prime factorization
        t.Add(new Template{
            id="E_PRIME_FACTORIZATION", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int n = R(30, 151);
                var f = PrimeFactors(n);
                return Base(
                    "Prime factorization",
                    $"Prime-factorize {n}.",
                    "Break into primes.",
                    "Repeatedly divide by primes.",
                    FactorsToString(f),
                    H("Divide by smallest prime repeatedly"),
                    S($"Factors: {FactorsToString(f)}"),
                    $"{n} = {FactorsToString(f)}.",
                    TextUtil.Mistakes("Stopping at composite factors", "Missing repeated factors"),
                    false, "None"
                );
            }
        });

        // 5 GCD small
        t.Add(new Template{
            id="E_GCD_SMALL", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a = R(12, 101);
                int b = R(12, 101);
                int g = Gcd(a,b);
                return Base(
                    "GCD",
                    $"Find gcd({a}, {b}).",
                    "Greatest common divisor.",
                    "Use Euclidean algorithm idea. [web:92]",
                    g.ToString(),
                    H("Euclidean algorithm finds gcd efficiently"),
                    S($"gcd({a},{b}) = {g}"),
                    $"gcd({a},{b}) = {g}.",
                    TextUtil.Mistakes("Taking product", "Taking smaller number always"),
                    false, "None"
                );
            }
        });

        // 6 LCM via gcd relation [web:104]
        t.Add(new Template{
            id="E_LCM_VIA_GCD", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a = R(6, 51);
                int b = R(6, 51);
                int g = Gcd(a,b);
                int l = Lcm(a,b);
                return Base(
                    "LCM",
                    $"Find lcm({a}, {b}).",
                    "Least common multiple.",
                    "Use lcm(a,b)=a/gcd(a,b)·b. [web:104]",
                    l.ToString(),
                    H("lcm(a,b)=a/gcd(a,b)·b"),
                    S($"gcd({a},{b})={g}",
                      $"lcm = {a}/{g}×{b} = {l}"),
                    $"lcm({a},{b}) = {l}.",
                    TextUtil.Mistakes("Using lcm=a+b", "Forgetting divide by gcd"),
                    false, "None"
                );
            }
        });

        // 7 Remainder
        t.Add(new Template{
            id="E_REMAINDER", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(20, 301);
                int m = R(3, 21);
                int r = Mod(a,m);
                return Base(
                    "Remainder",
                    $"Find the remainder when {a} is divided by {m}.",
                    "Remainder = a mod m.",
                    "Compute a mod m.",
                    r.ToString(),
                    H("a mod m is the remainder"),
                    S($"{a} mod {m} = {r}"),
                    $"Remainder is {r}.",
                    TextUtil.Mistakes("Quotient instead of remainder", "Negative remainder"),
                    false, "None"
                );
            }
        });

        // 8 Congruence statement
        t.Add(new Template{
            id="E_CONGRUENCE", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int a = R(10, 80);
                int m = R(3, 15);
                int r = Mod(a,m);
                return Base(
                    "Congruence",
                    $"Fill in the blank: {a} ≡ ___ (mod {m}) with the least nonnegative residue.",
                    "Find remainder.",
                    "Least residue is a mod m. [web:102]",
                    r.ToString(),
                    H("a ≡ r (mod m) where r = a mod m"),
                    S($"{a} mod {m} = {r}"),
                    $"{a} ≡ {r} (mod {m}).",
                    TextUtil.Mistakes("Using quotient", "Giving negative residue"),
                    false, "None"
                );
            }
        });

        // 9 Modular addition
        t.Add(new Template{
            id="E_MOD_ADD", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a=R(0,50), b=R(0,50), m=R(3,21);
                int r = Mod(a+b, m);
                return Base(
                    "Mod addition",
                    $"Compute ({a}+{b}) mod {m}.",
                    "Add then take remainder.",
                    "Mod arithmetic reduces by remainder. [web:102]",
                    r.ToString(),
                    H("(a+b) mod m is remainder after adding"),
                    S($"{a}+{b}={a+b}", $"{a+b} mod {m} = {r}"),
                    $"Answer: {r}.",
                    TextUtil.Mistakes("Doing a mod m + b without mod", "Not reducing final"),
                    false, "None"
                );
            }
        });

        // 10 Modular multiplication
        t.Add(new Template{
            id="E_MOD_MUL", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a=R(0,30), b=R(0,30), m=R(3,21);
                int r = Mod(a*b, m);
                return Base(
                    "Mod multiplication",
                    $"Compute ({a}×{b}) mod {m}.",
                    "Multiply then take remainder.",
                    "You can reduce factors mod m then multiply. [web:102]",
                    r.ToString(),
                    H("(ab) mod m is remainder after multiplying"),
                    S($"{a}×{b}={a*b}", $"{a*b} mod {m} = {r}"),
                    $"Answer: {r}.",
                    TextUtil.Mistakes("Multiplying remainders but forgetting final mod", "Using division"),
                    false, "None"
                );
            }
        });

        // 11–20: more easy templates via loop (parity, last digit, gcd concept, etc.)
        for (int i = 11; i <= 20; i++)
        {
            int idn = i;
            t.Add(new Template{
                id=$"E_MISC_{idn}", minDiff=QuestionDifficulty.Easy, weight=2,
                build=()=>{
                    int type = R(0,6);
                    if (type==0)
                    {
                        int n = R(10, 200);
                        string ans = (n%5==0) ? "Yes" : "No";
                        return Base("Divisible by 5", $"Is {n} divisible by 5?", "Ends with 0 or 5?", "Divisible by 5 ⇔ last digit 0 or 5.", ans,
                            H("Last digit 0 or 5"), S($"Last digit {n%10} ⇒ {ans}"), ans+".", TextUtil.Mistakes("Checking sum digits", "Thinking even means divisible by 5"), false,"None");
                    }
                    if (type==1)
                    {
                        int n = R(10, 250);
                        string ans = (n%10==0) ? "Yes" : "No";
                        return Base("Divisible by 10", $"Is {n} divisible by 10?", "Ends with 0?", "Divisible by 10 ⇔ last digit 0.", ans,
                            H("Ends with 0"), S($"Last digit {n%10} ⇒ {ans}"), ans+".", TextUtil.Mistakes("Ends with even digit", "Divisible by 2 means by 10"), false,"None");
                    }
                    if (type==2)
                    {
                        int a=R(20,150), b=R(20,150);
                        int g=Gcd(a,b);
                        return Base("Coprime?", $"Are {a} and {b} coprime?", "Coprime means gcd=1.", "Two numbers are coprime if gcd=1.", (g==1?"Yes":"No"),
                            H("Coprime ⇔ gcd = 1"), S($"gcd({a},{b})={g}"), (g==1?"Yes":"No")+".", TextUtil.Mistakes("Thinking prime numbers only", "Using lcm instead"), false,"None");
                    }
                    if (type==3)
                    {
                        int a=R(30,200), m=R(4,21);
                        int r=Mod(-a, m);
                        return Base("Negative modulo", $"Compute (−{a}) mod {m}.", "Make it 0..m-1.", "Use least nonnegative residue. [web:102]", r.ToString(),
                            H("Keep remainder in {0..m−1}"), S($"−{a} mod {m} = {r}"), $"Answer: {r}.", TextUtil.Mistakes("Leaving it negative", "Using quotient"), false,"None");
                    }
                    if (type==4)
                    {
                        int n = R(2, 60);
                        var f=PrimeFactors(n);
                        return Base("Prime factors count", $"How many prime factors (with repetition) does {n} have?", "Count primes in factorization.", "Prime factorization lists repeated primes.", f.Count.ToString(),
                            H("Count repeated primes"), S($"{n} = {FactorsToString(f)} ⇒ count={f.Count}"), $"Count = {f.Count}.", TextUtil.Mistakes("Counting distinct only", "Missing repetitions"), false,"None");
                    }
                    else
                    {
                        int a=R(1,50), b=R(1,50), m=R(3,21);
                        int r=Mod(a-b,m);
                        return Base("Mod subtraction", $"Compute ({a}−{b}) mod {m}.", "Subtract then take mod.", "Mod subtraction uses remainder reduction. [web:102]", r.ToString(),
                            H("(a−b) mod m"), S($"{a}-{b}={a-b}", $"{a-b} mod {m}={r}"), $"Answer: {r}.", TextUtil.Mistakes("Making remainder negative", "Swapping order"), false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): Euclidean algorithm steps, modular equations, CRT-lite, totient
        // ============================================================

        // 21 Euclidean algorithm step (gcd(a,b)=gcd(b,r)) [web:92]
        t.Add(new Template{
            id="M_EUCLID_STEP", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int a = R(60, 201);
                int b = R(20, 101);
                int q = a / b;
                int r = a % b;
                int g = Gcd(a,b);
                return Base(
                    "Euclidean algorithm (one step)",
                    $"Compute gcd({a},{b}). First do {a} = {b}·q + r. What are q and r, and what is gcd({a},{b})?",
                    "Divide and take remainder.",
                    "Euclidean algorithm uses gcd(a,b)=gcd(b,r). [web:92]",
                    $"q={q}, r={r}, gcd={g}",
                    H("Write a = bq + r", "Then gcd(a,b)=gcd(b,r)"),
                    S($"{a} = {b}·{q} + {r}", $"gcd({a},{b}) = {g}"),
                    $"q={q}, r={r}, gcd={g}.",
                    TextUtil.Mistakes("Using a%b as quotient", "Stopping after one step without gcd"),
                    false, "None"
                );
            }
        });

        // 22 Solve linear congruence ax ≡ b (mod m) for easy invertible a
        t.Add(new Template{
            id="M_LINEAR_CONGRUENCE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int m = new int[]{7,9,11,13}[R(0,4)];
                int a = R(2, m);
                while (Gcd(a,m)!=1) a = R(2,m);
                int x = R(0, m);
                int b = Mod(a*x, m);
                return Base(
                    "Linear congruence",
                    $"Solve for x (0..{m-1}): {a}x ≡ {b} (mod {m}).",
                    "Find the inverse of a mod m.",
                    "If gcd(a,m)=1, a has an inverse mod m. [web:102]",
                    x.ToString(),
                    H("If gcd(a,m)=1, multiply both sides by a⁻¹"),
                    S($"One solution is x={x} because {a}·{x} = {a*x} ≡ {b} (mod {m})."),
                    $"x = {x} (mod {m}).",
                    TextUtil.Mistakes("Dividing by a in integers", "Forgetting mod wrap"),
                    false, "None"
                );
            }
        });

        // 23 Modular exponent
        t.Add(new Template{
            id="M_MOD_POW", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(2, 15);
                int e = R(3, 12);
                int m = R(5, 17);
                int r = ModPow(a,e,m);
                return Base(
                    "Modular exponent",
                    $"Compute {a}^{e} mod {m}.",
                    "Reduce as you multiply.",
                    "Use repeated squaring / reduce often.",
                    r.ToString(),
                    H("Reduce intermediate results modulo m"),
                    S($"{a}^{e} mod {m} = {r}"),
                    $"Answer: {r}.",
                    TextUtil.Mistakes("Computing huge number first", "Forgetting to mod at end"),
                    false, "None"
                );
            }
        });

        // 24 Euler totient for prime p: φ(p)=p-1 [web:100]
        t.Add(new Template{
            id="M_TOTIENT_PRIME", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int[] primes = {2,3,5,7,11,13,17,19};
                int p = primes[R(0, primes.Length)];
                return Base(
                    "Euler totient (prime)",
                    $"Compute φ({p}).",
                    "For prime p, everything 1..p−1 is coprime.",
                    "If p is prime, φ(p)=p−1. [web:100]",
                    (p-1).ToString(),
                    H("Prime p ⇒ φ(p)=p−1"),
                    S($"φ({p}) = {p} − 1 = {p-1}"),
                    $"φ({p}) = {p-1}.",
                    TextUtil.Mistakes("Answering p", "Thinking φ(p)=number of factors"),
                    false, "None"
                );
            }
        });

        // 25 Totient for composite using factor formula (computed)
        t.Add(new Template{
            id="M_TOTIENT_COMPOSITE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int n = R(10, 61);
                int phi = Totient(n);
                return Base(
                    "Euler totient",
                    $"Compute φ({n}).",
                    "Count numbers 1..n coprime to n.",
                    "Use prime-factor formula for φ(n). [web:100]",
                    phi.ToString(),
                    H("φ(n)=n∏(1−1/p) over distinct prime factors p"),
                    S($"φ({n}) = {phi}"),
                    $"φ({n}) = {phi}.",
                    TextUtil.Mistakes("Using n−1 always", "Using all prime factors with repetition"),
                    false, "None"
                );
            }
        });

        // 26–40: medium mixed (LCM/GCD properties, congruence simplifications, remainder patterns)
        for (int i = 26; i <= 40; i++)
        {
            int idn = i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type = R(0,7);
                    if (type==0)
                    {
                        int a=R(12,101), b=R(12,101);
                        int g=Gcd(a,b);
                        int l=Lcm(a,b);
                        // verify ab = gcd*lcm [web:101]
                        return Base("gcd·lcm relation",
                            $"Given a={a}, b={b}. Compute gcd(a,b) and lcm(a,b), then compute gcd·lcm.",
                            "Use Euclid and lcm formula.",
                            "For positive integers, gcd(a,b)·lcm(a,b)=ab. [web:101]",
                            $"{g} and {l}; product={g*l}",
                            H("gcd·lcm = ab"),
                            S($"gcd={g}, lcm={l}", $"{g}×{l}={g*l}", $"{a}×{b}={a*b}"),
                            $"gcd·lcm = {g*l} (and ab={a*b}).",
                            TextUtil.Mistakes("Thinking gcd+lcm=ab", "Computing lcm as ab"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        int m=R(5,21);
                        int a=R(0,200), b=R(0,200), c=R(0,200);
                        int r = Mod(a+b+c, m);
                        return Base("Mod sum",
                            $"Compute ({a}+{b}+{c}) mod {m}.",
                            "Add and reduce.",
                            "You can reduce step-by-step mod m. [web:102]",
                            r.ToString(),
                            H("Reduce anytime: (a+b) mod m"),
                            S($"Sum={a+b+c}", $"Remainder={r}"),
                            $"Answer: {r}.",
                            TextUtil.Mistakes("Only modding one term", "Dropping terms"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        int m=R(4,21);
                        int a=R(0,200), b=R(0,200);
                        int r = Mod(a*b + a, m);
                        return Base("Mod distribute",
                            $"Compute ({a}·{b}+{a}) mod {m}.",
                            "Factor a if helpful.",
                            "Use modular arithmetic rules. [web:102]",
                            r.ToString(),
                            H("You can reduce and factor in mod arithmetic"),
                            S($"Value={a*b+a}", $"mod {m} = {r}"),
                            $"Answer: {r}.",
                            TextUtil.Mistakes("Forgetting to mod at end", "Wrong multiplication"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        int n=R(20,201);
                        int m=R(2,11);
                        int r = Mod(n, m);
                        return Base("Least residue",
                            $"Find the least nonnegative residue of {n} modulo {m}.",
                            "It's the remainder 0..m−1.",
                            "Least residue is n mod m. [web:102]",
                            r.ToString(),
                            H("Residues are 0..m−1"),
                            S($"{n} mod {m} = {r}"),
                            $"Least residue = {r}.",
                            TextUtil.Mistakes("Giving quotient", "Giving negative residue"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        int a=R(2,50), b=R(2,50);
                        int g=Gcd(a,b);
                        return Base("Common divisor?",
                            $"Is {g} a common divisor of {a} and {b}?",
                            "gcd divides both numbers.",
                            "gcd(a,b) divides both a and b.",
                            "Yes",
                            H("gcd divides both numbers"),
                            S($"{a} mod {g} = {a%g}, {b} mod {g} = {b%g}"),
                            "Yes.",
                            TextUtil.Mistakes("Thinking gcd might not divide", "Using lcm instead"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        int n=R(10,150);
                        var f=PrimeFactors(n);
                        // count distinct primes
                        int distinct=0; int last=-1;
                        foreach (var p in f) { if (p!=last) { distinct++; last=p; } }
                        return Base("Distinct primes",
                            $"How many distinct prime factors does {n} have?",
                            "List primes without repeats.",
                            "Distinct primes are unique primes in factorization.",
                            distinct.ToString(),
                            H("Distinct factors ignore repeats"),
                            S($"{n} = {FactorsToString(f)}", $"Distinct primes = {distinct}"),
                            $"Distinct prime factors = {distinct}.",
                            TextUtil.Mistakes("Counting repeats", "Missing a prime factor"),
                            false,"None");
                    }
                    else
                    {
                        int m = R(6, 16);
                        int a = R(2, 10);
                        int b = R(2, 10);
                        int r = ModPow(a, b, m);
                        return Base("Power remainder",
                            $"Find remainder when {a}^{b} is divided by {m}.",
                            "Compute mod power.",
                            "Use modular exponent reduction.",
                            r.ToString(),
                            H("Compute a^b mod m"),
                            S($"{a}^{b} mod {m} = {r}"),
                            $"Remainder = {r}.",
                            TextUtil.Mistakes("Computing full a^b", "Forgetting mod"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): modular inverses (easy), Fermat/Euler light, CRT-lite, Diophantine concept
        // ============================================================

        // 41 Fermat little theorem special case (prime modulus) [web:103]
        t.Add(new Template{
            id="H_FERMAT_LITTLE", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int[] primes = {5,7,11,13,17};
                int p = primes[R(0, primes.Length)];
                int a = R(2, p);
                while (a % p == 0) a = R(2, p);
                // a^(p-1) mod p = 1
                return Base(
                    "Fermat (mod prime)",
                    $"If p={p} is prime and p∤a, what is {a}^{p-1} mod {p}?",
                    "Fermat says it's 1.",
                    "Fermat's little theorem: a^(p−1)≡1 (mod p) when p∤a. [web:103]",
                    "1",
                    H("If p prime and p∤a ⇒ a^(p−1)≡1 (mod p)"),
                    S($"{a}^{p-1} mod {p} = 1"),
                    "Answer: 1.",
                    TextUtil.Mistakes("Answering 0", "Using p instead of p−1"),
                    false, "None"
                );
            }
        });

        // 42 Modular inverse check (small)
        t.Add(new Template{
            id="H_MOD_INVERSE", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int m = new int[]{7,9,11,13}[R(0,4)];
                int a = R(2, m);
                while (Gcd(a,m)!=1) a = R(2,m);
                int inv = 1;
                for (int x=1; x<m; x++) if (Mod(a*x,m)==1) { inv=x; break; }
                return Base(
                    "Mod inverse",
                    $"Find the multiplicative inverse of {a} modulo {m} (smallest positive).",
                    "Find x so that ax≡1 (mod m).",
                    "Inverse exists when gcd(a,m)=1. [web:102]",
                    inv.ToString(),
                    H("Find x with a·x ≡ 1 (mod m)"),
                    S($"Try x=1..{m-1}. {a}·{inv} = {a*inv} ≡ 1 (mod {m})."),
                    $"Inverse is {inv}.",
                    TextUtil.Mistakes("Thinking inverse always exists", "Using 1/a in decimals"),
                    false, "None"
                );
            }
        });

        // 43 CRT-lite: x≡r1 (mod m1), x≡r2 (mod m2) small coprime
        t.Add(new Template{
            id="H_CRT_LITE", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                int m1 = new int[]{3,4,5,7}[R(0,4)];
                int m2 = new int[]{4,5,7,9,11}[R(0,5)];
                while (Gcd(m1,m2)!=1) m2 = new int[]{4,5,7,9,11}[R(0,5)];
                int x = R(0, m1*m2);
                int r1 = Mod(x,m1);
                int r2 = Mod(x,m2);
                return Base(
                    "CRT (small)",
                    $"Find x (0..{m1*m2-1}) such that x≡{r1} (mod {m1}) and x≡{r2} (mod {m2}).",
                    "Search small range or use CRT idea.",
                    "When moduli are coprime, there is a unique solution mod m1m2.",
                    x.ToString(),
                    H("Unique solution mod m1m2 when gcd(m1,m2)=1"),
                    S($"One solution is x={x} because {x} mod {m1}={r1} and {x} mod {m2}={r2}."),
                    $"x = {x} (mod {m1*m2}).",
                    TextUtil.Mistakes("Adding remainders", "Forgetting solution is modulo product"),
                    false, "None"
                );
            }
        });

        // 44 Solve ax≡b (mod m) by trial (small)
        t.Add(new Template{
            id="H_SOLVE_CONGRUENCE_TRIAL", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                int m = R(7, 16);
                int a = R(2, m);
                int x = R(0, m);
                int b = Mod(a*x, m);
                return Base(
                    "Solve congruence",
                    $"Solve x in 0..{m-1}: {a}x ≡ {b} (mod {m}).",
                    "Try values 0..m−1.",
                    "Find x such that ax mod m equals b.",
                    x.ToString(),
                    H("Compute ax mod m for x=0..m−1"),
                    S($"x={x} works: {a}·{x}={a*x} ≡ {b} (mod {m})."),
                    $"x = {x}.",
                    TextUtil.Mistakes("Dividing b/a normally", "Ignoring mod"),
                    false, "None"
                );
            }
        });

        // 45–50: hard mixed (totient + Euler theorem style, gcd linear combo concept, modular simplification)
        for (int i = 45; i <= 50; i++)
        {
            int idn = i;
            t.Add(new Template{
                id=$"H_MISC_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type = R(0,4);
                    if (type==0)
                    {
                        int n = R(10, 61);
                        int phi = Totient(n);
                        return Base("Totient meaning",
                            $"What does φ({n}) count?",
                            "Counts numbers coprime to n.",
                            "φ(n) counts integers 1..n that are coprime to n. [web:100]",
                            $"Count of integers 1..{n} coprime to {n} = {phi}",
                            H("φ(n) counts coprime integers"),
                            S($"φ({n}) = {phi}"),
                            $"It counts coprime integers; here φ({n})={phi}.",
                            TextUtil.Mistakes("Counting factors of n", "Saying it counts primes only"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        int a=R(20,150), b=R(20,150);
                        int g=Gcd(a,b);
                        return Base("Euclid property",
                            $"True/False: gcd({a},{b}) = gcd({b}, {a}%{b}).",
                            "This is Euclidean step.",
                            "Euclidean algorithm uses gcd(a,b)=gcd(b, a mod b). [web:92]",
                            "True",
                            H("Euclid step property"),
                            S($"{a} mod {b} = {a%b}, gcd stays the same."),
                            "True.",
                            TextUtil.Mistakes("Saying false", "Thinking gcd changes after mod"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        int m=R(5,17);
                        int a=R(0,200);
                        int b=R(0,200);
                        int r1=Mod(a,m), r2=Mod(b,m);
                        int r=Mod(r1*r2,m);
                        return Base("Reduce then multiply",
                            $"Compute ({a}×{b}) mod {m} using reductions.",
                            "Reduce a and b first.",
                            "You can reduce operands mod m before multiplying. [web:102]",
                            r.ToString(),
                            H("(a mod m)(b mod m) mod m = (ab) mod m"),
                            S($"{a} mod {m}={r1}", $"{b} mod {m}={r2}", $"{r1}×{r2} mod {m}={r}"),
                            $"Answer: {r}.",
                            TextUtil.Mistakes("Reducing only at end (overflow)", "Wrong remainder sign"),
                            false,"None");
                    }
                    else
                    {
                        int a=R(2,30), b=R(2,30);
                        int g=Gcd(a,b);
                        int l=Lcm(a,b);
                        return Base("If gcd=1",
                            $"If gcd({a},{b})={g}, what is lcm({a},{b}) in terms of a and b?",
                            "Use gcd·lcm=ab.",
                            "For positive integers, lcm = ab/gcd. [web:104]",
                            (Math.Abs(a*b)/Math.Max(1,g)).ToString(),
                            H("lcm = ab / gcd"),
                            S($"lcm = {a}×{b}/{g} = {Math.Abs(a*b)/Math.Max(1,g)}"),
                            $"lcm({a},{b}) = {Math.Abs(a*b)/Math.Max(1,g)}.",
                            TextUtil.Mistakes("Using a+b", "Using gcd instead of divide"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }
}
