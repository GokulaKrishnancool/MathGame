using System;
using System.Collections.Generic;
using Script;
public class CalculusGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public CalculusGen() : this(QuestionDifficulty.Easy) { }
    public CalculusGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive); // int max exclusive [web:3]
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);            // float max inclusive [web:3]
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
            topic = "Calculus",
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

    // ---------- Tiny math helpers ----------
    static string PolyTerm(int a, int n, string var = "x")
    {
        if (n == 0) return a.ToString();
        if (a == 0) return "0";
        string coef = (a == 1) ? "" : (a == -1 ? "-" : a.ToString());
        if (n == 1) return $"{coef}{var}";
        return $"{coef}{var}^{n}";
    }

    static int PowInt(int x, int n)
    {
        int r = 1;
        for (int i = 0; i < n; i++) r *= x;
        return r;
    }

    static double Round2(double v) => Math.Round(v, 2);

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): limits basics, derivative basics, power rule, tangents
        // ============================================================

        // 1 Limit of polynomial at a point (direct substitution)
        t.Add(new Template {
            id="E_LIMIT_POLY_SUB", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int a = R(1, 6);
                int b = R(-5, 6);
                int c = R(-6, 7);
                int x0 = R(-3, 4);
                // f(x)=ax^2+bx+c
                int val = a*PowInt(x0,2) + b*x0 + c;
                return Base(
                    "Limit by substitution",
                    $"Find lim(x→{x0}) [{a}x^2 + {b}x + {c}]",
                    $"Plug in x={x0}. What do you get?",
                    "For polynomials, limit equals the value at the point.",
                    val.ToString(),
                    TextUtil.H("Polynomials are continuous", "Use direct substitution"),
                    TextUtil.S($"Substitute x={x0}", $"{a}({x0})^2 + {b}({x0}) + {c} = {val}"),
                    $"The limit is {val}.",
                    TextUtil.Mistakes("Forgetting parentheses", "Doing limit tricks unnecessarily"),
                    false, "None"
                );
            }
        });

        // 2 Limit with factoring: (x^2-9)/(x-3)
        t.Add(new Template {
            id="E_LIMIT_FACTOR_CANCEL", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int k = R(2, 9);
                int x0 = k;
                // (x^2-k^2)/(x-k) => x+k => 2k at x=k
                int ans = 2*k;
                return Base(
                    "Limit by factoring",
                    $"Find lim(x→{x0}) (x^2 - {k*k})/(x - {k})",
                    $"Factor and cancel, then plug in.",
                    "Cancel the common factor (x-k).",
                    ans.ToString(),
                    TextUtil.H("Factor difference of squares: x²−k²=(x−k)(x+k)", "Cancel then substitute"),
                    TextUtil.S($"x^2 - {k*k} = (x - {k})(x + {k})",
                               $"(x^2 - {k*k})/(x - {k}) = x + {k}",
                               $"Now plug x={k}: {k}+{k} = {ans}"),
                    $"The limit is {ans}.",
                    TextUtil.Mistakes("Canceling without factoring", "Plugging in too early gives 0/0"),
                    false, "None"
                );
            }
        });

        // 3 One-sided limit from piecewise (simple)
        t.Add(new Template {
            id="E_ONE_SIDED_PIECEWISE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(1, 6);
                int b = R(1, 6);
                int c = R(-3, 4);
                // f(x)=ax+b for x<0, and c for x>=0
                return Base(
                    "One-sided limits",
                    $"f(x) = {a}x + {b} (x < 0), and f(x) = {c} (x ≥ 0). Find lim(x→0-) f(x).",
                    $"Coming from the left side, what is f(x) near 0?",
                    "Left-hand limit uses the x<0 rule.",
                    b.ToString(),
                    TextUtil.H("For x→0-, use the piece for x<0", "Then substitute x=0"),
                    TextUtil.S($"Use {a}x+{b}", $"Plug in x=0: {a}·0+{b} = {b}"),
                    $"Left-hand limit is {b}.",
                    TextUtil.Mistakes("Using the x≥0 piece", "Mixing left/right limits"),
                    false, "None"
                );
            }
        });

        // 4 Derivative of x^n
        t.Add(new Template {
            id="E_DERIV_POWER", minDiff=QuestionDifficulty.Easy, weight=7,
            build=()=>{
                int n = R(2, 8);
                // d/dx x^n = n x^(n-1)
                return Base(
                    "Power rule",
                    $"Differentiate: d/dx (x^{n})",
                    $"What is the slope formula for x^{n}?",
                    "Use the power rule for derivatives.",
                    $"{n}x^{n-1}",
                    TextUtil.H("Power rule: d/dx(x^n)=n x^(n−1)"),
                    TextUtil.S($"d/dx(x^{n}) = {n}x^{n-1}"),
                    $"Derivative is {n}x^{n-1}.",
                    TextUtil.Mistakes("Keeping exponent same", "Subtracting wrong exponent"),
                    false, "None"
                );
            }
        });

        // 5 Derivative of ax^n
        t.Add(new Template {
            id="E_DERIV_AXN", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int a = R(2, 10) * (R(0,2)==0?1:-1);
                int n = R(2, 8);
                int coef = a*n;
                return Base(
                    "Power rule with constant",
                    $"Differentiate: d/dx ({a}x^{n})",
                    $"Multiply by the power, then drop the power by 1.",
                    "Constant multiple rule + power rule.",
                    $"{coef}x^{n-1}",
                    TextUtil.H("d/dx(a·f)=a·f'", "Power rule"),
                    TextUtil.S($"d/dx({a}x^{n}) = {a}·{n}x^{n-1} = {coef}x^{n-1}"),
                    $"Derivative is {coef}x^{n-1}.",
                    TextUtil.Mistakes("Not multiplying by a", "Not reducing exponent"),
                    false, "None"
                );
            }
        });

        // 6 Derivative of polynomial
        t.Add(new Template {
            id="E_DERIV_POLY", minDiff=QuestionDifficulty.Easy, weight=7,
            build=()=>{
                int a = R(1, 7);
                int b = R(-6, 7);
                int c = R(-6, 7);
                // f=ax^3+bx^2+cx
                int da = 3*a;
                int db = 2*b;
                return Base(
                    "Derivative of polynomial",
                    $"Differentiate: f(x) = {a}x^3 + {b}x^2 + {c}x",
                    $"Differentiate term by term.",
                    "Use the power rule on each term.",
                    $"f'(x) = {da}x^2 + {db}x + {c}",
                    TextUtil.H("Derivative is linear", "Power rule on each term"),
                    TextUtil.S($"d/dx({a}x^3) = {da}x^2",
                               $"d/dx({b}x^2) = {db}x",
                               $"d/dx({c}x) = {c}",
                               $"So f'(x) = {da}x^2 + {db}x + {c}"),
                    $"Derivative is {da}x^2 + {db}x + {c}.",
                    TextUtil.Mistakes("Forgetting derivative of cx is c", "Sign mistakes"),
                    false, "None"
                );
            }
        });

        // 7 Evaluate derivative at a point
        t.Add(new Template {
            id="E_DERIV_AT_POINT", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a = R(1, 6);
                int b = R(1, 6);
                int x0 = R(-3, 4);
                // f=ax^2+bx, f' = 2ax+b
                int val = 2*a*x0 + b;
                return Base(
                    "Slope at a point",
                    $"f(x) = {a}x^2 + {b}x. Find f'({x0}).",
                    $"Find the slope at x={x0}.",
                    "Differentiate, then substitute x0.",
                    val.ToString(),
                    TextUtil.H("f'(x)=2ax+b"),
                    TextUtil.S($"f'(x) = 2·{a}x + {b}", $"f'({x0}) = 2·{a}·{x0} + {b} = {val}"),
                    $"Slope at x={x0} is {val}.",
                    TextUtil.Mistakes("Plugging in before differentiating", "Multiplying 2a wrong"),
                    false, "None"
                );
            }
        });

        // 8 Tangent line equation at x0
        t.Add(new Template {
            id="E_TANGENT_LINE", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a = R(1, 5);
                int b = R(-4, 5);
                int c = R(-5, 6);
                int x0 = R(-2, 3);
                // f=ax^2+bx+c, f'=2ax+b
                int m = 2*a*x0 + b;
                int y0 = a*x0*x0 + b*x0 + c;
                // y - y0 = m(x - x0) => y = m x + (y0 - m x0)
                int intercept = y0 - m*x0;
                string eq = $"y = {m}x + {intercept}";
                return Base(
                    "Tangent line",
                    $"f(x) = {a}x^2 + {b}x + {c}. Find equation of tangent line at x = {x0}.",
                    $"Find slope and point, then write line equation.",
                    "Use slope m=f'(x0) and point (x0,f(x0)).",
                    eq,
                    TextUtil.H("Tangent slope m = f'(x0)", "Point: (x0, f(x0))", "Line: y = mx + b"),
                    TextUtil.S($"f'(x)=2·{a}x+{b}", $"m=f'({x0})={m}",
                               $"y0=f({x0})={y0}",
                               $"b = y0 - m·x0 = {y0} - {m}·{x0} = {intercept}",
                               $"Tangent: {eq}"),
                    $"Tangent line is {eq}.",
                    TextUtil.Mistakes("Using secant slope", "Using wrong intercept formula"),
                    true, "Draw curve and tangent at x0"
                );
            }
        });

        // 9 Simple integral power rule
        t.Add(new Template {
            id="E_INT_POWER", minDiff=QuestionDifficulty.Easy, weight=7,
            build=()=>{
                int n = R(1, 6);
                int a = R(2, 9);
                // ∫ a x^n dx = a x^(n+1)/(n+1) + C
                return Base(
                    "Indefinite integral",
                    $"Compute ∫ {a}x^{n} dx",
                    $"Reverse the power rule.",
                    "Use the power rule for integrals (n≠-1).",
                    $"{a}/" + (n+1) + $" x^{n+1} + C",
                    TextUtil.H("∫x^n dx = x^(n+1)/(n+1) + C (n≠-1)"),
                    TextUtil.S($"∫ {a}x^{n} dx = {a}·x^{n+1}/{n+1} + C"),
                    $"Answer: {a}/{n+1} x^{n+1} + C.",
                    TextUtil.Mistakes("Not adding +1 to power", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 10 Definite integral of polynomial using FTC
        t.Add(new Template {
            id="E_DEF_INT_POLY", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int a = R(1, 6);
                int n = R(1, 4);
                int L = R(0, 3);
                int U = L + R(2, 6);
                // ∫ a x^n dx = a/(n+1) [U^(n+1)-L^(n+1)]
                double ans = a * (Math.Pow(U, n+1) - Math.Pow(L, n+1)) / (n+1);
                return Base(
                    "Definite integral",
                    $"Compute ∫_{L}^{U} {a}x^{n} dx",
                    $"Find area under curve from {L} to {U}.",
                    "Find antiderivative, then evaluate upper-lower (FTC).",
                    Fmt(ans),
                    TextUtil.H("FTC: ∫_L^U f(x)dx = F(U) - F(L)", "Use power rule to find F(x)"),
                    TextUtil.S($"F(x) = {a}·x^{n+1}/{n+1}",
                               $"F({U}) - F({L}) = {Fmt(ans)}"),
                    $"Integral = {Fmt(ans)}.",
                    TextUtil.Mistakes("Forgetting to subtract F(L)", "Wrong exponent"),
                    false, "None"
                );
            }
        });

        // 11 Average rate of change (secant slope)
        t.Add(new Template {
            id="E_AVG_RATE_CHANGE", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(1, 6);
                int b = R(-5, 6);
                int x1 = R(-2, 3);
                int x2 = x1 + R(1, 5);
                // f=ax+b
                int f1 = a*x1 + b;
                int f2 = a*x2 + b;
                double slope = (double)(f2-f1)/(x2-x1);
                return Base(
                    "Average rate of change",
                    $"For f(x) = {a}x + {b}, find average rate of change from x={x1} to x={x2}.",
                    $"Find slope between two points on the line.",
                    "Average rate of change is the secant slope.",
                    Fmt(slope),
                    TextUtil.H("Average rate = (f(x2)-f(x1))/(x2-x1)"),
                    TextUtil.S($"f({x1})={f1}, f({x2})={f2}",
                               $"Rate = ({f2}-{f1})/({x2}-{x1}) = {Fmt(slope)}"),
                    $"Average rate of change = {Fmt(slope)}.",
                    TextUtil.Mistakes("Swapping x1 and x2 inconsistently", "Subtracting wrong"),
                    false, "None"
                );
            }
        });

        // 12 Instantaneous rate for linear (derivative constant)
        t.Add(new Template {
            id="E_DERIV_LINEAR", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(-8, 9);
                int b = R(-8, 9);
                return Base(
                    "Derivative of line",
                    $"Differentiate: f(x) = {a}x + {b}",
                    $"Slope of a line is constant.",
                    "Derivative of ax+b is a.",
                    a.ToString(),
                    TextUtil.H("d/dx(ax+b) = a"),
                    TextUtil.S($"f'(x) = {a}"),
                    $"Derivative is {a}.",
                    TextUtil.Mistakes("Answering b", "Saying ax"),
                    false, "None"
                );
            }
        });

        // 13 Constant derivative
        t.Add(new Template {
            id="E_DERIV_CONSTANT", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int c = R(-20, 21);
                return Base(
                    "Derivative of constant",
                    $"Differentiate: f(x) = {c}",
                    $"Constant has zero slope.",
                    "Derivative of a constant is 0.",
                    "0",
                    TextUtil.H("d/dx(constant) = 0"),
                    TextUtil.S($"f'(x) = 0"),
                    "Derivative is 0.",
                    TextUtil.Mistakes("Answering the same constant", "Answering 1"),
                    false, "None"
                );
            }
        });

        // 14 Integral of constant
        t.Add(new Template {
            id="E_INT_CONSTANT", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int c = R(1, 13);
                return Base(
                    "Integral of constant",
                    $"Compute ∫ {c} dx",
                    $"Constant integrates to constant·x.",
                    "∫c dx = c x + C.",
                    $"{c}x + C",
                    TextUtil.H("∫c dx = cx + C"),
                    TextUtil.S($"∫ {c} dx = {c}x + C"),
                    $"Answer: {c}x + C.",
                    TextUtil.Mistakes("Forgetting +C", "Answering c"),
                    false, "None"
                );
            }
        });

        // 15 Limit at infinity (leading terms) simple rational
        t.Add(new Template {
            id="E_LIMIT_INFINITY_RATIONAL", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int a = R(1, 6);
                int b = R(1, 8);
                // lim x→∞ (ax + ...)/(bx + ...) = a/b
                return Base(
                    "Limit at infinity",
                    $"Find lim(x→∞) ({a}x + 5)/({b}x - 3)",
                    $"As x gets huge, only leading terms matter.",
                    "For same degree, limit is ratio of leading coefficients.",
                    $"{a}/{b}",
                    TextUtil.H("As x→∞, lower terms become insignificant", "Same degree ⇒ ratio of leading coefficients"),
                    TextUtil.S($"Leading terms: ({a}x)/({b}x) → {a}/{b}"),
                    $"Limit is {a}/{b}.",
                    TextUtil.Mistakes("Plugging ∞ directly", "Using constants 5 and -3"),
                    false, "None"
                );
            }
        });

        // 16 Simple continuity check at a point (poly)
        t.Add(new Template {
            id="E_CONTINUITY_POLY", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int a = R(1, 6);
                int x0 = R(-3, 4);
                return Base(
                    "Continuity",
                    $"Is f(x) = {a}x^2 continuous at x={x0}?",
                    $"Does the graph break at x={x0}?",
                    "Polynomials are continuous everywhere.",
                    "Yes",
                    TextUtil.H("Polynomials are continuous for all real x"),
                    TextUtil.S("f(x) is a polynomial ⇒ continuous everywhere."),
                    $"Yes, it is continuous at x={x0}.",
                    TextUtil.Mistakes("Thinking 'continuous' means 'increasing'", "Confusing with differentiable"),
                    false, "None"
                );
            }
        });

        // 17 Interpret derivative as slope (concept)
        t.Add(new Template {
            id="E_CONCEPT_DERIV_SLOPE", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Meaning of derivative",
                    "What does f'(x) represent?",
                    "What does the derivative tell you?",
                    "Derivative is the slope of the tangent line / instantaneous rate of change.",
                    "Slope (instantaneous rate of change)",
                    TextUtil.H("Derivative = slope of tangent line", "Also instantaneous rate of change"),
                    TextUtil.S("f'(x) tells how fast f changes as x changes."),
                    "It represents the slope/instantaneous rate of change.",
                    TextUtil.Mistakes("Saying 'area under curve'", "Confusing with average rate"),
                    false, "None"
                );
            }
        });

        // 18 Interpret integral as area (concept)
        t.Add(new Template {
            id="E_CONCEPT_INT_AREA", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Meaning of integral",
                    "What does a definite integral ∫_a^b f(x) dx represent (geometrically)?",
                    "What does the definite integral mean?",
                    "Definite integral gives signed area under curve from a to b.",
                    "Signed area under the curve",
                    TextUtil.H("Definite integral = signed area", "Can be negative if below x-axis"),
                    TextUtil.S("It measures accumulated change / area between curve and x-axis."),
                    "It represents signed area (accumulation) from a to b.",
                    TextUtil.Mistakes("Always calling it positive area", "Mixing with derivative meaning"),
                    false, "None"
                );
            }
        });

        // 19 Simple limit with sqrt rationalization
        t.Add(new Template {
            id="E_LIMIT_RATIONALIZE", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int a = R(1, 10);
                // lim x->0 (sqrt(x+a)-sqrt(a))/x = 1/(2sqrt(a))
                double ans = 1.0/(2.0*Math.Sqrt(a));
                return Base(
                    "Limit by rationalizing",
                    $"Find lim(x→0) (√(x+{a}) - √{a}) / x",
                    $"Use the conjugate to remove the square root on top.",
                    "Multiply by conjugate to simplify.",
                    Fmt(Round2(ans)),
                    TextUtil.H("Multiply by conjugate", "Use (u-v)(u+v)=u²−v²"),
                    TextUtil.S($"Multiply numerator & denominator by √(x+{a}) + √{a}",
                               $"Numerator becomes (x+{a}) - {a} = x",
                               $"Limit becomes 1/(√(x+{a}) + √{a})",
                               $"Plug x=0 ⇒ 1/(2√{a}) ≈ {Fmt(Round2(ans))}"),
                    $"Limit ≈ {Fmt(Round2(ans))}.",
                    TextUtil.Mistakes("Forgetting to multiply denominator too", "Plugging in before simplifying"),
                    false, "None"
                );
            }
        });

        // 20 Basic derivative of sqrt(x) as power
        t.Add(new Template {
            id="E_DERIV_SQRT", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Derivative of √x",
                    "Differentiate: f(x) = √x",
                    "Rewrite √x as a power first.",
                    "√x = x^(1/2). Use power rule.",
                    "1/(2√x)",
                    TextUtil.H("√x = x^(1/2)", "Power rule"),
                    TextUtil.S("f(x)=x^(1/2) ⇒ f'(x)=(1/2)x^(-1/2)=1/(2√x)"),
                    "Derivative is 1/(2√x).",
                    TextUtil.Mistakes("Answering 2√x", "Not converting to exponent"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // MEDIUM (21..40): product/quotient/chain, implicit, related rates, optimization, FTC1
        // ============================================================

        // 21 Product rule (f*g) [web:35]
        t.Add(new Template {
            id="M_DERIV_PRODUCT", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int a = R(1, 6);
                int b = R(1, 6);
                // f=(ax+b), g=x^2
                // (ax+b)'*x^2 + (ax+b)*(2x) = a x^2 + 2x(ax+b)
                // simplify: a x^2 + 2a x^2 + 2b x = (3a)x^2 + 2b x
                int A = 3*a;
                int B = 2*b;
                return Base(
                    "Product rule",
                    $"Differentiate: f(x) = ({a}x + {b})·x^2",
                    "Use product rule.",
                    "d(fg)=f'g + fg'.",
                    $"{A}x^2 + {B}x",
                    TextUtil.H("Product rule: (fg)'=f'g+fg'"), // [web:35]
                    TextUtil.S($"Let f={a}x+{b}, g=x^2",
                               $"f'={a}, g'=2x",
                               $"(fg)' = {a}·x^2 + ({a}x+{b})·2x",
                               $"= {A}x^2 + {B}x"),
                    $"Derivative is {A}x^2 + {B}x.",
                    TextUtil.Mistakes("Multiplying derivatives", "Forgetting one term"),
                    false, "None"
                );
            }
        });

        // 22 Quotient rule (x^2+1)/(x+1) [web:35]
        t.Add(new Template {
            id="M_DERIV_QUOTIENT", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                // (x^2+1)/(x+1) derivative = ((2x)(x+1)-(x^2+1)(1))/(x+1)^2
                return Base(
                    "Quotient rule",
                    "Differentiate: f(x) = (x^2 + 1)/(x + 1)",
                    "Use quotient rule carefully.",
                    "Quotient rule: (u/v)'=(u'v - uv')/v^2.",
                    "((2x)(x+1) - (x^2+1))/ (x+1)^2",
                    TextUtil.H("Quotient rule: (u/v)'=(u'v - uv')/v^2"), // [web:35]
                    TextUtil.S("u=x^2+1, v=x+1",
                               "u'=2x, v'=1",
                               "f'(x) = (2x(x+1) - (x^2+1)·1)/(x+1)^2",
                               "= ((2x)(x+1) - (x^2+1))/(x+1)^2"),
                    "Derivative is ((2x)(x+1) - (x^2+1))/(x+1)^2.",
                    TextUtil.Mistakes("Doing u'/v'", "Forgetting square in denominator"),
                    false, "None"
                );
            }
        });

        // 23 Chain rule simple: (3x+2)^5 [web:35]
        t.Add(new Template {
            id="M_DERIV_CHAIN_POWER", minDiff=QuestionDifficulty.Medium, weight=6,
            build=()=>{
                int a = 3;
                int b = 2;
                int n = R(3, 8);
                int coef = n*a;
                return Base(
                    "Chain rule",
                    $"Differentiate: f(x) = ({a}x + {b})^{n}",
                    "Outer power, inner linear.",
                    "Chain rule: derivative of outside * derivative of inside.",
                    $"{coef}({a}x+{b})^{n-1}",
                    TextUtil.H("Chain rule: d/dx[g(h(x))]=g'(h(x))·h'(x)"), // [web:35]
                    TextUtil.S($"Outer: u^{n} ⇒ n·u^{n-1}",
                               $"Inner u={a}x+{b} ⇒ u'={a}",
                               $"f'(x) = {n}({a}x+{b})^{n-1}·{a} = {coef}({a}x+{b})^{n-1}"),
                    $"Derivative is {coef}({a}x+{b})^{n-1}.",
                    TextUtil.Mistakes("Not multiplying by inner derivative", "Reducing wrong exponent"),
                    false, "None"
                );
            }
        });

        // 24 Chain rule with sqrt: sqrt(2x+1)
        t.Add(new Template {
            id="M_DERIV_CHAIN_SQRT", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(2, 6);
                int b = R(-2, 4);
                // d/dx sqrt(ax+b) = a/(2*sqrt(ax+b))
                return Base(
                    "Chain rule with √",
                    $"Differentiate: f(x) = √({a}x + {b})",
                    "Rewrite as power and use chain rule.",
                    "√u = u^(1/2).",
                    $"{a}/(2√({a}x+{b}))",
                    TextUtil.H("√u = u^(1/2)", "Chain rule"),
                    TextUtil.S($"f(x)=({a}x+{b})^(1/2)",
                               $"f'(x)=(1/2)({a}x+{b})^(-1/2)·{a}",
                               $"= {a}/(2√({a}x+{b}))"),
                    $"Derivative is {a}/(2√({a}x+{b})).",
                    TextUtil.Mistakes("Forgetting inner derivative", "Not putting √ in denominator"),
                    false, "None"
                );
            }
        });

        // 25 Implicit differentiation: x^2 + y^2 = r^2
        t.Add(new Template {
            id="M_IMPLICIT_CIRCLE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int r = R(3, 10);
                return Base(
                    "Implicit differentiation",
                    $"Given x^2 + y^2 = {r*r}, find dy/dx.",
                    "Differentiate both sides with respect to x.",
                    "Use implicit differentiation: y is a function of x.",
                    "-x/y",
                    TextUtil.H("d/dx(y^2)=2y·(dy/dx)", "Solve for dy/dx"),
                    TextUtil.S("Differentiate: 2x + 2y(dy/dx) = 0",
                               "2y(dy/dx) = -2x",
                               "dy/dx = -x/y"),
                    "dy/dx = -x/y.",
                    TextUtil.Mistakes("Treating y as constant", "Forgetting dy/dx factor"),
                    true, "Draw circle; tangent slope depends on x,y"
                );
            }
        });

        // 26 Related rates: expanding circle area A=πr^2
        t.Add(new Template {
            id="M_RELATED_RATES_CIRCLE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int r = R(4, 16);
                int dr = R(1, 6);
                // dA/dt = 2πr dr/dt
                string ans = $"{2*r*dr}π";
                return Base(
                    "Related rates",
                    $"Circle radius r={r} cm and dr/dt={dr} cm/s. Find dA/dt at this moment.",
                    "How fast is the area growing?",
                    "A=πr^2 ⇒ dA/dt=2πr·dr/dt.",
                    $"{ans} cm²/s",
                    TextUtil.H("A=πr²", "Differentiate w.r.t time: dA/dt=2πr dr/dt"),
                    TextUtil.S($"dA/dt = 2π·{r}·{dr} = {2*r*dr}π cm²/s"),
                    $"Area is increasing at {ans} cm²/s.",
                    TextUtil.Mistakes("Using πr instead of 2πr", "Forgetting units"),
                    false, "None"
                );
            }
        });

        // 27 Optimization: rectangle with fixed perimeter P, max area is square (simple numeric)
        t.Add(new Template {
            id="M_OPT_RECT_MAX_AREA", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int P = R(20, 61); if (P % 4 != 0) P += (4 - (P % 4));
                int side = P/4;
                int maxArea = side*side;
                return Base(
                    "Optimization (concept)",
                    $"A rectangle has perimeter {P}. What dimensions maximize area?",
                    "Which rectangle gives the biggest area?",
                    "For fixed perimeter, the maximum-area rectangle is a square.",
                    $"{side} by {side}",
                    TextUtil.H("Square gives maximum area for fixed perimeter"),
                    TextUtil.S($"Perimeter {P} ⇒ 4 equal sides ⇒ side = {P}/4 = {side}",
                               $"Max area = {side}² = {maxArea}"),
                    $"Max area happens for {side}×{side}.",
                    TextUtil.Mistakes("Choosing long thin rectangle", "Dividing perimeter by 2"),
                    false, "None"
                );
            }
        });

        // 28 FTC Part 1 concept: derivative of integral function [web:39]
        t.Add(new Template {
            id="M_FTC1", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int n = R(1, 5);
                return Base(
                    "FTC Part 1",
                    $"Let F(x)=∫_0^x t^{n} dt. Find F'(x).",
                    "Derivative of an accumulated-area function.",
                    "FTC Part 1: d/dx ∫_a^x f(t)dt = f(x).",
                    $"x^{n}",
                    TextUtil.H("FTC1: d/dx ∫_a^x f(t)dt = f(x)"), // [web:39]
                    TextUtil.S($"F'(x) = x^{n}"),
                    $"F'(x)=x^{n}.",
                    TextUtil.Mistakes("Integrating again", "Changing variable incorrectly"),
                    false, "None"
                );
            }
        });

        // 29 Derivative of sin, cos (basic)
        t.Add(new Template {
            id="M_DERIV_SIN", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Derivative of sin",
                    "Differentiate: f(x)=sin(x)",
                    "Remember the basic derivative.",
                    "d/dx(sin x)=cos x.",
                    "cos(x)",
                    TextUtil.H("d/dx(sin x)=cos x"),
                    TextUtil.S("f'(x)=cos(x)"),
                    "Derivative is cos(x).",
                    TextUtil.Mistakes("Answering -cos(x)", "Confusing with cos derivative"),
                    false, "None"
                );
            }
        });

        // 30 d/dx cos(x)
        t.Add(new Template {
            id="M_DERIV_COS", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Derivative of cos",
                    "Differentiate: f(x)=cos(x)",
                    "Remember the sign.",
                    "d/dx(cos x) = -sin x.",
                    "-sin(x)",
                    TextUtil.H("d/dx(cos x) = -sin x"),
                    TextUtil.S("f'(x)=-sin(x)"),
                    "Derivative is -sin(x).",
                    TextUtil.Mistakes("Answering sin(x)", "Dropping the minus sign"),
                    false, "None"
                );
            }
        });

        // 31 Chain with sin: sin(ax+b)
        t.Add(new Template {
            id="M_DERIV_CHAIN_SIN", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(2, 9);
                int b = R(-5, 6);
                return Base(
                    "Chain rule with sin",
                    $"Differentiate: f(x)=sin({a}x+{b})",
                    "Derivative of sin(u) is cos(u)·u'.",
                    "Use chain rule.",
                    $"{a}cos({a}x+{b})",
                    TextUtil.H("d/dx(sin u)=cos u·u'"),
                    TextUtil.S($"u={a}x+{b} ⇒ u'={a}",
                               $"f'(x)=cos(u)·u'={a}cos({a}x+{b})"),
                    $"Derivative is {a}cos({a}x+{b}).",
                    TextUtil.Mistakes("Forgetting multiply by a", "Turning cos into sin"),
                    false, "None"
                );
            }
        });

        // 32 Chain with cos: cos(ax+b)
        t.Add(new Template {
            id="M_DERIV_CHAIN_COS", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(2, 9);
                int b = R(-5, 6);
                return Base(
                    "Chain rule with cos",
                    $"Differentiate: f(x)=cos({a}x+{b})",
                    "Derivative of cos(u) is -sin(u)·u'.",
                    "Use chain rule.",
                    $"-{a}sin({a}x+{b})",
                    TextUtil.H("d/dx(cos u)=-sin u·u'"),
                    TextUtil.S($"u={a}x+{b} ⇒ u'={a}",
                               $"f'(x)=-sin(u)·u'=-{a}sin({a}x+{b})"),
                    $"Derivative is -{a}sin({a}x+{b}).",
                    TextUtil.Mistakes("Missing the minus sign", "Forgetting u'"),
                    false, "None"
                );
            }
        });

        // 33 Basic exponential derivative: e^x
        t.Add(new Template {
            id="M_DERIV_EXP", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Derivative of e^x",
                    "Differentiate: f(x)=e^x",
                    "e^x is special: derivative is itself.",
                    "d/dx(e^x)=e^x.",
                    "e^x",
                    TextUtil.H("d/dx(e^x)=e^x"),
                    TextUtil.S("f'(x)=e^x"),
                    "Derivative is e^x.",
                    TextUtil.Mistakes("Answering xe^(x-1)", "Treating like power rule"),
                    false, "None"
                );
            }
        });

        // 34 Exponential chain: e^(ax)
        t.Add(new Template {
            id="M_DERIV_EXP_CHAIN", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int a = R(2, 9);
                return Base(
                    "Chain with e^u",
                    $"Differentiate: f(x)=e^({a}x)",
                    "Derivative is e^u·u'.",
                    "Use chain rule.",
                    $"{a}e^({a}x)",
                    TextUtil.H("d/dx(e^u)=e^u·u'"),
                    TextUtil.S($"u={a}x ⇒ u'={a}", $"f'(x)=e^u·u'={a}e^({a}x)"),
                    $"Derivative is {a}e^({a}x).",
                    TextUtil.Mistakes("Forgetting multiply by a", "Answering e^(ax-1)"),
                    false, "None"
                );
            }
        });

        // 35 Integral of e^x
        t.Add(new Template {
            id="M_INT_EXP", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Integral of e^x",
                    "Compute ∫ e^x dx",
                    "Antiderivative of e^x is itself.",
                    "∫e^x dx = e^x + C.",
                    "e^x + C",
                    TextUtil.H("∫e^x dx = e^x + C"),
                    TextUtil.S("Answer: e^x + C"),
                    "e^x + C",
                    TextUtil.Mistakes("Answering e^x/x", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 36 Integral of sin/cos
        t.Add(new Template {
            id="M_INT_SIN", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Integral of sin",
                    "Compute ∫ sin(x) dx",
                    "Antiderivative of sin is -cos.",
                    "∫sin x dx = -cos x + C.",
                    "-cos(x) + C",
                    TextUtil.H("∫sin x dx = -cos x + C"),
                    TextUtil.S("Answer: -cos(x) + C"),
                    "-cos(x) + C",
                    TextUtil.Mistakes("Answering cos(x)", "Dropping the minus"),
                    false, "None"
                );
            }
        });

        // 37 Integral of cos
        t.Add(new Template {
            id="M_INT_COS", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Integral of cos",
                    "Compute ∫ cos(x) dx",
                    "Antiderivative of cos is sin.",
                    "∫cos x dx = sin x + C.",
                    "sin(x) + C",
                    TextUtil.H("∫cos x dx = sin x + C"),
                    TextUtil.S("Answer: sin(x) + C"),
                    "sin(x) + C",
                    TextUtil.Mistakes("Answering -sin(x)", "Forgetting +C"),
                    false, "None"
                );
            }
        });

        // 38 Critical points: find where f'(x)=0 for parabola
        t.Add(new Template {
            id="M_CRITICAL_POINT_PARABOLA", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(1, 6);
                int b = R(-8, 9);
                // f = ax^2+bx, f' = 2ax+b => 0 at x=-b/(2a)
                double x = -b / (2.0*a);
                return Base(
                    "Critical point",
                    $"f(x) = {a}x^2 + {b}x. Find x where f'(x)=0.",
                    "Where is the slope zero?",
                    "Set derivative equal to 0 and solve.",
                    Fmt(x),
                    TextUtil.H("Critical points when f'(x)=0"),
                    TextUtil.S($"f'(x) = {2*a}x + {b}",
                               $"Set 0 = {2*a}x + {b}",
                               $"x = {-b}/{2*a} = {Fmt(x)}"),
                    $"Critical point at x = {Fmt(x)}.",
                    TextUtil.Mistakes("Solving ax^2+bx=0 instead", "Sign mistake on -b"),
                    false, "None"
                );
            }
        });

        // 39 Velocity from position
        t.Add(new Template {
            id="M_VELOCITY_FROM_POSITION", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(1, 5);
                int b = R(1, 7);
                // s(t)=a t^2 + b t, v=2a t + b
                int t0 = R(1, 6);
                int v = 2*a*t0 + b;
                return Base(
                    "Velocity",
                    $"Position: s(t) = {a}t^2 + {b}t (meters). Find velocity v({t0}).",
                    "Velocity is the derivative of position.",
                    "v(t)=s'(t).",
                    $"{v} m/s",
                    TextUtil.H("Velocity = derivative of position"),
                    TextUtil.S($"v(t)=d/dt[{a}t^2+{b}t]={2*a}t+{b}",
                               $"v({t0})={2*a}·{t0}+{b}={v}"),
                    $"Velocity at t={t0} is {v} m/s.",
                    TextUtil.Mistakes("Using s(t) directly", "Forgetting derivative of bt is b"),
                    false, "None"
                );
            }
        });

        // 40 Acceleration from velocity
        t.Add(new Template {
            id="M_ACCELERATION", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int a = R(1, 7);
                int b = R(-5, 6);
                // v(t)=a t + b => accel=a
                return Base(
                    "Acceleration",
                    $"Velocity: v(t) = {a}t + {b}. Find acceleration a(t).",
                    "Acceleration is derivative of velocity.",
                    "a(t)=v'(t).",
                    a.ToString(),
                    TextUtil.H("Acceleration = derivative of velocity"),
                    TextUtil.S($"a(t)=d/dt({a}t+{b})={a}"),
                    $"Acceleration is {a}.",
                    TextUtil.Mistakes("Answering at+b", "Answering b"),
                    false, "None"
                );
            }
        });

        // ============================================================
        // HARD (41..50): L'Hôpital, more chain/product combos, definite integrals, separable DE
        // ============================================================

        // 41 L'Hôpital simple 0/0: (e^x - 1)/x at 0
        t.Add(new Template {
            id="H_LHOPITAL_EXP", minDiff=QuestionDifficulty.Hard, weight=6,
            build=()=>{
                return Base(
                    "L'Hôpital limit",
                    "Find lim(x→0) (e^x − 1)/x",
                    "0/0 form: differentiate top and bottom.",
                    "Using L'Hôpital's Rule for 0/0.",
                    "1",
                    TextUtil.H("L'Hôpital applies to 0/0 forms", "Differentiate numerator and denominator"), // [web:37]
                    TextUtil.S("Numerator→0 and denominator→0 ⇒ 0/0",
                               "Differentiate: d/dx(e^x−1)=e^x, d/dx(x)=1",
                               "Limit becomes lim(x→0) e^x = 1"),
                    "Limit is 1.",
                    TextUtil.Mistakes("Plugging in directly and stopping", "Differentiating denominator wrong"),
                    false, "None"
                );
            }
        });

        // 42 L'Hôpital infinity/infinity: (3x^2+1)/(x^2-5)
        t.Add(new Template {
            id="H_LHOPITAL_POLY", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                return Base(
                    "L'Hôpital at infinity",
                    "Find lim(x→∞) (3x^2 + 1)/(x^2 − 5)",
                    "∞/∞ form: you can use leading coefficients or L'Hôpital.",
                    "Differentiate top and bottom once or compare leading terms.",
                    "3",
                    TextUtil.H("For same-degree polynomials, limit is ratio of leading coefficients", "L'Hôpital also works for ∞/∞"), // [web:37]
                    TextUtil.S("Leading terms: (3x^2)/(x^2) → 3",
                               "So the limit is 3"),
                    "Limit is 3.",
                    TextUtil.Mistakes("Answering 0", "Only comparing constants"),
                    false, "None"
                );
            }
        });

        // 43 Derivative of ln(x)
        t.Add(new Template {
            id="H_DERIV_LN", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                return Base(
                    "Derivative of ln(x)",
                    "Differentiate: f(x)=ln(x)",
                    "Basic derivative rule.",
                    "d/dx(ln x)=1/x.",
                    "1/x",
                    TextUtil.H("d/dx(ln x)=1/x"),
                    TextUtil.S("f'(x)=1/x"),
                    "Derivative is 1/x.",
                    TextUtil.Mistakes("Answering ln'(x)=ln(x)", "Answering 1/ln(x)"),
                    false, "None"
                );
            }
        });

        // 44 Chain with ln(ax+b)
        t.Add(new Template {
            id="H_DERIV_LN_CHAIN", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int a = R(2, 9);
                int b = R(-6, 7);
                return Base(
                    "Chain with ln",
                    $"Differentiate: f(x)=ln({a}x+{b})",
                    "ln(u)' = u'/u.",
                    "Use chain rule.",
                    $"{a}/({a}x+{b})",
                    TextUtil.H("d/dx ln(u) = u'/u"),
                    TextUtil.S($"u={a}x+{b} ⇒ u'={a}",
                               $"f'(x)=u'/u={a}/({a}x+{b})"),
                    $"Derivative is {a}/({a}x+{b}).",
                    TextUtil.Mistakes("Answering 1/(ax+b) only", "Forgetting u'"),
                    false, "None"
                );
            }
        });

        // 45 Product+chain combo: x*(3x+1)^n
        t.Add(new Template {
            id="H_PRODUCT_CHAIN", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int n = R(2, 6);
                // f=x, g=(3x+1)^n => f'=1, g'=n(3x+1)^(n-1)*3
                return Base(
                    "Product + chain",
                    $"Differentiate: f(x)=x(3x+1)^{n}",
                    "Use product rule and chain rule.",
                    "(fg)'=f'g+fg'.",
                    $"(3x+1)^{n} + 3{n}x(3x+1)^{n-1}",
                    TextUtil.H("Product rule and chain rule together"), // [web:35]
                    TextUtil.S("Let f=x, g=(3x+1)^n",
                               "f'=1",
                               "g' = n(3x+1)^(n-1)·3",
                               "f'·g + f·g' = (3x+1)^n + x·3n(3x+1)^(n-1)"),
                    $"Derivative: (3x+1)^{n} + 3{n}x(3x+1)^{n-1}.",
                    TextUtil.Mistakes("Forgetting f'g term", "Forgetting factor 3"),
                    false, "None"
                );
            }
        });

        // 46 Definite integral using FTC (slightly harder polynomial)
        t.Add(new Template {
            id="H_DEF_INT_POLY2", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int a = R(1, 5);
                int b = R(1, 6);
                int L = R(0, 3);
                int U = L + R(2, 6);
                // ∫(a x^2 + b x) dx = a x^3/3 + b x^2/2
                double F(double x) => a*Math.Pow(x,3)/3.0 + b*Math.Pow(x,2)/2.0;
                double ans = F(U)-F(L);
                return Base(
                    "Definite integral (FTC)",
                    $"Compute ∫_{L}^{U} ({a}x^2 + {b}x) dx",
                    "Find antiderivative and plug in bounds.",
                    "Use power rule then FTC: F(U)-F(L).",
                    Fmt(ans),
                    TextUtil.H("FTC evaluates definite integrals using antiderivative"), // [web:39]
                    TextUtil.S($"Antiderivative: F(x) = {a}x^3/3 + {b}x^2/2",
                               $"F({U}) - F({L}) = {Fmt(ans)}"),
                    $"Integral = {Fmt(ans)}.",
                    TextUtil.Mistakes("Not applying bounds", "Wrong antiderivative exponents"),
                    false, "None"
                );
            }
        });

        // 47 Separable differential equation: dy/dx = ky
        t.Add(new Template {
            id="H_SEPARABLE_EXP_GROWTH", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int k = R(1, 6);
                return Base(
                    "Differential equation",
                    $"Solve: dy/dx = {k}y",
                    "Separate variables and integrate.",
                    "Separable: (1/y)dy = k dx ⇒ ln|y| = kx + C.",
                    $"y = Ce^({k}x)",
                    TextUtil.H("Separate variables", "Integrate both sides", "Exponentiate"),
                    TextUtil.S("dy/dx = ky",
                               "(1/y)dy = k dx",
                               "∫(1/y)dy = ∫k dx",
                               "ln|y| = kx + C",
                               $"y = Ce^({k}x)"),
                    $"General solution: y = Ce^({k}x).",
                    TextUtil.Mistakes("Writing y=e^{kx} only (missing C)", "Forgetting absolute value in ln"),
                    false, "None"
                );
            }
        });

        // 48 Area under line: ∫_0^a (mx) dx
        t.Add(new Template {
            id="H_AREA_UNDER_LINE", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                int m = R(1, 9);
                int a = R(2, 8);
                // ∫0^a m x dx = m a^2/2
                double ans = m * a * a / 2.0;
                return Base(
                    "Area under line",
                    $"Compute ∫_0^{a} {m}x dx",
                    "This is the area under y=mx from 0 to a.",
                    "Use antiderivative or triangle area.",
                    Fmt(ans),
                    TextUtil.H("∫ x dx = x^2/2", "Multiply by constant"), // [web:36]
                    TextUtil.S($"∫_0^{a} {m}x dx = {m}·[x^2/2]_0^{a} = {m}·({a*a}/2) = {Fmt(ans)}"),
                    $"Area/Integral = {Fmt(ans)}.",
                    TextUtil.Mistakes("Forgetting /2", "Not applying lower bound"),
                    false, "None"
                );
            }
        });

        // 49 Limit using derivative idea: (sin x)/x at 0 (common)
        t.Add(new Template {
            id="H_LIMIT_SINX_OVER_X", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                return Base(
                    "Special limit",
                    "Find lim(x→0) (sin x)/x",
                    "This is a famous limit.",
                    "Standard trig limit equals 1.",
                    "1",
                    TextUtil.H("lim(x→0) sin x / x = 1"),
                    TextUtil.S("This standard limit evaluates to 1."),
                    "Limit is 1.",
                    TextUtil.Mistakes("Answering 0", "Treating sin x like x^2"),
                    false, "None"
                );
            }
        });

        // 50 Second derivative (concavity) of ax^3+bx
        t.Add(new Template {
            id="H_SECOND_DERIV", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int a = R(1, 6);
                int b = R(-8, 9);
                // f=ax^3+bx, f'=3ax^2+b, f''=6ax
                int coef = 6*a;
                return Base(
                    "Second derivative",
                    $"f(x) = {a}x^3 + {b}x. Find f''(x).",
                    "Differentiate twice.",
                    "Second derivative is derivative of derivative.",
                    $"{coef}x",
                    TextUtil.H("Differentiate twice", "Power rule each time"), // [web:35]
                    TextUtil.S($"f'(x)=3·{a}x^2+{b}={3*a}x^2+{b}",
                               $"f''(x)=2·{3*a}x={coef}x"),
                    $"f''(x) = {coef}x.",
                    TextUtil.Mistakes("Stopping at first derivative", "Wrong coefficient after second derivative"),
                    false, "None"
                );
            }
        });

        return t;
    }
}
