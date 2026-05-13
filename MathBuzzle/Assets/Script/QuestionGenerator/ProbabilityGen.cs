using System;
using System.Collections.Generic;
using Script;

public class ProbabilityGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public ProbabilityGen() : this(QuestionDifficulty.Easy) { }
    public ProbabilityGen(QuestionDifficulty diff) { _diff = diff; }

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
            topic = "Probability",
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

    // ---------- Math helpers ----------
    static long Fact(int n) { long r = 1; for (int i = 2; i <= n; i++) r *= i; return r; }

    static long nPr(int n, int r) => Fact(n) / Fact(n - r);
    static long nCr(int n, int r)
    {
        r = Math.Min(r, n - r);
        long num = 1, den = 1;
        for (int i = 1; i <= r; i++)
        {
            num *= (n - (r - i));
            den *= i;
        }
        return num / den;
    }

    static double BinomP(int n, int k, double p) => nCr(n, k) * Math.Pow(p, k) * Math.Pow(1 - p, n - k);

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): basic probability, complements, simple events
        // ============================================================

        // 1
        t.Add(new Template {
            id="E_DIE_SINGLE", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int face = R(1,7);
                return Base(
                    "Die probability",
                    $"A fair die is rolled. Find P(rolling a {face}).",
                    $"What's the chance of rolling {face}?",
                    "One favorable outcome out of 6.",
                    "1/6",
                    H("Probability = favorable/total", "Fair die has 6 equally likely outcomes"),
                    S("Favorable=1, total=6 ⇒ 1/6"),
                    "P = 1/6.",
                    TextUtil.Mistakes("Answering 1/5", "Thinking 0 is included"),
                    false, "None"
                );
            }
        });

        // 2
        t.Add(new Template {
            id="E_DIE_EVEN", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                return Base(
                    "Even on die",
                    "A fair die is rolled. Find P(even).",
                    "Even results: 2,4,6.",
                    "Count favorable outcomes (3 out of 6).",
                    "1/2",
                    H("Even outcomes are {2,4,6}"),
                    S("P(even)=3/6=1/2"),
                    "P = 1/2.",
                    TextUtil.Mistakes("Answering 3/5", "Counting 1 as even"),
                    false, "None"
                );
            }
        });

        // 3
        t.Add(new Template {
            id="E_COIN_HEAD", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Coin probability",
                    "Flip a fair coin once. Find P(heads).",
                    "Heads or tails are equally likely.",
                    "1 favorable out of 2.",
                    "1/2",
                    H("Fair coin has 2 equally likely outcomes"),
                    S("P(H)=1/2"),
                    "P = 1/2.",
                    TextUtil.Mistakes("Answering 1/1", "Thinking heads is more likely"),
                    false, "None"
                );
            }
        });

        // 4
        t.Add(new Template {
            id="E_TWO_COIN_EXACTLY_ONE_HEAD", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Two coins",
                    "Flip a fair coin twice. Find P(exactly one head).",
                    "Outcomes: HH, HT, TH, TT.",
                    "Exactly one head: HT or TH (2 out of 4).",
                    "1/2",
                    H("List outcomes: HH, HT, TH, TT"),
                    S("Favorable=2, total=4 ⇒ 2/4=1/2"),
                    "P = 1/2.",
                    TextUtil.Mistakes("Answering 1/4", "Counting HH"),
                    false, "None"
                );
            }
        });

        // 5 Complement rule [web:62][web:63]
        t.Add(new Template {
            id="E_COMPLEMENT", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                double p = Math.Round(RD(0.1,0.9), 2);
                double q = Math.Round(1-p, 2);
                return Base(
                    "Complement",
                    $"If P(A)={Fmt(p)}, find P(Aᶜ).",
                    "Probability of NOT A.",
                    "Complement rule: P(Aᶜ)=1−P(A). [web:63]",
                    Fmt(q),
                    H("P(Aᶜ)=1−P(A)"),
                    S($"1 − {Fmt(p)} = {Fmt(q)}"),
                    $"P(Aᶜ) = {Fmt(q)}.",
                    TextUtil.Mistakes("Adding instead of subtracting", "Answering P(A) again"),
                    false, "None"
                );
            }
        });

        // 6 Sum of probabilities equals 1
        t.Add(new Template {
            id="E_SUM_TO_ONE", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                double p1 = Math.Round(RD(0.1,0.6),2);
                double p2 = Math.Round(RD(0.1,0.6),2);
                double p3 = Math.Round(1 - p1 - p2, 2);
                if (p3 <= 0) { p1 = 0.3; p2 = 0.4; p3 = 0.3; }
                return Base(
                    "Probabilities sum",
                    $"Three outcomes have probabilities {Fmt(p1)}, {Fmt(p2)}, and p. Find p.",
                    "All outcomes must add to 1.",
                    "Total probability is 1.",
                    Fmt(p3),
                    H("All probabilities in a sample space sum to 1"),
                    S($"p = 1 − {Fmt(p1)} − {Fmt(p2)} = {Fmt(p3)}"),
                    $"p = {Fmt(p3)}.",
                    TextUtil.Mistakes("Adding instead of subtracting", "Getting negative p"),
                    false, "None"
                );
            }
        });

        // 7 Deck: Ace
        t.Add(new Template {
            id="E_DECK_ACE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Cards: Ace",
                    "From a standard 52-card deck, find P(drawing an Ace).",
                    "There are 4 Aces.",
                    "P=4/52=1/13.",
                    "1/13",
                    H("52 cards total", "4 Aces"),
                    S("4/52 = 1/13"),
                    "P = 1/13.",
                    TextUtil.Mistakes("Answering 4/50", "Using 54 cards"),
                    false, "None"
                );
            }
        });

        // 8 Deck: heart
        t.Add(new Template {
            id="E_DECK_HEART", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Cards: Heart",
                    "From a standard 52-card deck, find P(drawing a heart).",
                    "13 hearts in a deck.",
                    "P=13/52=1/4.",
                    "1/4",
                    H("Each suit has 13 cards"),
                    S("13/52 = 1/4"),
                    "P = 1/4.",
                    TextUtil.Mistakes("Answering 1/13", "Forgetting 4 suits"),
                    false, "None"
                );
            }
        });

        // 9 Spinner equally likely
        t.Add(new Template {
            id="E_SPINNER", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int n = R(4, 9);
                int favorable = R(1, n);
                return Base(
                    "Spinner",
                    $"A spinner has {n} equal sections. Find P(landing on one of {favorable} winning sections).",
                    "Winning sections / total sections.",
                    "Equally likely outcomes.",
                    $"{favorable}/{n}",
                    H("Probability = favorable/total"),
                    S($"{favorable}/{n}"),
                    $"P = {favorable}/{n}.",
                    TextUtil.Mistakes("Using 1/n always", "Reducing fraction wrong"),
                    false, "None"
                );
            }
        });

        // 10 Without replacement (single draw)
        t.Add(new Template {
            id="E_BAG_SINGLE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int red = R(2, 10);
                int blue = R(2, 10);
                int total = red + blue;
                return Base(
                    "Bag probability",
                    $"A bag has {red} red and {blue} blue balls. Find P(red).",
                    "Red / total.",
                    "Count outcomes.",
                    $"{red}/{total}",
                    H("Probability = favorable/total"),
                    S($"Total = {total}", $"P(red) = {red}/{total}"),
                    $"P(red) = {red}/{total}.",
                    TextUtil.Mistakes("Using red/blue", "Forgetting total"),
                    false, "None"
                );
            }
        });

        // 11 At least one head (2 flips)
        t.Add(new Template {
            id="E_AT_LEAST_ONE_HEAD", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "At least one head",
                    "Flip a fair coin twice. Find P(at least one head).",
                    "Use complement: 1 − P(no heads).",
                    "At least one head = 1 − P(TT).",
                    "3/4",
                    H("Use complement rule"),
                    S("P(no heads)=P(TT)=1/4", "So P(at least one head)=1−1/4=3/4"),
                    "P = 3/4.",
                    TextUtil.Mistakes("Answering 1/4", "Counting HH only"),
                    false, "None"
                );
            }
        });

        // 12 Simple union given overlap formula [web:62]
        t.Add(new Template {
            id="E_UNION_WITH_OVERLAP", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.2,0.8),2);
                double pB = Math.Round(RD(0.2,0.8),2);
                double pAB = Math.Round(Math.Min(pA, pB) * RD(0.1,0.6), 2);
                double pUnion = Math.Round(pA + pB - pAB, 2);
                if (pUnion > 1) pUnion = Math.Round(1 - RD(0.01,0.1), 2);
                return Base(
                    "Addition rule",
                    $"If P(A)={Fmt(pA)}, P(B)={Fmt(pB)}, and P(A∩B)={Fmt(pAB)}, find P(A∪B).",
                    "Add then subtract overlap.",
                    "Addition rule: P(A∪B)=P(A)+P(B)−P(A∩B). [web:62]",
                    Fmt(pUnion),
                    H("P(A∪B)=P(A)+P(B)−P(A∩B)"),
                    S($"{Fmt(pA)} + {Fmt(pB)} − {Fmt(pAB)} = {Fmt(pUnion)}"),
                    $"P(A∪B) = {Fmt(pUnion)}.",
                    TextUtil.Mistakes("Forgetting to subtract overlap", "Subtracting twice"),
                    false, "None"
                );
            }
        });

        // 13 Mutually exclusive union
        t.Add(new Template {
            id="E_MUTUALLY_EXCLUSIVE_UNION", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.1,0.6),2);
                double pB = Math.Round(RD(0.1,0.6),2);
                double sum = Math.Round(pA+pB,2);
                if (sum > 1) { pB = Math.Round(1 - pA - 0.05,2); sum = Math.Round(pA+pB,2); }
                return Base(
                    "Mutually exclusive",
                    $"Events A and B are mutually exclusive. If P(A)={Fmt(pA)} and P(B)={Fmt(pB)}, find P(A∪B).",
                    "No overlap means just add.",
                    "If mutually exclusive, P(A∪B)=P(A)+P(B). [web:62]",
                    Fmt(sum),
                    H("Mutually exclusive ⇒ P(A∩B)=0"),
                    S($"{Fmt(pA)} + {Fmt(pB)} = {Fmt(sum)}"),
                    $"P(A∪B) = {Fmt(sum)}.",
                    TextUtil.Mistakes("Subtracting overlap anyway", "Adding wrong decimals"),
                    false, "None"
                );
            }
        });

        // 14 Simple intersection from conditional
        t.Add(new Template {
            id="E_INTERSECTION_FROM_CONDITIONAL", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                double pB = Math.Round(RD(0.2,0.9),2);
                double pA_given_B = Math.Round(RD(0.1,0.9),2);
                double pAB = Math.Round(pA_given_B * pB, 2);
                return Base(
                    "Intersection via conditional",
                    $"If P(A|B)={Fmt(pA_given_B)} and P(B)={Fmt(pB)}, find P(A∩B).",
                    "Use P(A∩B)=P(A|B)P(B).",
                    "From definition of conditional probability.",
                    Fmt(pAB),
                    H("P(A|B)=P(A∩B)/P(B) ⇒ P(A∩B)=P(A|B)P(B)"),
                    S($"{Fmt(pA_given_B)}×{Fmt(pB)} = {Fmt(pAB)}"),
                    $"P(A∩B) = {Fmt(pAB)}.",
                    TextUtil.Mistakes("Dividing instead of multiplying", "Using P(A) instead of P(B)"),
                    false, "None"
                );
            }
        });

        // 15 Experimental probability
        t.Add(new Template {
            id="E_EXPERIMENTAL", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int trials = R(20, 81);
                int success = R(1, Math.Min(35, trials));
                double p = Math.Round((double)success/trials, 2);
                return Base(
                    "Experimental probability",
                    $"In {trials} trials, an event occurred {success} times. Estimate the probability.",
                    "success/trials.",
                    "Experimental probability is relative frequency.",
                    Fmt(p),
                    H("Experimental P ≈ successes / trials"),
                    S($"{success}/{trials} = {Fmt(p)}"),
                    $"Estimated P ≈ {Fmt(p)}.",
                    TextUtil.Mistakes("Using trials/success", "Not simplifying"),
                    false, "None"
                );
            }
        });

        // 16 Sample space size: 2 dice
        t.Add(new Template {
            id="E_SAMPLE_SPACE_2DICE", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Sample space",
                    "Two fair dice are rolled. How many equally likely outcomes are there?",
                    "Each die has 6 outcomes.",
                    "Multiply outcomes: 6×6.",
                    "36",
                    H("Independent outcomes multiply"),
                    S("6×6 = 36"),
                    "There are 36 outcomes.",
                    TextUtil.Mistakes("Answering 12", "Adding instead of multiplying"),
                    false, "None"
                );
            }
        });

        // 17 P(sum=7) two dice
        t.Add(new Template {
            id="E_2DICE_SUM7", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Two dice sum",
                    "Two fair dice are rolled. Find P(sum = 7).",
                    "Count pairs: (1,6),(2,5),(3,4),(4,3),(5,2),(6,1).",
                    "6 favorable out of 36.",
                    "1/6",
                    H("Total outcomes=36", "Count favorable pairs"),
                    S("Favorable=6, total=36 ⇒ 6/36=1/6"),
                    "P = 1/6.",
                    TextUtil.Mistakes("Answering 7/36", "Forgetting order matters"),
                    false, "None"
                );
            }
        });

        // 18 P(at least one 6) two dice
        t.Add(new Template {
            id="E_2DICE_AT_LEAST_ONE_6", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                // 1 - (5/6)^2 = 11/36
                return Base(
                    "At least one 6",
                    "Two fair dice are rolled. Find P(at least one 6).",
                    "Use complement: none are 6.",
                    "P(at least one 6)=1−(5/6)².",
                    "11/36",
                    H("Complement rule", "P(no 6 on one die)=5/6"),
                    S("P(no 6 on both)=(5/6)²=25/36", "So 1−25/36=11/36"),
                    "P = 11/36.",
                    TextUtil.Mistakes("Doubling 1/6", "Using 1−5/6"),
                    false, "None"
                );
            }
        });

        // 19 Simple permutation count
        t.Add(new Template {
            id="E_PERM_COUNT", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int n = R(5, 10);
                int r = R(2, Math.Min(5,n));
                long ways = nPr(n,r);
                return Base(
                    "Counting (permutations)",
                    $"How many ways to arrange {r} items chosen from {n} distinct items?",
                    "Order matters.",
                    "Permutations: nPr = n!/(n−r)!",
                    ways.ToString(),
                    H("Order matters ⇒ permutations"),
                    S($"{n}P{r} = {ways}"),
                    $"Answer: {ways}.",
                    TextUtil.Mistakes("Using combinations", "Wrong factorial"),
                    false, "None"
                );
            }
        });

        // 20 Combination count
        t.Add(new Template {
            id="E_COMB_COUNT", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int n = R(6, 13);
                int r = R(2, Math.Min(6,n));
                long ways = nCr(n,r);
                return Base(
                    "Counting (combinations)",
                    $"How many ways to choose {r} items from {n} distinct items?",
                    "Order does NOT matter.",
                    "Combinations: nCr = n!/(r!(n−r)!).",
                    ways.ToString(),
                    H("Order does not matter ⇒ combinations"),
                    S($"{n}C{r} = {ways}"),
                    $"Answer: {ways}.",
                    TextUtil.Mistakes("Using permutations", "Forgetting divide by r!"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // MEDIUM (21..40): conditional, independence, Bayes, multi-step counting
        // ============================================================

        // 21 Conditional probability [web:66]
        t.Add(new Template {
            id="M_CONDITIONAL", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                double pAB = Math.Round(RD(0.05,0.4),2);
                double pB = Math.Round(RD(pAB+0.05,0.95),2);
                double pA_given_B = Math.Round(pAB/pB, 2);
                return Base(
                    "Conditional probability",
                    $"If P(A∩B)={Fmt(pAB)} and P(B)={Fmt(pB)}, find P(A|B).",
                    "Use P(A|B)=P(A∩B)/P(B).",
                    "Conditional probability definition. [web:66]",
                    Fmt(pA_given_B),
                    H("P(A|B)=P(A∩B)/P(B)"),
                    S($"{Fmt(pAB)}/{Fmt(pB)} = {Fmt(pA_given_B)}"),
                    $"P(A|B) = {Fmt(pA_given_B)}.",
                    TextUtil.Mistakes("Dividing by P(A)", "Adding probabilities"),
                    false, "None"
                );
            }
        });

        // 22 Independence via multiplication rule
        t.Add(new Template {
            id="M_INDEPENDENT_AND", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                double pA = Math.Round(RD(0.2,0.9),2);
                double pB = Math.Round(RD(0.2,0.9),2);
                double p = Math.Round(pA*pB, 2);
                return Base(
                    "Independent events",
                    $"A and B are independent. If P(A)={Fmt(pA)} and P(B)={Fmt(pB)}, find P(A∩B).",
                    "Independent ⇒ multiply.",
                    "Multiplication rule for independent events.",
                    Fmt(p),
                    H("If independent: P(A∩B)=P(A)P(B)"),
                    S($"{Fmt(pA)}×{Fmt(pB)} = {Fmt(p)}"),
                    $"P(A∩B) = {Fmt(p)}.",
                    TextUtil.Mistakes("Adding", "Using 1−P"),
                    false, "None"
                );
            }
        });

        // 23 Not independent (use conditional) P(A∩B)=P(A)P(B|A)
        t.Add(new Template {
            id="M_DEPENDENT_AND", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.2,0.8),2);
                double pB_given_A = Math.Round(RD(0.1,0.9),2);
                double pAB = Math.Round(pA*pB_given_A,2);
                return Base(
                    "Dependent events",
                    $"If P(A)={Fmt(pA)} and P(B|A)={Fmt(pB_given_A)}, find P(A∩B).",
                    "Use P(A∩B)=P(A)P(B|A).",
                    "General multiplication rule.",
                    Fmt(pAB),
                    H("P(A∩B)=P(A)P(B|A)"),
                    S($"{Fmt(pA)}×{Fmt(pB_given_A)} = {Fmt(pAB)}"),
                    $"P(A∩B) = {Fmt(pAB)}.",
                    TextUtil.Mistakes("Using P(B) instead of P(B|A)", "Adding"),
                    false, "None"
                );
            }
        });

        // 24 Bayes theorem [web:66]
        t.Add(new Template {
            id="M_BAYES", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                double pA = Math.Round(RD(0.1,0.6),2);
                double pB_given_A = Math.Round(RD(0.2,0.95),2);
                double pB = Math.Round(RD(0.2,0.95),2);
                double pA_given_B = Math.Round((pB_given_A*pA)/pB, 2);
                return Base(
                    "Bayes' theorem",
                    $"Given P(A)={Fmt(pA)}, P(B|A)={Fmt(pB_given_A)}, P(B)={Fmt(pB)}, find P(A|B).",
                    "Use Bayes’ formula.",
                    "Bayes: P(A|B) = P(B|A)P(A)/P(B). [web:66]",
                    Fmt(pA_given_B),
                    H("P(A|B)=P(B|A)P(A)/P(B)"),
                    S($"{Fmt(pB_given_A)}×{Fmt(pA)}/{Fmt(pB)} = {Fmt(pA_given_B)}"),
                    $"P(A|B) = {Fmt(pA_given_B)}.",
                    TextUtil.Mistakes("Multiplying by P(B)", "Swapping A and B"),
                    false, "None"
                );
            }
        });

        // 25 Without replacement 2 draws (bag)
        t.Add(new Template {
            id="M_BAG_TWO_DRAWS_NO_REPLACE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int red = R(3, 11);
                int blue = R(3, 11);
                int total = red + blue;
                // P(2 reds) = (red/total)*((red-1)/(total-1))
                double p = (double)red/total * (double)(red-1)/(total-1);
                return Base(
                    "Without replacement",
                    $"A bag has {red} red and {blue} blue balls. Two balls are drawn without replacement. Find P(both red) (nearest hundredth).",
                    "Multiply changing fractions.",
                    "Without replacement changes totals.",
                    Fmt(Math.Round(p,2)),
                    H("P(both)=P(first red)×P(second red | first red)"),
                    S($"P = {red}/{total} × {red-1}/{total-1}",
                      $"≈ {Fmt(Math.Round(p,2))}"),
                    $"P ≈ {Fmt(Math.Round(p,2))}.",
                    TextUtil.Mistakes("Not changing denominator", "Treating as with replacement"),
                    false, "None"
                );
            }
        });

        // 26 With replacement 2 draws
        t.Add(new Template {
            id="M_BAG_TWO_DRAWS_REPLACE", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int red = R(2, 10);
                int blue = R(2, 10);
                int total = red + blue;
                double p = Math.Pow((double)red/total, 2);
                return Base(
                    "With replacement",
                    $"A bag has {red} red and {blue} blue balls. Two balls are drawn with replacement. Find P(both red) (nearest hundredth).",
                    "Same fraction twice.",
                    "With replacement keeps probabilities same each draw.",
                    Fmt(Math.Round(p,2)),
                    H("With replacement ⇒ independent draws", "Multiply same probability"),
                    S($"P = ({red}/{total})^2 ≈ {Fmt(Math.Round(p,2))}"),
                    $"P ≈ {Fmt(Math.Round(p,2))}.",
                    TextUtil.Mistakes("Reducing red by 1", "Not squaring"),
                    false, "None"
                );
            }
        });

        // 27 At least one success in n trials (independent)
        t.Add(new Template {
            id="M_AT_LEAST_ONE_SUCCESS", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int n = R(3, 8);
                double p = Math.Round(RD(0.2,0.6),2);
                double ans = 1 - Math.Pow(1-p, n);
                return Base(
                    "At least one",
                    $"An event has probability p={Fmt(p)} each trial (independent). Over n={n} trials, find P(at least one success) (nearest hundredth).",
                    "Use complement: none succeed.",
                    "P(at least one)=1−(1−p)^n.",
                    Fmt(Math.Round(ans,2)),
                    H("Use complement rule", "P(none)=(1-p)^n"),
                    S($"P = 1 − ({Fmt(1-p)})^{n} ≈ {Fmt(Math.Round(ans,2))}"),
                    $"P ≈ {Fmt(Math.Round(ans,2))}.",
                    TextUtil.Mistakes("Using 1−p^n", "Forgetting independence"),
                    false, "None"
                );
            }
        });

        // 28 Exactly k successes (binomial)
        t.Add(new Template {
            id="M_BINOMIAL", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int n = R(4, 11);
                int k = R(0, n+1);
                double p = Math.Round(RD(0.2,0.8),2);
                double ans = BinomP(n,k,p);
                return Base(
                    "Binomial probability",
                    $"Independent trials with success probability p={Fmt(p)}. For n={n}, find P(exactly k={k} successes) (nearest thousandth).",
                    "Use combinations times powers.",
                    "Binomial: C(n,k)p^k(1-p)^(n-k).",
                    Fmt(Math.Round(ans,3)),
                    H("P(X=k)=C(n,k)p^k(1-p)^(n-k)"),
                    S($"C({n},{k})={nCr(n,k)}",
                      $"P ≈ {Fmt(Math.Round(ans,3))}"),
                    $"P ≈ {Fmt(Math.Round(ans,3))}.",
                    TextUtil.Mistakes("Using permutations", "Using wrong exponent on (1-p)"),
                    false, "None"
                );
            }
        });

        // 29 Expected value of binomial successes
        t.Add(new Template {
            id="M_BINOMIAL_EXPECTED", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int n = R(10, 51);
                double p = Math.Round(RD(0.1,0.9),2);
                double mu = n*p;
                return Base(
                    "Expected successes",
                    $"For n={n} independent trials with success probability p={Fmt(p)}, find expected successes.",
                    "E=np.",
                    "Expected value for binomial is np.",
                    Fmt(Math.Round(mu,2)),
                    H("E = n·p"),
                    S($"{n}×{Fmt(p)} = {Fmt(Math.Round(mu,2))}"),
                    $"Expected ≈ {Fmt(Math.Round(mu,2))}.",
                    TextUtil.Mistakes("Using n(1-p)", "Rounding too early"),
                    false, "None"
                );
            }
        });

        // 30 Geometric distribution: first success on trial k
        t.Add(new Template {
            id="M_GEOMETRIC", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int k = R(2, 8);
                double p = Math.Round(RD(0.2,0.7),2);
                double ans = Math.Pow(1-p, k-1)*p;
                return Base(
                    "Geometric probability",
                    $"A success has probability p={Fmt(p)} each independent trial. Find P(first success on trial {k}) (nearest thousandth).",
                    "Fail (k−1) times then succeed.",
                    "Geometric: (1−p)^(k−1)·p.",
                    Fmt(Math.Round(ans,3)),
                    H("P(first success on k)=(1−p)^(k−1)·p"),
                    S($"P = ({Fmt(1-p)})^{k-1}×{Fmt(p)} ≈ {Fmt(Math.Round(ans,3))}"),
                    $"P ≈ {Fmt(Math.Round(ans,3))}.",
                    TextUtil.Mistakes("Using (1-p)^k", "Forgetting final ×p"),
                    false, "None"
                );
            }
        });

        // 31–40: ten more medium templates (counting + conditional + inclusion-exclusion)
        for (int i = 31; i <= 40; i++)
        {
            int idx = i;
            t.Add(new Template {
                id=$"M_MIXED_{idx}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type = R(0, 5);
                    if (type == 0)
                    {
                        int n = R(6, 13); int r = R(2, Math.Min(6,n));
                        long c = nCr(n,r);
                        return Base("Combinations", $"Compute C({n},{r}).", "Choose without order.", "Use nCr.", c.ToString(),
                            H("C(n,r)=n!/(r!(n−r)!)"), S($"C({n},{r})={c}"),
                            $"C({n},{r})={c}.", TextUtil.Mistakes("Using permutations", "Factorial mistakes"), false, "None");
                    }
                    if (type == 1)
                    {
                        int n = R(5, 11); int r = R(2, Math.Min(5,n));
                        long p = nPr(n,r);
                        return Base("Permutations", $"Compute P({n},{r}) (arrangements).", "Order matters.", "Use nPr.", p.ToString(),
                            H("nPr=n!/(n−r)!"), S($"{n}P{r}={p}"),
                            $"{n}P{r}={p}.", TextUtil.Mistakes("Using combinations", "Wrong factorial"), false, "None");
                    }
                    if (type == 2)
                    {
                        double pA = Math.Round(RD(0.2,0.8),2);
                        double pB = Math.Round(RD(0.2,0.8),2);
                        double pAB = Math.Round(Math.Min(pA,pB)*RD(0.2,0.7),2);
                        double pUnion = Math.Round(pA+pB-pAB,2);
                        return Base("Addition rule", $"P(A)={Fmt(pA)}, P(B)={Fmt(pB)}, P(A∩B)={Fmt(pAB)}. Find P(A∪B).",
                            "Add then subtract overlap.", "Use addition rule. [web:62]", Fmt(pUnion),
                            H("P(A∪B)=P(A)+P(B)−P(A∩B)"), S($"{Fmt(pA)}+{Fmt(pB)}−{Fmt(pAB)}={Fmt(pUnion)}"),
                            $"P(A∪B)={Fmt(pUnion)}.", TextUtil.Mistakes("Forgetting overlap", "Subtracting twice"), false, "None");
                    }
                    if (type == 3)
                    {
                        double pB = Math.Round(RD(0.2,0.9),2);
                        double pA_given_B = Math.Round(RD(0.1,0.9),2);
                        double pAB = Math.Round(pA_given_B*pB,2);
                        return Base("Intersection", $"If P(B)={Fmt(pB)} and P(A|B)={Fmt(pA_given_B)}, find P(A∩B).",
                            "Multiply conditional by P(B).", "P(A∩B)=P(A|B)P(B).", Fmt(pAB),
                            H("P(A∩B)=P(A|B)P(B)"), S($"{Fmt(pA_given_B)}×{Fmt(pB)}={Fmt(pAB)}"),
                            $"P(A∩B)={Fmt(pAB)}.", TextUtil.Mistakes("Dividing", "Using P(A)"), false, "None");
                    }
                    else
                    {
                        // simple “at least one” using complement
                        int n = R(2, 7);
                        double p = Math.Round(RD(0.2,0.6),2);
                        double ans = 1 - Math.Pow(1-p, n);
                        return Base("At least one", $"Independent trials with p={Fmt(p)}. For n={n}, find P(at least one success) (nearest hundredth).",
                            "Use 1−P(none).", "Complement: 1−(1−p)^n.", Fmt(Math.Round(ans,2)),
                            H("P(at least one)=1−(1−p)^n"), S($"1−({Fmt(1-p)})^{n}≈{Fmt(Math.Round(ans,2))}"),
                            $"P≈{Fmt(Math.Round(ans,2))}.", TextUtil.Mistakes("1−p^n", "Not using complement"), false, "None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): Bayes with two groups, multi-step without replacement, 3-event inclusion-exclusion
        // ============================================================

        // 41 Bayes with two causes (expanded denominator) [web:66]
        t.Add(new Template {
            id="H_BAYES_TWO_GROUPS", minDiff=QuestionDifficulty.Hard, weight=6,
            build=()=>{
                double pA = Math.Round(RD(0.2,0.8),2);
                double pNotA = Math.Round(1 - pA,2);
                double pB_given_A = Math.Round(RD(0.2,0.9),2);
                double pB_given_notA = Math.Round(RD(0.05,0.8),2);
                double pA_given_B = (pB_given_A*pA) / (pB_given_A*pA + pB_given_notA*pNotA);
                pA_given_B = Math.Round(pA_given_B, 2);
                return Base(
                    "Bayes (2 causes)",
                    $"Given P(A)={Fmt(pA)}, P(B|A)={Fmt(pB_given_A)}, and P(B|Aᶜ)={Fmt(pB_given_notA)}, find P(A|B) (nearest hundredth).",
                    "Use Bayes with total probability in denominator.",
                    "Bayes: P(A|B)=P(B|A)P(A) / (P(B|A)P(A)+P(B|Aᶜ)P(Aᶜ)). [web:66]",
                    Fmt(pA_given_B),
                    H("Bayes with two groups in denominator"),
                    S($"Numerator = {Fmt(pB_given_A)}×{Fmt(pA)}",
                      $"Denominator = Numerator + {Fmt(pB_given_notA)}×{Fmt(pNotA)}",
                      $"P(A|B) ≈ {Fmt(pA_given_B)}"),
                    $"P(A|B) ≈ {Fmt(pA_given_B)}.",
                    TextUtil.Mistakes("Forgetting denominator has two parts", "Using P(B) without computing it"),
                    false, "None"
                );
            }
        });

        // 42 3 draws without replacement: all same color
        t.Add(new Template {
            id="H_THREE_DRAWS_NO_REPLACE", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int red = R(4, 12);
                int blue = R(4, 12);
                int total = red + blue;
                double pRRR = (double)red/total * (double)(red-1)/(total-1) * (double)(red-2)/(total-2);
                double pBBB = (double)blue/total * (double)(blue-1)/(total-1) * (double)(blue-2)/(total-2);
                double ans = Math.Round(pRRR + pBBB, 3);
                return Base(
                    "3 draws (no replacement)",
                    $"A bag has {red} red and {blue} blue balls. Draw 3 without replacement. Find P(all three are the same color) (nearest thousandth).",
                    "Compute P(RRR)+P(BBB).",
                    "Add disjoint cases: all red or all blue.",
                    Fmt(ans),
                    H("No replacement: probabilities change each draw", "Add disjoint cases"),
                    S($"P(RRR) = {red}/{total}×{red-1}/{total-1}×{red-2}/{total-2} ≈ {Fmt(Math.Round(pRRR,3))}",
                      $"P(BBB) = {blue}/{total}×{blue-1}/{total-1}×{blue-2}/{total-2} ≈ {Fmt(Math.Round(pBBB,3))}",
                      $"Total ≈ {Fmt(ans)}"),
                    $"Probability ≈ {Fmt(ans)}.",
                    TextUtil.Mistakes("Using replacement", "Forgetting to add both colors"),
                    false, "None"
                );
            }
        });

        // 43 Inclusion–exclusion for 3 events (given intersections) [web:68]
        t.Add(new Template {
            id="H_INCLUSION_EXCLUSION_3", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.2,0.6),2);
                double pB = Math.Round(RD(0.2,0.6),2);
                double pC = Math.Round(RD(0.2,0.6),2);
                double pAB = Math.Round(RD(0.05, Math.Min(pA,pB)*0.9),2);
                double pAC = Math.Round(RD(0.05, Math.Min(pA,pC)*0.9),2);
                double pBC = Math.Round(RD(0.05, Math.Min(pB,pC)*0.9),2);
                double pABC = Math.Round(RD(0.01, Math.Min(pAB, Math.Min(pAC,pBC))*0.9),2);
                double ans = Math.Round(pA+pB+pC - pAB - pAC - pBC + pABC, 2);
                ans = Math.Max(0, Math.Min(1, ans));
                return Base(
                    "3-event addition",
                    $"Given P(A)={Fmt(pA)}, P(B)={Fmt(pB)}, P(C)={Fmt(pC)}, P(A∩B)={Fmt(pAB)}, P(A∩C)={Fmt(pAC)}, P(B∩C)={Fmt(pBC)}, P(A∩B∩C)={Fmt(pABC)}, find P(A∪B∪C).",
                    "Add singles, subtract pairs, add triple.",
                    "Inclusion–exclusion for 3 events. [web:68]",
                    Fmt(ans),
                    H("P(A∪B∪C)=ΣP(single)−ΣP(pair)+P(triple)"),
                    S($"P = {Fmt(pA)}+{Fmt(pB)}+{Fmt(pC)} − {Fmt(pAB)} − {Fmt(pAC)} − {Fmt(pBC)} + {Fmt(pABC)}",
                      $"= {Fmt(ans)}"),
                    $"P(A∪B∪C) = {Fmt(ans)}.",
                    TextUtil.Mistakes("Not adding back triple overlap", "Subtracting triple overlap"),
                    false, "None"
                );
            }
        });

        // 44 Conditional from counts (table style)
        t.Add(new Template {
            id="H_CONDITIONAL_FROM_COUNTS", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int totalB = R(20, 61);
                int AB = R(5, Math.Min(25, totalB));
                double p = Math.Round((double)AB/totalB, 2);
                return Base(
                    "Conditional from counts",
                    $"In a group, {totalB} people have property B. Among them, {AB} also have property A. Find P(A|B) (nearest hundredth).",
                    "Within the B group, what fraction also has A?",
                    "P(A|B)=count(A and B)/count(B).",
                    Fmt(p),
                    H("Conditional probability = restricted sample space"),
                    S($"{AB}/{totalB} = {Fmt(p)}"),
                    $"P(A|B) ≈ {Fmt(p)}.",
                    TextUtil.Mistakes("Dividing by total group size", "Using 1−p"),
                    false, "None"
                );
            }
        });

        // 45–50: six hard variants (binomial cumulative, geometric at most, hypergeometric-ish)
        for (int i = 45; i <= 50; i++)
        {
            int idn = i;
            t.Add(new Template {
                id=$"H_HARD_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type = R(0, 3);
                    if (type == 0)
                    {
                        // Binomial: P(X>=1) = 1 - (1-p)^n
                        int n = R(6, 16);
                        double p = Math.Round(RD(0.15, 0.6),2);
                        double ans = 1 - Math.Pow(1-p, n);
                        return Base("Binomial (≥1)", $"X~Binomial(n={n}, p={Fmt(p)}). Find P(X≥1) (nearest thousandth).",
                            "Use complement: P(X=0).", "P(X≥1)=1−P(0)=1−(1−p)^n.",
                            Fmt(Math.Round(ans,3)),
                            H("P(X=0)=(1−p)^n"), S($"1−({Fmt(1-p)})^{n} ≈ {Fmt(Math.Round(ans,3))}"),
                            $"P(X≥1) ≈ {Fmt(Math.Round(ans,3))}.",
                            TextUtil.Mistakes("Using 1−p^n", "Forgetting complement"), false, "None");
                    }
                    if (type == 1)
                    {
                        // Geometric: P(first success within k) = 1-(1-p)^k
                        int k = R(2, 10);
                        double p = Math.Round(RD(0.2, 0.7),2);
                        double ans = 1 - Math.Pow(1-p, k);
                        return Base("Geometric (within k)", $"Success prob p={Fmt(p)} each trial. Find P(first success within {k} trials) (nearest thousandth).",
                            "Use complement: no success in k trials.", "P(within k)=1−(1−p)^k.",
                            Fmt(Math.Round(ans,3)),
                            H("P(no success in k)=(1−p)^k"), S($"1−({Fmt(1-p)})^{k} ≈ {Fmt(Math.Round(ans,3))}"),
                            $"Probability ≈ {Fmt(Math.Round(ans,3))}.",
                            TextUtil.Mistakes("Using (1-p)^(k-1)", "Forgetting complement"), false, "None");
                    }
                    else
                    {
                        // Hypergeometric-style: exactly 2 successes in 4 draws without replacement
                        int good = R(6, 16);
                        int bad = R(6, 16);
                        int N = good + bad;
                        int n = 4;
                        int k = 2;
                        // C(good,k)C(bad,n-k)/C(N,n)
                        double ans = (double)(nCr(good,k) * nCr(bad, n-k)) / (double)nCr(N,n);
                        return Base("Hypergeometric",
                            $"A box has {good} good and {bad} bad items. Draw {n} without replacement. Find P(exactly {k} good) (nearest thousandth).",
                            "Use combinations (hypergeometric).",
                            "P = C(G,k)C(B,n−k) / C(N,n).",
                            Fmt(Math.Round(ans,3)),
                            H("Hypergeometric: C(G,k)C(B,n−k)/C(N,n)"),
                            S($"= C({good},{k})C({bad},{n-k}) / C({N},{n})",
                              $"≈ {Fmt(Math.Round(ans,3))}"),
                            $"Probability ≈ {Fmt(Math.Round(ans,3))}.",
                            TextUtil.Mistakes("Using binomial with replacement", "Using permutations"),
                            false, "None");
                    }
                }
            });
        }

        return t;
    }
}
