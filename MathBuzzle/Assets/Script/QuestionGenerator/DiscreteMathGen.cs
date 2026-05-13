using System;
using System.Collections.Generic;
using Script;

public class DiscreteMathGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public DiscreteMathGen() : this(QuestionDifficulty.Easy) { }
    public DiscreteMathGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive); // int max exclusive [web:3]
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);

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
            topic = "Discrete Math",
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

    // ---------- Small helpers ----------
    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    static long Fact(int n) { long r = 1; for (int i = 2; i <= n; i++) r *= i; return r; }
    static long nPr(int n, int r) => Fact(n) / Fact(n - r);
    static long nCr(int n, int r)
    {
        r = Math.Min(r, n - r);
        long num = 1, den = 1;
        for (int i = 1; i <= r; i++) { num *= (n - (r - i)); den *= i; }
        return num / den;
    }

    static int Pow2(int n) => 1 << n;

    // Truth helpers
    static bool Imp(bool p, bool q) => (!p) || q; // p -> q
    static bool Iff(bool p, bool q) => p == q;   // p <-> q

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): sets + basic logic + simple counting + graphs basics
        // ============================================================

        // 1 Set union size (with overlap) [web:114]
        t.Add(new Template{
            id="E_SET_UNION_2", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int A = R(10, 51);
                int B = R(10, 51);
                int inter = R(0, Math.Min(A,B)+1);
                int union = A + B - inter;
                return Base(
                    "Union size",
                    $"If |A|={A}, |B|={B}, and |A∩B|={inter}, find |A∪B|.",
                    "Add then subtract overlap.",
                    "Use inclusion–exclusion: |A∪B|=|A|+|B|−|A∩B|. [web:114]",
                    union.ToString(),
                    H("|A∪B|=|A|+|B|−|A∩B|"),
                    S($"{A}+{B}−{inter}={union}"),
                    $"|A∪B| = {union}.",
                    TextUtil.Mistakes("Forgetting to subtract intersection", "Subtracting twice"),
                    false, "None"
                );
            }
        });

        // 2 Set complement size
        t.Add(new Template{
            id="E_SET_COMPLEMENT", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int U = R(20, 101);
                int A = R(0, U+1);
                int comp = U - A;
                return Base(
                    "Complement size",
                    $"Universe has |U|={U}. If |A|={A}, find |Aᶜ|.",
                    "Everything not in A.",
                    "Complement size: |Aᶜ|=|U|−|A|.",
                    comp.ToString(),
                    H("|Aᶜ|=|U|−|A|"),
                    S($"{U}−{A}={comp}"),
                    $"|Aᶜ| = {comp}.",
                    TextUtil.Mistakes("Adding instead of subtracting", "Using intersection formula"),
                    false, "None"
                );
            }
        });

        // 3 Power set size
        t.Add(new Template{
            id="E_POWERSET", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int n = R(1, 11);
                int ans = Pow2(n);
                return Base(
                    "Power set",
                    $"A set has {n} elements. How many subsets does it have?",
                    "Each element is in or out.",
                    "A set with n elements has 2^n subsets.",
                    ans.ToString(),
                    H("Number of subsets = 2^n"),
                    S($"2^{n} = {ans}"),
                    $"{ans} subsets.",
                    TextUtil.Mistakes("Answering n!", "Answering n^2"),
                    false, "None"
                );
            }
        });

        // 4 Cartesian product size
        t.Add(new Template{
            id="E_CARTESIAN_PRODUCT", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(2, 11);
                int b = R(2, 11);
                return Base(
                    "Cartesian product size",
                    $"If |A|={a} and |B|={b}, find |A×B|.",
                    "Pairs (a,b).",
                    "Cartesian product size is |A×B|=|A||B|.",
                    (a*b).ToString(),
                    H("|A×B|=|A||B|"),
                    S($"{a}×{b}={a*b}"),
                    $"|A×B| = {a*b}.",
                    TextUtil.Mistakes("Adding sizes", "Using 2^n"),
                    false, "None"
                );
            }
        });

        // 5 Evaluate a proposition (single assignment)
        t.Add(new Template{
            id="E_LOGIC_EVAL", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                bool p = R(0,2)==0;
                bool q = R(0,2)==0;
                bool val = (p && !q) || (!p && q); // XOR
                return Base(
                    "Logic evaluation",
                    $"Let p={p} and q={q}. Evaluate (p ∧ ¬q) ∨ (¬p ∧ q).",
                    "This is XOR (different truth values).",
                    "Compute step-by-step with ∧, ∨, ¬.",
                    val ? "True" : "False",
                    H("¬ flips truth", "∧ means both true", "∨ means at least one true"),
                    S($"p∧¬q = {p && !q}", $"¬p∧q = {!p && q}", $"OR ⇒ {val}"),
                    val ? "True." : "False.",
                    TextUtil.Mistakes("Negating wrong variable", "Mixing AND/OR"),
                    false, "None"
                );
            }
        });

        // 6 Implication evaluation
        t.Add(new Template{
            id="E_IMPLICATION", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                bool p = R(0,2)==0;
                bool q = R(0,2)==0;
                bool val = Imp(p,q);
                return Base(
                    "Implication",
                    $"Let p={p} and q={q}. Evaluate (p → q).",
                    "Only false when p is true and q is false.",
                    "Implication p→q is false only for (T,F).",
                    val ? "True" : "False",
                    H("p→q is false only if p=true and q=false"),
                    S($"p→q = {val}"),
                    val ? "True." : "False.",
                    TextUtil.Mistakes("Thinking true→false is true", "Treating → as ∧"),
                    false, "None"
                );
            }
        });

        // 7 De Morgan (concept)
        t.Add(new Template{
            id="E_DEMORGAN", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "De Morgan",
                    "Fill in: ¬(p ∧ q) is equivalent to ____.",
                    "Negate and switch AND to OR.",
                    "De Morgan: ¬(p∧q) ≡ (¬p ∨ ¬q).",
                    "(¬p ∨ ¬q)",
                    H("Negate each and flip AND/OR"),
                    S("¬(p∧q) ≡ ¬p ∨ ¬q"),
                    "Answer: (¬p ∨ ¬q).",
                    TextUtil.Mistakes("Writing ¬p ∧ ¬q", "Forgetting parentheses"),
                    false, "None"
                );
            }
        });

        // 8 Permutations
        t.Add(new Template{
            id="E_PERM", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int n = R(5, 10);
                int r = R(2, Math.Min(5,n));
                long ans = nPr(n,r);
                return Base(
                    "Permutations",
                    $"How many ways to arrange {r} items chosen from {n} distinct items?",
                    "Order matters.",
                    "Permutations: nPr=n!/(n−r)!",
                    ans.ToString(),
                    H("Order matters ⇒ permutations"),
                    S($"{n}P{r} = {ans}"),
                    $"Answer: {ans}.",
                    TextUtil.Mistakes("Using combinations", "Factorial mistakes"),
                    false, "None"
                );
            }
        });

        // 9 Combinations
        t.Add(new Template{
            id="E_COMB", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int n = R(6, 13);
                int r = R(2, Math.Min(6,n));
                long ans = nCr(n,r);
                return Base(
                    "Combinations",
                    $"How many ways to choose {r} items from {n} distinct items?",
                    "Order does not matter.",
                    "Combinations: nCr=n!/(r!(n−r)!).",
                    ans.ToString(),
                    H("Order does not matter ⇒ combinations"),
                    S($"{n}C{r} = {ans}"),
                    $"Answer: {ans}.",
                    TextUtil.Mistakes("Using permutations", "Forgetting divide by r!"),
                    false, "None"
                );
            }
        });

        // 10 Handshaking lemma (sum degrees = 2E) concept
        t.Add(new Template{
            id="E_HANDSHAKING", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int E = R(3, 21);
                return Base(
                    "Graph degrees",
                    $"A simple undirected graph has E={E} edges. What is the sum of degrees of all vertices?",
                    "Each edge contributes 2.",
                    "In an undirected graph, sum of degrees equals 2E.",
                    (2*E).ToString(),
                    H("Sum of degrees = 2×edges"),
                    S($"2×{E} = {2*E}"),
                    $"Sum of degrees = {2*E}.",
                    TextUtil.Mistakes("Answering E", "Multiplying by number of vertices"),
                    false, "None"
                );
            }
        });

        // 11–20: easy mix
        for (int i=11;i<=20;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"E_MISC_{idn}", minDiff=QuestionDifficulty.Easy, weight=2,
                build=()=>{
                    int type=R(0,6);
                    if (type==0)
                    {
                        // subset check
                        return Base("Subset",
                            "True/False: If A ⊆ B then |A| ≤ |B|.",
                            "Subset can't have more elements than the set.",
                            "A subset cannot exceed its superset in size.",
                            "True",
                            H("Subset has elements already in B"),
                            S("|A| ≤ |B|"),
                            "True.",
                            TextUtil.Mistakes("Thinking subset means strictly smaller", "Confusing ⊆ with ⊂"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // simple function count: number of functions from n-set to m-set = m^n
                        int n=R(1,6), m=R(2,6);
                        int ans=(int)Math.Pow(m,n);
                        return Base("Functions count",
                            $"How many functions f:A→B exist if |A|={n} and |B|={m}?",
                            "Each input chooses an output.",
                            "Number of functions is m^n.",
                            ans.ToString(),
                            H("Each of n elements has m choices"),
                            S($"{m}^{n} = {ans}"),
                            $"Answer: {ans}.",
                            TextUtil.Mistakes("Using n^m", "Using combinations"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // injection possible?
                        int n=R(2,9), m=R(2,9);
                        string ans = (n<=m) ? "Yes" : "No";
                        return Base("Injection possible?",
                            $"Is an injective function possible from a set of size {n} to a set of size {m}?",
                            "Injection needs enough distinct targets.",
                            "Injection A→B requires |A|≤|B|.",
                            ans,
                            H("Injective requires distinct outputs"),
                            S($"{n} ≤ {m} ⇒ {ans}"),
                            ans + ".",
                            TextUtil.Mistakes("Reversing inequality", "Confusing injective/surjective"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // floor/ceiling tiny
                        int a=R(1,10), b=R(2,10);
                        double x=(double)a/b;
                        int floor=(int)Math.Floor(x);
                        return Base("Floor",
                            $"Compute ⌊{a}/{b}⌋.",
                            "Floor means round down.",
                            "⌊x⌋ is the greatest integer ≤ x.",
                            floor.ToString(),
                            H("Divide then round down"),
                            S($"{a}/{b} = {x:0.###} ⇒ floor = {floor}"),
                            $"⌊{a}/{b}⌋ = {floor}.",
                            TextUtil.Mistakes("Rounding to nearest", "Taking ceiling"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // simple recurrence: a_n = a_{n-1}+d
                        int a1=R(1,10), d=R(1,6), n=R(3,10);
                        int an = a1 + (n-1)*d;
                        return Base("Arithmetic sequence",
                            $"Given a₁={a1} and aₙ=aₙ₋₁+{d}. Find a_{n}.",
                            "Add d each step.",
                            "Arithmetic sequence formula a_n=a1+(n−1)d.",
                            an.ToString(),
                            H("a_n=a1+(n−1)d"),
                            S($"{a1}+({n}-1)·{d}={an}"),
                            $"a_{n} = {an}.",
                            TextUtil.Mistakes("Using n·d", "Using (n−1) wrong"),
                            false,"None");
                    }
                    else
                    {
                        // basic graph: complete graph edges
                        int n=R(3,11);
                        int edges = n*(n-1)/2;
                        return Base("Complete graph edges",
                            $"How many edges are in the complete graph K_{n}?",
                            "Every pair of vertices is connected.",
                            "K_n has n(n−1)/2 edges.",
                            edges.ToString(),
                            H("Edges = choose 2 vertices"),
                            S($"C({n},2) = {n}·{n-1}/2 = {edges}"),
                            $"Edges = {edges}.",
                            TextUtil.Mistakes("Using n^2", "Forgetting divide by 2"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): inclusion–exclusion, pigeonhole, relations, induction-lite, graphs
        // ============================================================

        // 21 Inclusion–exclusion 2 sets (counting in survey) [web:114]
        t.Add(new Template{
            id="M_SURVEY_2SETS", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int total = R(30, 121);
                int A = R(10, total-5);
                int B = R(10, total-5);
                int inter = R(0, Math.Min(A,B)+1);
                int neither = total - (A + B - inter);
                if (neither < 0) { total = A + B - inter + R(0,20); neither = total - (A+B-inter); }
                return Base(
                    "Survey counting",
                    $"In a group of {total} students, {A} like A, {B} like B, and {inter} like both. How many like neither?",
                    "Use union, then subtract from total.",
                    "Neither = total − |A∪B| and |A∪B| = A+B−both. [web:114]",
                    neither.ToString(),
                    H("Union = A+B−both", "Neither = total−union"),
                    S($"Union = {A}+{B}−{inter} = {A+B-inter}",
                      $"Neither = {total}−{A+B-inter} = {neither}"),
                    $"Neither = {neither}.",
                    TextUtil.Mistakes("Adding both twice", "Subtracting intersection from total directly"),
                    false, "None"
                );
            }
        });

        // 22 Pigeonhole basic [web:112]
        t.Add(new Template{
            id="M_PIGEONHOLE", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int holes = R(5, 16);
                int pigeons = holes + R(1, 10);
                return Base(
                    "Pigeonhole",
                    $"If {pigeons} objects are placed into {holes} boxes, what is the minimum number of objects in some box?",
                    "At least one box has to repeat.",
                    "Pigeonhole principle guarantees at least one box has ≥ ⌈pigeons/holes⌉. [web:112]",
                    ((int)Math.Ceiling((double)pigeons/holes)).ToString(),
                    H("Use ceiling: ⌈n/m⌉"),
                    S($"⌈{pigeons}/{holes}⌉ = {Math.Ceiling((double)pigeons/holes)}"),
                    $"At least one box has {Math.Ceiling((double)pigeons/holes)} objects.",
                    TextUtil.Mistakes("Using floor", "Saying 2 always"),
                    false, "None"
                );
            }
        });

        // 23 Relation properties (reflexive/symmetric/transitive) small concept
        t.Add(new Template{
            id="M_RELATION_DEF", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Equivalence relation",
                    "Which three properties define an equivalence relation?",
                    "Reflexive, symmetric, transitive.",
                    "Equivalence relations are reflexive, symmetric, and transitive.",
                    "Reflexive, symmetric, transitive",
                    H("Equivalence = RST"),
                    S("Reflexive + Symmetric + Transitive"),
                    "Reflexive, symmetric, transitive.",
                    TextUtil.Mistakes("Including antisymmetric", "Missing transitive"),
                    false, "None"
                );
            }
        });

        // 24 Simple induction statement (concept)
        t.Add(new Template{
            id="M_INDUCTION_STEPS", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Mathematical induction",
                    "What are the two main steps in a proof by induction?",
                    "Base case and inductive step.",
                    "Induction uses a base case and an inductive step (assume n, prove n+1).",
                    "Base case; Inductive step",
                    H("Prove it starts", "Prove it continues"),
                    S("1) Base case  2) Inductive step"),
                    "Base case and inductive step.",
                    TextUtil.Mistakes("Skipping base case", "Proving n+2 directly"),
                    false, "None"
                );
            }
        });

        // 25 Graph degree count question
        t.Add(new Template{
            id="M_ODD_DEGREES", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Odd degrees",
                    "True/False: In any undirected graph, the number of vertices with odd degree is even.",
                    "Odd degrees come in pairs.",
                    "Handshaking lemma implies odd-degree vertex count is even.",
                    "True",
                    H("Sum of degrees is even", "Odd degrees must come in even count"),
                    S("Sum degrees = 2E (even) ⇒ #odd-degree vertices is even."),
                    "True.",
                    TextUtil.Mistakes("Saying false", "Thinking it depends on edges"),
                    false, "None"
                );
            }
        });

        // 26–40: medium mix generator
        for (int i=26;i<=40;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type=R(0,8);
                    if (type==0)
                    {
                        // inclusion-exclusion 3 numbers divisible by a or b (in range 1..N)
                        int N=R(30,201);
                        int a=R(2,11);
                        int b=R(2,11);
                        int l = a / Gcd(a,b) * b;
                        int ca = N/a;
                        int cb = N/b;
                        int cab = N/l;
                        int ans = ca + cb - cab;
                        return Base("Divisibility count",
                            $"How many integers from 1 to {N} are divisible by {a} or {b}?",
                            "Count multiples and subtract overlap.",
                            "Use inclusion–exclusion: ⌊N/a⌋+⌊N/b⌋−⌊N/lcm(a,b)⌋. [web:114]",
                            ans.ToString(),
                            H("Inclusion–exclusion for two sets of multiples"),
                            S($"Multiples of {a}: {ca}",
                              $"Multiples of {b}: {cb}",
                              $"Overlap (lcm {l}): {cab}",
                              $"Total: {ans}"),
                            $"Answer: {ans}.",
                            TextUtil.Mistakes("Adding overlaps", "Using gcd instead of lcm"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // onto function possible? |A|>=|B|
                        int n=R(2,10), m=R(2,10);
                        string ans = (n>=m) ? "Yes" : "No";
                        return Base("Surjection possible?",
                            $"Is a surjective function possible from a set of size {n} to a set of size {m}?",
                            "Surjection must hit every target.",
                            "Surjection A→B requires |A|≥|B|.",
                            ans,
                            H("Onto means every element in codomain is hit"),
                            S($"{n} ≥ {m} ⇒ {ans}"),
                            ans + ".",
                            TextUtil.Mistakes("Reversing inequality", "Confusing with injective"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // counting bitstrings length n with exactly k ones
                        int n=R(5,13);
                        int k=R(0,n+1);
                        long ans=nCr(n,k);
                        return Base("Bitstrings",
                            $"How many bitstrings of length {n} have exactly {k} ones?",
                            "Choose positions of the ones.",
                            "Choose k positions out of n ⇒ C(n,k).",
                            ans.ToString(),
                            H("Pick k places for 1s"),
                            S($"C({n},{k}) = {ans}"),
                            $"Answer: {ans}.",
                            TextUtil.Mistakes("Using permutations", "Using 2^n"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // recurrence compute a_n
                        int a1=R(1,8), a2=R(1,8);
                        int n=R(3,8);
                        // Fibonacci-like: a_n=a_{n-1}+a_{n-2}
                        int p=a1, q=a2, cur=q;
                        for (int j=3;j<=n;j++){ cur=p+q; p=q; q=cur; }
                        return Base("Recurrence value",
                            $"Given a₁={a1}, a₂={a2}, and aₙ=aₙ₋₁+aₙ₋₂, find a_{n}.",
                            "Compute step by step.",
                            "Use recurrence repeatedly.",
                            cur.ToString(),
                            H("Build terms until n"),
                            S($"a₃={a1}+{a2}={a1+a2}", $"Continue until a_{n}={cur}"),
                            $"a_{n} = {cur}.",
                            TextUtil.Mistakes("Using multiplication", "Off-by-one index"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // simple path count in complete graph K_n from a to b length 1
                        int n=R(4,11);
                        return Base("Adjacent vertices in K_n",
                            $"In K_{n}, how many vertices are adjacent to a given vertex?",
                            "Connected to everyone else.",
                            "In complete graph, each vertex connects to all other n−1 vertices.",
                            (n-1).ToString(),
                            H("Degree in K_n is n−1"),
                            S($"Adjacent vertices = {n}-1 = {n-1}"),
                            $"{n-1}.",
                            TextUtil.Mistakes("Answering n", "Answering n/2"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        // logical equivalence check: p->q ≡ ¬p∨q
                        return Base("Implication form",
                            "Fill in: (p → q) is equivalent to ____.",
                            "Replace implication.",
                            "Implication equivalence: p→q ≡ ¬p ∨ q.",
                            "(¬p ∨ q)",
                            H("p→q ≡ ¬p∨q"),
                            S("p→q ≡ ¬p∨q"),
                            "Answer: (¬p ∨ q).",
                            TextUtil.Mistakes("Writing p∨q", "Writing ¬q∨p"),
                            false,"None");
                    }
                    if (type==6)
                    {
                        // simple adjacency matrix size
                        int n=R(3,13);
                        return Base("Adjacency matrix size",
                            $"A simple graph has {n} vertices. What is the size of its adjacency matrix?",
                            "n by n.",
                            "Adjacency matrix is n×n.",
                            $"{n}×{n}",
                            H("One row/col per vertex"),
                            S($"Size = {n}×{n}"),
                            $"{n}×{n}.",
                            TextUtil.Mistakes("Using edges count", "Using n×(n−1)"),
                            false,"None");
                    }
                    else
                    {
                        // pigeonhole: birthdays months
                        int people=R(13,40);
                        return Base("Pigeonhole (months)",
                            $"With {people} people, must two share a birth month?",
                            "12 months only.",
                            "If people > 12, pigeonhole implies at least two share a month. [web:112]",
                            people>12 ? "Yes" : "Not guaranteed",
                            H("12 months are the pigeonholes"),
                            S(people>12 ? $"{people}>12 ⇒ yes." : $"{people}≤12 ⇒ not guaranteed."),
                            people>12 ? "Yes." : "Not guaranteed.",
                            TextUtil.Mistakes("Saying always yes", "Forgetting 'must' condition"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): stronger inclusion–exclusion, generalized pigeonhole, graph properties, proof patterns
        // ============================================================

        // 41 Inclusion–exclusion 3 sets size [web:114][web:111]
        t.Add(new Template{
            id="H_INEX_3SETS", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int A=R(10,51), B=R(10,51), C=R(10,51);
                int AB=R(0,Math.Min(A,B)+1);
                int AC=R(0,Math.Min(A,C)+1);
                int BC=R(0,Math.Min(B,C)+1);
                int ABC=R(0,Math.Min(AB,Math.Min(AC,BC))+1);
                int union = A+B+C - AB - AC - BC + ABC;
                return Base(
                    "Inclusion–exclusion (3 sets)",
                    $"Given |A|={A},|B|={B},|C|={C}, |A∩B|={AB},|A∩C|={AC},|B∩C|={BC}, |A∩B∩C|={ABC}, find |A∪B∪C|.",
                    "Add singles, subtract pairs, add triple.",
                    "3-set inclusion–exclusion adds triple overlap back. [web:111]",
                    union.ToString(),
                    H("|A∪B∪C|=A+B+C−AB−AC−BC+ABC"),
                    S($"{A}+{B}+{C} − {AB} − {AC} − {BC} + {ABC} = {union}"),
                    $"|A∪B∪C| = {union}.",
                    TextUtil.Mistakes("Forgetting +ABC", "Subtracting ABC instead of adding"),
                    false, "None"
                );
            }
        });

        // 42 Generalized pigeonhole: ceil(n/m) [web:112]
        t.Add(new Template{
            id="H_PIGEONHOLE_GENERAL", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int boxes=R(3,13);
                int k=R(2,6);
                int objects = boxes*k + R(1, boxes); // > k*boxes
                return Base(
                    "Generalized pigeonhole",
                    $"What is the smallest number of objects needed to guarantee some box has at least {k+1} objects if there are {boxes} boxes?",
                    "Need more than k in each box.",
                    "Generalized pigeonhole: to force ≥(k+1) in some box, need k·boxes + 1 objects. [web:112]",
                    (boxes*k + 1).ToString(),
                    H("Guarantee ≥k+1 ⇒ k·boxes + 1"),
                    S($"{k}·{boxes}+1 = {boxes*k+1}"),
                    $"{boxes*k+1}.",
                    TextUtil.Mistakes("Answering k·boxes", "Using ceiling formula wrong"),
                    false, "None"
                );
            }
        });

        // 43 Euler trail condition (concept)
        t.Add(new Template{
            id="H_EULER_TRAIL_CONCEPT", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Euler trail",
                    "In an undirected connected graph, when does an Euler trail (uses every edge exactly once) exist?",
                    "0 or 2 odd-degree vertices.",
                    "Euler trail exists iff exactly 0 or 2 vertices have odd degree.",
                    "0 or 2 odd-degree vertices",
                    H("Euler trail condition"),
                    S("0 odd degrees ⇒ Euler circuit; 2 odd degrees ⇒ Euler trail."),
                    "0 or 2 odd-degree vertices.",
                    TextUtil.Mistakes("Saying any graph has one", "Mixing with Hamilton path"),
                    false, "None"
                );
            }
        });

        // 44 Hamilton path concept (no simple criterion)
        t.Add(new Template{
            id="H_HAMILTON_NOTE", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Hamilton path",
                    "True/False: There is a simple degree-based test that always decides if a graph has a Hamiltonian cycle.",
                    "It’s hard in general.",
                    "Hamiltonian cycle decision has no single simple always-working test taught at basics; it is computationally hard in general.",
                    "False",
                    H("Hamilton problems are harder than Euler"),
                    S("There are sufficient conditions (like Dirac/Ore), but no universal simple test."),
                    "False.",
                    TextUtil.Mistakes("Confusing with Euler criteria", "Thinking degree sum always works"),
                    false, "None"
                );
            }
        });

        // 45–50: hard mixed
        for (int i=45;i<=50;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"H_MISC_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type=R(0,5);
                    if (type==0)
                    {
                        // count onto functions using inclusion-exclusion (small)
                        int n=R(3,6);
                        int m=R(2,Math.Min(4,n)+1);
                        // onto count: m^n - C(m,1)(m-1)^n + C(m,2)(m-2)^n - ...
                        long total=0;
                        for (int k=0;k<=m;k++)
                        {
                            long term = nCr(m,k) * (long)Math.Pow(m-k, n);
                            total += (k%2==0) ? term : -term;
                        }
                        return Base("Onto functions count",
                            $"How many surjective (onto) functions exist from an n-set to an m-set, with n={n}, m={m}?",
                            "Use inclusion–exclusion on missing targets.",
                            "Onto count uses inclusion–exclusion over excluded codomain elements. [web:114]",
                            total.ToString(),
                            H("Onto = total functions − those missing ≥1 value"),
                            S($"Answer (by inclusion–exclusion) = {total}"),
                            $"Number of onto functions = {total}.",
                            TextUtil.Mistakes("Using m^n only", "Forgetting alternating signs"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // tautology check on simple identity
                        return Base("Tautology",
                            "Is (p ∨ ¬p) a tautology?",
                            "Always true.",
                            "Law of excluded middle: p ∨ ¬p is always true.",
                            "Yes",
                            H("Try p=true and p=false"),
                            S("If p=true ⇒ true; if p=false ⇒ ¬p true ⇒ true."),
                            "Yes, it is a tautology.",
                            TextUtil.Mistakes("Saying depends on p", "Confusing with p∧¬p"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // contradiction
                        return Base("Contradiction",
                            "Is (p ∧ ¬p) a contradiction?",
                            "Can't be true.",
                            "p and not p cannot both be true.",
                            "Yes",
                            H("p and ¬p cannot hold together"),
                            S("For p=true ⇒ ¬p false, for p=false ⇒ p false."),
                            "Yes, it is a contradiction.",
                            TextUtil.Mistakes("Calling it tautology", "Mixing ∧ and ∨"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // bijection possible sizes equal
                        int n=R(2,10), m=R(2,10);
                        string ans=(n==m)?"Yes":"No";
                        return Base("Bijection possible?",
                            $"Is a bijection possible between a set of size {n} and a set of size {m}?",
                            "Bijection needs same size.",
                            "Finite sets have a bijection iff they have equal size.",
                            ans,
                            H("Bijection ⇔ same number of elements"),
                            S($"{n} {(n==m?"=":"≠")} {m} ⇒ {ans}"),
                            ans+".",
                            TextUtil.Mistakes("Saying yes when n<m", "Confusing with injection"),
                            false,"None");
                    }
                    else
                    {
                        // graph edges in bipartite complete K_{a,b}
                        int a=R(2,10), b=R(2,10);
                        int edges=a*b;
                        return Base("Complete bipartite edges",
                            $"How many edges are in the complete bipartite graph K_{{{a},{b}}}?",
                            "Every left vertex connects to every right vertex.",
                            "K_{a,b} has a·b edges.",
                            edges.ToString(),
                            H("Multiply part sizes"),
                            S($"{a}×{b}={edges}"),
                            $"Edges = {edges}.",
                            TextUtil.Mistakes("Using a+b", "Dividing by 2"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }

    // local gcd for the divisibility-count template
    static int Gcd(int a, int b)
    {
        a=Math.Abs(a); b=Math.Abs(b);
        while (b!=0){ int t=a%b; a=b; b=t; }
        return a==0?0:a;
    }
}
