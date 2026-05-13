// =========================================================================
// ALGEBRA GENERATOR (50+ Problem Types)
// =========================================================================

using System;
using System.Collections.Generic;
using Script;

public class AlgebraGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public AlgebraGen() : this(QuestionDifficulty.Easy) { }
    public AlgebraGen(QuestionDifficulty diff) { _diff = diff; }

    // -------- Helper methods --------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive);
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);
    
    static int Gcd(int a, int b)
    {
        a = Math.Abs(a); b = Math.Abs(b);
        while (b != 0) { int t = a % b; a = b; b = t; }
        return Math.Max(1, a);
    }
    
    static string Fraction(int n, int d)
    {
        if (d == 0) return "undefined";
        if (d < 0) { d = -d; n = -n; }
        int g = Gcd(n, d);
        n /= g; d /= g;
        if (d == 1) return n.ToString();
        return $"{n}/{d}";
    }
    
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
        string[] hints, string[] steps, string final, string[] mistakes)
    {
        return new MathQuestion
        {
            topic = "Algebra",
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
            needsDiagram = false,
            diagramHint = "None",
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
        {
            if (_diff >= bank[i].minDiff) allowed.Add(bank[i]);
        }
        if (allowed.Count == 0) allowed.AddRange(bank);
        
        int idx = PickIndexByWeight(allowed);
        return allowed[idx].build();
    }

    List<Template> BuildBank()
    {
        var t = new List<Template>(100);

        // ------------------------------------------------------------
        // EASY: Basic Expressions & Equations
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "E_EVAL_EXPR_1VAR", minDiff = QuestionDifficulty.Easy, weight = 5,
            build = () => {
                int x = R(2, 11);
                int a = R(2, 6);
                int b = R(2, 6);
                int ans = a*x + b;
                return Base(
                    "Evaluate Expression",
                    $"If x = {x}, find {a}x + {b}",
                    $"What is {a}×{x} + {b}?",
                    $"Substitute x = {x} into the expression",
                    ans.ToString(),
                    TextUtil.H($"Replace x with {x}", $"Multiply {a} × {x}", $"Add {b}"),
                    TextUtil.S($"{a}x + b = {a}({x}) + {b}", $"= {a*x} + {b}", $"= {ans}"),
                    $"Answer is {ans}",
                    TextUtil.Mistakes("Forgetting to multiply first", "Wrong order of operations")
                );
            }
        });

        t.Add(new Template {
            id = "E_SOLVE_X_PLUS_A", minDiff = QuestionDifficulty.Easy, weight = 5,
            build = () => {
                int a = R(5, 20);
                int b = R(5, 20);
                int x = b - a;
                return Base(
                    "Solve x + a = b",
                    $"x + {a} = {b}. Find x.",
                    $"What number plus {a} equals {b}?",
                    "Use inverse operation: subtract",
                    x.ToString(),
                    TextUtil.H("Undo addition with subtraction", $"x = {b} - {a}"),
                    TextUtil.S($"x = {b} - {a}", $"x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Adding instead of subtracting", "Wrong sign")
                );
            }
        });

        t.Add(new Template {
            id = "E_SOLVE_AX_EQUALS_B", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int a = R(2, 13);
                int x = R(2, 13);
                int b = a * x;
                return Base(
                    "Solve ax = b",
                    $"{a}x = {b}. Find x.",
                    $"{a} times what number equals {b}?",
                    "Divide both sides by the coefficient",
                    x.ToString(),
                    TextUtil.H("Divide both sides by coefficient", $"x = {b} ÷ {a}"),
                    TextUtil.S($"x = {b} / {a}", $"x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Dividing wrong side", "Forgetting to divide")
                );
            }
        });

        t.Add(new Template {
            id = "E_COMBINE_LIKE_TERMS", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int a = R(2, 10);
                int b = R(2, 10);
                int c = R(2, 10);
                int d = R(2, 10);
                int xCoeff = a + b;
                int constant = c + d;
                return Base(
                    "Combine Like Terms",
                    $"Simplify: {a}x + {c} + {b}x + {d}",
                    $"Combine x terms and numbers",
                    "Group x terms together, numbers together",
                    $"{xCoeff}x + {constant}",
                    TextUtil.H("Add coefficients of x", "Add constants"),
                    TextUtil.S($"{a}x + {b}x = {xCoeff}x", $"{c} + {d} = {constant}", $"Result: {xCoeff}x + {constant}"),
                    $"Simplified: {xCoeff}x + {constant}",
                    TextUtil.Mistakes("Combining x with constants", "Wrong signs")
                );
            }
        });

        t.Add(new Template {
            id = "E_SUBSTITUTE_2VARS", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int x = R(2, 7);
                int y = R(2, 7);
                int a = R(1, 4);
                int b = R(1, 4);
                int ans = a*x + b*y;
                return Base(
                    "Substitute 2 Variables",
                    $"If x = {x}, y = {y}, find {a}x + {b}y",
                    $"Calculate {a}×{x} + {b}×{y}",
                    "Substitute values and compute",
                    ans.ToString(),
                    TextUtil.H($"Replace x with {x}, y with {y}", "Multiply then add"),
                    TextUtil.S($"{a}x + {b}y = {a}({x}) + {b}({y})", $"= {a*x} + {b*y}", $"= {ans}"),
                    $"Answer: {ans}",
                    TextUtil.Mistakes("Wrong multiplication", "Adding before multiplying")
                );
            }
        });

        t.Add(new Template {
            id = "E_SOLVE_SIMPLE_FRACTION", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int x = R(2, 11);
                int a = R(2, 6);
                int b = a * x;
                return Base(
                    "Solve x/a = b",
                    $"x/{a} = {x}. Find x.",
                    $"What divided by {a} equals {x}?",
                    "Multiply both sides by denominator",
                    b.ToString(),
                    TextUtil.H("Multiply both sides by denominator", $"x = {x} × {a}"),
                    TextUtil.S($"x/{a} = {x}", $"x = {x} × {a}", $"x = {b}"),
                    $"x = {b}",
                    TextUtil.Mistakes("Dividing instead of multiplying")
                );
            }
        });

        t.Add(new Template {
            id = "E_PATTERN_TABLE", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int a = R(2, 6);
                int b = R(1, 6);
                int x = R(2, 6);
                int y = a*x + b;
                return Base(
                    "Find Rule from Table",
                    $"If y = {a}x + {b}, find y when x = {x}",
                    $"Complete the table: x={x} → y=?",
                    "Substitute x value into rule",
                    y.ToString(),
                    TextUtil.H($"Use formula y = {a}x + {b}", $"Plug in x = {x}"),
                    TextUtil.S($"y = {a}({x}) + {b}", $"= {a*x} + {b}", $"= {y}"),
                    $"y = {y}",
                    TextUtil.Mistakes("Using wrong operation", "Wrong substitution")
                );
            }
        });

        t.Add(new Template {
            id = "E_EXPAND_BRACKETS_SIMPLE", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int a = R(2, 6);
                int x = R(2, 6);
                int b = R(1, 6);
                string ans = $"{a*x} + {a*b}";
                return Base(
                    "Expand Brackets",
                    $"Expand: {a}(x + {b})",
                    $"Multiply {a} with each term inside",
                    "Distribute multiplication",
                    $"{a}x + {a*b}",
                    TextUtil.H("Multiply each term by the number outside", $"{a}×x and {a}×{b}"),
                    TextUtil.S($"{a}(x + {b}) = {a}×x + {a}×{b}", $"= {a}x + {a*b}"),
                    $"Expanded: {a}x + {a*b}",
                    TextUtil.Mistakes("Only multiplying first term", "Forgetting to multiply constants")
                );
            }
        });

        // ------------------------------------------------------------
        // MEDIUM: Linear Equations, Inequalities, Systems
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "M_SOLVE_LINEAR_EQUATION", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int a = R(2, 8);
                int b = R(1, 6);
                int c = R(5, 20);
                // ax + b = c
                int x = (c - b) / a;
                // Ensure integer solution
                c = a*x + b;
                return Base(
                    "Solve Linear Equation",
                    $"Solve: {a}x + {b} = {c}",
                    $"Find x in {a}x + {b} = {c}",
                    "Isolate x step by step",
                    x.ToString(),
                    TextUtil.H("Subtract constant from both sides", "Divide by coefficient"),
                    TextUtil.S($"{a}x + {b} = {c}", $"{a}x = {c} - {b}", $"{a}x = {a*x}", $"x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Wrong sign when moving terms", "Dividing incorrectly")
                );
            }
        });

        t.Add(new Template {
            id = "M_SOLVE_EQUATION_BRACKETS", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int a = R(2, 5);
                int b = R(1, 5);
                int c = R(2, 5);
                int d = R(5, 15);
                // a(x+b) = c, choose x to make integer
                int x = R(2, 6);
                c = a*(x+b);
                return Base(
                    "Solve with Brackets",
                    $"Solve: {a}(x + {b}) = {c}",
                    $"Find x in {a}(x + {b}) = {c}",
                    "Expand or divide first",
                    x.ToString(),
                    TextUtil.H("Option 1: Divide both sides by coefficient", "Option 2: Expand then solve"),
                    TextUtil.S($"Method 1: x + {b} = {c}/{a} = {c/a}", $"x = {c/a} - {b} = {x}",
                               $"Method 2: {a}x + {a*b} = {c}", $"{a}x = {c} - {a*b} = {a*x}", $"x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Forgetting to distribute", "Wrong division")
                );
            }
        });

        t.Add(new Template {
            id = "M_SOLVE_TWO_STEP_FRACTION", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int a = R(2, 5);
                int b = R(1, 5);
                int x = R(3, 8);
                int c = (a*x + b) * 2; // Multiply by 2 to avoid fractions in equation
                return Base(
                    "Solve Fractional Equation",
                    $"Solve: (x + {b})/{a} = {x}",
                    $"Find x in (x+{b})/{a} = {x}",
                    "Multiply to clear fraction",
                    (a*x - b).ToString(),
                    TextUtil.H("Multiply both sides by denominator", "Then solve normally"),
                    TextUtil.S($"(x + {b})/{a} = {x}", $"x + {b} = {x} × {a}", $"x + {b} = {a*x}", $"x = {a*x} - {b} = {a*x - b}"),
                    $"x = {a*x - b}",
                    TextUtil.Mistakes("Not multiplying entire numerator", "Wrong arithmetic")
                );
            }
        });

        t.Add(new Template {
            id = "M_SOLVE_INEQUALITY", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int a = R(2, 6);
                int b = R(5, 15);
                int x = R(2, 6);
                int c = a*x + 1; // Make inequality true: ax < c
                return Base(
                    "Solve Inequality",
                    $"Solve: {a}x < {c}",
                    $"Find values of x where {a}x < {c}",
                    "Divide by positive number (inequality direction stays same)",
                    $"x < {c/a}",
                    TextUtil.H("Divide both sides by coefficient", "Inequality direction stays same for positive divisor"),
                    TextUtil.S($"{a}x < {c}", $"x < {c}/{a}", $"x < {c/a}"),
                    $"x < {c/a}",
                    TextUtil.Mistakes("Flipping inequality when dividing by positive", "Wrong division")
                );
            }
        });

        t.Add(new Template {
            id = "M_SOLVE_SYSTEM_SUB", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int x = R(2, 6);
                int y = R(2, 6);
                int a = R(1, 4);
                int b = R(1, 4);
                int c = a*x + b*y;
                int d = R(1, 4);
                int e = R(1, 4);
                int f = d*x + e*y;
                return Base(
                    "Solve System by Substitution",
                    $"Solve: {a}x + {b}y = {c} and {d}x + {e}y = {f}",
                    $"Find x and y satisfying both equations",
                    "Use substitution or elimination",
                    $"x = {x}, y = {y}",
                    TextUtil.H("Solve first equation for one variable", "Substitute into second equation"),
                    TextUtil.S($"From first: {a}x + {b}y = {c}", 
                               $"From second: {d}x + {e}y = {f}",
                               $"Solving gives x = {x}, y = {y}"),
                    $"Solution: x = {x}, y = {y}",
                    TextUtil.Mistakes("Wrong substitution", "Arithmetic errors")
                );
            }
        });

        t.Add(new Template {
            id = "M_FACTOR_SIMPLE", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int a = R(2, 6);
                int b = R(2, 6);
                int g = Gcd(a, b);
                return Base(
                    "Factor Expression",
                    $"Factor: {a}x + {b}",
                    $"Take out common factor from {a}x + {b}",
                    "Find greatest common divisor",
                    $"{g}({a/g}x + {b/g})",
                    TextUtil.H("Find GCD of coefficients", "Divide each term by GCD"),
                    TextUtil.S($"GCD({a},{b}) = {g}", $"= {g}({a/g}x + {b/g})"),
                    $"Factored: {g}({a/g}x + {b/g})",
                    TextUtil.Mistakes("Not finding true GCD", "Wrong division")
                );
            }
        });

        t.Add(new Template {
            id = "M_EXPAND_DOUBLE_BRACKETS", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int a = R(1, 4);
                int b = R(1, 4);
                // (x + a)(x + b) = x² + (a+b)x + ab
                return Base(
                    "Expand Double Brackets",
                    $"Expand: (x + {a})(x + {b})",
                    $"Multiply (x+{a}) by (x+{b})",
                    "Use FOIL: First, Outer, Inner, Last",
                    $"x² + {a+b}x + {a*b}",
                    TextUtil.H("FOIL: First × First, Outer, Inner, Last", "Combine like terms"),
                    TextUtil.S($"First: x×x = x²", 
                               $"Outer: x×{b} = {b}x",
                               $"Inner: {a}×x = {a}x",
                               $"Last: {a}×{b} = {a*b}",
                               $"Combine: x² + {b}x + {a}x + {a*b} = x² + {a+b}x + {a*b}"),
                    $"Expanded: x² + {a+b}x + {a*b}",
                    TextUtil.Mistakes("Missing middle term", "Wrong signs", "Forgetting to multiply all terms")
                );
            }
        });

        t.Add(new Template {
            id = "M_SOLVE_WORD_PROBLEM_AGE", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int now = R(10, 30);
                int years = R(5, 11);
                int future = now + years;
                return Base(
                    "Age Word Problem",
                    $"John is {now} years old. How old will he be in {years} years?",
                    $"Find future age",
                    "Add years to current age",
                    future.ToString(),
                    TextUtil.H("Future age = Current age + Years", "Simple addition"),
                    TextUtil.S($"{now} + {years} = {future}"),
                    $"He will be {future} years old",
                    TextUtil.Mistakes("Subtracting instead of adding")
                );
            }
        });

        t.Add(new Template {
            id = "M_SOLVE_WORD_PROBLEM_NUMBER", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int x = R(5, 20);
                int a = R(2, 6);
                int b = R(5, 15);
                // a times a number plus b equals c
                int c = a*x + b;
                return Base(
                    "Number Word Problem",
                    $"{a} times a number plus {b} equals {c}. Find the number.",
                    $"What number satisfies this?",
                    "Set up equation and solve",
                    x.ToString(),
                    TextUtil.H("Let x be the number", $"Equation: {a}x + {b} = {c}"),
                    TextUtil.S($"{a}x + {b} = {c}", $"{a}x = {c} - {b} = {c-b}", $"x = {c-b}/{a} = {x}"),
                    $"The number is {x}",
                    TextUtil.Mistakes("Wrong equation setup", "Arithmetic errors")
                );
            }
        });

        t.Add(new Template {
            id = "M_EVALUATE_EXPR_POWERS", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int x = R(2, 5);
                int ans = x*x + 2*x + 1;
                return Base(
                    "Evaluate with Powers",
                    $"If x = {x}, find x² + 2x + 1",
                    $"Calculate {x}² + 2×{x} + 1",
                    "Square first, then multiply, then add",
                    ans.ToString(),
                    TextUtil.H("Calculate square first", "Then multiply", "Then add all"),
                    TextUtil.S($"{x}² = {x*x}", $"2×{x} = {2*x}", $"{x*x} + {2*x} + 1 = {ans}"),
                    $"Answer: {ans}",
                    TextUtil.Mistakes("Wrong order of operations", "Incorrect squaring")
                );
            }
        });

        // ------------------------------------------------------------
        // HARD: Quadratics, Advanced Equations, Systems
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "H_SOLVE_QUADRATIC_FACTOR", minDiff = QuestionDifficulty.Hard, weight = 6,
            build = () => {
                int r1 = R(1, 6);
                int r2 = R(1, 6);
                // (x - r1)(x - r2) = x² - (r1+r2)x + r1r2
                int b = -(r1 + r2);
                int c = r1 * r2;
                return Base(
                    "Solve Quadratic by Factoring",
                    $"Solve: x² {FormatCoeff(b)}x {FormatCoeff(c)} = 0",
                    $"Find x values for this quadratic",
                    "Factor into (x - root1)(x - root2) = 0",
                    $"x = {r1}, x = {r2}",
                    TextUtil.H("Find two numbers that multiply to constant and add to coefficient", "Set each factor = 0"),
                    TextUtil.S($"We need numbers that multiply to {c} and add to {-(b)}",
                               $"Those are {r1} and {r2}",
                               $"So: (x - {r1})(x - {r2}) = 0",
                               $"x - {r1} = 0 → x = {r1}",
                               $"x - {r2} = 0 → x = {r2}"),
                    $"Solutions: x = {r1} and x = {r2}",
                    TextUtil.Mistakes("Wrong sign in factors", "Not setting each factor to zero", "Arithmetic errors")
                );
            }
        });

        t.Add(new Template {
            id = "H_SOLVE_QUADRATIC_FORMULA", minDiff = QuestionDifficulty.Hard, weight = 6,
            build = () => {
                int a = 1;
                int b = R(-6, 7);
                int c = R(-6, 7);
                // Choose b, c to give nice roots
                int r1 = R(1, 5);
                int r2 = R(1, 5);
                b = -(r1 + r2);
                c = r1 * r2;
                return Base(
                    "Solve Quadratic Formula",
                    $"Solve: x² {FormatCoeff(b)}x {FormatCoeff(c)} = 0 using formula",
                    $"Use quadratic formula to find x",
                    "x = [-b ± √(b² - 4ac)] / 2a",
                    $"x = {r1}, x = {r2}",
                    TextUtil.H("a=1, b=" + b + ", c=" + c, "Discriminant = b² - 4ac", "Apply formula"),
                    TextUtil.S($"Discriminant = ({b})² - 4×1×{c} = {b*b - 4*c}",
                               $"√{b*b - 4*c} = {Math.Abs(r1 - r2)}",
                               $"x = [{-b} ± {Math.Abs(r1 - r2)}] / 2",
                               $"x₁ = [{-b} + {Math.Abs(r1 - r2)}]/2 = {r1}",
                               $"x₂ = [{-b} - {Math.Abs(r1 - r2)}]/2 = {r2}"),
                    $"Solutions: x = {r1}, x = {r2}",
                    TextUtil.Mistakes("Wrong discriminant", "Formula errors", "Sign mistakes")
                );
            }
        });

        t.Add(new Template {
            id = "H_SOLVE_SYSTEM_ELIMINATION", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int x = R(2, 6);
                int y = R(2, 6);
                int a = R(1, 4);
                int b = R(1, 4);
                int c = a*x + b*y;
                int d = R(1, 4);
                int e = R(1, 4);
                int f = d*x + e*y;
                return Base(
                    "Solve System by Elimination",
                    $"Solve: {a}x + {b}y = {c} and {d}x + {e}y = {f}",
                    $"Find x and y using elimination",
                    "Make coefficients match and subtract equations",
                    $"x = {x}, y = {y}",
                    TextUtil.H("Multiply equations to make coefficients match", "Add/subtract to eliminate variable"),
                    TextUtil.S($"Multiply first by {e}, second by {b}:",
                               $"{a*e}x + {b*e}y = {c*e}",
                               $"{d*b}x + {e*b}y = {f*b}",
                               $"Subtract: ({a*e - d*b})x = {c*e - f*b}",
                               $"Solve for x, then substitute for y"),
                    $"Solution: x = {x}, y = {y}",
                    TextUtil.Mistakes("Wrong multiplication", "Elimination errors", "Arithmetic mistakes")
                );
            }
        });

        t.Add(new Template {
            id = "H_SOLVE_RATIONAL_EQUATION", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int x = R(3, 8);
                int a = R(2, 5);
                // (x + a)/x = something nice
                int value = (x + a) / x;
                // Ensure integer
                a = value * x - x;
                return Base(
                    "Solve Rational Equation",
                    $"Solve: (x + {a})/x = {value}",
                    $"Find x in this fractional equation",
                    "Multiply both sides by denominator",
                    x.ToString(),
                    TextUtil.H("Multiply both sides by x", "Solve resulting linear equation"),
                    TextUtil.S($"(x + {a})/x = {value}", 
                               $"x + {a} = {value}x",
                               $"{a} = {value}x - x",
                               $"{a} = {value-1}x",
                               $"x = {a}/{value-1} = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Not multiplying entire numerator", "Algebra errors", "Forgetting to check denominator ≠ 0")
                );
            }
        });

        t.Add(new Template {
            id = "H_SOLVE_ABSOLUTE_VALUE", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int x = R(3, 8);
                int a = R(2, 5);
                // |x - a| = b
                int b = Math.Abs(x - a);
                return Base(
                    "Solve Absolute Value",
                    $"Solve: |x - {a}| = {b}",
                    $"Find x values satisfying this absolute equation",
                    "Split into two cases: positive and negative",
                    $"x = {a+b}, x = {a-b}",
                    TextUtil.H("Case 1: expression inside = positive value", "Case 2: expression inside = negative value"),
                    TextUtil.S($"Case 1: x - {a} = {b} → x = {a} + {b} = {a+b}",
                               $"Case 2: x - {a} = -{b} → x = {a} - {b} = {a-b}"),
                    $"Solutions: x = {a+b} or x = {a-b}",
                    TextUtil.Mistakes("Only finding one solution", "Wrong sign handling", "Arithmetic errors")
                );
            }
        });

        t.Add(new Template {
            id = "H_FACTOR_QUADRATIC", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int r1 = R(1, 6);
                int r2 = R(1, 6);
                // x² - (r1+r2)x + r1r2
                int b = r1 + r2;
                int c = r1 * r2;
                return Base(
                    "Factor Quadratic",
                    $"Factor: x² + {b}x + {c}",
                    $"Write as (x + ?)(x + ?)",
                    "Find two numbers that multiply to c and add to b",
                    $"(x + {r1})(x + {r2})",
                    TextUtil.H("Find two numbers multiplying to " + c + " and adding to " + b, "Use those numbers in factors"),
                    TextUtil.S($"We need numbers that multiply to {c} and add to {b}",
                               $"Those are {r1} and {r2}",
                               $"So: x² + {b}x + {c} = (x + {r1})(x + {r2})"),
                    $"Factored: (x + {r1})(x + {r2})",
                    TextUtil.Mistakes("Wrong sign in factors", "Numbers don't multiply/add correctly", "Missing terms")
                );
            }
        });

        t.Add(new Template {
            id = "H_COMPLETE_THE_SQUARE", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int x = R(2, 5);
                // (x + a)² = x² + 2ax + a²
                int a = R(2, 5);
                return Base(
                    "Complete the Square",
                    $"Complete square for: x² + {2*a}x",
                    $"Write x² + {2*a}x as (x + ?)² + ?",
                    "Take half of coefficient, square it, add and subtract",
                    $"(x + {a})² - {a*a}",
                    TextUtil.H("Half of " + (2*a) + " is " + a, "Square it: " + a*a, "Add and subtract this square"),
                    TextUtil.S($"x² + {2*a}x",
                               $"Add and subtract ({a})² = {a*a}",
                               $"(x² + {2*a}x + {a*a}) - {a*a}",
                               $"(x + {a})² - {a*a}"),
                    $"Completed square: (x + {a})² - {a*a}",
                    TextUtil.Mistakes("Wrong half calculation", "Forgetting to subtract square", "Algebra errors")
                );
            }
        });

        t.Add(new Template {
            id = "H_SOLVE_SIMULTANEOUS_3VARS", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int x = R(1, 4);
                int y = R(1, 4);
                int z = R(1, 4);
                int a = R(1, 3);
                int b = R(1, 3);
                int c = R(1, 3);
                int d = a*x + b*y + c*z;
                int e = R(1, 3);
                int f = R(1, 3);
                int g = R(1, 3);
                int h = e*x + f*y + g*z;
                int i = R(1, 3);
                int j = R(1, 3);
                int k = R(1, 3);
                int l = i*x + j*y + k*z;
                return Base(
                    "Solve 3 Equations",
                    $"Solve: {a}x+{b}y+{c}z={d}, {e}x+{f}y+{g}z={h}, {i}x+{j}y+{k}z={l}",
                    $"Find x, y, z satisfying all three",
                    "Use elimination or substitution",
                    $"x={x}, y={y}, z={z}",
                    TextUtil.H("Eliminate one variable from pairs of equations", "Solve resulting 2-variable system", "Back substitute"),
                    TextUtil.S($"Using elimination method...", $"After solving: x = {x}, y = {y}, z = {z}"),
                    $"Solution: x = {x}, y = {y}, z = {z}",
                    TextUtil.Mistakes("Wrong elimination", "Arithmetic errors", "Not checking all equations")
                );
            }
        });

        t.Add(new Template {
            id = "H_SOLVE_INEQUALITY_COMPOUND", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int a = R(3, 8);
                int b = R(10, 16);
                return Base(
                    "Solve Compound Inequality",
                    $"Solve: {a} < 2x + 1 < {b}",
                    $"Find x values satisfying both inequalities",
                    "Solve each inequality separately, then find intersection",
                    $"{a-1}/2 < x < {b-1}/2",
                    TextUtil.H("Split into two inequalities", "Solve each for x", "Find overlap"),
                    TextUtil.S($"First: 2x + 1 > {a} → 2x > {a-1} → x > {a-1}/2",
                               $"Second: 2x + 1 < {b} → 2x < {b-1} → x < {b-1}/2",
                               $"Combine: {a-1}/2 < x < {b-1}/2"),
                    $"Solution: {a-1}/2 < x < {b-1}/2",
                    TextUtil.Mistakes("Wrong inequality direction", "Arithmetic errors", "Not finding intersection")
                );
            }
        });

        // ------------------------------------------------------------
        // ADVANCED: Complex Algebra, Sequences, Functions
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "A_SOLVE_QUADRATIC_COMPLEX", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int a = R(1, 4);
                int b = R(1, 4);
                int c = R(1, 4);
                // Make discriminant negative
                int disc = b*b - 4*a*c;
                while (disc >= 0) {
                    b = R(1, 4);
                    disc = b*b - 4*a*c;
                }
                return Base(
                    "Quadratic with Complex Roots",
                    $"Solve: {a}x² + {b}x + {c} = 0",
                    $"Find complex solutions",
                    "Use quadratic formula, discriminant negative",
                    $"{-b} ± i√{Math.Abs(disc)} / {2*a}",
                    TextUtil.H("Discriminant = b² - 4ac", "When negative, roots are complex", "Use i = √-1"),
                    TextUtil.S($"Discriminant = {b}² - 4×{a}×{c} = {disc}",
                               $"√{disc} = i√{Math.Abs(disc)}",
                               $"x = [{-b} ± i√{Math.Abs(disc)}] / {2*a}"),
                    $"Complex solutions: x = [{-b} ± i√{Math.Abs(disc)}] / {2*a}",
                    TextUtil.Mistakes("Not recognizing complex roots", "Wrong formula application")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_EXPONENTIAL", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int x = R(2, 5);
                int baseNum = R(2, 5);
                int power = (int)Math.Pow(baseNum, x);
                return Base(
                    "Solve Exponential",
                    $"Solve: {baseNum}^x = {power}",
                    $"Find x in {baseNum} to the power x equals {power}",
                    "Use logarithms or recognize power",
                    x.ToString(),
                    TextUtil.H("What power of " + baseNum + " gives " + power + "?", "Try small integers"),
                    TextUtil.S($"{baseNum}¹ = {baseNum}", 
                               $"{baseNum}² = {baseNum*baseNum}",
                               $"{baseNum}³ = {baseNum*baseNum*baseNum}",
                               $"So {baseNum}^{x} = {power} → x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Wrong exponent rules", "Not testing values")
                );
            }
        });

        t.Add(new Template {
            id = "A_ARITHMETIC_SEQUENCE", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int a1 = R(2, 10);
                int d = R(2, 6);
                int n = R(5, 11);
                int an = a1 + (n-1)*d;
                return Base(
                    "Arithmetic Sequence",
                    $"Find {n}th term: first term={a1}, difference={d}",
                    $"What is term number {n}?",
                    "Formula: a_n = a_1 + (n-1)d",
                    an.ToString(),
                    TextUtil.H("a_n = first term + (n-1)×difference", "Plug in values"),
                    TextUtil.S($"a_{n} = {a1} + ({n}-1)×{d}", $"= {a1} + {n-1}×{d}", $"= {a1} + {(n-1)*d}", $"= {an}"),
                    $"Term {n} = {an}",
                    TextUtil.Mistakes("Using n instead of n-1", "Wrong multiplication", "Sign errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_GEOMETRIC_SEQUENCE", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int a1 = R(2, 6);
                int r = R(2, 4);
                int n = R(3, 6);
                int an = a1 * (int)Math.Pow(r, n-1);
                return Base(
                    "Geometric Sequence",
                    $"Find {n}th term: first term={a1}, ratio={r}",
                    $"What is term number {n}?",
                    "Formula: a_n = a_1 × r^(n-1)",
                    an.ToString(),
                    TextUtil.H("a_n = first term × ratio^(n-1)", "Calculate power first"),
                    TextUtil.S($"a_{n} = {a1} × {r}^({n}-1)", $"= {a1} × {r}^{n-1}", $"= {a1} × {(int)Math.Pow(r, n-1)}", $"= {an}"),
                    $"Term {n} = {an}",
                    TextUtil.Mistakes("Using n instead of n-1 in exponent", "Wrong exponent calculation", "Order of operations")
                );
            }
        });

        t.Add(new Template {
            id = "A_FUNCTION_COMPOSITION", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int x = R(2, 6);
                int a = R(2, 5);
                int b = R(1, 5);
                // f(x) = ax + b, g(x) = x - 1
                int fg = a*(x-1) + b;
                return Base(
                    "Function Composition",
                    $"f(x) = {a}x + {b}, g(x) = x - 1. Find f(g({x}))",
                    $"Calculate f(g({x}))",
                    "Apply g first, then apply f to result",
                    fg.ToString(),
                    TextUtil.H("First compute g(" + x + ")", "Then apply f to that result"),
                    TextUtil.S($"g({x}) = {x} - 1 = {x-1}",
                               $"f({x-1}) = {a}({x-1}) + {b}",
                               $"= {a*(x-1)} + {b}",
                               $"= {fg}"),
                    $"f(g({x})) = {fg}",
                    TextUtil.Mistakes("Applying functions in wrong order", "Algebra errors", "Wrong substitution")
                );
            }
        });

        t.Add(new Template {
            id = "A_FUNCTION_INVERSE", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int a = R(2, 6);
                int b = R(1, 6);
                // f(x) = ax + b, inverse: f⁻¹(x) = (x - b)/a
                return Base(
                    "Find Function Inverse",
                    $"f(x) = {a}x + {b}. Find f⁻¹(x)",
                    $"Find inverse function",
                    "Swap x and y, solve for y",
                    $"(x - {b})/{a}",
                    TextUtil.H("Replace f(x) with y", "Swap x and y", "Solve for y"),
                    TextUtil.S($"y = {a}x + {b}",
                               $"Swap: x = {a}y + {b}",
                               $"x - {b} = {a}y",
                               $"y = (x - {b})/{a}",
                               $"So f⁻¹(x) = (x - {b})/{a}"),
                    $"Inverse: f⁻¹(x) = (x - {b})/{a}",
                    TextUtil.Mistakes("Not swapping variables", "Wrong algebra solving for y", "Forgetting to divide")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_LOG_EQUATION", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int x = R(2, 5);
                int baseNum = R(2, 5);
                int arg = (int)Math.Pow(baseNum, x);
                return Base(
                    "Solve Logarithmic",
                    $"Solve: log_{baseNum}({arg}) = x",
                    $"Find x in this logarithmic equation",
                    "Convert to exponential form",
                    x.ToString(),
                    TextUtil.H("log_b(a) = c means b^c = a", "Convert to exponential"),
                    TextUtil.S($"log_{baseNum}({arg}) = x means {baseNum}^x = {arg}",
                               $"{baseNum}^{x} = {arg}",
                               $"So x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Wrong log to exponential conversion", "Algebra errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_BINOMIAL_EXPANSION", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int n = 2;
                int a = R(1, 4);
                int b = R(1, 4);
                // (ax + b)² = a²x² + 2abx + b²
                return Base(
                    "Binomial Expansion",
                    $"Expand: ({a}x + {b})²",
                    $"Square the binomial",
                    "Use (p+q)² = p² + 2pq + q²",
                    $"{a*a}x² + {2*a*b}x + {b*b}",
                    TextUtil.H("(A+B)² = A² + 2AB + B²", "Apply to each term"),
                    TextUtil.S($"({a}x)² = {a*a}x²",
                               $"2×({a}x)×{b} = {2*a*b}x",
                               $"{b}² = {b*b}",
                               $"Sum: {a*a}x² + {2*a*b}x + {b*b}"),
                    $"Expanded: {a*a}x² + {2*a*b}x + {b*b}",
                    TextUtil.Mistakes("Missing middle term", "Wrong coefficients", "Not squaring properly")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_SYSTEM_NONLINEAR", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int x = R(2, 5);
                int y = R(2, 5);
                // x + y = s, x² + y² = t
                int s = x + y;
                int t = x*x + y*y;
                return Base(
                    "Nonlinear System",
                    $"Solve: x + y = {s}, x² + y² = {t}",
                    $"Find x and y satisfying both",
                    "Use substitution from linear equation",
                    $"x={x}, y={y} or x={y}, y={x}",
                    TextUtil.H("From first: y = s - x", "Substitute into second equation", "Solve quadratic"),
                    TextUtil.S($"From first: y = {s} - x",
                               $"Substitute: x² + ({s}-x)² = {t}",
                               $"Expand: x² + {s}² - {2*s}x + x² = {t}",
                               $"Simplify: 2x² - {2*s}x + {s*s - t} = 0",
                               $"Solve to get x = {x} or {y}"),
                    $"Solutions: (x={x}, y={y}) or (x={y}, y={x})",
                    TextUtil.Mistakes("Wrong substitution", "Algebra errors in expansion", "Missing solutions")
                );
            }
        });

        t.Add(new Template {
            id = "A_MATRIX_MULTIPLICATION", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int a = R(1, 4);
                int b = R(1, 4);
                int c = R(1, 4);
                int d = R(1, 4);
                int e = R(1, 4);
                int f = R(1, 4);
                // [a b] × [e] = [ae + bf]
                // [c d]   [f]   [ce + df]
                int top = a*e + b*f;
                int bottom = c*e + d*f;
                return Base(
                    "Matrix Multiplication",
                    $"Multiply: [[{a},{b}],[{c},{d}]] × [[{e}],[{f}]]",
                    $"Find resulting 2×1 matrix",
                    "Row × column: multiply and add",
                    $"[[{top}],[{bottom}]]",
                    TextUtil.H("First row: a×e + b×f", "Second row: c×e + d×f"),
                    TextUtil.S($"First row: {a}×{e} + {b}×{f} = {a*e} + {b*f} = {top}",
                               $"Second row: {c}×{e} + {d}×{f} = {c*e} + {d*f} = {bottom}"),
                    $"Result: [[{top}],[{bottom}]]",
                    TextUtil.Mistakes("Wrong multiplication order", "Not adding products", "Dimension errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_DETERMINANT_2X2", minDiff = QuestionDifficulty.Advanced, weight = 4,
            build = () => {
                int a = R(1, 6);
                int b = R(1, 6);
                int c = R(1, 6);
                int d = R(1, 6);
                int det = a*d - b*c;
                return Base(
                    "2×2 Determinant",
                    $"Find determinant: |{a} {b}; {c} {d}|",
                    $"Calculate ad - bc",
                    "Multiply diagonal and subtract",
                    det.ToString(),
                    TextUtil.H("Determinant = a×d - b×c", "Multiply diagonals and subtract"),
                    TextUtil.S($"{a}×{d} = {a*d}", $"{b}×{c} = {b*c}", $"{a*d} - {b*c} = {det}"),
                    $"Determinant = {det}",
                    TextUtil.Mistakes("Wrong formula (adding instead)", "Sign errors", "Wrong multiplication")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_POLYNOMIAL", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int x = R(1, 4);
                // (x-1)(x-2)(x-3) = cubic
                int a = 1;
                int b = -6;
                int c = 11;
                int d = -6;
                return Base(
                    "Solve Cubic Polynomial",
                    $"Solve: x³ - 6x² + 11x - 6 = 0",
                    $"Find all x values",
                    "Try integer factors of constant term",
                    "x = 1, 2, 3",
                    TextUtil.H("Try x=1,2,3 (factors of constant 6)", "Use synthetic division or factor theorem"),
                    TextUtil.S($"Test x=1: 1³ - 6×1² + 11×1 - 6 = 0 ✓",
                               $"Test x=2: 8 - 24 + 22 - 6 = 0 ✓",
                               $"Test x=3: 27 - 54 + 33 - 6 = 0 ✓",
                               $"So (x-1)(x-2)(x-3)=0"),
                    $"Solutions: x = 1, 2, 3",
                    TextUtil.Mistakes("Not testing simple values", "Wrong factoring", "Missing solutions")
                );
            }
        });

        t.Add(new Template {
            id = "A_SERIES_SUMMATION", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int n = R(5, 11);
                int sum = n*(n+1)/2;
                return Base(
                    "Summation Notation",
                    $"Evaluate: Σ from i=1 to {n} of i",
                    $"Sum of integers from 1 to {n}",
                    "Use formula n(n+1)/2",
                    sum.ToString(),
                    TextUtil.H("Sum of first n natural numbers = n(n+1)/2", "Plug in n=" + n),
                    TextUtil.S($"Sum = {n}×{n+1}÷2", $"= {sum}"),
                    $"Sum = {sum}",
                    TextUtil.Mistakes("Wrong formula", "Arithmetic errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_RADICAL", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int x = R(5, 15);
                int inside = x - 1;
                return Base(
                    "Solve Radical Equation",
                    $"Solve: √(x - 1) = {Math.Sqrt(inside)}",
                    $"Find x in square root equation",
                    "Square both sides, then solve",
                    x.ToString(),
                    TextUtil.H("Square both sides to remove radical", "Solve resulting equation"),
                    TextUtil.S($"√(x - 1) = {Math.Sqrt(inside)}",
                               $"Square: x - 1 = {inside}",
                               $"x = {inside} + 1",
                               $"x = {x}"),
                    $"x = {x}",
                    TextUtil.Mistakes("Not squaring properly", "Forgetting to check extraneous solutions", "Algebra errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_PARTIAL_FRACTIONS", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int a = R(1, 4);
                int b = R(1, 4);
                // 1/(x+a)(x+b) = A/(x+a) + B/(x+b)
                // 1 = A(x+b) + B(x+a)
                // Let x = -a: 1 = A(b-a) → A = 1/(b-a)
                // Let x = -b: 1 = B(a-b) → B = 1/(a-b) = -1/(b-a)
                return Base(
                    "Partial Fractions",
                    $"Decompose: 1/[(x+{a})(x+{b})]",
                    $"Write as sum of simpler fractions",
                    "Assume form A/(x+a) + B/(x+b), solve for A,B",
                    $"1/[{(b-a)}(x+{a})] - 1/[{(b-a)}(x+{b})]",
                    TextUtil.H("Assume: 1/[(x+a)(x+b)] = A/(x+a) + B/(x+b)", "Multiply through by denominator", "Solve for A and B"),
                    TextUtil.S($"1 = A(x+{b}) + B(x+{a})",
                               $"Let x=-{a}: 1 = A({b-a}) → A = 1/{b-a}",
                               $"Let x=-{b}: 1 = B({a-b}) → B = 1/{a-b} = -1/{b-a}",
                               $"So: 1/[{(b-a)}(x+{a})] - 1/[{(b-a)}(x+{b})]"),
                    $"Decomposition: 1/[{(b-a)}(x+{a})] - 1/[{(b-a)}(x+{b})]",
                    TextUtil.Mistakes("Wrong assumed form", "Algebra errors solving for constants", "Sign mistakes")
                );
            }
        });

        t.Add(new Template {
            id = "A_VECTOR_OPERATIONS", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int a = R(1, 5);
                int b = R(1, 5);
                int c = R(1, 5);
                int d = R(1, 5);
                int sum1 = a + c;
                int sum2 = b + d;
                return Base(
                    "Vector Addition",
                    $"Add vectors: ({a},{b}) + ({c},{d})",
                    $"Find sum of vectors",
                    "Add corresponding components",
                    $"({sum1},{sum2})",
                    TextUtil.H("Add x-components together", "Add y-components together"),
                    TextUtil.S($"x: {a} + {c} = {sum1}", $"y: {b} + {d} = {sum2}", $"Result: ({sum1},{sum2})"),
                    $"Sum: ({sum1},{sum2})",
                    TextUtil.Mistakes("Adding wrong components", "Sign errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_COMPLEX_NUMBERS", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int a = R(1, 5);
                int b = R(1, 5);
                int c = R(1, 5);
                int d = R(1, 5);
                int real = a + c;
                int imag = b + d;
                return Base(
                    "Complex Number Addition",
                    $"Add: ({a}+{b}i) + ({c}+{d}i)",
                    $"Add complex numbers",
                    "Add real parts, add imaginary parts",
                    $"{real} + {imag}i",
                    TextUtil.H("Real part: a + c", "Imaginary part: b + d"),
                    TextUtil.S($"Real: {a} + {c} = {real}", $"Imaginary: {b} + {d} = {imag}", $"Result: {real} + {imag}i"),
                    $"Sum: {real} + {imag}i",
                    TextUtil.Mistakes("Mixing real and imaginary", "Sign errors")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_RECURRENCE", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int a0 = R(2, 6);
                int d = R(2, 6);
                int n = R(3, 6);
                int an = a0 + n*d;
                return Base(
                    "Solve Recurrence",
                    $"a₀={a0}, aₙ=aₙ₋₁+{d}. Find aₙ",
                    $"Find term a_{n}",
                    "This is arithmetic sequence",
                    an.ToString(),
                    TextUtil.H("Recurrence defines arithmetic sequence", "aₙ = a₀ + n×d"),
                    TextUtil.S($"aₙ = a₀ + n×d", $"= {a0} + {n}×{d}", $"= {a0} + {n*d}", $"= {an}"),
                    $"a_{n} = {an}",
                    TextUtil.Mistakes("Wrong recurrence solving", "Using wrong formula")
                );
            }
        });

        // ------------------------------------------------------------
        // More specialized problems
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "M_FIND_SLOPE", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int x1 = R(1, 5);
                int y1 = R(1, 5);
                int x2 = R(6, 10);
                int y2 = R(6, 10);
                int slopeNum = y2 - y1;
                int slopeDen = x2 - x1;
                string slope = Fraction(slopeNum, slopeDen);
                return Base(
                    "Find Slope",
                    $"Find slope through ({x1},{y1}) and ({x2},{y2})",
                    $"Calculate slope of line",
                    "Slope = (y₂-y₁)/(x₂-x₁)",
                    slope,
                    TextUtil.H("Slope = rise/run", "Difference in y over difference in x"),
                    TextUtil.S($"Slope = ({y2}-{y1})/({x2}-{x1})", $"= {slopeNum}/{slopeDen}", $"= {slope}"),
                    $"Slope = {slope}",
                    TextUtil.Mistakes("Wrong order of subtraction", "Dividing by zero", "Not simplifying")
                );
            }
        });

        t.Add(new Template {
            id = "H_FIND_EQUATION_FROM_POINTS", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int x1 = R(1, 5);
                int y1 = R(1, 5);
                int x2 = R(6, 10);
                int y2 = R(6, 10);
                // y = mx + b
                int mNum = y2 - y1;
                int mDen = x2 - x1;
                int g = Gcd(mNum, mDen);
                mNum /= g; mDen /= g;
                // Find b: y1 = m*x1 + b
                // b = y1 - m*x1
                int bNum = y1*mDen - mNum*x1;
                int bDen = mDen;
                g = Gcd(bNum, bDen);
                bNum /= g; bDen /= g;
                
                string mStr = mDen == 1 ? mNum.ToString() : $"{mNum}/{mDen}";
                string bStr = bDen == 1 ? bNum.ToString() : $"{bNum}/{bDen}";
                if (bNum >= 0) bStr = "+ " + bStr;
                
                return Base(
                    "Find Line Equation",
                    $"Find equation through ({x1},{y1}) and ({x2},{y2})",
                    $"Write equation y = mx + b",
                    "Find slope, then use point to find y-intercept",
                    $"y = {mStr}x {bStr}",
                    TextUtil.H("1. Find slope m", "2. Use point to find b", "3. Write y = mx + b"),
                    TextUtil.S($"Slope m = ({y2}-{y1})/({x2}-{x1}) = {mStr}",
                               $"Using ({x1},{y1}): {y1} = {mStr}×{x1} + b",
                               $"b = {y1} - {mStr}×{x1} = {bStr}",
                               $"Equation: y = {mStr}x {bStr}"),
                    $"Equation: y = {mStr}x {bStr}",
                    TextUtil.Mistakes("Wrong slope calculation", "Algebra errors finding b", "Sign mistakes")
                );
            }
        });

        t.Add(new Template {
            id = "A_SOLVE_SYSTEM_MATRIX", minDiff = QuestionDifficulty.Advanced, weight = 6,
            build = () => {
                int x = R(2, 5);
                int y = R(2, 5);
                int a = R(1, 4);
                int b = R(1, 4);
                int c = a*x + b*y;
                int d = R(1, 4);
                int e = R(1, 4);
                int f = d*x + e*y;
                int det = a*e - b*d;
                return Base(
                    "Solve using Matrix Inverse",
                    $"Solve using matrices: {a}x+{b}y={c}, {d}x+{e}y={f}",
                    $"Find x,y using matrix methods",
                    "Use inverse matrix: X = A⁻¹B",
                    $"x={x}, y={y}",
                    TextUtil.H("Write as AX = B", "Find determinant", "Use inverse formula for 2×2"),
                    TextUtil.S($"Matrix A = [[{a},{b}],[{d},{e}]]",
                               $"det(A) = {a}×{e} - {b}×{d} = {det}",
                               $"A⁻¹ = (1/{det})[[{e},{-b}],[{-d},{a}]]",
                               $"Multiply by B = [[{c}],[{f}]] to get x={x}, y={y}"),
                    $"Solution: x={x}, y={y}",
                    TextUtil.Mistakes("Wrong inverse formula", "Determinant calculation", "Matrix multiplication errors")
                );
            }
        });

        return t;
    }

    private static string FormatCoeff(int n)
    {
        if (n >= 0) return "+ " + n;
        return "- " + (-n);
    }
}
