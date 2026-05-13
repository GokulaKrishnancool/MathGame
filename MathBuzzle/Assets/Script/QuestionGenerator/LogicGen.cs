using System;
using System.Collections.Generic;
using Script;

public class LogicGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public LogicGen() : this(QuestionDifficulty.Easy) { }
    public LogicGen(QuestionDifficulty diff) { _diff = diff; }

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
        bool needsDiagram = false, string diagramHint = "None")
    {
        return new MathQuestion
        {
            topic = "Logic",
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

    // ---------- Logic helpers ----------
    static string TF(bool v) => v ? "True" : "False";
    static bool Imp(bool p, bool q) => (!p) || q;      // p → q [web:193]
    static bool Iff(bool p, bool q) => p == q;         // p ↔ q
    static bool Xor(bool p, bool q) => p ^ q;

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    // Build a 2-variable truth table as a compact string (for UI text)
    static string TruthTable2(string exprName, Func<bool,bool,bool> f)
    {
        // rows: (T,T), (T,F), (F,T), (F,F)
        bool[] P = { true, true, false, false };
        bool[] Q = { true, false, true, false };
        string s = "p q | " + exprName + "\n";
        for (int i = 0; i < 4; i++)
            s += (P[i] ? "T" : "F") + " " + (Q[i] ? "T" : "F") + " | " + (f(P[i],Q[i]) ? "T" : "F") + "\n";
        return s.TrimEnd();
    }

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): evaluate formulas, truth table basics, De Morgan/implication equivalences
        // ============================================================

        // 1 Evaluate implication [web:193]
        t.Add(new Template{
            id="E_EVAL_IMP", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                bool p = R(0,2)==0;
                bool q = R(0,2)==0;
                bool v = Imp(p,q);
                return Base(
                    "Evaluate implication",
                    $"Let p={p} and q={q}. Evaluate (p → q).",
                    "Only false when p is True and q is False.",
                    "Implication is false only in the case (T→F). [web:193]",
                    TF(v),
                    H("p→q is false only when p is true and q is false"),
                    S($"p={p}, q={q} ⇒ p→q = {v}"),
                    TF(v) + ".",
                    TextUtil.Mistakes("Treating → as AND", "Thinking false→true is false"),
                    false, "None"
                );
            }
        });

        // 2 Evaluate biconditional
        t.Add(new Template{
            id="E_EVAL_IFF", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                bool p = R(0,2)==0;
                bool q = R(0,2)==0;
                bool v = Iff(p,q);
                return Base(
                    "Evaluate biconditional",
                    $"Let p={p} and q={q}. Evaluate (p ↔ q).",
                    "True when both have same truth value.",
                    "Biconditional is true when p and q match (both true or both false). [web:193]",
                    TF(v),
                    H("p↔q is true when p and q are the same"),
                    S($"p={p}, q={q} ⇒ p↔q = {v}"),
                    TF(v) + ".",
                    TextUtil.Mistakes("Thinking ↔ means →", "Thinking it is always true"),
                    false, "None"
                );
            }
        });

        // 3 De Morgan (¬(p∧q) ≡ ¬p∨¬q)
        t.Add(new Template{
            id="E_DEMORGAN", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "De Morgan",
                    "Fill in: ¬(p ∧ q) is logically equivalent to ____.",
                    "Negate each and change AND to OR.",
                    "De Morgan’s law: ¬(p∧q) ≡ (¬p ∨ ¬q). [web:199]",
                    "(¬p ∨ ¬q)",
                    H("Negate inside and flip ∧ to ∨"),
                    S("¬(p∧q) ≡ ¬p ∨ ¬q"),
                    "Answer: (¬p ∨ ¬q).",
                    TextUtil.Mistakes("Writing ¬p ∧ ¬q", "Forgetting parentheses"),
                    false, "None"
                );
            }
        });

        // 4 Implication rewrite (p→q ≡ ¬p∨q)
        t.Add(new Template{
            id="E_IMP_REWRITE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Implication rewrite",
                    "Fill in: (p → q) is logically equivalent to ____.",
                    "Replace 'if p then q' form.",
                    "Implication equivalence: p→q ≡ (¬p ∨ q). [web:199]",
                    "(¬p ∨ q)",
                    H("p→q ≡ ¬p∨q"),
                    S("p→q ≡ ¬p ∨ q"),
                    "Answer: (¬p ∨ q).",
                    TextUtil.Mistakes("Writing p∨q", "Writing ¬q∨p"),
                    false, "None"
                );
            }
        });

        // 5 Contrapositive equivalence
        t.Add(new Template{
            id="E_CONTRAPOSITIVE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Contrapositive",
                    "Fill in: (p → q) is logically equivalent to ____.",
                    "Swap and negate: ¬q → ¬p.",
                    "Contrapositive: (p→q) ≡ (¬q → ¬p). [web:196]",
                    "(¬q → ¬p)",
                    H("Contrapositive keeps truth table same"),
                    S("p→q ≡ ¬q→¬p"),
                    "Answer: (¬q → ¬p).",
                    TextUtil.Mistakes("Writing q→p (converse)", "Negating wrong variable"),
                    false, "None"
                );
            }
        });

        // 6 Tautology: p∨¬p
        t.Add(new Template{
            id="E_TAUTOLOGY", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Tautology",
                    "Is (p ∨ ¬p) a tautology?",
                    "Always true.",
                    "Law of excluded middle: p∨¬p is always true. [web:193]",
                    "Yes",
                    H("Try p=true and p=false"),
                    S("If p=T then p∨¬p=T; if p=F then ¬p=T so p∨¬p=T."),
                    "Yes.",
                    TextUtil.Mistakes("Saying it depends on p", "Confusing with p∧¬p"),
                    false, "None"
                );
            }
        });

        // 7 Contradiction: p∧¬p
        t.Add(new Template{
            id="E_CONTRADICTION", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Contradiction",
                    "Is (p ∧ ¬p) a contradiction?",
                    "Always false.",
                    "p and ¬p cannot both be true, so p∧¬p is always false. [web:193]",
                    "Yes",
                    H("Check both values of p"),
                    S("If p=T, ¬p=F. If p=F, p is F. So p∧¬p is always F."),
                    "Yes.",
                    TextUtil.Mistakes("Calling it tautology", "Using OR by mistake"),
                    false, "None"
                );
            }
        });

        // 8 Simple truth table output
        t.Add(new Template{
            id="E_TRUTH_TABLE_IMP", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                string table = TruthTable2("p→q", (p,q)=>Imp(p,q));
                return Base(
                    "Truth table",
                    "Write the truth table for (p → q).",
                    "Only false when p is true and q is false.",
                    "A truth table lists truth values for all combinations. [web:193]",
                    "See steps/table",
                    H("Rows: TT, TF, FT, FF", "Implication false only on TF"),
                    S(table),
                    "Use the table above.",
                    TextUtil.Mistakes("Making FT false", "Only listing 2 rows"),
                    false, "None"
                );
            }
        });

        // 9–20 easy mix
        for (int i = 9; i <= 20; i++)
        {
            int idn = i;
            t.Add(new Template{
                id=$"E_MISC_{idn}", minDiff=QuestionDifficulty.Easy, weight=2,
                build=()=>{
                    int type = R(0,7);
                    bool p = R(0,2)==0;
                    bool q = R(0,2)==0;

                    if (type==0)
                    {
                        bool v = (p && q);
                        return Base("Evaluate",
                            $"Let p={p}, q={q}. Evaluate (p ∧ q).",
                            "AND needs both true.",
                            "Conjunction is true iff both are true. [web:193]",
                            TF(v),
                            H("∧ means both true"),
                            S($"p∧q = {v}"),
                            TF(v)+".",
                            TextUtil.Mistakes("Using OR rules", "Negating by mistake"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        bool v = (p || q);
                        return Base("Evaluate",
                            $"Let p={p}, q={q}. Evaluate (p ∨ q).",
                            "OR needs at least one true.",
                            "Disjunction is true iff at least one is true. [web:193]",
                            TF(v),
                            H("∨ means at least one true"),
                            S($"p∨q = {v}"),
                            TF(v)+".",
                            TextUtil.Mistakes("Treating OR as XOR", "Thinking OR needs both true"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        bool v = Xor(p,q);
                        return Base("Evaluate XOR",
                            $"Let p={p}, q={q}. Evaluate (p ⊕ q).",
                            "XOR means different.",
                            "Exclusive OR is true when exactly one is true.",
                            TF(v),
                            H("⊕ means exactly one true"),
                            S($"p⊕q = {v}"),
                            TF(v)+".",
                            TextUtil.Mistakes("Treating XOR as OR", "Treating XOR as AND"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // simplify ¬¬p
                        return Base("Double negation",
                            "Simplify: ¬¬p",
                            "Two negations cancel.",
                            "Double negation elimination: ¬¬p ≡ p. [web:201]",
                            "p",
                            H("¬¬ cancels out"),
                            S("¬¬p ≡ p"),
                            "Answer: p.",
                            TextUtil.Mistakes("Answering ¬p", "Answering False"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // conditional reasoning: modus ponens [web:198]
                        return Base("Modus ponens",
                            "Identify the rule: If P then Q. P. Therefore Q.",
                            "That is modus ponens.",
                            "This inference pattern is modus ponens. [web:198]",
                            "Modus ponens",
                            H("If P→Q and P, conclude Q"),
                            S("Premises: P→Q and P ⇒ conclude Q."),
                            "Modus ponens.",
                            TextUtil.Mistakes("Saying modus tollens", "Calling it converse"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        // equivalence check idea [web:192]
                        return Base("Logical equivalence test",
                            "How can you verify two propositions are logically equivalent?",
                            "Compare truth tables.",
                            "Two propositions are equivalent if their truth tables match. [web:192]",
                            "Make truth tables and compare",
                            H("Equivalence means same truth value in all cases"),
                            S("If the final columns match for all rows, they’re equivalent."),
                            "Make truth tables and compare.",
                            TextUtil.Mistakes("Testing only one assignment", "Comparing syntax not meaning"),
                            false,"None");
                    }
                    else
                    {
                        // negation of implication
                        return Base("Negate implication",
                            "Simplify: ¬(p → q)",
                            "p and not q.",
                            "¬(p→q) ≡ p ∧ ¬q (since p→q ≡ ¬p∨q). [web:199]",
                            "(p ∧ ¬q)",
                            H("Use p→q ≡ ¬p∨q then negate"),
                            S("p→q ≡ ¬p∨q", "¬(¬p∨q) ≡ p∧¬q (De Morgan)"),
                            "Answer: (p ∧ ¬q).",
                            TextUtil.Mistakes("Answering ¬p∧q", "Answering p∨¬q"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): more truth tables, CNF/DNF-lite, inference rules, quantifiers basics
        // ============================================================

        // 21 Modus tollens [web:201]
        t.Add(new Template{
            id="M_MODUS_TOLLENS", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                return Base(
                    "Modus tollens",
                    "Identify the rule: If P then Q. ¬Q. Therefore ¬P.",
                    "Deny the consequent.",
                    "This inference pattern is modus tollens. [web:201]",
                    "Modus tollens",
                    H("P→Q and ¬Q ⇒ ¬P"),
                    S("From P→Q, if Q is false then P cannot be true."),
                    "Modus tollens.",
                    TextUtil.Mistakes("Calling it modus ponens", "Calling it converse error"),
                    false, "None"
                );
            }
        });

        // 22 Hypothetical syllogism
        t.Add(new Template{
            id="M_HYP_SYLLOGISM", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Hypothetical syllogism",
                    "Identify the rule: (P→Q) and (Q→R). Therefore (P→R).",
                    "Chain implications.",
                    "This is hypothetical syllogism. [web:201]",
                    "Hypothetical syllogism",
                    H("Chain: P→Q and Q→R gives P→R"),
                    S("If P implies Q and Q implies R, then P implies R."),
                    "Hypothetical syllogism.",
                    TextUtil.Mistakes("Calling it disjunctive syllogism", "Thinking it proves R directly"),
                    false, "None"
                );
            }
        });

        // 23 Quantifier negation (∀) [web:200]
        t.Add(new Template{
            id="M_NEGATE_FORALL", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                return Base(
                    "Negate quantifiers",
                    "Negate: ∀x P(x). (Write with quantifier and negation pushed inside.)",
                    "Swap ∀ to ∃ and negate predicate.",
                    "¬∀x P(x) is equivalent to ∃x ¬P(x). [web:200]",
                    "∃x ¬P(x)",
                    H("Negation swaps ∀ and ∃"),
                    S("¬∀x P(x) ≡ ∃x ¬P(x)."),
                    "Answer: ∃x ¬P(x).",
                    TextUtil.Mistakes("Writing ∀x ¬P(x)", "Keeping ∀ and just adding ¬ in front"),
                    false, "None"
                );
            }
        });

        // 24 Quantifier negation (∃) [web:200]
        t.Add(new Template{
            id="M_NEGATE_EXISTS", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                return Base(
                    "Negate quantifiers",
                    "Negate: ∃x P(x). (Write with quantifier and negation pushed inside.)",
                    "Swap ∃ to ∀ and negate predicate.",
                    "¬∃x P(x) is equivalent to ∀x ¬P(x). [web:200]",
                    "∀x ¬P(x)",
                    H("Negation swaps ∃ and ∀"),
                    S("¬∃x P(x) ≡ ∀x ¬P(x)."),
                    "Answer: ∀x ¬P(x).",
                    TextUtil.Mistakes("Writing ∃x ¬P(x)", "Keeping ∃ and adding ¬ outside only"),
                    false, "None"
                );
            }
        });

        // 25 Determine if argument is valid (modus ponens) [web:198]
        t.Add(new Template{
            id="M_ARGUMENT_VALID", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Argument validity",
                    "Is this argument form valid? (P→Q), P ⟹ Q",
                    "Yes, it’s a standard rule.",
                    "This is modus ponens, a valid rule of inference. [web:198]",
                    "Valid",
                    H("Recognize modus ponens"),
                    S("Given P→Q and P, Q must follow."),
                    "Valid.",
                    TextUtil.Mistakes("Saying invalid because of real-world meaning", "Confusing with affirming the consequent"),
                    false, "None"
                );
            }
        });

        // 26–40 medium mix
        for (int i = 26; i <= 40; i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type=R(0,8);

                    if (type==0)
                    {
                        // disjunctive syllogism [web:201]
                        return Base("Disjunctive syllogism",
                            "Identify the rule: (P∨Q), ¬P ⟹ Q.",
                            "Eliminate the false option.",
                            "This is disjunctive syllogism. [web:201]",
                            "Disjunctive syllogism",
                            H("P∨Q and ¬P ⇒ Q"),
                            S("If at least one is true and P is false, Q must be true."),
                            "Disjunctive syllogism.",
                            TextUtil.Mistakes("Calling it hypothetical syllogism", "Concluding ¬Q"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // affirming the consequent invalid
                        return Base("Invalid form",
                            "Is this form valid? (P→Q), Q ⟹ P.",
                            "No, that’s affirming the consequent.",
                            "This is the fallacy of affirming the consequent (not a valid rule). [web:201]",
                            "Invalid",
                            H("Converse does not follow in general"),
                            S("Q can be true for reasons other than P."),
                            "Invalid.",
                            TextUtil.Mistakes("Saying valid", "Confusing with biconditional"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // denying the antecedent invalid
                        return Base("Invalid form",
                            "Is this form valid? (P→Q), ¬P ⟹ ¬Q.",
                            "No, denying the antecedent.",
                            "This is a known invalid inference (denying the antecedent). [web:201]",
                            "Invalid",
                            H("¬P doesn’t force ¬Q"),
                            S("Q might still be true even if P is false."),
                            "Invalid.",
                            TextUtil.Mistakes("Saying valid", "Confusing with modus tollens"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // truth table for XOR
                        string table = TruthTable2("p⊕q", (p,q)=>Xor(p,q));
                        return Base("Truth table",
                            "Write the truth table for (p ⊕ q).",
                            "True when exactly one is true.",
                            "Truth tables list outputs for all truth assignments. [web:192]",
                            "See steps/table",
                            H("Rows: TT, TF, FT, FF"),
                            S(table),
                            "Use the table above.",
                            TextUtil.Mistakes("Making TT true", "Making FF true"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // equivalence: ¬(p→q) ≡ p∧¬q
                        return Base("Equivalence",
                            "Simplify: ¬(p → q).",
                            "This means p is true and q is false.",
                            "Negation of implication gives p ∧ ¬q. [web:199]",
                            "(p ∧ ¬q)",
                            H("p→q false exactly when p=true and q=false"),
                            S("¬(p→q) ≡ p∧¬q"),
                            "Answer: (p ∧ ¬q).",
                            TextUtil.Mistakes("Answering ¬p∨¬q", "Answering ¬p∧q"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        // quantifiers with two: negate ∀x∃y P(x,y)
                        return Base("Negate nested quantifiers",
                            "Negate and push negation inside: ∀x ∃y P(x,y).",
                            "Swap each quantifier and negate predicate.",
                            "Negation swaps ∀/∃ in order: ¬∀x∃y P ≡ ∃x∀y ¬P. [web:200]",
                            "∃x ∀y ¬P(x,y)",
                            H("Swap quantifiers one by one"),
                            S("¬(∀x∃y P) ≡ ∃x∀y ¬P"),
                            "Answer: ∃x ∀y ¬P(x,y).",
                            TextUtil.Mistakes("Only swapping one quantifier", "Not negating P"),
                            false,"None");
                    }
                    if (type==6)
                    {
                        // equivalence check method
                        return Base("Prove equivalence",
                            "Name one standard method to prove two propositional formulas are equivalent.",
                            "Truth table or equivalence laws.",
                            "Truth tables can verify equivalence by matching final columns. [web:192]",
                            "Truth table (compare columns)",
                            H("Equivalence = same truth values in all cases"),
                            S("Compute truth tables and check columns match."),
                            "Truth table (compare columns).",
                            TextUtil.Mistakes("Testing only one case", "Comparing text strings"),
                            false,"None");
                    }
                    else
                    {
                        // CNF/DNF-lite: identify that (p∧q)∨(p∧r) factors to p∧(q∨r)
                        return Base("Distributive law",
                            "Simplify using distributive law: (p ∧ q) ∨ (p ∧ r).",
                            "Factor out p.",
                            "Distributive: (p∧q)∨(p∧r) ≡ p∧(q∨r).",
                            "p ∧ (q ∨ r)",
                            H("Factor common term"),
                            S("Factor p: p∧(q∨r)."),
                            "Answer: p ∧ (q ∨ r).",
                            TextUtil.Mistakes("Writing p∨(q∧r)", "Dropping p"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): more inference / predicate logic translation/negation, validity by counterexample idea
        // ============================================================

        // 41 Modus ponens definition [web:198]
        t.Add(new Template{
            id="H_DEFINE_MP", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Define modus ponens",
                    "State modus ponens in symbolic form.",
                    "If P→Q and P then Q.",
                    "Modus ponens: P→Q, P ⟹ Q. [web:198]",
                    "P→Q, P ⟹ Q",
                    H("Two premises, one conclusion"),
                    S("Premises: P→Q and P; conclude Q."),
                    "P→Q, P ⟹ Q.",
                    TextUtil.Mistakes("Writing Q→P", "Writing P→Q, Q ⟹ P"),
                    false, "None"
                );
            }
        });

        // 42 Quantifier order matters (concept) [web:200]
        t.Add(new Template{
            id="H_QUANTIFIER_ORDER", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Quantifier order",
                    "True/False: ∀x ∃y P(x,y) is always equivalent to ∃y ∀x P(x,y).",
                    "Not equivalent in general.",
                    "Changing quantifier order generally changes meaning; they are not equivalent in general. [web:200]",
                    "False",
                    H("Quantifier order matters"),
                    S("“For every x there exists y …” is not the same as “There exists one y that works for all x …”."),
                    "False.",
                    TextUtil.Mistakes("Saying true", "Thinking ∀ and ∃ commute"),
                    false, "None"
                );
            }
        });

        // 43–50: hard mix
        for (int i=43;i<=50;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"H_MISC_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type=R(0,5);
                    if (type==0)
                    {
                        // Prove invalid by counterexample (concept)
                        return Base("Invalidity by counterexample",
                            "How can you show an argument form is invalid using a truth assignment?",
                            "Find a case where premises true and conclusion false.",
                            "An argument form is invalid if there exists a truth assignment making all premises true and the conclusion false. [web:192]",
                            "Find a truth assignment with true premises and false conclusion",
                            H("Invalid = counterexample row in truth table"),
                            S("Look for a row where premises are T but conclusion is F."),
                            "Find a truth assignment with true premises and false conclusion.",
                            TextUtil.Mistakes("Only checking one premise", "Checking conclusion true instead"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // Quantifier negation with implication inside (concept)
                        return Base("Negate quantified implication",
                            "Negate and push inside: ∀x (P(x) → Q(x)).",
                            "Swap ∀ to ∃ and negate inside.",
                            "¬∀x(P→Q) ≡ ∃x ¬(P→Q) and ¬(P→Q) ≡ P∧¬Q. [web:200][web:199]",
                            "∃x (P(x) ∧ ¬Q(x))",
                            H("Swap ∀/∃ then negate implication"),
                            S("¬∀x(...) ≡ ∃x ¬(...)", "¬(P→Q) ≡ P∧¬Q"),
                            "Answer: ∃x (P(x) ∧ ¬Q(x)).",
                            TextUtil.Mistakes("Writing ∀x(¬P∨¬Q)", "Forgetting to swap quantifier"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // Rule: conjunction elimination
                        return Base("Rule of inference",
                            "Name the rule: From (P ∧ Q), conclude P.",
                            "Take one part of an AND.",
                            "This is conjunction elimination (simplification). [web:201]",
                            "Conjunction elimination",
                            H("From P∧Q you can infer P (and also Q)"),
                            S("P∧Q guarantees P is true."),
                            "Conjunction elimination.",
                            TextUtil.Mistakes("Calling it conjunction introduction", "Calling it modus ponens"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // Rule: conjunction introduction
                        return Base("Rule of inference",
                            "Name the rule: From P and Q, conclude (P ∧ Q).",
                            "Combine two truths into an AND.",
                            "This is conjunction introduction. [web:201]",
                            "Conjunction introduction",
                            H("If P is true and Q is true, P∧Q is true"),
                            S("Combine the two statements with ∧."),
                            "Conjunction introduction.",
                            TextUtil.Mistakes("Calling it elimination", "Using OR instead"),
                            false,"None");
                    }
                    else
                    {
                        // Predicate logic: translate “All are ...” to ∀
                        return Base("Quantifier meaning",
                            "Which quantifier is used for statements like 'for all' / 'every'?",
                            "Universal quantifier.",
                            "“For all” corresponds to the universal quantifier ∀. [web:200]",
                            "∀",
                            H("Universal quantifier = for all"),
                            S("∀x P(x) means P holds for every x in the domain."),
                            "∀.",
                            TextUtil.Mistakes("Answering ∃", "Thinking quantifier depends on predicate"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }
}
