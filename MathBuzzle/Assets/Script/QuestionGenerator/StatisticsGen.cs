using System;
using System.Collections.Generic;
using Script;
public class StatisticsGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public StatisticsGen() : this(QuestionDifficulty.Easy) { }
    public StatisticsGen(QuestionDifficulty diff) { _diff = diff; }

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
            topic = "Statistics",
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

    // ---------- Stats helpers ----------
    static int[] MakeData(int n, int min, int max)
    {
        var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = R(min, max + 1);
        return a;
    }

    static string Join(int[] a)
    {
        var s = "";
        for (int i = 0; i < a.Length; i++)
        {
            if (i > 0) s += ", ";
            s += a[i].ToString();
        }
        return s;
    }

    static double Mean(int[] a)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++) sum += a[i];
        return sum / a.Length;
    }

    static int[] Sorted(int[] a)
    {
        var b = (int[])a.Clone();
        Array.Sort(b);
        return b;
    }

    static double Median(int[] a)
    {
        var b = Sorted(a);
        int n = b.Length;
        if (n % 2 == 1) return b[n / 2];
        return (b[n / 2 - 1] + b[n / 2]) / 2.0;
    }

    static int Range(int[] a)
    {
        var b = Sorted(a);
        return b[b.Length - 1] - b[0];
    }

    static double PopVariance(int[] a)
    {
        // σ^2 = Σ(xi - x̄)^2 / N [web:50]
        double m = Mean(a);
        double s = 0;
        for (int i = 0; i < a.Length; i++)
        {
            double d = a[i] - m;
            s += d * d;
        }
        return s / a.Length;
    }

    static double SampleVariance(int[] a)
    {
        // s^2 = Σ(xi - x̄)^2 / (n-1) (Bessel correction) [web:50]
        double m = Mean(a);
        double s = 0;
        for (int i = 0; i < a.Length; i++)
        {
            double d = a[i] - m;
            s += d * d;
        }
        return s / (a.Length - 1);
    }

    static double StdDev(double variance) => Math.Sqrt(Math.Max(0, variance));

    static long Factorial(int n)
    {
        long r = 1;
        for (int i = 2; i <= n; i++) r *= i;
        return r;
    }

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

    static double BinomP(int n, int k, double p)
    {
        // C(n,k) p^k (1-p)^(n-k)
        return nCr(n, k) * Math.Pow(p, k) * Math.Pow(1 - p, n - k);
    }

    static double NormalPdf(double z)
    {
        return Math.Exp(-0.5 * z * z) / Math.Sqrt(2.0 * Math.PI);
    }

    static double NormalCdfApprox(double z)
    {
        // Simple approximation (good enough for practice content): Abramowitz-Stegun-ish
        // Not for scientific use; for a game practice generator only.
        double t = 1.0 / (1.0 + 0.2316419 * Math.Abs(z));
        double d = NormalPdf(z);
        double p = 1.0 - d * (0.319381530 * t - 0.356563782 * Math.Pow(t, 2) + 1.781477937 * Math.Pow(t, 3)
                              - 1.821255978 * Math.Pow(t, 4) + 1.330274429 * Math.Pow(t, 5));
        return (z >= 0) ? p : (1.0 - p);
    }

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): mean/median/mode/range, simple probability, counting basics
        // ============================================================

        // 1 Mean
        t.Add(new Template {
            id="E_MEAN", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                var data = MakeData(5, 2, 12);
                double m = Mean(data);
                return Base(
                    "Mean",
                    $"Find the mean of: {Join(data)}",
                    $"What is the average of: {Join(data)}?",
                    "Mean is sum divided by number of values.",
                    Fmt(m),
                    H("Mean = (sum of values)/n"),
                    S($"Sum = {SumText(data)}", $"Mean = {Fmt(m)}"),
                    $"Mean = {Fmt(m)}.",
                    TextUtil.Mistakes("Dividing by wrong n", "Forgetting to add all numbers"),
                    false, "None"
                );
            }
        });

        // 2 Median
        t.Add(new Template {
            id="E_MEDIAN", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                var data = MakeData(7, 1, 15);
                double med = Median(data);
                return Base(
                    "Median",
                    $"Find the median of: {Join(data)}",
                    $"What is the middle value after sorting?",
                    "Median is the middle number (or average of two middle numbers).",
                    Fmt(med),
                    H("Sort first", "Median is the middle"),
                    S($"Sorted: {Join(Sorted(data))}", $"Median = {Fmt(med)}"),
                    $"Median = {Fmt(med)}.",
                    TextUtil.Mistakes("Not sorting", "Picking the average for odd n"),
                    false, "None"
                );
            }
        });

        // 3 Mode (force a mode)
        t.Add(new Template {
            id="E_MODE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a = R(2, 10);
                int b = R(2, 10);
                int c = R(2, 10);
                int mode = a;
                var data = new int[] { a, a, b, c, R(2, 10), R(2, 10) };
                return Base(
                    "Mode",
                    $"Find the mode of: {Join(data)}",
                    "Which number appears most often?",
                    "Mode is the most frequent value.",
                    mode.ToString(),
                    H("Mode = most frequent"),
                    S($"Count frequencies", $"Mode = {mode}"),
                    $"Mode = {mode}.",
                    TextUtil.Mistakes("Choosing the middle value (median)", "Choosing the largest number"),
                    false, "None"
                );
            }
        });

        // 4 Range
        t.Add(new Template {
            id="E_RANGE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                var data = MakeData(6, 1, 20);
                int r = Range(data);
                var srt = Sorted(data);
                return Base(
                    "Range",
                    $"Find the range of: {Join(data)}",
                    "Largest minus smallest.",
                    "Range = max − min.",
                    r.ToString(),
                    H("Range = max − min"),
                    S($"Sorted: {Join(srt)}", $"Range = {srt[srt.Length-1]} − {srt[0]} = {r}"),
                    $"Range = {r}.",
                    TextUtil.Mistakes("Subtracting in wrong order", "Using average instead"),
                    false, "None"
                );
            }
        });

        // 5 Population variance
        t.Add(new Template {
            id="E_POP_VARIANCE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                var data = MakeData(5, 2, 10);
                double v = PopVariance(data);
                return Base(
                    "Population variance",
                    $"For the population data: {Join(data)}, find σ² (nearest hundredth).",
                    "How spread out are the values (population)?",
                    "Population variance divides by N. [web:50]",
                    Fmt(Math.Round(v,2)),
                    H("Population variance: σ² = Σ(x−x̄)² / N"),
                    S($"Mean x̄ = {Fmt(Mean(data))}",
                      $"σ² = Σ(x−x̄)² / {data.Length} ≈ {Fmt(Math.Round(v,2))}"),
                    $"σ² ≈ {Fmt(Math.Round(v,2))}.",
                    TextUtil.Mistakes("Dividing by n−1 (sample)", "Not squaring deviations"),
                    false, "None"
                );
            }
        });

        // 6 Sample variance
        t.Add(new Template {
            id="E_SAMPLE_VARIANCE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                var data = MakeData(6, 2, 12);
                double v = SampleVariance(data);
                return Base(
                    "Sample variance",
                    $"For the sample data: {Join(data)}, find s² (nearest hundredth).",
                    "Variance for a sample uses n−1.",
                    "Sample variance divides by (n−1) (Bessel correction). [web:50]",
                    Fmt(Math.Round(v,2)),
                    H("Sample variance: s² = Σ(x−x̄)² / (n−1)"),
                    S($"Mean x̄ = {Fmt(Mean(data))}",
                      $"s² = Σ(x−x̄)² / {data.Length-1} ≈ {Fmt(Math.Round(v,2))}"),
                    $"s² ≈ {Fmt(Math.Round(v,2))}.",
                    TextUtil.Mistakes("Dividing by n", "Forgetting to compute mean first"),
                    false, "None"
                );
            }
        });

        // 7 Std dev from variance
        t.Add(new Template {
            id="E_STD_FROM_VAR", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                double v = RD(2, 30);
                double sd = Math.Sqrt(v);
                return Base(
                    "Standard deviation",
                    $"If variance = {Fmt(Math.Round(v,2))}, find standard deviation (nearest hundredth).",
                    "Standard deviation is the square root of variance.",
                    "SD = √variance. [web:50]",
                    Fmt(Math.Round(sd,2)),
                    H("Standard deviation = √variance"),
                    S($"SD = √{Fmt(Math.Round(v,2))} ≈ {Fmt(Math.Round(sd,2))}"),
                    $"SD ≈ {Fmt(Math.Round(sd,2))}.",
                    TextUtil.Mistakes("Not taking square root", "Taking sqrt twice"),
                    false, "None"
                );
            }
        });

        // 8 Probability of simple event (die)
        t.Add(new Template {
            id="E_PROB_DIE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int face = R(1, 7);
                return Base(
                    "Probability (die)",
                    $"A fair die is rolled. What is P(rolling a {face})?",
                    "One face out of six.",
                    "Probability = favorable / total outcomes.",
                    "1/6",
                    H("Fair die has 6 equally likely outcomes"),
                    S($"Favorable outcomes = 1, total = 6 ⇒ P = 1/6"),
                    "P = 1/6.",
                    TextUtil.Mistakes("Answering 1/5", "Thinking two faces count"),
                    false, "None"
                );
            }
        });

        // 9 Probability of even (die)
        t.Add(new Template {
            id="E_PROB_EVEN_DIE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Probability (even)",
                    "A fair die is rolled. What is P(even)?",
                    "Even results are 2,4,6.",
                    "Count favorable outcomes.",
                    "1/2",
                    H("Even outcomes: 2,4,6 (3 outcomes)"),
                    S("P(even)=3/6=1/2"),
                    "P = 1/2.",
                    TextUtil.Mistakes("Answering 3/5", "Counting 0 as die face"),
                    false, "None"
                );
            }
        });

        // 10 Complement rule
        t.Add(new Template {
            id="E_COMPLEMENT", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                double p = Math.Round(RD(0.1, 0.9), 2);
                return Base(
                    "Complement",
                    $"If P(A) = {Fmt(p)}, find P(Aᶜ).",
                    "Probability of NOT A.",
                    "Complement rule: P(Aᶜ)=1−P(A).",
                    Fmt(Math.Round(1-p,2)),
                    H("P(Aᶜ) = 1 − P(A)"),
                    S($"P(Aᶜ) = 1 − {Fmt(p)} = {Fmt(Math.Round(1-p,2))}"),
                    $"P(Aᶜ) = {Fmt(Math.Round(1-p,2))}.",
                    TextUtil.Mistakes("Adding instead of subtracting", "Answering same as P(A)"),
                    false, "None"
                );
            }
        });

        // 11 Addition rule for mutually exclusive
        t.Add(new Template {
            id="E_ADD_MUTUALLY_EXCLUSIVE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.1, 0.6), 2);
                double pB = Math.Round(RD(0.1, 0.6), 2);
                double sum = Math.Round(pA + pB, 2);
                if (sum > 1) { pB = Math.Round(1 - pA - 0.05, 2); sum = Math.Round(pA+pB,2); }
                return Base(
                    "Mutually exclusive",
                    $"Events A and B are mutually exclusive. If P(A)={Fmt(pA)} and P(B)={Fmt(pB)}, find P(A or B).",
                    "If they can't happen together, just add.",
                    "Mutually exclusive: P(A∪B)=P(A)+P(B).",
                    Fmt(sum),
                    H("Mutually exclusive ⇒ no overlap", "P(A∪B)=P(A)+P(B)"),
                    S($"{Fmt(pA)} + {Fmt(pB)} = {Fmt(sum)}"),
                    $"P(A or B) = {Fmt(sum)}.",
                    TextUtil.Mistakes("Subtracting overlap when overlap is 0", "Adding wrong decimals"),
                    false, "None"
                );
            }
        });

        // 12 Multiplication rule for independent events [web:51]
        t.Add(new Template {
            id="E_INDEPENDENT_MULTIPLY", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.2, 0.8), 2);
                double pB = Math.Round(RD(0.2, 0.8), 2);
                double p = Math.Round(pA * pB, 2);
                return Base(
                    "Independent events",
                    $"A and B are independent. If P(A)={Fmt(pA)} and P(B)={Fmt(pB)}, find P(A and B).",
                    "Independent means multiply.",
                    "If independent: P(A∩B)=P(A)·P(B). [web:51]",
                    Fmt(p),
                    H("Independent ⇒ multiply probabilities"),
                    S($"{Fmt(pA)} × {Fmt(pB)} = {Fmt(p)}"),
                    $"P(A and B) = {Fmt(p)}.",
                    TextUtil.Mistakes("Adding instead of multiplying", "Assuming dependent"),
                    false, "None"
                );
            }
        });

        // 13 Simple counting: permutations nPr
        t.Add(new Template {
            id="E_PERMUTATIONS", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int n = R(5, 10);
                int r = R(2, Math.Min(5, n));
                long ways = Factorial(n) / Factorial(n - r);
                return Base(
                    "Permutations",
                    $"How many ways to arrange {r} items chosen from {n} distinct items? (order matters)",
                    "Order matters = permutations.",
                    "nPr = n!/(n−r)!.",
                    ways.ToString(),
                    H("Permutations: order matters", "nPr = n!/(n−r)!"),
                    S($"{n}P{r} = {n}!/({n}-{r})! = {ways}"),
                    $"Answer: {ways}.",
                    TextUtil.Mistakes("Using combinations instead", "Computing factorial wrong"),
                    false, "None"
                );
            }
        });

        // 14 Combinations nCr
        t.Add(new Template {
            id="E_COMBINATIONS", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int n = R(5, 12);
                int r = R(2, Math.Min(6, n));
                long ways = nCr(n, r);
                return Base(
                    "Combinations",
                    $"How many ways to choose {r} items from {n} distinct items? (order does NOT matter)",
                    "Order doesn't matter = combinations.",
                    "nCr = n!/(r!(n−r)!).",
                    ways.ToString(),
                    H("Combinations: order does not matter", "nCr = n!/(r!(n−r)!)"),
                    S($"{n}C{r} = {ways}"),
                    $"Answer: {ways}.",
                    TextUtil.Mistakes("Using permutations", "Forgetting divide by r!"),
                    false, "None"
                );
            }
        });

        // 15 Probability from a deck (single card)
        t.Add(new Template {
            id="E_PROB_DECK_ACE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Probability (cards)",
                    "A standard deck has 52 cards. What is P(drawing an Ace)?",
                    "There are 4 Aces.",
                    "Probability = 4/52 = 1/13.",
                    "1/13",
                    H("Standard deck: 52 cards", "There are 4 Aces"),
                    S("P = 4/52 = 1/13"),
                    "P = 1/13.",
                    TextUtil.Mistakes("Answering 4/50", "Using 54 cards"),
                    false, "None"
                );
            }
        });

        // 16 Experimental probability
        t.Add(new Template {
            id="E_EXPERIMENTAL_PROB", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int trials = R(20, 51);
                int success = R(5, Math.Min(trials-1, 30));
                double p = (double)success / trials;
                return Base(
                    "Experimental probability",
                    $"In {trials} trials, an event happened {success} times. Estimate the probability.",
                    "Use successes / total trials.",
                    "Experimental probability = successes / trials.",
                    Fmt(Math.Round(p, 2)),
                    H("Experimental probability = successes/trials"),
                    S($"{success}/{trials} = {Fmt(Math.Round(p,2))}"),
                    $"Estimated probability ≈ {Fmt(Math.Round(p,2))}.",
                    TextUtil.Mistakes("Using trials/success", "Not simplifying"),
                    false, "None"
                );
            }
        });

        // 17 Outlier impact concept
        t.Add(new Template {
            id="E_OUTLIER_MEAN_MEDIAN", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Outlier effect",
                    "Which is more affected by an outlier: mean or median?",
                    "Outliers pull the average.",
                    "Mean is sensitive to outliers; median is resistant. [web:46]",
                    "Mean",
                    H("Mean changes a lot with extreme values", "Median is more resistant"),
                    S("Mean is pulled by extreme values; median is not as affected."),
                    "Mean is more affected by outliers.",
                    TextUtil.Mistakes("Saying median always changes more", "Thinking both same"),
                    false, "None"
                );
            }
        });

        // 18 Identify variable type
        t.Add(new Template {
            id="E_VARIABLE_TYPE", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                string[] prompts = {
                    "Number of siblings", "Height in cm", "Favorite color", "Test score out of 100"
                };
                string p = prompts[R(0, prompts.Length)];
                string ans = (p=="Favorite color") ? "Categorical" : "Numerical";
                return Base(
                    "Variable type",
                    $"Is \"{p}\" categorical or numerical?",
                    "Is it a number measurement or a label?",
                    "Categorical = labels; Numerical = counts/measurements.",
                    ans,
                    H("Categorical = names/labels", "Numerical = counts/measures"),
                    S($"{p} ⇒ {ans}"),
                    $"{ans}.",
                    TextUtil.Mistakes("Calling everything numerical", "Mixing count vs category"),
                    false, "None"
                );
            }
        });

        // 19 Simple relative frequency
        t.Add(new Template {
            id="E_REL_FREQ", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                int total = R(20, 61);
                int count = R(1, Math.Min(25, total));
                double rf = (double)count / total;
                return Base(
                    "Relative frequency",
                    $"A category appears {count} times out of {total}. Find relative frequency (nearest hundredth).",
                    "Count/total.",
                    "Relative frequency = count ÷ total.",
                    Fmt(Math.Round(rf,2)),
                    H("Relative frequency = count/total"),
                    S($"{count}/{total} = {Fmt(Math.Round(rf,2))}"),
                    $"Relative frequency ≈ {Fmt(Math.Round(rf,2))}.",
                    TextUtil.Mistakes("Using total/count", "Not rounding"),
                    false, "None"
                );
            }
        });

        // 20 Simple bar chart / histogram concept (no diagram)
        t.Add(new Template {
            id="E_HISTOGRAM_USED_FOR", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Histogram use",
                    "A histogram is mainly used for which type of data?",
                    "What kind of data goes in a histogram?",
                    "Histograms display distributions of numerical data using bins.",
                    "Numerical data (grouped into intervals)",
                    H("Histogram = numerical distribution", "Bars touch (bins)"),
                    S("Use histogram for numerical data grouped into ranges."),
                    "Numerical data grouped into intervals.",
                    TextUtil.Mistakes("Saying categorical labels", "Confusing with bar chart"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // MEDIUM (21..40): conditional probability, Bayes, expected value, binomial, z-scores
        // ============================================================

        // 21 Conditional probability P(A|B) [web:51]
        t.Add(new Template {
            id="M_CONDITIONAL", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                double pAB = Math.Round(RD(0.05, 0.4), 2);
                double pB  = Math.Round(RD(pAB + 0.05, 0.9), 2);
                double pA_given_B = Math.Round(pAB / pB, 2);
                return Base(
                    "Conditional probability",
                    $"If P(A and B)={Fmt(pAB)} and P(B)={Fmt(pB)}, find P(A|B).",
                    "Use P(A|B)=P(A∩B)/P(B).",
                    "Conditional probability formula. [web:51]",
                    Fmt(pA_given_B),
                    H("P(A|B)=P(A∩B)/P(B)"),
                    S($"P(A|B) = {Fmt(pAB)} / {Fmt(pB)} = {Fmt(pA_given_B)}"),
                    $"P(A|B) = {Fmt(pA_given_B)}.",
                    TextUtil.Mistakes("Dividing by P(A)", "Using P(A)+P(B)"),
                    false, "None"
                );
            }
        });

        // 22 Independence check: if P(A|B)=P(A) [web:57]
        t.Add(new Template {
            id="M_INDEPENDENCE_CHECK", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                double pA = Math.Round(RD(0.2, 0.8), 2);
                double pA_given_B = (R(0,2)==0) ? pA : Math.Round(Math.Min(0.99, pA + RD(0.05, 0.2)), 2);
                string ans = (Math.Abs(pA_given_B - pA) < 0.0001) ? "Independent" : "Not independent";
                return Base(
                    "Independence test",
                    $"Given P(A)={Fmt(pA)} and P(A|B)={Fmt(pA_given_B)}, are A and B independent?",
                    "If conditional equals original, it's independent.",
                    "Independence: P(A|B)=P(A). [web:57]",
                    ans,
                    H("Independent if P(A|B)=P(A)"),
                    S($"Compare {Fmt(pA_given_B)} to {Fmt(pA)}", $"Result: {ans}"),
                    ans + ".",
                    TextUtil.Mistakes("Thinking any two events are independent", "Comparing P(B|A) instead without data"),
                    false, "None"
                );
            }
        });

        // 23 Bayes theorem [web:51]
        t.Add(new Template {
            id="M_BAYES", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                double pA = Math.Round(RD(0.1, 0.6), 2);
                double pB_given_A = Math.Round(RD(0.2, 0.9), 2);
                double pB = Math.Round(RD(0.2, 0.9), 2);
                double pA_given_B = Math.Round((pB_given_A * pA) / pB, 2);
                return Base(
                    "Bayes' theorem",
                    $"Given P(A)={Fmt(pA)}, P(B|A)={Fmt(pB_given_A)}, and P(B)={Fmt(pB)}, find P(A|B).",
                    "Update probability using Bayes' formula.",
                    "Bayes: P(A|B)=P(B|A)P(A)/P(B). [web:51]",
                    Fmt(pA_given_B),
                    H("P(A|B)=P(B|A)P(A)/P(B)"),
                    S($"P(A|B) = {Fmt(pB_given_A)}×{Fmt(pA)}/{Fmt(pB)} = {Fmt(pA_given_B)}"),
                    $"P(A|B) = {Fmt(pA_given_B)}.",
                    TextUtil.Mistakes("Multiplying by P(B)", "Swapping A and B"),
                    false, "None"
                );
            }
        });

        // 24 Expected value from simple discrete table (2-3 outcomes)
        t.Add(new Template {
            id="M_EXPECTED_VALUE_TABLE", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int x1 = R(0, 6);
                int x2 = x1 + R(1, 6);
                int x3 = x2 + R(1, 6);
                double p1 = Math.Round(RD(0.1, 0.6), 2);
                double p2 = Math.Round(RD(0.1, 0.6), 2);
                double p3 = Math.Round(1 - p1 - p2, 2);
                if (p3 <= 0) { p1 = 0.2; p2 = 0.3; p3 = 0.5; }
                double ev = x1*p1 + x2*p2 + x3*p3;
                return Base(
                    "Expected value",
                    $"A random variable X takes values {x1}, {x2}, {x3} with probabilities {Fmt(p1)}, {Fmt(p2)}, {Fmt(p3)}. Find E[X].",
                    "Multiply each value by its probability and add.",
                    "Expected value = Σ x·P(x).",
                    Fmt(Math.Round(ev,2)),
                    H("E[X]=Σ x·P(x)", "Probabilities should sum to 1"),
                    S($"{x1}·{Fmt(p1)} + {x2}·{Fmt(p2)} + {x3}·{Fmt(p3)} = {Fmt(Math.Round(ev,2))}"),
                    $"E[X] ≈ {Fmt(Math.Round(ev,2))}.",
                    TextUtil.Mistakes("Adding x values without probabilities", "Probabilities not summing to 1"),
                    false, "None"
                );
            }
        });

        // 25 Binomial probability P(X=k)
        t.Add(new Template {
            id="M_BINOMIAL_PMF", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int n = R(4, 11);
                int k = R(0, n+1);
                double p = Math.Round(RD(0.2, 0.8), 2);
                double ans = BinomP(n, k, p);
                return Base(
                    "Binomial probability",
                    $"Let X~Binomial(n={n}, p={Fmt(p)}). Find P(X={k}) (nearest thousandth).",
                    "Use C(n,k)p^k(1-p)^(n-k).",
                    "Binomial pmf.",
                    Fmt(Math.Round(ans,3)),
                    H("P(X=k)=C(n,k)p^k(1-p)^(n-k)"),
                    S($"C({n},{k})={nCr(n,k)}",
                      $"P = {nCr(n,k)}·{Fmt(p)}^{k}·{Fmt(1-p)}^{n-k}",
                      $"≈ {Fmt(Math.Round(ans,3))}"),
                    $"P(X={k}) ≈ {Fmt(Math.Round(ans,3))}.",
                    TextUtil.Mistakes("Using permutations instead of combinations", "Using (1-p)^k"),
                    false, "None"
                );
            }
        });

        // 26 Binomial mean np [web:52]
        t.Add(new Template {
            id="M_BINOMIAL_MEAN", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int n = R(5, 31);
                double p = Math.Round(RD(0.1, 0.9), 2);
                double mu = n * p;
                return Base(
                    "Binomial mean",
                    $"If X~Binomial(n={n}, p={Fmt(p)}), find E[X].",
                    "For binomial, mean is n·p.",
                    "Binomial mean: E[X]=np. [web:52]",
                    Fmt(Math.Round(mu,2)),
                    H("Binomial mean: μ=np"),
                    S($"{n}×{Fmt(p)} = {Fmt(Math.Round(mu,2))}"),
                    $"E[X] = {Fmt(Math.Round(mu,2))}.",
                    TextUtil.Mistakes("Using n(1-p)", "Rounding too early"),
                    false, "None"
                );
            }
        });

        // 27 Binomial variance np(1-p)
        t.Add(new Template {
            id="M_BINOMIAL_VARIANCE", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int n = R(5, 31);
                double p = Math.Round(RD(0.1, 0.9), 2);
                double var = n * p * (1 - p);
                return Base(
                    "Binomial variance",
                    $"If X~Binomial(n={n}, p={Fmt(p)}), find Var(X).",
                    "Var = np(1-p).",
                    "Binomial variance formula.",
                    Fmt(Math.Round(var,2)),
                    H("Var(X)=np(1-p)"),
                    S($"{n}×{Fmt(p)}×{Fmt(1-p)} = {Fmt(Math.Round(var,2))}"),
                    $"Var(X) = {Fmt(Math.Round(var,2))}.",
                    TextUtil.Mistakes("Using np", "Using (1-p)^2"),
                    false, "None"
                );
            }
        });

        // 28 Z-score
        t.Add(new Template {
            id="M_Z_SCORE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                double x = Math.Round(RD(40, 90), 1);
                double mu = Math.Round(RD(50, 80), 1);
                double sd = Math.Round(RD(4, 15), 1);
                double z = (x - mu) / sd;
                return Base(
                    "Z-score",
                    $"A value is x={Fmt(x)}, mean μ={Fmt(mu)}, SD σ={Fmt(sd)}. Find z (nearest hundredth).",
                    "z tells how many SDs from the mean.",
                    "z=(x−μ)/σ (standard score).",
                    Fmt(Math.Round(z,2)),
                    H("z = (x−μ)/σ"),
                    S($"z = ({Fmt(x)} − {Fmt(mu)}) / {Fmt(sd)} = {Fmt(Math.Round(z,2))}"),
                    $"z ≈ {Fmt(Math.Round(z,2))}.",
                    TextUtil.Mistakes("Using μ−x", "Dividing by variance instead of SD"),
                    false, "None"
                );
            }
        });

        // 29 Normal probability approx: P(Z<z)
        t.Add(new Template {
            id="M_NORMAL_CDF_APPROX", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double z = Math.Round(RD(-2.0, 2.0), 2);
                double p = NormalCdfApprox(z);
                return Base(
                    "Normal probability (approx)",
                    $"For Z~N(0,1), estimate P(Z < {Fmt(z)}).",
                    "Use CDF (z-table idea).",
                    "Standard normal CDF value (approx).",
                    Fmt(Math.Round(p,3)),
                    H("Standard normal CDF gives P(Z<z)"),
                    S($"P(Z<{Fmt(z)}) ≈ {Fmt(Math.Round(p,3))}"),
                    $"Approx probability ≈ {Fmt(Math.Round(p,3))}.",
                    TextUtil.Mistakes("Using 1−P instead", "Reading z-table wrong side"),
                    false, "None"
                );
            }
        });

        // 30 Normal probability between: P(a<Z<b)
        t.Add(new Template {
            id="M_NORMAL_BETWEEN", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double a = Math.Round(RD(-1.8, 0.5), 2);
                double b = Math.Round(RD(0.6, 2.0), 2);
                double p = NormalCdfApprox(b) - NormalCdfApprox(a);
                return Base(
                    "Normal between (approx)",
                    $"For Z~N(0,1), estimate P({Fmt(a)} < Z < {Fmt(b)}).",
                    "Subtract CDF values.",
                    "P(a<Z<b)=Φ(b)−Φ(a).",
                    Fmt(Math.Round(p,3)),
                    H("P(a<Z<b)=Φ(b)−Φ(a)"),
                    S($"Φ({Fmt(b)})−Φ({Fmt(a)}) ≈ {Fmt(Math.Round(p,3))}"),
                    $"Approx probability ≈ {Fmt(Math.Round(p,3))}.",
                    TextUtil.Mistakes("Adding Φ(a) and Φ(b)", "Swapping a and b"),
                    false, "None"
                );
            }
        });

        // 31 Interpreting correlation sign
        t.Add(new Template {
            id="M_CORRELATION_SIGN", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                string[] scen = {
                    "As hours studied increase, test scores tend to increase.",
                    "As speed increases, travel time for a fixed distance tends to decrease.",
                    "As temperature increases, ice cream sales tend to increase.",
                    "As number of absences increases, grades tend to decrease."
                };
                string s = scen[R(0, scen.Length)];
                string ans = s.Contains("decrease") && s.Contains("increase") ? "Negative" : "Positive";
                // better handle “increase increase” positive and “increase decrease” negative
                if (s.Contains("increase") && s.Contains("decrease")) ans = "Negative";
                if (s.Contains("increase") && !s.Contains("decrease")) ans = "Positive";
                return Base(
                    "Correlation direction",
                    s + " Is the correlation positive or negative?",
                    "Do they move together or opposite?",
                    "Positive: move together, Negative: move opposite.",
                    ans,
                    H("Positive: both up/down together", "Negative: one up, other down"),
                    S($"This describes a {ans.ToLower()} relationship."),
                    $"{ans} correlation.",
                    TextUtil.Mistakes("Mixing up positive/negative", "Thinking correlation means causation"),
                    false, "None"
                );
            }
        });

        // 32 Compute covariance sign (quick)
        t.Add(new Template {
            id="M_COV_SIGN", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "Covariance sign",
                    "If two variables tend to increase together, is covariance positive or negative?",
                    "Same-direction movement gives what sign?",
                    "Same-direction variation ⇒ positive covariance.",
                    "Positive",
                    H("Same direction ⇒ positive", "Opposite direction ⇒ negative"),
                    S("If they increase together, covariance is positive."),
                    "Positive.",
                    TextUtil.Mistakes("Answering negative", "Confusing with variance"),
                    false, "None"
                );
            }
        });

        // 33 Probability tree style: two coin flips P(exactly one head)
        t.Add(new Template {
            id="M_COIN_EXACTLY_ONE_HEAD", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Coin probability",
                    "Flip a fair coin twice. Find P(exactly one head).",
                    "Outcomes: HT or TH.",
                    "There are 4 equally likely outcomes.",
                    "1/2",
                    H("HH, HT, TH, TT", "Exactly one head: HT or TH"),
                    S("Favorable=2, total=4 ⇒ 2/4=1/2"),
                    "Probability = 1/2.",
                    TextUtil.Mistakes("Answering 1/4", "Counting HH too"),
                    false, "None"
                );
            }
        });

        // 34 Law of total probability (2-part partition)
        t.Add(new Template {
            id="M_TOTAL_PROBABILITY", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                double pB = Math.Round(RD(0.2, 0.8), 2);
                double pNotB = Math.Round(1 - pB, 2);
                double pA_given_B = Math.Round(RD(0.1, 0.9), 2);
                double pA_given_notB = Math.Round(RD(0.1, 0.9), 2);
                double pA = Math.Round(pA_given_B*pB + pA_given_notB*pNotB, 2);
                return Base(
                    "Total probability",
                    $"If P(B)={Fmt(pB)}, P(A|B)={Fmt(pA_given_B)}, and P(A|Bᶜ)={Fmt(pA_given_notB)}, find P(A).",
                    "Use weighted average over B and not B.",
                    "P(A)=P(A|B)P(B)+P(A|Bᶜ)P(Bᶜ).",
                    Fmt(pA),
                    H("P(A)=P(A|B)P(B)+P(A|Bᶜ)P(Bᶜ)"),
                    S($"P(A) = {Fmt(pA_given_B)}·{Fmt(pB)} + {Fmt(pA_given_notB)}·{Fmt(pNotB)}",
                      $"= {Fmt(pA)}"),
                    $"P(A) = {Fmt(pA)}.",
                    TextUtil.Mistakes("Adding conditionals without weights", "Using P(B) twice"),
                    false, "None"
                );
            }
        });

        // 35 Expected value of binomial (again) story
        t.Add(new Template {
            id="M_BINOMIAL_STORY_EXPECTED", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int n = R(10, 51);
                double p = Math.Round(RD(0.1, 0.6), 2);
                double mu = n*p;
                return Base(
                    "Expected successes",
                    $"A player has success probability p={Fmt(p)} each try. Over n={n} tries, how many successes do you expect?",
                    "Expected = n·p.",
                    "For binomial, expected successes is np. [web:52]",
                    Fmt(Math.Round(mu,1)),
                    H("Expected = n·p"),
                    S($"{n}×{Fmt(p)} = {Fmt(Math.Round(mu,1))}"),
                    $"Expected successes ≈ {Fmt(Math.Round(mu,1))}.",
                    TextUtil.Mistakes("Using n(1-p)", "Rounding to int too early"),
                    false, "None"
                );
            }
        });

        // 36 Margin of error for mean (given z, sigma known): ME = z*sigma/sqrt(n)
        t.Add(new Template {
            id="M_ME_MARGIN_ERROR", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double z = new double[]{1.64, 1.96, 2.58}[R(0,3)];
                double sigma = Math.Round(RD(2, 20), 1);
                int n = R(20, 201);
                double me = z * sigma / Math.Sqrt(n);
                return Base(
                    "Margin of error (mean)",
                    $"For a mean estimate with known σ={Fmt(sigma)}, sample size n={n}, and z*={Fmt(z)}, find margin of error (nearest hundredth).",
                    "ME = z*·σ/√n.",
                    "Use the margin of error formula for known σ.",
                    Fmt(Math.Round(me,2)),
                    H("ME = z*·σ/√n"),
                    S($"ME = {Fmt(z)}×{Fmt(sigma)}/√{n} ≈ {Fmt(Math.Round(me,2))}"),
                    $"ME ≈ {Fmt(Math.Round(me,2))}.",
                    TextUtil.Mistakes("Multiplying by √n", "Using variance instead of σ"),
                    false, "None"
                );
            }
        });

        // 37 Confidence interval for mean: xbar ± ME
        t.Add(new Template {
            id="M_CONFIDENCE_INTERVAL_MEAN", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double xbar = Math.Round(RD(40, 90), 1);
                double me = Math.Round(RD(1, 8), 2);
                double lo = Math.Round(xbar - me, 2);
                double hi = Math.Round(xbar + me, 2);
                return Base(
                    "Confidence interval",
                    $"A sample mean is x̄={Fmt(xbar)} with margin of error ME={Fmt(me)}. Find the confidence interval.",
                    "Lower = x̄−ME, Upper = x̄+ME.",
                    "CI = x̄ ± ME.",
                    $"({Fmt(lo)}, {Fmt(hi)})",
                    H("CI = x̄ − ME to x̄ + ME"),
                    S($"Lower = {Fmt(xbar)} − {Fmt(me)} = {Fmt(lo)}",
                      $"Upper = {Fmt(xbar)} + {Fmt(me)} = {Fmt(hi)}"),
                    $"CI = ({Fmt(lo)}, {Fmt(hi)}).",
                    TextUtil.Mistakes("Swapping lower/upper", "Adding ME twice"),
                    false, "None"
                );
            }
        });

        // 38 Type I vs Type II error concept
        t.Add(new Template {
            id="M_TYPE_I_ERROR", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "Type I error",
                    "In hypothesis testing, what is a Type I error?",
                    "Is it a false positive or false negative?",
                    "Type I error = rejecting a true null hypothesis (false positive).",
                    "Rejecting a true null (false positive)",
                    H("Type I = false positive", "Reject H0 when H0 is true"),
                    S("Type I error occurs when you reject H0 even though it is actually true."),
                    "Rejecting a true null hypothesis (false positive).",
                    TextUtil.Mistakes("Calling it false negative", "Mixing with Type II"),
                    false, "None"
                );
            }
        });

        // 39 Type II concept
        t.Add(new Template {
            id="M_TYPE_II_ERROR", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "Type II error",
                    "In hypothesis testing, what is a Type II error?",
                    "Is it false positive or false negative?",
                    "Type II error = failing to reject a false null (false negative).",
                    "Failing to reject a false null (false negative)",
                    H("Type II = false negative", "Fail to reject H0 when H0 is false"),
                    S("Type II error occurs when you miss a real effect (you keep H0 but it is false)."),
                    "Failing to reject a false null hypothesis (false negative).",
                    TextUtil.Mistakes("Calling it false positive", "Thinking it means 'wrong test'"),
                    false, "None"
                );
            }
        });

        // 40 P-value meaning concept
        t.Add(new Template {
            id="M_PVALUE_MEANING", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "P-value meaning",
                    "What does a p-value represent (in words)?",
                    "Probability of data given the null hypothesis.",
                    "It is the probability of results at least as extreme as observed, assuming H0 is true.",
                    "Probability of results as/extreme assuming H0 true",
                    H("p-value assumes H0 is true", "It measures extremeness of data under H0"),
                    S("p-value = P(data at least as extreme | H0 true)."),
                    "It is the probability of getting results at least as extreme, assuming H0 is true.",
                    TextUtil.Mistakes("Calling it P(H0 is true)", "Calling it 'chance the study is wrong'"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // HARD (41..50): regression line, residuals, sampling, hypothesis test calculations, CLT-ish
        // ============================================================

        // 41 Simple linear regression prediction y = a + bx
        t.Add(new Template {
            id="H_REGRESSION_PREDICT", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                double a = Math.Round(RD(-10, 10), 1);
                double b = Math.Round(RD(0.5, 3.5), 2);
                double x = Math.Round(RD(1, 10), 1);
                double y = a + b*x;
                return Base(
                    "Regression prediction",
                    $"A regression line is ŷ = {Fmt(a)} + {Fmt(b)}x. Predict ŷ when x={Fmt(x)}.",
                    "Plug x into the line.",
                    "Prediction from regression line.",
                    Fmt(Math.Round(y,2)),
                    H("ŷ = a + bx", "Substitute x"),
                    S($"ŷ = {Fmt(a)} + {Fmt(b)}·{Fmt(x)} = {Fmt(Math.Round(y,2))}"),
                    $"Predicted ŷ ≈ {Fmt(Math.Round(y,2))}.",
                    TextUtil.Mistakes("Adding x instead of multiplying", "Using wrong sign"),
                    false, "None"
                );
            }
        });

        // 42 Residual = y - yhat
        t.Add(new Template {
            id="H_RESIDUAL", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                double y = Math.Round(RD(10, 50), 1);
                double yhat = Math.Round(RD(10, 50), 1);
                double r = y - yhat;
                return Base(
                    "Residual",
                    $"Observed y={Fmt(y)}, predicted ŷ={Fmt(yhat)}. Find residual.",
                    "Residual = observed - predicted.",
                    "Residual r = y − ŷ.",
                    Fmt(Math.Round(r,2)),
                    H("Residual = y − ŷ"),
                    S($"{Fmt(y)} − {Fmt(yhat)} = {Fmt(Math.Round(r,2))}"),
                    $"Residual = {Fmt(Math.Round(r,2))}.",
                    TextUtil.Mistakes("Using ŷ−y", "Taking absolute value automatically"),
                    false, "None"
                );
            }
        });

        // 43 Sampling bias concept
        t.Add(new Template {
            id="H_SAMPLING_BIAS", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Sampling bias",
                    "A survey about school lunch quality is done only by asking students in the cafeteria. What issue is this?",
                    "Who is missing from the sample?",
                    "This is selection bias (not representative).",
                    "Sampling/selection bias",
                    H("Sample must represent the population", "Avoid convenience-only sampling"),
                    S("Only surveying cafeteria students can miss students who avoid lunch, causing bias."),
                    "Sampling/selection bias (non-representative sample).",
                    TextUtil.Mistakes("Calling it random sampling", "Saying it's fine because large n"),
                    false, "None"
                );
            }
        });

        // 44 Central Limit idea (concept)
        t.Add(new Template {
            id="H_CLT_CONCEPT", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Central Limit Theorem (concept)",
                    "What happens to the sampling distribution of the mean as sample size gets large (in general)?",
                    "Does it look more normal?",
                    "By CLT, it becomes approximately normal (under broad conditions).",
                    "Approximately normal",
                    H("CLT: distribution of sample mean tends to normal as n grows"),
                    S("As n increases, the sampling distribution of the mean becomes approximately normal."),
                    "It becomes approximately normal.",
                    TextUtil.Mistakes("Saying population becomes normal", "Saying variance always becomes 0"),
                    false, "None"
                );
            }
        });

        // 45 One-sample z test statistic: z=(xbar-mu0)/(sigma/sqrt(n))
        t.Add(new Template {
            id="H_Z_TEST_STAT", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                double xbar = Math.Round(RD(45, 85), 1);
                double mu0  = Math.Round(RD(45, 85), 1);
                double sigma= Math.Round(RD(4, 18), 1);
                int n = R(20, 201);
                double z = (xbar - mu0) / (sigma / Math.Sqrt(n));
                return Base(
                    "z test statistic",
                    $"Compute z for x̄={Fmt(xbar)}, μ₀={Fmt(mu0)}, σ={Fmt(sigma)}, n={n}. (nearest hundredth)",
                    "Compute standardized difference.",
                    "z=(x̄−μ₀)/(σ/√n).",
                    Fmt(Math.Round(z,2)),
                    H("z=(x̄−μ₀)/(σ/√n)"),
                    S($"z=({Fmt(xbar)}−{Fmt(mu0)})/({Fmt(sigma)}/√{n}) = {Fmt(Math.Round(z,2))}"),
                    $"z ≈ {Fmt(Math.Round(z,2))}.",
                    TextUtil.Mistakes("Dividing by σ not σ/√n", "Using μ₀−x̄"),
                    false, "None"
                );
            }
        });

        // 46 Confidence level concept
        t.Add(new Template {
            id="H_CONF_LEVEL_MEANING", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Confidence level meaning",
                    "In words: what does a 95% confidence level mean?",
                    "Many intervals would capture the true mean.",
                    "About 95% of intervals from repeated samples would contain the true parameter.",
                    "95% of repeated-sample intervals contain the true value",
                    H("Confidence level is about the method over repetitions"),
                    S("If we repeat sampling many times, about 95% of constructed intervals would include the true parameter."),
                    "About 95% of repeated-sample intervals would contain the true value.",
                    TextUtil.Mistakes("Saying 95% chance the parameter is in THIS interval", "Saying 95% of data is in interval"),
                    false, "None"
                );
            }
        });

        // 47 Confounding variable concept
        t.Add(new Template {
            id="H_CONFOUNDING", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Confounding variable",
                    "A study finds people who carry lighters have more lung disease. What could explain this without lighters causing disease?",
                    "Think: what variable links both?",
                    "Smoking is a confounder: it increases lighter carrying and lung disease.",
                    "Smoking (confounding variable)",
                    H("Confounder affects both variables", "Correlation ≠ causation"),
                    S("Smoking increases likelihood of carrying a lighter and increases lung disease risk."),
                    "Smoking (a confounding variable).",
                    TextUtil.Mistakes("Saying lighters directly cause disease", "Ignoring third variables"),
                    false, "None"
                );
            }
        });

        // 48 Chi-square good fit degrees of freedom (k-1) concept
        t.Add(new Template {
            id="H_CHISQ_DF", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                int k = R(3, 9);
                int df = k - 1;
                return Base(
                    "Chi-square df",
                    $"A chi-square goodness-of-fit test has {k} categories. What are the degrees of freedom?",
                    "df = categories - 1.",
                    "For GOF, df = k − 1.",
                    df.ToString(),
                    H("GOF df = k − 1"),
                    S($"{k} − 1 = {df}"),
                    $"df = {df}.",
                    TextUtil.Mistakes("Using k", "Using n−1"),
                    false, "None"
                );
            }
        });

        // 49 Binomial normal approx condition concept (np and n(1-p) large)
        t.Add(new Template {
            id="H_BINOM_NORMAL_APPROX_COND", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Binomial → Normal (condition)",
                    "When is it reasonable to approximate a binomial distribution with a normal distribution?",
                    "Check expected successes and failures are large.",
                    "A common rule: np and n(1−p) should both be sufficiently large (often ≥10). [web:58]",
                    "When np and n(1−p) are both large (often ≥10)",
                    H("Check np and n(1-p)", "Both should be large for normal approx"),
                    S("If np and n(1−p) are both large (often ≥10), normal approximation is reasonable."),
                    "When np and n(1−p) are both large (often ≥10).",
                    TextUtil.Mistakes("Approximating for very small n", "Checking only np"),
                    false, "None"
                );
            }
        });

        // 50 Population vs sample parameter symbol concept
        t.Add(new Template {
            id="H_POP_VS_SAMPLE_SYMBOLS", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Population vs sample",
                    "Which symbol is typically used for population mean: μ or x̄?",
                    "Population uses Greek letter.",
                    "Population mean is μ; sample mean is x̄.",
                    "μ",
                    H("μ = population mean", "x̄ = sample mean"),
                    S("Population mean is μ."),
                    "μ",
                    TextUtil.Mistakes("Answering x̄", "Thinking symbols are interchangeable"),
                    false, "None"
                );
            }
        });

        return t;
    }

    static string SumText(int[] a)
    {
        int sum = 0;
        for (int i = 0; i < a.Length; i++) sum += a[i];
        return $"{Join(a)} = {sum}";
    }
}
