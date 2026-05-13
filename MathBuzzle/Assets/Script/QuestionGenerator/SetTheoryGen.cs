using System;
using System.Collections.Generic;
using Script;

public class SetTheoryGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public SetTheoryGen() : this(QuestionDifficulty.Easy) { }
    public SetTheoryGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive); // int max exclusive [web:3]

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
        bool needsDiagram=false, string diagramHint="None")
    {
        return new MathQuestion
        {
            topic = "Set Theory",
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

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    // ---------- Set helpers (small finite sets) ----------
    static HashSet<int> RandSet(int minVal, int maxVal, int size)
    {
        var s = new HashSet<int>();
        while (s.Count < size)
            s.Add(R(minVal, maxVal + 1));
        return s;
    }

    static string SetToString(HashSet<int> s)
    {
        var list = new List<int>(s);
        list.Sort();
        string outp = "{";
        for (int i=0;i<list.Count;i++)
        {
            if (i>0) outp += ",";
            outp += list[i];
        }
        outp += "}";
        return outp;
    }

    static HashSet<int> Union(HashSet<int> A, HashSet<int> B)
    {
        var u = new HashSet<int>(A);
        u.UnionWith(B);
        return u;
    }
    static HashSet<int> Inter(HashSet<int> A, HashSet<int> B)
    {
        var u = new HashSet<int>(A);
        u.IntersectWith(B);
        return u;
    }
    static HashSet<int> Diff(HashSet<int> A, HashSet<int> B)
    {
        var u = new HashSet<int>(A);
        u.ExceptWith(B);
        return u;
    }
    static HashSet<int> Comp(HashSet<int> U, HashSet<int> A)
    {
        var u = new HashSet<int>(U);
        u.ExceptWith(A);
        return u;
    }

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): compute union/intersection/difference/complement, subset checks, power set size
        // ============================================================

        // 1 Union compute [web:151]
        t.Add(new Template{
            id="E_UNION", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                var A = RandSet(1, 12, R(3,6));
                var B = RandSet(1, 12, R(3,6));
                var U = Union(A,B);
                return Base(
                    "Union",
                    $"Let A={SetToString(A)} and B={SetToString(B)}. Find A ∪ B.",
                    "Union combines all elements from both sets.",
                    "Union contains elements in A or in B. [web:151]",
                    SetToString(U),
                    H("Union = in A OR in B"),
                    S("Combine elements and remove duplicates."),
                    $"A ∪ B = {SetToString(U)}.",
                    TextUtil.Mistakes("Keeping duplicates", "Taking only common elements (intersection)"),
                    false, "None"
                );
            }
        });

        // 2 Intersection compute [web:151]
        t.Add(new Template{
            id="E_INTERSECTION", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                var A = RandSet(1, 12, R(3,6));
                var B = RandSet(1, 12, R(3,6));
                var I = Inter(A,B);
                return Base(
                    "Intersection",
                    $"Let A={SetToString(A)} and B={SetToString(B)}. Find A ∩ B.",
                    "Intersection = common elements.",
                    "Intersection contains elements in both A and B. [web:151]",
                    SetToString(I),
                    H("Intersection = in A AND in B"),
                    S("Pick only elements that appear in both sets."),
                    $"A ∩ B = {SetToString(I)}.",
                    TextUtil.Mistakes("Taking union", "Missing shared elements"),
                    false, "None"
                );
            }
        });

        // 3 Difference compute
        t.Add(new Template{
            id="E_DIFFERENCE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                var A = RandSet(1, 12, R(4,7));
                var B = RandSet(1, 12, R(3,6));
                var D = Diff(A,B);
                return Base(
                    "Difference",
                    $"Let A={SetToString(A)} and B={SetToString(B)}. Find A \\ B.",
                    "Elements in A but not in B.",
                    "Set difference keeps items from A that are not in B.",
                    SetToString(D),
                    H("A\\B = in A AND not in B"),
                    S("Remove from A any element that is also in B."),
                    $"A \\ B = {SetToString(D)}.",
                    TextUtil.Mistakes("Doing B\\A", "Taking intersection"),
                    false, "None"
                );
            }
        });

        // 4 Complement compute (finite universe)
        t.Add(new Template{
            id="E_COMPLEMENT", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                var U = RandSet(1, 15, 10);
                var A = new HashSet<int>();
                foreach (var x in U) if (R(0,2)==0) A.Add(x);
                if (A.Count==0) { foreach (var x in U) { A.Add(x); break; } }
                var C = Comp(U,A);
                return Base(
                    "Complement",
                    $"Universe U={SetToString(U)}. Let A={SetToString(A)}. Find Aᶜ (complement in U).",
                    "Everything in U but not in A.",
                    "Complement depends on the chosen universe U. [web:151]",
                    SetToString(C),
                    H("Aᶜ = U \\ A"),
                    S("Remove elements of A from U."),
                    $"Aᶜ = {SetToString(C)}.",
                    TextUtil.Mistakes("Using wrong universe", "Answering empty set always"),
                    false, "None"
                );
            }
        });

        // 5 Subset check
        t.Add(new Template{
            id="E_SUBSET_CHECK", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                var B = RandSet(1, 12, R(4,7));
                var A = new HashSet<int>();
                foreach (var x in B) if (R(0,2)==0) A.Add(x);
                if (A.Count==0) { foreach (var x in B) { A.Add(x); break; } }
                return Base(
                    "Subset",
                    $"Let A={SetToString(A)} and B={SetToString(B)}. Is A ⊆ B?",
                    "Check every element of A is in B.",
                    "A ⊆ B means every element of A is also in B.",
                    "Yes",
                    H("Subset means 'all A inside B'"),
                    S("All elements of A were chosen from B ⇒ A ⊆ B."),
                    "Yes.",
                    TextUtil.Mistakes("Thinking subset must be smaller", "Confusing ⊆ with ⊂"),
                    false, "None"
                );
            }
        });

        // 6 Proper subset check
        t.Add(new Template{
            id="E_PROPER_SUBSET", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                var B = RandSet(1, 12, R(4,7));
                var A = new HashSet<int>(B);
                // remove one element to make proper subset
                foreach (var x in B) { A.Remove(x); break; }
                return Base(
                    "Proper subset",
                    $"Let A={SetToString(A)} and B={SetToString(B)}. Is A a proper subset of B (A ⊂ B)?",
                    "Proper subset means subset but not equal.",
                    "A ⊂ B means A ⊆ B and A ≠ B.",
                    "Yes",
                    H("Proper subset means strictly smaller"),
                    S("A is B with one element removed ⇒ A ⊂ B."),
                    "Yes.",
                    TextUtil.Mistakes("Confusing ⊂ with ⊆", "Saying no because A is subset"),
                    false, "None"
                );
            }
        });

        // 7 Power set size [web:156]
        t.Add(new Template{
            id="E_POWERSET_SIZE", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int n = R(0, 11);
                int ans = 1 << n;
                return Base(
                    "Power set size",
                    $"If a finite set S has |S|={n}, find |P(S)|.",
                    "Each element is in or out of a subset.",
                    "A set with n elements has 2^n subsets, so |P(S)|=2^n. [web:156]",
                    ans.ToString(),
                    H("|P(S)| = 2^n"),
                    S($"2^{n} = {ans}"),
                    $"|P(S)| = {ans}.",
                    TextUtil.Mistakes("Answering n!", "Answering n^2"),
                    false, "None"
                );
            }
        });

        // 8 Empty set subset
        t.Add(new Template{
            id="E_EMPTY_SUBSET", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Empty set",
                    "True/False: ∅ ⊆ A for every set A.",
                    "Empty set has no counterexample elements.",
                    "The empty set is a subset of every set.",
                    "True",
                    H("Subset means: every element of ∅ is in A (vacuously true)"),
                    S("∅ has no elements, so it cannot violate subset condition."),
                    "True.",
                    TextUtil.Mistakes("Saying false when A is empty", "Thinking ∅ has an element"),
                    false, "None"
                );
            }
        });

        // 9–20 easy mixed computations
        for (int i=9;i<=20;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"E_MISC_{idn}", minDiff=QuestionDifficulty.Easy, weight=2,
                build=()=>{
                    int type=R(0,6);
                    var A = RandSet(1, 12, R(3,6));
                    var B = RandSet(1, 12, R(3,6));
                    if (type==0)
                    {
                        var ans = Diff(Union(A,B), Inter(A,B)); // symmetric difference
                        return Base("Symmetric difference",
                            $"Let A={SetToString(A)}, B={SetToString(B)}. Compute (A\\B) ∪ (B\\A).",
                            "Elements in exactly one set.",
                            "Symmetric difference = elements in A or B but not both.",
                            SetToString(ans),
                            H("Remove the intersection from the union"),
                            S("Compute A\\B and B\\A, then union them."),
                            $"Answer: {SetToString(ans)}.",
                            TextUtil.Mistakes("Keeping common elements", "Taking union only"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        var ans = Union(A, Inter(A,B)); // absorption A ∪ (A∩B)=A
                        return Base("Absorption",
                            $"Let A={SetToString(A)}, B={SetToString(B)}. Compute A ∪ (A ∩ B).",
                            "Absorption gives A.",
                            "Absorption law: A ∪ (A ∩ B) = A.",
                            SetToString(A),
                            H("A absorbs A∩B"),
                            S("Any element in A∩B is already in A, so union is just A."),
                            $"Answer: {SetToString(A)}.",
                            TextUtil.Mistakes("Answering A∩B", "Adding extra elements"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        var ans = Inter(A, Union(A,B)); // absorption A ∩ (A∪B)=A
                        return Base("Absorption",
                            $"Let A={SetToString(A)}, B={SetToString(B)}. Compute A ∩ (A ∪ B).",
                            "Absorption gives A.",
                            "Absorption law: A ∩ (A ∪ B) = A.",
                            SetToString(A),
                            H("A absorbs A∪B"),
                            S("Any element in A is in A∪B, so intersection returns A."),
                            $"Answer: {SetToString(A)}.",
                            TextUtil.Mistakes("Answering A∪B", "Answering B"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        var ans = Inter(A,B);
                        return Base("Subset from intersection",
                            $"Let A={SetToString(A)}, B={SetToString(B)}. True/False: A ∩ B ⊆ A.",
                            "Intersection can't add new elements.",
                            "Intersection contains only elements from A and B, so it's always a subset of A.",
                            "True",
                            H("A∩B elements must be in A"),
                            S("Every element of A∩B is in A by definition."),
                            "True.",
                            TextUtil.Mistakes("Saying depends on A,B", "Confusing with union"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        return Base("De Morgan (sets)",
                            "Fill in: (A ∪ B)ᶜ = ____.",
                            "Complement of union becomes intersection of complements.",
                            "De Morgan’s law: (A ∪ B)ᶜ = Aᶜ ∩ Bᶜ. [web:152]",
                            "Aᶜ ∩ Bᶜ",
                            H("Switch ∪ to ∩ and complement each set"),
                            S("(A ∪ B)ᶜ = Aᶜ ∩ Bᶜ"),
                            "Answer: Aᶜ ∩ Bᶜ.",
                            TextUtil.Mistakes("Writing Aᶜ ∪ Bᶜ", "Forgetting complements"),
                            false,"None");
                    }
                    else
                    {
                        return Base("De Morgan (sets)",
                            "Fill in: (A ∩ B)ᶜ = ____.",
                            "Complement of intersection becomes union of complements.",
                            "De Morgan’s law: (A ∩ B)ᶜ = Aᶜ ∪ Bᶜ. [web:152]",
                            "Aᶜ ∪ Bᶜ",
                            H("Switch ∩ to ∪ and complement each set"),
                            S("(A ∩ B)ᶜ = Aᶜ ∪ Bᶜ"),
                            "Answer: Aᶜ ∪ Bᶜ.",
                            TextUtil.Mistakes("Writing Aᶜ ∩ Bᶜ", "Dropping complements"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): counting with inclusion–exclusion, Venn problems, identities
        // ============================================================

        // 21 Inclusion–exclusion 2 sets cardinalities [web:114]
        t.Add(new Template{
            id="M_INEX_2", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int A = R(10, 61);
                int B = R(10, 61);
                int inter = R(0, Math.Min(A,B)+1);
                int union = A + B - inter;
                return Base(
                    "Inclusion–exclusion",
                    $"If |A|={A}, |B|={B}, |A∩B|={inter}, find |A∪B|.",
                    "Add and subtract overlap.",
                    "Use |A∪B|=|A|+|B|−|A∩B|. [web:114]",
                    union.ToString(),
                    H("|A∪B|=|A|+|B|−|A∩B|"),
                    S($"{A}+{B}−{inter}={union}"),
                    $"|A∪B|={union}.",
                    TextUtil.Mistakes("Adding intersection", "Forgetting overlap"),
                    false, "None"
                );
            }
        });

        // 22 Survey: neither
        t.Add(new Template{
            id="M_SURVEY_NEITHER", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int total = R(40, 151);
                int A = R(10, total-10);
                int B = R(10, total-10);
                int inter = R(0, Math.Min(A,B)+1);
                int union = A + B - inter;
                int neither = total - union;
                if (neither < 0) { total = union + R(0,30); neither = total - union; }
                return Base(
                    "Venn counting",
                    $"In a group of {total} people, |A|={A}, |B|={B}, and |A∩B|={inter}. How many are in neither A nor B?",
                    "Neither = total − union.",
                    "Compute |A∪B| then subtract from total. [web:114]",
                    neither.ToString(),
                    H("Union first", "Neither = total − union"),
                    S($"|A∪B|={A}+{B}−{inter}={union}", $"{total}−{union}={neither}"),
                    $"Neither = {neither}.",
                    TextUtil.Mistakes("Subtracting intersection from total", "Adding intersection twice"),
                    false, "None"
                );
            }
        });

        // 23–40: medium mixed (3-set IE formula (concept), subset counts, partitions light)
        for (int i=23;i<=40;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type=R(0,7);
                    if (type==0)
                    {
                        // 3-set inclusion–exclusion formula (symbolic) [web:114]
                        return Base("Inclusion–exclusion (3 sets)",
                            "Fill in: |A∪B∪C| = |A|+|B|+|C| − (____) + |A∩B∩C|.",
                            "Subtract pairwise intersections.",
                            "3-set inclusion–exclusion subtracts pairwise intersections then adds triple overlap. [web:114]",
                            "|A∩B|+|A∩C|+|B∩C|",
                            H("Subtract all pairwise overlaps"),
                            S("|A∪B∪C| = A+B+C − (AB+AC+BC) + ABC"),
                            "Answer: |A∩B|+|A∩C|+|B∩C|.",
                            TextUtil.Mistakes("Adding pairwise intersections", "Forgetting ABC term"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        int n=R(1,11);
                        int proper = (1<<n) - 1; // all subsets except the set itself
                        return Base("Proper subsets count",
                            $"A set has {n} elements. How many proper subsets does it have?",
                            "All subsets except itself.",
                            "Total subsets are 2^n; proper subsets exclude the set itself. [web:156]",
                            proper.ToString(),
                            H("Proper subsets = 2^n − 1"),
                            S($"2^{n} − 1 = {(1<<n)} − 1 = {proper}"),
                            $"{proper}.",
                            TextUtil.Mistakes("Answering 2^n", "Subtracting 2 instead of 1"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        int n=R(3,12);
                        int k=R(0,n+1);
                        long ans=nCr(n,k);
                        return Base("k-subsets",
                            $"How many subsets of size {k} does an n-element set have when n={n}?",
                            "Choose k elements.",
                            "Number of k-subsets is C(n,k).",
                            ans.ToString(),
                            H("Choose k from n"),
                            S($"C({n},{k}) = {ans}"),
                            $"{ans}.",
                            TextUtil.Mistakes("Using permutations", "Using 2^n"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // distributive law compute on concrete sets
                        var A=RandSet(1,12,R(3,6));
                        var B=RandSet(1,12,R(3,6));
                        var C=RandSet(1,12,R(3,6));
                        var left = Inter(A, Union(B,C));
                        return Base("Distributive (compute)",
                            $"Let A={SetToString(A)}, B={SetToString(B)}, C={SetToString(C)}. Compute A ∩ (B ∪ C).",
                            "Union inside then intersect.",
                            "Use operations in order (or distributive law).",
                            SetToString(left),
                            H("Compute B∪C, then intersect with A"),
                            S($"B∪C = {SetToString(Union(B,C))}", $"A∩(B∪C) = {SetToString(left)}"),
                            $"Answer: {SetToString(left)}.",
                            TextUtil.Mistakes("Doing (A∩B)∪C", "Mixing ∩ and ∪"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // set identity: A\B = A ∩ B^c
                        return Base("Difference identity",
                            "Fill in: A \\ B = A ∩ ____.",
                            "Complement of B.",
                            "Difference equals intersection with complement: A\\B = A ∩ Bᶜ.",
                            "Bᶜ",
                            H("Remove B by intersecting with not-B"),
                            S("A\\B keeps elements in A but not in B ⇒ A ∩ Bᶜ."),
                            "Answer: Bᶜ.",
                            TextUtil.Mistakes("Writing Aᶜ", "Writing B"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        // cardinality bound
                        int a=R(5,40), b=R(5,40);
                        int min = Math.Max(a,b);
                        int max = a+b;
                        return Base("Union bound",
                            $"If |A|={a} and |B|={b}, what are possible values of |A∪B|? (give min and max)",
                            "Min when one contains other; max when disjoint.",
                            "|A∪B| ranges from max(|A|,|B|) to |A|+|B|.",
                            $"min={min}, max={max}",
                            H("Min: overlap as much as possible", "Max: no overlap"),
                            S($"min = max({a},{b}) = {min}", $"max = {a}+{b} = {max}"),
                            $"min={min}, max={max}.",
                            TextUtil.Mistakes("Min=a+b", "Max=max(a,b)"),
                            false,"None");
                    }
                    else
                    {
                        // universal set identity: A ∪ A^c = U
                        return Base("Complement law",
                            "Fill in: A ∪ Aᶜ = ____.",
                            "Everything in the universe.",
                            "A union its complement equals the universe.",
                            "U",
                            H("A and not-A cover everything"),
                            S("Every element is either in A or not in A."),
                            "Answer: U.",
                            TextUtil.Mistakes("Writing ∅", "Writing A"),
                            false,"None");
                    }
                }
            });
        }
        static long nCr(int n, int r)
        {
            if (r < 0 || r > n) return 0;
            r = Math.Min(r, n - r);

            long num = 1;
            long den = 1;

            for (int i = 1; i <= r; i++)
            {
                num *= (n - (r - i));
                den *= i;
            }
            return num / den;
        }
        // ============================================================
        // HARD (41..50): 3-set inclusion–exclusion numeric, prove-like identities (still short), set builder
        // ============================================================

        // 41 Numeric 3-set inclusion–exclusion [web:114]
        t.Add(new Template{
            id="H_INEX_3_NUM", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int A=R(20,71), B=R(20,71), C=R(20,71);
                int AB=R(0, Math.Min(A,B)/2 + 1);
                int AC=R(0, Math.Min(A,C)/2 + 1);
                int BC=R(0, Math.Min(B,C)/2 + 1);
                int ABC=R(0, Math.Min(AB, Math.Min(AC,BC)) + 1);
                int union = A+B+C - AB - AC - BC + ABC;
                return Base(
                    "Inclusion–exclusion (3 sets)",
                    $"Given |A|={A}, |B|={B}, |C|={C}, |A∩B|={AB}, |A∩C|={AC}, |B∩C|={BC}, |A∩B∩C|={ABC}, find |A∪B∪C|.",
                    "Add singles, subtract pairs, add triple.",
                    "Use 3-set inclusion–exclusion. [web:114]",
                    union.ToString(),
                    H("|A∪B∪C| = A+B+C − (AB+AC+BC) + ABC"),
                    S($"{A}+{B}+{C} − ({AB}+{AC}+{BC}) + {ABC} = {union}"),
                    $"|A∪B∪C| = {union}.",
                    TextUtil.Mistakes("Subtracting ABC", "Forgetting one pair term"),
                    false, "None"
                );
            }
        });

        // 42 Prove identity by element method (prompt-style)
        t.Add(new Template{
            id="H_PROVE_DEMORGAN", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Prove De Morgan",
                    "Which method is standard to prove (A ∪ B)ᶜ = Aᶜ ∩ Bᶜ?",
                    "Use element-chasing (membership) proof.",
                    "A common proof uses x∈(A∪B)ᶜ ⇔ x∉A∪B ⇔ (x∉A and x∉B) ⇔ x∈Aᶜ∩Bᶜ. [web:152]",
                    "Element (membership) proof",
                    H("Start with arbitrary x", "Rewrite membership step-by-step"),
                    S("Show both directions using x∈... ⇔ ..."),
                    "Use an element (membership) proof.",
                    TextUtil.Mistakes("Only checking one direction", "Using examples only"),
                    false, "None"
                );
            }
        });

        // 43–50 hard mixed
        for (int i=43;i<=50;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"H_MISC_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type=R(0,5);
                    if (type==0)
                    {
                        // symmetric difference size formula: |A△B|=|A|+|B|-2|A∩B|
                        int A=R(10,61), B=R(10,61), I=R(0, Math.Min(A,B)+1);
                        int ans = A + B - 2*I;
                        return Base("Symmetric difference size",
                            $"If |A|={A}, |B|={B}, |A∩B|={I}, find |A △ B|.",
                            "Count only elements in exactly one set.",
                            "A△B = (A\\B)∪(B\\A) and |A△B|=|A|+|B|−2|A∩B|.",
                            ans.ToString(),
                            H("Remove the overlap twice"),
                            S($"{A}+{B}−2·{I} = {ans}"),
                            $"|A△B|={ans}.",
                            TextUtil.Mistakes("Using A+B−I", "Using 2^n"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // show (A\B) ∩ B = ∅
                        return Base("Disjointness",
                            "True/False: (A \\ B) ∩ B = ∅.",
                            "Elements in A\\B are not in B.",
                            "By definition, A\\B contains elements not in B, so intersection with B is empty.",
                            "True",
                            H("A\\B means 'not in B'"),
                            S("No element can be both in B and not in B."),
                            "True.",
                            TextUtil.Mistakes("Saying false", "Confusing with A∩B"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // subset relation from union: A⊆A∪B
                        return Base("Subset with union",
                            "True/False: A ⊆ (A ∪ B).",
                            "Union contains all of A.",
                            "Union includes everything in A, so A⊆A∪B.",
                            "True",
                            H("Union contains A"),
                            S("If x∈A then x∈A∪B."),
                            "True.",
                            TextUtil.Mistakes("Saying depends on B", "Mixing with intersection"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // intersection subset: A∩B ⊆ A
                        return Base("Subset with intersection",
                            "True/False: (A ∩ B) ⊆ A.",
                            "Intersection can't introduce new elements.",
                            "Every element of A∩B is in A by definition.",
                            "True",
                            H("A∩B elements must be in A"),
                            S("If x∈A∩B then x∈A."),
                            "True.",
                            TextUtil.Mistakes("Saying false", "Confusing with A⊆A∩B"),
                            false,"None");
                    }
                    else
                    {
                        // cardinality of complement in finite universe: |A^c|=|U|-|A|
                        int U=R(20,101);
                        int A=R(0,U+1);
                        return Base("Complement cardinality",
                            $"If |U|={U} and |A|={A}, find |Aᶜ|.",
                            "Subtract from universe size.",
                            "In a finite universe, |Aᶜ|=|U|−|A|.",
                            (U-A).ToString(),
                            H("|Aᶜ|=|U|−|A|"),
                            S($"{U}−{A}={U-A}"),
                            $"|Aᶜ|={U-A}.",
                            TextUtil.Mistakes("Adding", "Using wrong U"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }
}
