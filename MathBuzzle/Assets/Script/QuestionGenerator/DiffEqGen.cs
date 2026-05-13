using System;
using System.Collections.Generic;
using System.Globalization;
using Script;

public class DiffEqGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;

    public DiffEqGen() : this(QuestionDifficulty.Easy) { }
    public DiffEqGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive);
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);
    static string Fmt(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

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
            topic = "Differential Eq",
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

    // ---------- Tiny helpers ----------
    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    // ---------- Bank (50 questions) ----------
    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): separable, basic integration, identify type
        // ============================================================

        // 1) dy/dx = k
        t.Add(new Template {
            id="E_CONST_DERIV", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int k = R(-8, 9);
                if (k == 0) k = 3;
                return Base(
                    "Constant slope",
                    $"Solve: dy/dx = {k}.",
                    "If the slope is constant, what kind of function is y?",
                    "A constant derivative means a straight-line function.",
                    $"y = {k}x + C",
                    H("If y' is constant, y is linear.", "Integrate both sides."),
                    S($"dy/dx = {k}", $"Integrate: y = ∫ {k} dx = {k}x + C"),
                    $"The general solution is y = {k}x + C.",
                    TextUtil.Mistakes("Forgetting +C", "Writing y=k only"),
                    false, "None"
                );
            }
        });

        // 2) dy/dx = ax + b
        t.Add(new Template {
            id="E_INTEGRATE_LINEAR_RHS", minDiff=QuestionDifficulty.Easy, weight=7,
            build=()=>{
                int a = R(1, 7) * (R(0,2)==0?1:-1);
                int b = R(-6, 7);
                return Base(
                    "Integrate a simple DE",
                    $"Solve: dy/dx = {a}x + {b}.",
                    "This is just an integral problem.",
                    "When y' is given as a function of x only, integrate it.",
                    $"y = {a}/2 x^2 + {b}x + C",
                    H("Integrate term-by-term.", "Remember +C."),
                    S($"dy/dx = {a}x + {b}",
                      $"Integrate: y = ∫({a}x + {b}) dx",
                      $"y = {a}·x^2/2 + {b}x + C"),
                    $"So y = {a}/2 x^2 + {b}x + C.",
                    TextUtil.Mistakes("Forgetting to divide by 2 on x^2", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 3) Separable: dy/dx = kx
        t.Add(new Template {
            id="E_SEP_KX", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int k = R(1, 8) * (R(0,2)==0?1:-1);
                return Base(
                    "Separable (warm-up)",
                    $"Solve: dy/dx = {k}x.",
                    "Integrate the right side.",
                    "This one is separable and depends only on x.",
                    $"y = {k}/2 x^2 + C",
                    H("Integrate x.", "Add +C."),
                    S($"dy/dx = {k}x",
                      $"y = ∫ {k}x dx = {k}·x^2/2 + C"),
                    $"General solution: y = {k}/2 x^2 + C.",
                    TextUtil.Mistakes("Missing /2", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 4) Separable: dy/dx = x y
        t.Add(new Template {
            id="E_SEP_XY", minDiff=QuestionDifficulty.Easy, weight=7,
            build=()=>{
                int a = R(1, 6);
                return Base(
                    "Separable: xy",
                    $"Solve: dy/dx = {a} x y.",
                    "Move y to the left, x to the right.",
                    "Separate variables and integrate.",
                    $"y = Ce^({a}x^2/2)",
                    H("Separate: (1/y)dy = ax dx.", "Integrate both sides.", "Exponentiate."),
                    S($"dy/dx = {a}xy",
                      $"(1/y) dy = {a}x dx",
                      $"∫(1/y)dy = ∫{a}x dx",
                      $"ln|y| = {a}x^2/2 + C",
                      $"y = Ce^({a}x^2/2)"),
                    $"So y = Ce^({a}x^2/2).",
                    TextUtil.Mistakes("Forgetting absolute value in ln", "Dropping constant C"),
                    false, "None"
                );
            }
        });

        // 5) Separable: dy/dx = y
        t.Add(new Template {
            id="E_SEP_Y", minDiff=QuestionDifficulty.Easy, weight=8,
            build=()=>{
                int k = 1;
                return Base(
                    "Exponential growth",
                    "Solve: dy/dx = y.",
                    "This is the classic exponential equation.",
                    "When y' equals y, the solution is exponential.",
                    "y = Ce^x",
                    H("Separate: dy/y = dx.", "Integrate: ln|y| = x + C."),
                    S("dy/dx = y",
                      "(1/y)dy = dx",
                      "∫(1/y)dy = ∫ dx",
                      "ln|y| = x + C",
                      "y = Ce^x"),
                    "General solution: y = Ce^x.",
                    TextUtil.Mistakes("Missing constant C", "Writing y=e^x only"),
                    false, "None"
                );
            }
        });

        // 6) Separable: dy/dx = ky
        t.Add(new Template {
            id="E_SEP_KY", minDiff=QuestionDifficulty.Easy, weight=8,
            build=()=>{
                int k = R(1, 7) * (R(0,2)==0?1:-1);
                return Base(
                    "Exponential (ky)",
                    $"Solve: dy/dx = {k}y.",
                    "Separate and integrate.",
                    "This is exponential growth/decay depending on k.",
                    $"y = Ce^({k}x)",
                    H("dy/y = k dx.", "ln|y| = kx + C.", "Exponentiate."),
                    S($"dy/dx = {k}y",
                      $"(1/y)dy = {k} dx",
                      $"ln|y| = {k}x + C",
                      $"y = Ce^({k}x)"),
                    $"General solution: y = Ce^({k}x).",
                    TextUtil.Mistakes("Forgetting multiply by k in exponent", "Dropping constant C"),
                    false, "None"
                );
            }
        });

        // 7) Initial value: y' = ky, y(0)=y0
        t.Add(new Template {
            id="E_IVP_EXP", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int k = R(1, 6);
                int y0 = R(1, 10);
                return Base(
                    "IVP exponential",
                    $"Solve: dy/dx = {k}y, with y(0) = {y0}.",
                    "Find C using the initial value.",
                    "Use y = Ce^(kx), then plug in x=0.",
                    $"y = {y0}e^({k}x)",
                    H("General: y=Ce^(kx).", "Use y(0)=y0 ⇒ C=y0."),
                    S($"General: y = Ce^({k}x)",
                      $"Plug x=0: y(0)=C·e^0=C",
                      $"So C={y0}",
                      $"Therefore y = {y0}e^({k}x)"),
                    $"Solution: y = {y0}e^({k}x).",
                    TextUtil.Mistakes("Using y(0)=0 by mistake", "Forgetting e^0 = 1"),
                    false, "None"
                );
            }
        });

        // 8) Identify separable
        t.Add(new Template {
            id="E_IDENTIFY_SEPARABLE", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Identify type",
                    "Is dy/dx = x·y separable?",
                    "Can you separate x terms and y terms?",
                    "If it can be written as (1/y)dy = x dx, it is separable.",
                    "Yes",
                    H("Try to separate variables."),
                    S("dy/dx = xy ⇒ (1/y)dy = x dx (separable)"),
                    "Yes, it is separable.",
                    TextUtil.Mistakes("Saying no because it has both x and y", "Trying to use integrating factor"),
                    false, "None"
                );
            }
        });

        // 9) dy/dx = x^2
        t.Add(new Template {
            id="E_INTEGRATE_X2", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Integrate x^2",
                    "Solve: dy/dx = x^2.",
                    "Integrate x^2.",
                    "Integrating gives a power + constant.",
                    "y = x^3/3 + C",
                    H("∫ x^2 dx = x^3/3.", "Add +C."),
                    S("dy/dx = x^2",
                      "y = ∫ x^2 dx = x^3/3 + C"),
                    "Solution: y = x^3/3 + C.",
                    TextUtil.Mistakes("Writing x^2/2", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 10) dy/dx = 1/x (basic)
        t.Add(new Template {
            id="E_INTEGRATE_1_OVER_X", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Integrate 1/x",
                    "Solve: dy/dx = 1/x.",
                    "What is ∫(1/x)dx?",
                    "Integral of 1/x is ln|x|.",
                    "y = ln|x| + C",
                    H("∫(1/x)dx = ln|x| + C."),
                    S("dy/dx = 1/x",
                      "y = ∫(1/x)dx = ln|x| + C"),
                    "Solution: y = ln|x| + C.",
                    TextUtil.Mistakes("Writing ln(x) without abs", "Writing 1/ln(x)"),
                    false, "None"
                );
            }
        });

        // 11) dy/dx = sin x
        t.Add(new Template {
            id="E_INTEGRATE_SIN", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Integrate sin",
                    "Solve: dy/dx = sin(x).",
                    "Integral of sin is -cos.",
                    "Integrate both sides.",
                    "y = -cos(x) + C",
                    H("∫ sin(x) dx = -cos(x) + C."),
                    S("dy/dx = sin(x)",
                      "y = ∫ sin(x) dx = -cos(x) + C"),
                    "Solution: y = -cos(x) + C.",
                    TextUtil.Mistakes("Writing cos(x) (missing minus)", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 12) dy/dx = cos x
        t.Add(new Template {
            id="E_INTEGRATE_COS", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Integrate cos",
                    "Solve: dy/dx = cos(x).",
                    "Integral of cos is sin.",
                    "Integrate both sides.",
                    "y = sin(x) + C",
                    H("∫ cos(x) dx = sin(x) + C."),
                    S("dy/dx = cos(x)",
                      "y = ∫ cos(x) dx = sin(x) + C"),
                    "Solution: y = sin(x) + C.",
                    TextUtil.Mistakes("Writing -sin(x)", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 13) dy/dx = e^x
        t.Add(new Template {
            id="E_INTEGRATE_EXP", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Integrate e^x",
                    "Solve: dy/dx = e^x.",
                    "e^x integrates to e^x.",
                    "Integrate both sides.",
                    "y = e^x + C",
                    H("∫ e^x dx = e^x + C."),
                    S("dy/dx = e^x",
                      "y = ∫ e^x dx = e^x + C"),
                    "Solution: y = e^x + C.",
                    TextUtil.Mistakes("Writing xe^x", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 14) dy/dx = 2x + 3, y(1)=5
        t.Add(new Template {
            id="E_IVP_POLY", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a = 2;
                int b = 3;
                int x0 = 1;
                int y0 = 5;
                // y = x^2 + 3x + C; at x=1 -> 1+3+C=5 -> C=1
                return Base(
                    "IVP polynomial",
                    $"Solve: dy/dx = {a}x + {b}, with y({x0}) = {y0}.",
                    "Integrate then use the point to find C.",
                    "An initial value determines the constant.",
                    "y = x^2 + 3x + 1",
                    H("Integrate: y = x^2 + 3x + C.", "Plug x=1, y=5."),
                    S("y = ∫(2x+3)dx = x^2 + 3x + C",
                      "Use y(1)=5: 1 + 3 + C = 5",
                      "C = 1",
                      "So y = x^2 + 3x + 1"),
                    "Solution: y = x^2 + 3x + 1.",
                    TextUtil.Mistakes("Not using the initial value", "Solving C wrong"),
                    false, "None"
                );
            }
        });

        // 15) dy/dx = y/x (separable)
        t.Add(new Template {
            id="E_SEP_Y_OVER_X", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Separable: y/x",
                    "Solve: dy/dx = y/x.",
                    "Separate variables: dy/y = dx/x.",
                    "This is separable and leads to a power law.",
                    "y = Cx",
                    H("Separate: (1/y)dy = (1/x)dx.", "ln|y| = ln|x| + C ⇒ y=Cx."),
                    S("dy/dx = y/x",
                      "(1/y)dy = (1/x)dx",
                      "∫(1/y)dy = ∫(1/x)dx",
                      "ln|y| = ln|x| + C",
                      "y = Cx"),
                    "General solution: y = Cx.",
                    TextUtil.Mistakes("Dropping the constant", "Forgetting absolute values in logs"),
                    false, "None"
                );
            }
        });

        // 16) dy/dx = x/y (separable)
        t.Add(new Template {
            id="E_SEP_X_OVER_Y", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Separable: x/y",
                    "Solve: dy/dx = x/y.",
                    "Multiply both sides by y.",
                    "Separate variables then integrate.",
                    "y^2 = x^2 + C",
                    H("y dy = x dx.", "Integrate: (1/2)y^2 = (1/2)x^2 + C."),
                    S("dy/dx = x/y",
                      "y dy = x dx",
                      "∫ y dy = ∫ x dx",
                      "(1/2)y^2 = (1/2)x^2 + C",
                      "y^2 = x^2 + C"),
                    "One common form is y^2 = x^2 + C.",
                    TextUtil.Mistakes("Integrating y dy as ln(y)", "Forgetting constant"),
                    false, "None"
                );
            }
        });

        // 17) dy/dx = 0
        t.Add(new Template {
            id="E_ZERO_DERIV", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int c = R(-10, 11);
                return Base(
                    "Zero derivative",
                    "Solve: dy/dx = 0.",
                    "If slope is zero, y is constant.",
                    "A zero derivative means y doesn't change with x.",
                    "y = C",
                    H("If y' = 0, y is constant."),
                    S("dy/dx = 0",
                      "Integrate: y = C"),
                    "General solution: y = C.",
                    TextUtil.Mistakes("Writing y=0 only", "Writing y=x+C"),
                    false, "None"
                );
            }
        });

        // 18) Identify order (first order)
        t.Add(new Template {
            id="E_IDENTIFY_ORDER", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Order of DE",
                    "What is the order of the equation dy/dx = x + y?",
                    "Order means the highest derivative used.",
                    "The order is the highest derivative appearing in the equation.",
                    "First order",
                    H("Highest derivative is dy/dx."),
                    S("Highest derivative present: dy/dx ⇒ first order."),
                    "It is first order.",
                    TextUtil.Mistakes("Saying second order because there are two terms", "Confusing degree with order"),
                    false, "None"
                );
            }
        });

        // 19) Identify solution check
        t.Add(new Template {
            id="E_VERIFY_SOLUTION", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Check a solution",
                    "Does y = 3e^(2x) satisfy dy/dx = 2y?",
                    "Differentiate and compare.",
                    "To verify, compute y' and see if it equals 2y.",
                    "Yes",
                    H("Find y'.", "Compute 2y."),
                    S("y = 3e^(2x)",
                      "y' = 3·2e^(2x) = 6e^(2x)",
                      "2y = 2·3e^(2x) = 6e^(2x)",
                      "y' = 2y ⇒ satisfies"),
                    "Yes, it satisfies the DE.",
                    TextUtil.Mistakes("Forgetting chain rule factor 2", "Comparing y' with y, not 2y"),
                    false, "None"
                );
            }
        });

        // 20) Direction field concept
        t.Add(new Template {
            id="E_CONCEPT_SLOPEFIELD", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Meaning of y'",
                    "In dy/dx = f(x,y), what does dy/dx represent at a point (x,y)?",
                    "It tells the slope right there.",
                    "dy/dx at (x,y) gives the slope of the solution curve at that point.",
                    "Slope of the solution curve (tangent)",
                    H("Derivative means slope of tangent."),
                    S("At a point, dy/dx is the instantaneous slope of y versus x."),
                    "It is the tangent slope of the solution curve at that point.",
                    TextUtil.Mistakes("Calling it area", "Calling it y value"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // MEDIUM (21..40): linear first-order y'+py=q, separable with powers, logistic basics
        // ============================================================

        // 21) Linear: y' + p y = 0
        t.Add(new Template {
            id="M_LINEAR_HOMOG", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int p = R(1, 7);
                return Base(
                    "Linear homogeneous",
                    $"Solve: y' + {p}y = 0.",
                    "This behaves like exponential decay.",
                    "Rewrite as y' = -py and separate variables.",
                    $"y = Ce^(-{p}x)",
                    H("y' = -py ⇒ dy/y = -p dx.", "Integrate then exponentiate."),
                    S($"y' + {p}y = 0",
                      $"y' = -{p}y",
                      $"(1/y)dy = -{p} dx",
                      $"ln|y| = -{p}x + C",
                      $"y = Ce^(-{p}x)"),
                    $"General solution: y = Ce^(-{p}x).",
                    TextUtil.Mistakes("Wrong sign in exponent", "Forgetting constant C"),
                    false, "None"
                );
            }
        });

        // 22) Linear: y' + p y = q (constant)
        t.Add(new Template {
            id="M_LINEAR_CONST_FORCING", minDiff=QuestionDifficulty.Medium, weight=7,
            build=()=>{
                int p = R(1, 6);
                int q = R(1, 10);
                // Steady-state y = q/p, general y = q/p + C e^{-px}
                string ans = $"y = {q}/{p} + Ce^(-{p}x)";
                return Base(
                    "Linear (constant forcing)",
                    $"Solve: y' + {p}y = {q}.",
                    "Try: steady value + decaying exponential.",
                    "A constant forcing gives a constant steady-state plus a homogeneous part.",
                    ans,
                    H("Homogeneous solution: Ce^(-px).", "Particular constant: y=q/p."),
                    S($"Solve homogeneous: y' + {p}y=0 ⇒ y_h=Ce^(-{p}x)",
                      $"Try constant y_p=A. Then 0 + {p}A = {q} ⇒ A={q}/{p}",
                      $"General: y = y_p + y_h = {q}/{p} + Ce^(-{p}x)"),
                    $"General solution: {ans}.",
                    TextUtil.Mistakes("Forgetting particular solution", "Using e^(+px) instead of e^(-px)"),
                    false, "None"
                );
            }
        });

        // 23) Linear: y' - p y = 0
        t.Add(new Template {
            id="M_LINEAR_GROWTH", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int p = R(1, 7);
                return Base(
                    "Linear growth",
                    $"Solve: y' - {p}y = 0.",
                    "This gives exponential growth.",
                    "Rewrite as y' = py.",
                    $"y = Ce^({p}x)",
                    H("y' = py ⇒ dy/y = p dx."),
                    S($"y' - {p}y = 0",
                      $"y' = {p}y",
                      $"(1/y)dy = {p}dx",
                      $"ln|y| = {p}x + C",
                      $"y = Ce^({p}x)"),
                    $"General solution: y = Ce^({p}x).",
                    TextUtil.Mistakes("Wrong sign", "Dropping constant C"),
                    false, "None"
                );
            }
        });

        // 24) Separable: y' = a x^n y
        t.Add(new Template {
            id="M_SEP_AXN_Y", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int a = R(1, 6);
                int n = R(1, 4);
                // ln|y| = a x^(n+1)/(n+1) + C
                return Base(
                    "Separable: x^n y",
                    $"Solve: dy/dx = {a} x^{n} y.",
                    "Separate dy/y from x terms.",
                    "Separate variables and integrate power of x.",
                    $"y = Ce^({a}x^{n+1}/{n+1})",
                    H("Separate: dy/y = a x^n dx.", "Integrate x^n."),
                    S($"dy/dx = {a}x^{n}y",
                      $"(1/y)dy = {a}x^{n}dx",
                      $"ln|y| = {a}·x^{n+1}/{n+1} + C",
                      $"y = Ce^({a}x^{n+1}/{n+1})"),
                    $"General solution: y = Ce^({a}x^{n+1}/{n+1}).",
                    TextUtil.Mistakes("Forgetting (n+1) in denominator", "Missing constant C"),
                    false, "None"
                );
            }
        });

        // 25) Separable: y' = y^2
        t.Add(new Template {
            id="M_SEP_Y2", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                return Base(
                    "Separable: y^2",
                    "Solve: dy/dx = y^2.",
                    "Separate: dy/y^2 = dx.",
                    "This produces a rational solution.",
                    "y = -1/(x + C)",
                    H("Rewrite as y^(-2) dy = dx.", "Integrate: -1/y = x + C."),
                    S("dy/dx = y^2",
                      "y^(-2) dy = dx",
                      "∫ y^(-2) dy = ∫ dx",
                      "-1/y = x + C",
                      "y = -1/(x + C)"),
                    "General solution: y = -1/(x + C).",
                    TextUtil.Mistakes("Integrating y^-2 incorrectly", "Dropping minus sign"),
                    false, "None"
                );
            }
        });

        // 26) Separable: y' = 1 + y^2
        t.Add(new Template {
            id="M_SEP_1_PLUS_Y2", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Separable: 1+y^2",
                    "Solve: dy/dx = 1 + y^2.",
                    "Integral of 1/(1+y^2) is arctan.",
                    "Separate variables and use arctan.",
                    "arctan(y) = x + C",
                    H("Separate: dy/(1+y^2) = dx.", "∫ dy/(1+y^2) = arctan(y)."),
                    S("dy/dx = 1 + y^2",
                      "dy/(1+y^2) = dx",
                      "∫ dy/(1+y^2) = ∫ dx",
                      "arctan(y) = x + C"),
                    "One valid implicit form is arctan(y) = x + C.",
                    TextUtil.Mistakes("Saying ln(1+y^2)", "Forgetting separation step"),
                    false, "None"
                );
            }
        });

        // 27) Linear: y' + p y = qx (give formula form)
        t.Add(new Template {
            id="M_LINEAR_QX", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int p = R(1, 5);
                int q = R(1, 6);
                return Base(
                    "Linear (qx forcing)",
                    $"Solve (general form): y' + {p}y = {q}x.",
                    "Use integrating factor.",
                    "This is linear first-order; integrating factor is e^(px).",
                    "Use integrating factor μ(x)=e^(px); y = e^(-px)(∫ e^(px)·qx dx + C)",
                    H("Integrating factor μ=e^(∫p dx)=e^(px).", "Then (μy)'=μ·q(x)."),
                    S($"μ(x)=e^({p}x)",
                      $"Multiply: e^({p}x)y' + {p}e^({p}x)y = {q}x e^({p}x)",
                      $"Left side is (e^({p}x)y)'",
                      $"Integrate: e^({p}x)y = ∫ {q}x e^({p}x) dx + C",
                      $"y = e^(-{p}x)(∫ {q}x e^({p}x) dx + C)"),
                    "That is the standard integrating-factor solution form.",
                    TextUtil.Mistakes("Using μ=e^(-px) instead of e^(px)", "Not grouping left side as derivative"),
                    false, "None"
                );
            }
        });

        // 28) Identify linear
        t.Add(new Template {
            id="M_IDENTIFY_LINEAR", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Identify linear",
                    "Is y' + 3y = x a linear differential equation?",
                    "It should look like y' + p(x)y = q(x).",
                    "A first-order linear DE has the form y' + p(x)y = q(x).",
                    "Yes",
                    H("Compare with y' + p(x)y = q(x)."),
                    S("y' + 3y = x matches y' + p(x)y = q(x) with p(x)=3, q(x)=x."),
                    "Yes, it is linear.",
                    TextUtil.Mistakes("Saying no because of x on right", "Confusing linear with constant coefficients only"),
                    false, "None"
                );
            }
        });

        // 29) Logistic (form only)
        t.Add(new Template {
            id="M_LOGISTIC_FORM", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int r = R(1, 6);
                int K = R(10, 51);
                return Base(
                    "Logistic model",
                    $"Write the logistic DE for population P(t) with r={r} and carrying capacity K={K}.",
                    "Use P' = rP(1 - P/K).",
                    "Logistic growth slows as it approaches K.",
                    $"dP/dt = {r}P(1 - P/{K})",
                    H("Logistic model: P' = rP(1 - P/K)."),
                    S($"Substitute r={r}, K={K}: dP/dt = {r}P(1 - P/{K})."),
                    $"Answer: dP/dt = {r}P(1 - P/{K}).",
                    TextUtil.Mistakes("Using +P/K instead of -P/K", "Forgetting P factor"),
                    false, "None"
                );
            }
        });

        // 30) Separable: y' = (x+1)/(y+1)
        t.Add(new Template {
            id="M_SEP_RATIONAL", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Separable rational",
                    "Solve: dy/dx = (x+1)/(y+1).",
                    "Cross-multiply to separate.",
                    "Separate variables by multiplying both sides by (y+1)dx.",
                    "(1/2)(y+1)^2 = (1/2)(x+1)^2 + C",
                    H("Multiply both sides: (y+1)dy = (x+1)dx.", "Integrate both sides."),
                    S("dy/dx = (x+1)/(y+1)",
                      "(y+1) dy = (x+1) dx",
                      "∫(y+1)dy = ∫(x+1)dx",
                      "(1/2)(y+1)^2 = (1/2)(x+1)^2 + C"),
                    "One correct implicit solution is (y+1)^2 = (x+1)^2 + C'.",
                    TextUtil.Mistakes("Putting (y+1) on wrong side", "Forgetting to square (y+1) after integrating"),
                    false, "None"
                );
            }
        });

        // 31) Existence/uniqueness quick (concept)
        t.Add(new Template {
            id="M_CONCEPT_IVP", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "IVP concept",
                    "What extra information turns a general solution into a particular solution?",
                    "You need one condition like y(x0)=y0.",
                    "A differential equation solution has a constant; an initial condition fixes it.",
                    "An initial condition (like y(x0)=y0)",
                    H("General solutions contain constants.", "Initial condition chooses the constant."),
                    S("Example: y=Ce^x becomes y=2e^x if y(0)=2."),
                    "An initial condition selects the constant and gives one particular solution.",
                    TextUtil.Mistakes("Saying 'differentiate again'", "Saying 'more variables'"),
                    false, "None"
                );
            }
        });

        // 32) Separable: y' = x/(1+y)
        t.Add(new Template {
            id="M_SEP_X_OVER_1_PLUS_Y", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Separable: x/(1+y)",
                    "Solve: dy/dx = x/(1+y).",
                    "Multiply by (1+y).",
                    "Separate and integrate.",
                    "(1/2)(1+y)^2 = (1/2)x^2 + C",
                    H("(1+y)dy = x dx.", "Integrate both sides."),
                    S("dy/dx = x/(1+y)",
                      "(1+y)dy = x dx",
                      "∫(1+y)dy = ∫x dx",
                      "(1/2)(1+y)^2 = (1/2)x^2 + C"),
                    "That implicit form is correct (you can expand if you want).",
                    TextUtil.Mistakes("Integrating 1+y as ln(1+y)", "Forgetting square after integration"),
                    false, "None"
                );
            }
        });

        // 33) Linear: y' + p y = 0 with IVP
        t.Add(new Template {
            id="M_LINEAR_HOMOG_IVP", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int p = R(1, 7);
                int x0 = R(0, 3);
                int y0 = R(1, 9);
                // y = C e^{-px}; C = y0 e^{p x0}
                string ans = $"y = {y0}e^(-{p}(x-{x0}))";
                return Base(
                    "Homogeneous IVP",
                    $"Solve: y' + {p}y = 0, with y({x0}) = {y0}.",
                    "Find C from the initial value.",
                    "Solve homogeneous first, then apply condition.",
                    ans,
                    H("General: y=Ce^(-px).", "Use y(x0)=y0."),
                    S($"General: y = Ce^(-{p}x)",
                      $"Plug x={x0}: {y0} = C e^(-{p}{x0})",
                      $"C = {y0} e^({p}{x0})",
                      $"So y = {y0}e^(-{p}(x-{x0}))"),
                    $"Solution: {ans}.",
                    TextUtil.Mistakes("Solving for C with wrong sign", "Forgetting to substitute x0"),
                    false, "None"
                );
            }
        });

        // 34) Simple second order: y''=0
        t.Add(new Template {
            id="M_SECOND_ORDER_ZERO", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Second-order basic",
                    "Solve: y'' = 0.",
                    "Integrate twice.",
                    "If second derivative is zero, y is linear.",
                    "y = C1 x + C2",
                    H("Integrate: y' = C1.", "Integrate again: y = C1 x + C2."),
                    S("y''=0",
                      "Integrate: y' = C1",
                      "Integrate: y = C1 x + C2"),
                    "General solution: y = C1 x + C2.",
                    TextUtil.Mistakes("Forgetting second constant", "Writing y=C only"),
                    false, "None"
                );
            }
        });

        // 35) Second order: y'' = k
        t.Add(new Template {
            id="M_SECOND_ORDER_CONST", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int k = R(-5, 6);
                if (k == 0) k = 2;
                return Base(
                    "Second-order constant",
                    $"Solve: y'' = {k}.",
                    "Integrate twice.",
                    "A constant second derivative gives a quadratic.",
                    $"y = {k}/2 x^2 + C1 x + C2",
                    H("Integrate y'' to get y'.", "Integrate again to get y."),
                    S($"y'' = {k}",
                      $"Integrate: y' = {k}x + C1",
                      $"Integrate: y = {k}·x^2/2 + C1 x + C2"),
                    $"General solution: y = {k}/2 x^2 + C1 x + C2.",
                    TextUtil.Mistakes("Missing /2", "Forgetting C1 or C2"),
                    false, "None"
                );
            }
        });

        // 36) Separable: y' = (1-x)y
        t.Add(new Template {
            id="M_SEP_1_MINUS_X_Y", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Separable: (1-x)y",
                    "Solve: dy/dx = (1 - x)y.",
                    "Separate: dy/y = (1-x)dx.",
                    "Integrate: ln|y| = x - x^2/2 + C.",
                    "y = Ce^(x - x^2/2)",
                    H("Separate variables.", "Integrate 1-x.", "Exponentiate."),
                    S("dy/dx = (1-x)y",
                      "(1/y)dy = (1-x)dx",
                      "ln|y| = ∫(1-x)dx = x - x^2/2 + C",
                      "y = Ce^(x - x^2/2)"),
                    "General solution: y = Ce^(x - x^2/2).",
                    TextUtil.Mistakes("Integrating 1-x incorrectly", "Dropping constant C"),
                    false, "None"
                );
            }
        });

        // 37) Identify separable vs linear: y' = x + y
        t.Add(new Template {
            id="M_IDENTIFY_LINEAR_NOT_SEP", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Classify DE",
                    "Classify: y' = x + y (separable or linear?)",
                    "Try to match y' + p(x)y = q(x).",
                    "y' = x + y can be written y' - y = x, so it is linear first-order.",
                    "Linear (first-order)",
                    H("Rewrite to y' + p(x)y = q(x)."),
                    S("y' = x + y ⇒ y' - y = x ⇒ linear."),
                    "It is linear first-order (not separable in simple product form).",
                    TextUtil.Mistakes("Calling it separable because x and y appear", "Thinking linear requires constant RHS"),
                    false, "None"
                );
            }
        });

        // 38) Linear with integrating factor: y' + y = e^x (give explicit)
        t.Add(new Template {
            id="M_LINEAR_E_TO_X", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Integrating factor",
                    "Solve: y' + y = e^x.",
                    "μ = e^x, then (e^x y)' = e^(2x).",
                    "Integrating factor makes left side a product derivative.",
                    "y = (1/2)e^x + Ce^(-x)",
                    H("μ=e^(∫1dx)=e^x.", "Multiply and integrate."),
                    S("y' + y = e^x",
                      "μ=e^x",
                      "Multiply: e^x y' + e^x y = e^(2x)",
                      "Left side: (e^x y)'",
                      "Integrate: e^x y = (1/2)e^(2x) + C",
                      "y = (1/2)e^x + Ce^(-x)"),
                    "Solution: y = (1/2)e^x + Ce^(-x).",
                    TextUtil.Mistakes("Using μ=e^(-x)", "Integrating e^(2x) as 2e^(2x)"),
                    false, "None"
                );
            }
        });

        // 39) Bernoulli identification (concept)
        t.Add(new Template {
            id="M_IDENTIFY_BERNOULLI", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "Identify Bernoulli",
                    "Is y' + p(x)y = q(x)y^n called a Bernoulli equation?",
                    "Yes, that is the definition.",
                    "Bernoulli form is y' + p(x)y = q(x)y^n (n≠0,1).",
                    "Yes",
                    H("Recognize the standard form."),
                    S("Standard Bernoulli: y' + p(x)y = q(x)y^n."),
                    "Yes, that is a Bernoulli equation form.",
                    TextUtil.Mistakes("Calling it separable always", "Calling it second order"),
                    false, "None"
                );
            }
        });

        // 40) Simple slope field evaluation: y' = x - y at (2,1)
        t.Add(new Template {
            id="M_SLOPE_AT_POINT", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int x = 2, y = 1;
                int slope = x - y;
                return Base(
                    "Slope at a point",
                    $"For dy/dx = x - y, find slope at ({x},{y}).",
                    "Just plug into the formula.",
                    "The DE gives slope directly at each point.",
                    slope.ToString(),
                    H("Substitute x and y."),
                    S($"dy/dx = x - y",
                      $"At ({x},{y}): slope = {x} - {y} = {slope}"),
                    $"Slope at ({x},{y}) is {slope}.",
                    TextUtil.Mistakes("Swapping x and y", "Adding instead of subtracting"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // HARD (41..50): 2nd order constant coefficients, exact check, Bernoulli solve (simple)
        // ============================================================

        // 41) y'' + a y' + b y = 0 (choose nice roots)
        t.Add(new Template {
            id="H_SECOND_ORDER_DISTINCT_ROOTS", minDiff=QuestionDifficulty.Hard, weight=6,
            build=()=>{
                int r1 = R(-4, 5); if (r1 == 0) r1 = -1;
                int r2 = R(-4, 5); if (r2 == 0) r2 = -2;
                while (r2 == r1) r2 = R(-4, 5);
                int a = -(r1 + r2);
                int b = r1 * r2;
                return Base(
                    "2nd order (distinct roots)",
                    $"Solve: y'' + {a}y' + {b}y = 0.",
                    "Solve the characteristic equation.",
                    "Assume y=e^(rx) ⇒ r^2 + a r + b = 0.",
                    $"y = C1 e^({r1}x) + C2 e^({r2}x)",
                    H("Characteristic equation r^2 + a r + b = 0.", "Two distinct real roots ⇒ two exponentials."),
                    S("Try y=e^(rx)",
                      $"r^2 + {a}r + {b} = 0",
                      $"Roots: r={r1}, r={r2}",
                      $"So y = C1 e^({r1}x) + C2 e^({r2}x)"),
                    $"General solution: y = C1 e^({r1}x) + C2 e^({r2}x).",
                    TextUtil.Mistakes("Using x in exponent wrong", "Forgetting two constants C1 and C2"),
                    false, "None"
                );
            }
        });

        // 42) Repeated root: y'' + 2ay' + a^2 y = 0
        t.Add(new Template {
            id="H_SECOND_ORDER_REPEATED", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int r = R(-4, 5); if (r == 0) r = -2;
                int a = -2*r;
                int b = r*r;
                return Base(
                    "2nd order (repeated root)",
                    $"Solve: y'' + {a}y' + {b}y = 0.",
                    "Repeated root gives x·e^(rx).",
                    "If characteristic has repeated root r, solution is (C1 + C2 x)e^(rx).",
                    $"y = (C1 + C2 x)e^({r}x)",
                    H("Characteristic r^2 + a r + b = 0.", "Repeated root ⇒ (C1 + C2x)e^(rx)."),
                    S("Try y=e^(rx)",
                      $"Characteristic: r^2 + {a}r + {b} = 0",
                      $"This factors as (r - ({r}))^2 = 0 (repeated root r={r})",
                      $"So y = (C1 + C2 x)e^({r}x)"),
                    $"General solution: y = (C1 + C2 x)e^({r}x).",
                    TextUtil.Mistakes("Using two exponentials instead of x·e^(rx)", "Forgetting x factor"),
                    false, "None"
                );
            }
        });

        // 43) Simple exactness check: Mdx+Ndy=0
        t.Add(new Template {
            id="H_EXACT_CHECK", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                // M = 2xy, N = x^2
                return Base(
                    "Exact equation check",
                    "Check if (2xy)dx + (x^2)dy = 0 is exact.",
                    "Compute ∂M/∂y and ∂N/∂x.",
                    "An equation is exact if ∂M/∂y = ∂N/∂x.",
                    "Yes (exact)",
                    H("M=2xy, N=x^2.", "Compute partial derivatives."),
                    S("∂M/∂y = ∂(2xy)/∂y = 2x",
                      "∂N/∂x = ∂(x^2)/∂x = 2x",
                      "They are equal ⇒ exact"),
                    "Yes, it is exact because the partial derivatives match.",
                    TextUtil.Mistakes("Differentiating with respect to wrong variable", "Mixing up M and N"),
                    false, "None"
                );
            }
        });

        // 44) Solve exact: (2xy)dx + (x^2)dy = 0
        t.Add(new Template {
            id="H_EXACT_SOLVE", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Solve exact DE",
                    "Solve: (2xy)dx + (x^2)dy = 0.",
                    "Find potential function F with Fx=M and Fy=N.",
                    "Integrate M w.r.t x and match Fy.",
                    "x^2 y = C",
                    H("M=2xy, integrate in x.", "Then check with N."),
                    S("M=2xy, N=x^2",
                      "Integrate M w.r.t x: F = ∫2xy dx = x^2 y + g(y)",
                      "Compute Fy: ∂/∂y (x^2 y + g(y)) = x^2 + g'(y)",
                      "Match Fy with N=x^2 ⇒ g'(y)=0 ⇒ g=const",
                      "So F = x^2 y = C"),
                    "Implicit solution: x^2 y = C.",
                    TextUtil.Mistakes("Forgetting g(y)", "Integrating N with respect to x incorrectly"),
                    false, "None"
                );
            }
        });

        // 45) Bernoulli: y' + y = y^2 (n=2)
        t.Add(new Template {
            id="H_BERNOULLI_SIMPLE", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                return Base(
                    "Bernoulli equation",
                    "Solve: y' + y = y^2.",
                    "Use substitution v = 1/y.",
                    "Bernoulli with n=2 becomes linear in v= y^(1-n)=y^-1.",
                    "y = 1/(1 + Ce^x)",
                    H("Let v=1/y.", "Compute v' = -(y')/y^2.", "Get linear v' - v = -1."),
                    S("y' + y = y^2",
                      "Divide by y^2: y'/y^2 + 1/y = 1",
                      "Let v=1/y ⇒ v' = -(y')/y^2",
                      "So: -v' + v = 1 ⇒ v' - v = -1",
                      "Solve linear: v = 1 + Ce^x",
                      "Thus y = 1/v = 1/(1 + Ce^x)"),
                    "One correct family is y = 1/(1 + Ce^x).",
                    TextUtil.Mistakes("Using v=y instead of 1/y", "Sign mistake when converting y'/y^2"),
                    false, "None"
                );
            }
        });

        // 46) 2nd order: y'' + ω^2 y = 0
        t.Add(new Template {
            id="H_SIMPLE_HARMONIC", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int w = R(1, 6);
                return Base(
                    "Simple harmonic",
                    $"Solve: y'' + {w*w}y = 0.",
                    "Solution is sine/cosine.",
                    "Characteristic roots are ± iω, giving trig solutions.",
                    $"y = C1 cos({w}x) + C2 sin({w}x)",
                    H("For y'' + ω^2 y=0 ⇒ y= C1 cos(ωx)+C2 sin(ωx)."),
                    S("Assume y=e^(rx)",
                      $"r^2 + {w*w} = 0 ⇒ r = ± {w}i",
                      $"So y = C1 cos({w}x) + C2 sin({w}x)"),
                    $"General solution: y = C1 cos({w}x) + C2 sin({w}x).",
                    TextUtil.Mistakes("Using exponentials with real roots", "Missing ω in trig arguments"),
                    false, "None"
                );
            }
        });

        // 47) 2nd order: y'' - ω^2 y = 0
        t.Add(new Template {
            id="H_HYPERBOLIC", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int w = R(1, 6);
                return Base(
                    "Exponential 2nd order",
                    $"Solve: y'' - {w*w}y = 0.",
                    "Roots are ±ω.",
                    "Characteristic roots are real, giving exponentials.",
                    $"y = C1 e^({w}x) + C2 e^(-{w}x)",
                    H("Characteristic r^2 - ω^2=0 ⇒ r=±ω."),
                    S("Assume y=e^(rx)",
                      $"r^2 - {w*w} = 0 ⇒ r = ±{w}",
                      $"So y = C1 e^({w}x) + C2 e^(-{w}x)"),
                    $"General solution: y = C1 e^({w}x) + C2 e^(-{w}x).",
                    TextUtil.Mistakes("Using trig instead of exponentials", "Dropping minus sign in exponent"),
                    false, "None"
                );
            }
        });

        // 48) Linear IF with numeric: y' + 2y = 4
        t.Add(new Template {
            id="H_LINEAR_SOLVE_NUMERIC", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                return Base(
                    "Linear solve",
                    "Solve: y' + 2y = 4.",
                    "Steady-state is 2, plus decaying exponential.",
                    "Constant forcing: y = q/p + Ce^(-px).",
                    "y = 2 + Ce^(-2x)",
                    H("Homogeneous: Ce^(-2x).", "Particular constant A: 2A=4 ⇒ A=2."),
                    S("Homogeneous: y_h=Ce^(-2x)",
                      "Try constant y_p=A: 0+2A=4 ⇒ A=2",
                      "General: y = 2 + Ce^(-2x)"),
                    "Solution: y = 2 + Ce^(-2x).",
                    TextUtil.Mistakes("Using e^(+2x)", "Using A=4 instead of 2"),
                    false, "None"
                );
            }
        });

        // 49) Convert to standard linear form: y' = x - y
        t.Add(new Template {
            id="H_REWRITE_LINEAR", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Rewrite linear",
                    "Rewrite y' = x - y in the form y' + p(x)y = q(x).",
                    "Move -y to left.",
                    "Linear standard form collects y terms on left.",
                    "y' + y = x",
                    H("Add y to both sides."),
                    S("y' = x - y",
                      "Add y: y' + y = x"),
                    "Standard form: y' + y = x.",
                    TextUtil.Mistakes("Writing y' - y = x", "Moving x instead of y"),
                    false, "None"
                );
            }
        });

        // 50) Stability (concept): y' = -ky, k>0
        t.Add(new Template {
            id="H_STABILITY_DECAY", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                int k = R(1, 7);
                return Base(
                    "Stability concept",
                    $"For y' = -{k}y (k>0), what happens to solutions as x increases?",
                    "It decays to zero.",
                    "Negative proportional feedback causes exponential decay toward 0.",
                    "They decay to 0",
                    H("Solution is y=Ce^(-kx).", "As x→∞, e^(-kx)→0."),
                    S($"y = Ce^(-{k}x)",
                      "As x increases, e^(-kx) shrinks toward 0",
                      "So y approaches 0"),
                    "Solutions decay toward 0 as x increases.",
                    TextUtil.Mistakes("Saying it grows", "Ignoring the minus sign"),
                    false, "None"
                );
            }
        });

        return t;
    }
}
