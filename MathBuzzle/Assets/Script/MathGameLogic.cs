using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class MathGameLogic
{
    public enum EndReason { TimeUp, WrongAnswer }

    public readonly struct Problem
    {
        public readonly string Category;
        public readonly string QuestionText;
        public readonly int Answer;
        public readonly int MaxTime;

        public Problem(string category, string questionText, int answer, int maxTime)
        {
            Category = category;
            QuestionText = questionText;
            Answer = answer;
            MaxTime = maxTime;
        }
    }

    public int Points { get; private set; }
    public int BestStreak { get; private set; }
    public int Streak { get; private set; }
    public int Level { get; private set; } = 1;

    public int TimeLeft { get; private set; }
    public int MaxTime { get; private set; }

    public int SolveCount { get; private set; }
    public int Target { get; private set; } = 10;

    public Problem CurrentProblem { get; private set; }

    // NEW: if wrong answer at/above this level => reset to Level 1.
    public int ResetToLevel1OnWrongAtOrAboveLevel { get; set; } = 5;

    // IMPORTANT: Signatures must match MathematicsHome.cs subscriptions. [file:3]
    public event Action StateChanged;            // UI refresh
    public event Action<Problem> ProblemChanged; // new question
    public event Action<float> TimeRatioChanged; // 0..1
    public event Action LevelUp;                 // show level up modal
    public event Action<EndReason> GameEnded;    // show game over modal

    readonly System.Random rng;

    public MathGameLogic(int seed = 99)
    {
        rng = new System.Random(seed);
    }

    public void LoadPrefs()
    {
        Points = PlayerPrefs.GetInt("mp_pts", 0);
        BestStreak = PlayerPrefs.GetInt("mp_best", 0);
        StateChanged?.Invoke();
    }

    public void SavePrefs()
    {
        PlayerPrefs.SetInt("mp_pts", Points);
        PlayerPrefs.SetInt("mp_best", BestStreak);
        PlayerPrefs.Save();
    }

    public void StartNewRun()
    {
        Streak = 0;
        SolveCount = 0;
        Target = 10;
        NewProblem();
        StateChanged?.Invoke();
    }

    public void ResetRunToLevel1()
    {
        Level = 1;
        StartNewRun();
    }

    public void TickOneSecond()
    {
        if (TimeLeft <= 0) return;

        TimeLeft--;
        TimeRatioChanged?.Invoke(MaxTime <= 0 ? 0f : Mathf.Clamp01((float)TimeLeft / MaxTime));

        if (TimeLeft <= 0)
            GameEnded?.Invoke(EndReason.TimeUp);
    }

    public bool SubmitAnswer(string userInput)
    {
        if (string.IsNullOrEmpty(userInput)) return false;

        // Digits-only keypad + int parse (your UI) [file:3]
        bool ok = int.TryParse(userInput, out int val) && val == CurrentProblem.Answer;

        if (ok)
        {
            Streak++;
            SolveCount++;
            Points += 5;

            if (Streak > BestStreak) BestStreak = Streak;
            SavePrefs();

            if (SolveCount >= Target)
            {
                Level++;
                SolveCount = 0;
                Target = Mathf.Min(50, Level * 10);
                LevelUp?.Invoke();
            }
            else
            {
                NewProblem();
            }

            StateChanged?.Invoke();
            return true;
        }

        // WRONG ANSWER:
        if (Level >= ResetToLevel1OnWrongAtOrAboveLevel)
        {
            ResetRunToLevel1();   // Level=1 and new problem
        }

        GameEnded?.Invoke(EndReason.WrongAnswer);
        return false;
    }

    public bool CanReviveWithPoints(int cost) => Points >= cost;

    public void ReviveWithPoints(int cost)
    {
        if (Points < cost) return;

        Points -= cost;
        SavePrefs();

        NewProblem();
        StateChanged?.Invoke();
    }

    public void GrantAdReward(int amount)
    {
        Points += amount;
        SavePrefs();
        StateChanged?.Invoke();
    }

    public void ContinueAfterLevelUp()
    {
        NewProblem();
        StateChanged?.Invoke();
    }

    void NewProblem()
    {
        var p = GenerateProblem(Level);
        CurrentProblem = p;

        MaxTime = p.MaxTime;
        TimeLeft = MaxTime;

        ProblemChanged?.Invoke(p);
        TimeRatioChanged?.Invoke(1f);
    }

    // -------------------- Difficulty / Limits --------------------
    // Your input is limited to 5 chars in MathematicsHome.cs, so keep answers <= 9999 ideally. [file:3]
    const int MaxAnswer = 9999;

    static int TierFromLevel(int level) => (level - 1) / 5 + 1; // every 5 levels a new tier
    static int Clamp(int v, int min, int max) => Mathf.Clamp(v, min, max);
    static bool IsGeniusTier(int tier) => tier >= 6; // levels 26+

    // -------------------- Complex pool (220 slots => 200+ variants) --------------------
    enum ComplexTemplate
    {
        MulPlus_ParenPlusQ,      // (a×b) + (v + ?) = u
        MulPlus_ParenMinusQ,     // (a×b) + (v - ?) = u
        MulQ_Plus_ParenPlus,     // (a×?) + (v + b) = u
        ParenPlus_MulPlusQ,      // (a + b)×c + ? = u
        ParenMinus_MulPlusQ,     // (a - b)×c + ? = u
        Mix_NoParen_Q,           // a + b×c - ? = u
        DivExact_ParenPlusQ,     // (a÷b) + (v + ?) = u
        TwoStepEquation,         // ax + b = c (x=?)
        LinearWithDivision,      // (ax+b)÷c = u (x=?)
        ChainConstraint          // a×?=b AND ?+c=d
    }

    static readonly ComplexTemplate[] ComplexPool = BuildComplexPool();

    static ComplexTemplate[] BuildComplexPool()
    {
        var list = new List<ComplexTemplate>(220);

        void Add(ComplexTemplate t, int count)
        {
            for (int i = 0; i < count; i++) list.Add(t);
        }

        // Total 220
        Add(ComplexTemplate.MulPlus_ParenPlusQ, 45);
        Add(ComplexTemplate.MulPlus_ParenMinusQ, 25);
        Add(ComplexTemplate.MulQ_Plus_ParenPlus, 35);
        Add(ComplexTemplate.ParenPlus_MulPlusQ, 20);
        Add(ComplexTemplate.ParenMinus_MulPlusQ, 10);
        Add(ComplexTemplate.Mix_NoParen_Q, 30);
        Add(ComplexTemplate.DivExact_ParenPlusQ, 20);
        Add(ComplexTemplate.TwoStepEquation, 15);
        Add(ComplexTemplate.LinearWithDivision, 10);
        Add(ComplexTemplate.ChainConstraint, 10);

        return list.ToArray();
    }

    // -------------------- Helpers to keep equations valid --------------------
    static int Rand(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive);
    static int ForcePositive(int value, int fallback = 1) => value <= 0 ? fallback : value;

    static int ClampAnswer(int ans)
    {
        if (ans < 0) return 0;
        if (ans > MaxAnswer) return MaxAnswer;
        return ans;
    }

    // -------------------- Genius problems (square / sqrt) --------------------
    Problem GenSquare(int tier)
    {
        int maxA = Mathf.FloorToInt(Mathf.Sqrt(MaxAnswer));
        int a = Rand(8, Mathf.Min(maxA + 1, 15 + tier));
        int ans = a * a;
        return new Problem("SQUARE", $"{a}²", ans, 30);
    }

    Problem GenSquareRoot(int tier)
    {
        int maxA = Mathf.FloorToInt(Mathf.Sqrt(MaxAnswer));
        int a = Rand(10, Mathf.Min(maxA + 1, 20 + tier));
        int n = a * a;
        return new Problem("SQUARE ROOT", $"√{n}", a, 42);
    }

    Problem Gen_SqrtInside_SolveQ(int tier)
    {
        int maxA = Mathf.FloorToInt(Mathf.Sqrt(MaxAnswer));
        int a = Rand(10, Mathf.Min(maxA + 1, 20 + tier));
        int n = a * a;

        int q = Rand(5 + tier, 60 + tier * 10);
        int u = a + q;

        if (u > MaxAnswer)
        {
            q = 10 + tier;
            u = a + q;
        }

        return new Problem("SQRT SOLVE ?", $"√{n} + ? = {u}", q, 55);
    }

    // -------------------- Ultra complex generators --------------------
    Problem Gen_NestedBrackets_SolveQ(int tier)
    {
        int a = Rand(2, Mathf.Min(10 + tier, 25));
        int b = Rand(2, Mathf.Min(10 + tier, 25));
        int c = Rand(2, Mathf.Min(10 + tier, 25));
        int d = Rand(2, Mathf.Min(10 + tier, 25));

        int left = (a * b) + (c * d);
        int v = Rand(10, 40 + tier * 10);
        int q = Rand(5 + tier, 40 + tier * 10);
        int u = left - (v + q);

        if (u <= 0)
        {
            q = Mathf.Max(1, left - v - 1);
            u = 1;
        }

        if (q > MaxAnswer)
        {
            q = Mathf.Min(MaxAnswer, 100 + tier * 10);
            u = left - (v + q);
            u = ForcePositive(u, 1);
        }

        return new Problem("NESTED SOLVE ?", $"(({a}×{b}) + ({c}×{d})) - ({v} + ?) = {u}", q, 70);
    }

    Problem Gen_LinearWithDivision_SolveX(int tier)
    {
        int x = Rand(2, 8 + tier);
        int a = Rand(2, Mathf.Min(8 + tier, 25));
        int c = Rand(2, Mathf.Min(8 + tier, 20));
        int b = Rand(0, 40 + tier * 10);

        int numerator = a * x + b;
        int rem = numerator % c;
        if (rem != 0) numerator += (c - rem);

        int u = numerator / c;
        b = numerator - a * x;

        if (u > MaxAnswer)
        {
            x = 2 + tier;
            numerator = a * x + b;
            rem = numerator % c;
            if (rem != 0) numerator += (c - rem);
            u = numerator / c;
            b = numerator - a * x;
        }

        return new Problem("EQUATION+", $"({a}x + {b}) ÷ {c} = {u} (x=?)", x, 75);
    }

    Problem Gen_ChainConstraint_FindQ(int tier)
    {
        int q = Rand(3 + tier, 25 + tier * 6);
        int a = Rand(2, Mathf.Min(10 + tier, 18));
        int b = a * q;
        int c = Rand(5, 40 + tier * 8);
        int d = q + c;

        if (b > MaxAnswer || d > MaxAnswer)
        {
            q = Mathf.Min(99, 10 + tier);
            a = 2 + (tier % 6);
            b = a * q;
            c = 10 + tier * 2;
            d = q + c;
        }

        return new Problem("CHAIN ?", $"Find ? : {a}×?={b} AND ?+{c}={d}", q, 80);
    }

    // -------------------- Complex pool generator --------------------
    Problem GenerateComplex(int tier)
    {
        var t = ComplexPool[Rand(0, ComplexPool.Length)];
        int a, b, c, v, u, q, ans;

        switch (t)
        {
            case ComplexTemplate.MulPlus_ParenPlusQ:
                a = Rand(2, Mathf.Min(8 + tier, 25));
                b = Rand(2, Mathf.Min(8 + tier, 25));
                v = Rand(5, 30 + tier * 8);
                q = Rand(3 + tier, 25 + tier * 10);
                u = a * b + v + q;
                if (u > MaxAnswer) { q = 5 + tier; u = a * b + v + q; }
                return new Problem("SOLVE ?", $"({a}×{b}) + ({v} + ?) = {u}", q, 40);

            case ComplexTemplate.MulPlus_ParenMinusQ:
                a = Rand(2, Mathf.Min(8 + tier, 25));
                b = Rand(2, Mathf.Min(8 + tier, 25));
                v = Rand(20, 60 + tier * 10);
                q = Rand(3 + tier, Mathf.Min(v - 1, 40 + tier * 10));
                u = a * b + (v - q);
                if (u > MaxAnswer) { q = 5 + tier; u = a * b + (v - q); }
                return new Problem("SOLVE ?", $"({a}×{b}) + ({v} - ?) = {u}", q, 42);

            case ComplexTemplate.MulQ_Plus_ParenPlus:
                a = Rand(2, Mathf.Min(8 + tier, 20));
                ans = Rand(2 + tier, 20 + tier * 6);
                v = Rand(5, 50 + tier * 10);
                b = Rand(2, 30 + tier * 8);
                u = a * ans + (v + b);
                if (u > MaxAnswer) { ans = 3 + tier; u = a * ans + (v + b); }
                return new Problem("SOLVE ?", $"({a}×?) + ({v} + {b}) = {u}", ans, 45);

            case ComplexTemplate.ParenPlus_MulPlusQ:
                a = Rand(2, 30 + tier * 5);
                b = Rand(2, 30 + tier * 5);
                c = Rand(2, Mathf.Min(8 + tier, 20));
                q = Rand(3 + tier, 40 + tier * 10);
                u = (a + b) * c + q;
                if (u > MaxAnswer) { q = 5 + tier; u = (a + b) * c + q; }
                return new Problem("SOLVE ?", $"({a} + {b})×{c} + ? = {u}", q, 46);

            case ComplexTemplate.ParenMinus_MulPlusQ:
                a = Rand(10, 60 + tier * 8);
                b = Rand(2, a);
                c = Rand(2, Mathf.Min(8 + tier, 20));
                q = Rand(3 + tier, 40 + tier * 10);
                u = (a - b) * c + q;
                if (u > MaxAnswer) { q = 5 + tier; u = (a - b) * c + q; }
                return new Problem("SOLVE ?", $"({a} - {b})×{c} + ? = {u}", q, 46);

            case ComplexTemplate.Mix_NoParen_Q:
                a = Rand(10, 80 + tier * 10);
                b = Rand(2, 12 + tier);
                c = Rand(2, 12 + tier);
                q = Rand(3 + tier, 40 + tier * 10);
                u = a + (b * c) - q;
                if (u <= 0) { q = Mathf.Max(1, a + (b * c) - 1); u = 1; }
                if (u > MaxAnswer) { q = 5 + tier; u = a + (b * c) - q; if (u <= 0) u = 1; }
                return new Problem("SOLVE ?", $"{a} + {b}×{c} - ? = {u}", q, 45);

            case ComplexTemplate.DivExact_ParenPlusQ:
                b = Rand(2, 10 + tier);
                ans = Rand(2, Clamp(25 + tier * 10, 60, 400));
                a = b * ans;
                v = Rand(5, 30 + tier * 10);
                q = Rand(3 + tier, 25 + tier * 10);
                u = (a / b) + v + q;
                if (u > MaxAnswer) { q = 5 + tier; u = (a / b) + v + q; }
                return new Problem("SOLVE ?", $"({a}÷{b}) + ({v} + ?) = {u}", q, 48);

            case ComplexTemplate.TwoStepEquation:
            {
                int x = Rand(2, 10 + tier);
                a = Rand(2, 6 + tier);
                b = Rand(0, 30 + tier * 10);
                c = a * x + b;
                return new Problem("EQUATION", $"{a}x + {b} = {c} (x=?)", x, 55);
            }

            case ComplexTemplate.LinearWithDivision:
                return Gen_LinearWithDivision_SolveX(tier);

            default: // ChainConstraint
                return Gen_ChainConstraint_FindQ(tier);
        }
    }

    // -------------------- Main generator --------------------
    Problem GenerateProblem(int level)
    {
        int tier = TierFromLevel(level);

        if (level == 1)
        {
            int a = Rand(1, 11);
            int b = Rand(1, 11);
            return new Problem("ADDITION", $"{a} + {b}", a + b, 15);
        }

        if (level == 2)
        {
            int a = Rand(5, 25);
            int b = Rand(0, a);
            return new Problem("SUBTRACTION", $"{a} - {b}", a - b, 20);
        }

        if (IsGeniusTier(tier))
        {
            int rr = Rand(0, 100);
            if (rr < 12) return GenSquareRoot(tier);
            if (rr < 22) return GenSquare(tier);
            if (rr < 32) return Gen_SqrtInside_SolveQ(tier);
            if (rr < 50) return Gen_NestedBrackets_SolveQ(tier);
            if (rr < 68) return Gen_LinearWithDivision_SolveX(tier);
            if (rr < 82) return Gen_ChainConstraint_FindQ(tier);
            return GenerateComplex(tier);
        }

        if (tier >= 3)
        {
            int complexChance = Clamp(25 + tier * 5, 35, 65);
            if (Rand(0, 100) < complexChance)
                return GenerateComplex(tier);
        }

        int roll = Rand(0, 100);
        int addMax = Clamp(20 + tier * 25, 40, 800);
        int mulMax = Clamp(12 + tier * 3, 15, 60);

        if (roll < 35)
        {
            int a = Rand(10, addMax);
            int b = Rand(10, addMax);
            int ans = a + b;
            if (ans > MaxAnswer) { a /= 2; b /= 2; ans = a + b; }
            return new Problem("ADDITION", $"{a} + {b}", ans, 18);
        }

        if (roll < 65)
        {
            int a = Rand(20, addMax);
            int b = Rand(0, a);
            return new Problem("SUBTRACTION", $"{a} - {b}", a - b, 20);
        }

        if (roll < 90)
        {
            int a = Rand(2, mulMax);
            int b = Rand(2, mulMax);
            int ans = a * b;

            if (ans > MaxAnswer)
            {
                a = Rand(2, 30);
                b = Rand(2, 30);
                ans = a * b;
            }

            return new Problem("MULTIPLICATION", $"{a} × {b}", ans, 26);
        }
        else
        {
            int b = Rand(2, mulMax);
            int ans = Rand(2, Clamp(20 + tier * 10, 50, 300));
            int a = b * ans;
            return new Problem("DIVISION", $"{a} ÷ {b}", ans, 26);
        }
    }
}
