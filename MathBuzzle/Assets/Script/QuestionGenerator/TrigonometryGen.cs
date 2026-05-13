using System;
using System.Collections.Generic;
using Script;

public class TrigonometryGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public TrigonometryGen() : this(QuestionDifficulty.Easy) { }
    public TrigonometryGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive); // int max is exclusive in Unity [web:3]
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);            // float max is inclusive in Unity [web:3]
    static string Fmt(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    const double PI = 3.141592653589793;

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
            topic = "Trigonometry",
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

    // ---------- Small trig helpers ----------
    static int Gcd(int a, int b) { a = Math.Abs(a); b = Math.Abs(b); while (b != 0) { int t = a % b; a = b; b = t; } return a == 0 ? 1 : a; }

    static string RadSimplify(int num, int den)
    {
        int g = Gcd(num, den);
        num /= g; den /= g;
        if (den == 1) return $"{num}π";
        if (num == 1) return $"π/{den}";
        return $"{num}π/{den}";
    }

    static string DegToRadExact(int deg)
    {
        // deg * π/180, simplify
        int num = deg;
        int den = 180;
        int g = Gcd(num, den);
        num /= g; den /= g;
        return RadSimplify(num, den);
    }

    static int RadToDegExact(int num, int den)
    {
        // (numπ/den) * (180/π) = num*180/den
        return (num * 180) / den;
    }

    static double ToRad(double deg) => deg * PI / 180.0;

    static double Round1(double v) => Math.Round(v, 1);
    static double Round2(double v) => Math.Round(v, 2);

    static string ExactSinDeg(int deg)
    {
        // only for {0,30,45,60,90} and their symmetric versions not needed here
        switch (deg)
        {
            case 0: return "0";
            case 30: return "1/2";
            case 45: return "√2/2";
            case 60: return "√3/2";
            case 90: return "1";
            default: return "N/A";
        }
    }
    static string ExactCosDeg(int deg)
    {
        switch (deg)
        {
            case 0: return "1";
            case 30: return "√3/2";
            case 45: return "√2/2";
            case 60: return "1/2";
            case 90: return "0";
            default: return "N/A";
        }
    }
    static string ExactTanDeg(int deg)
    {
        switch (deg)
        {
            case 0: return "0";
            case 30: return "√3/3";
            case 45: return "1";
            case 60: return "√3";
            case 90: return "Undefined";
            default: return "N/A";
        }
    }

    static string QuadrantSign(string func, int quadrant)
    {
        // ASTC: Q1 all +, Q2 sin +, Q3 tan +, Q4 cos + (and their reciprocals)
        bool sinPos = (quadrant == 1 || quadrant == 2);
        bool cosPos = (quadrant == 1 || quadrant == 4);
        bool tanPos = (quadrant == 1 || quadrant == 3);

        if (func == "sin" || func == "csc") return sinPos ? "+" : "-";
        if (func == "cos" || func == "sec") return cosPos ? "+" : "-";
        if (func == "tan" || func == "cot") return tanPos ? "+" : "-";
        return "?";
    }

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): SOHCAHTOA, special angles, degree/radian basics
        // ============================================================

        // 1
        t.Add(new Template {
            id="E_SIN_FROM_RIGHT_TRIANGLE", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int opp = R(3, 13);
                int hyp = R(opp+2, opp+16);
                double val = (double)opp / hyp;
                return Base(
                    "Find sin(θ)",
                    $"In a right triangle, opposite = {opp}, hypotenuse = {hyp}. Find sin(θ).",
                    $"What is sin if opposite is {opp} and hypotenuse is {hyp}?",
                    "Use SOH: sin = opposite / hypotenuse.",
                    $"{Fmt(val)}",
                    H("SOH: sin(θ) = opposite/hypotenuse"),
                    S($"sin(θ) = {opp}/{hyp}", $"= {Fmt(val)}"),
                    $"sin(θ) = {Fmt(val)}",
                    TextUtil.Mistakes("Using adjacent instead of opposite", "Flipping the fraction"),
                    true, "Draw right triangle; label opposite and hypotenuse"
                );
            }
        });

        // 2
        t.Add(new Template {
            id="E_COS_FROM_RIGHT_TRIANGLE", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int adj = R(3, 13);
                int hyp = R(adj+2, adj+16);
                double val = (double)adj / hyp;
                return Base(
                    "Find cos(θ)",
                    $"In a right triangle, adjacent = {adj}, hypotenuse = {hyp}. Find cos(θ).",
                    $"What is cos if adjacent is {adj} and hypotenuse is {hyp}?",
                    "Use CAH: cos = adjacent / hypotenuse.",
                    $"{Fmt(val)}",
                    H("CAH: cos(θ) = adjacent/hypotenuse"),
                    S($"cos(θ) = {adj}/{hyp}", $"= {Fmt(val)}"),
                    $"cos(θ) = {Fmt(val)}",
                    TextUtil.Mistakes("Using opposite instead of adjacent", "Flipping the fraction"),
                    true, "Draw right triangle; label adjacent and hypotenuse"
                );
            }
        });

        // 3
        t.Add(new Template {
            id="E_TAN_FROM_RIGHT_TRIANGLE", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int opp = R(3, 13);
                int adj = R(3, 13);
                double val = (double)opp / adj;
                return Base(
                    "Find tan(θ)",
                    $"In a right triangle, opposite = {opp}, adjacent = {adj}. Find tan(θ).",
                    $"What is tan if opposite is {opp} and adjacent is {adj}?",
                    "Use TOA: tan = opposite / adjacent.",
                    $"{Fmt(val)}",
                    H("TOA: tan(θ) = opposite/adjacent"),
                    S($"tan(θ) = {opp}/{adj}", $"= {Fmt(val)}"),
                    $"tan(θ) = {Fmt(val)}",
                    TextUtil.Mistakes("Using hypotenuse", "Flipping the fraction"),
                    true, "Draw right triangle; label opposite and adjacent"
                );
            }
        });

        // 4
        t.Add(new Template {
            id="E_FIND_OPPOSITE_FROM_SIN", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int hyp = R(10, 31);
                double sin = RD(0.3, 0.9);
                double opp = sin * hyp;
                return Base(
                    "Find opposite (sin)",
                    $"sin(θ) = {Fmt(sin)}, hypotenuse = {hyp}. Find opposite side.",
                    $"If sin is {Fmt(sin)} and hypotenuse is {hyp}, what's opposite?",
                    "Opposite = sin(θ) × hypotenuse.",
                    $"{Fmt(opp)}",
                    H("sin(θ)=O/H", "O = sin(θ) × H"),
                    S($"O = {Fmt(sin)} × {hyp}", $"= {Fmt(opp)}"),
                    $"Opposite ≈ {Fmt(opp)}",
                    TextUtil.Mistakes("Dividing instead of multiplying", "Using adjacent by mistake"),
                    true, "Draw right triangle; show O and H"
                );
            }
        });

        // 5
        t.Add(new Template {
            id="E_FIND_ADJACENT_FROM_COS", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int hyp = R(10, 31);
                double cos = RD(0.3, 0.95);
                double adj = cos * hyp;
                return Base(
                    "Find adjacent (cos)",
                    $"cos(θ) = {Fmt(cos)}, hypotenuse = {hyp}. Find adjacent side.",
                    $"If cos is {Fmt(cos)} and hypotenuse is {hyp}, what's adjacent?",
                    "Adjacent = cos(θ) × hypotenuse.",
                    $"{Fmt(adj)}",
                    H("cos(θ)=A/H", "A = cos(θ) × H"),
                    S($"A = {Fmt(cos)} × {hyp}", $"= {Fmt(adj)}"),
                    $"Adjacent ≈ {Fmt(adj)}",
                    TextUtil.Mistakes("Using sin instead of cos", "Dividing instead of multiplying"),
                    true, "Draw right triangle; show A and H"
                );
            }
        });

        // 6
        t.Add(new Template {
            id="E_FIND_OPPOSITE_FROM_TAN", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int adj = R(6, 21);
                double tan = RD(0.3, 2.0);
                double opp = tan * adj;
                return Base(
                    "Find opposite (tan)",
                    $"tan(θ) = {Fmt(tan)}, adjacent = {adj}. Find opposite side.",
                    $"If tan is {Fmt(tan)} and adjacent is {adj}, what's opposite?",
                    "Opposite = tan(θ) × adjacent.",
                    $"{Fmt(opp)}",
                    H("tan(θ)=O/A", "O = tan(θ) × A"),
                    S($"O = {Fmt(tan)} × {adj}", $"= {Fmt(opp)}"),
                    $"Opposite ≈ {Fmt(opp)}",
                    TextUtil.Mistakes("Dividing instead of multiplying", "Swapping adjacent/opposite"),
                    true, "Draw right triangle; show O and A"
                );
            }
        });

        // 7
        t.Add(new Template {
            id="E_FIND_ANGLE_FROM_TAN", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int opp = R(4, 13);
                int adj = R(4, 13);
                double angle = Math.Atan2(opp, adj) * 180.0 / PI;
                return Base(
                    "Find angle (tan⁻¹)",
                    $"Right triangle: opposite = {opp}, adjacent = {adj}. Find θ (degrees), nearest tenth.",
                    $"Find the angle when opposite is {opp} and adjacent is {adj}.",
                    "Use θ = tan⁻¹(opposite/adjacent).",
                    $"{Fmt(Round1(angle))}°",
                    H("tan(θ)=O/A", "θ = tan⁻¹(O/A)"),
                    S($"tan(θ) = {opp}/{adj} = {Fmt((double)opp/adj)}", $"θ = tan⁻¹({Fmt((double)opp/adj)})", $"θ ≈ {Fmt(Round1(angle))}°"),
                    $"θ ≈ {Fmt(Round1(angle))}°",
                    TextUtil.Mistakes("Using sin⁻¹ or cos⁻¹", "Flipping the ratio"),
                    true, "Draw right triangle; label O and A"
                );
            }
        });

        // 8
        t.Add(new Template {
            id="E_SPECIAL_SIN", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int[] a = {0,30,45,60,90};
                int deg = a[R(0,a.Length)];
                string exact = ExactSinDeg(deg);
                return Base(
                    "Exact sin value",
                    $"Find sin({deg}°) exactly.",
                    $"What is sin({deg}°) (exact)?",
                    "Use special right triangles / special angles.",
                    exact,
                    H("Special angles: 0°, 30°, 45°, 60°, 90° have exact values"),
                    S($"sin({deg}°) = {exact}"),
                    $"sin({deg}°) = {exact}",
                    TextUtil.Mistakes("Using decimal instead of exact", "Mixing up sin and cos"),
                    false, "None"
                );
            }
        });

        // 9
        t.Add(new Template {
            id="E_SPECIAL_COS", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int[] a = {0,30,45,60,90};
                int deg = a[R(0,a.Length)];
                string exact = ExactCosDeg(deg);
                return Base(
                    "Exact cos value",
                    $"Find cos({deg}°) exactly.",
                    $"What is cos({deg}°) (exact)?",
                    "Use special right triangles / special angles.",
                    exact,
                    H("Special angles have exact trig values"),
                    S($"cos({deg}°) = {exact}"),
                    $"cos({deg}°) = {exact}",
                    TextUtil.Mistakes("Mixing up cos(30) and cos(60)", "Forgetting cos(90)=0"),
                    false, "None"
                );
            }
        });

        // 10
        t.Add(new Template {
            id="E_SPECIAL_TAN", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int[] a = {0,30,45,60};
                int deg = a[R(0,a.Length)];
                string exact = ExactTanDeg(deg);
                return Base(
                    "Exact tan value",
                    $"Find tan({deg}°) exactly.",
                    $"What is tan({deg}°) (exact)?",
                    "Use special right triangles / special angles.",
                    exact,
                    H("tan = sin/cos for special angles"),
                    S($"tan({deg}°) = {exact}"),
                    $"tan({deg}°) = {exact}",
                    TextUtil.Mistakes("Using tan(60)=√3/3", "Rationalizing wrong"),
                    false, "None"
                );
            }
        });

        // 11
        t.Add(new Template {
            id="E_DEG_TO_RAD", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int[] degs = {30,45,60,90,120,150,180};
                int deg = degs[R(0,degs.Length)];
                string rad = DegToRadExact(deg);
                return Base(
                    "Degrees to radians",
                    $"Convert {deg}° to radians (exact).",
                    $"Turn {deg} degrees into radians.",
                    "Multiply degrees by π/180 and simplify.",
                    rad,
                    H("radians = degrees × (π/180)"),
                    S($"{deg}° × π/180 = {DegToRadExact(deg)}"),
                    $"{deg}° = {rad}",
                    TextUtil.Mistakes("Using 180/π instead of π/180", "Not simplifying fraction"),
                    false, "None"
                );
            }
        });

        // 12
        t.Add(new Template {
            id="E_RAD_TO_DEG", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                // pick from common simplified: π/6, π/4, π/3, π/2, 2π/3, 3π/4, 5π/6, π
                (int n, int d)[] rads = { (1,6),(1,4),(1,3),(1,2),(2,3),(3,4),(5,6),(1,1) };
                var (n,d) = rads[R(0,rads.Length)];
                int deg = RadToDegExact(n,d);
                string radTxt = d==1 ? $"{n}π" : $"{n}π/{d}";
                return Base(
                    "Radians to degrees",
                    $"Convert {radTxt} to degrees.",
                    $"Turn {radTxt} into degrees.",
                    "Multiply radians by 180/π.",
                    $"{deg}°",
                    H("degrees = radians × (180/π)"),
                    S($"{radTxt} × 180/π = {deg}°"),
                    $"{radTxt} = {deg}°",
                    TextUtil.Mistakes("Multiplying by π/180", "Dropping π incorrectly"),
                    false, "None"
                );
            }
        });

        // 13
        t.Add(new Template {
            id="E_PYTHAG_HELPER_FOR_TRIG", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(3, 9);
                int b = R(4, 10);
                double c = Math.Sqrt(a*a + b*b);
                double sin = a / c;
                return Base(
                    "Use Pythagoras then sin",
                    $"Right triangle: opposite = {a}, adjacent = {b}. First find hypotenuse, then find sin(θ).",
                    $"Find sin after finding the hypotenuse.",
                    "Use Pythagorean theorem to find hypotenuse, then SOH.",
                    $"{Fmt(sin)}",
                    H("c = √(a²+b²)", "sin = opposite/hypotenuse"),
                    S($"c = √({a}²+{b}²) = √({a*a}+{b*b}) ≈ {Fmt(c)}",
                      $"sin(θ) = {a}/{Fmt(c)} ≈ {Fmt(sin)}"),
                    $"sin(θ) ≈ {Fmt(sin)}",
                    TextUtil.Mistakes("Using a+b as hypotenuse", "Forgetting square root"),
                    true, "Draw right triangle; label legs and hypotenuse"
                );
            }
        });

        // 14
        t.Add(new Template {
            id="E_IDENTIFY_RATIO_SOHCAHTOA", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                string[] options = {"sin","cos","tan"};
                string f = options[R(0, options.Length)];
                string ans = (f=="sin") ? "opposite/hypotenuse" : (f=="cos" ? "adjacent/hypotenuse" : "opposite/adjacent");
                return Base(
                    "Which ratio?",
                    $"Which ratio matches {f}(θ)?",
                    $"What fraction is {f}?",
                    "Use SOH-CAH-TOA.",
                    ans,
                    H("SOH: sin=O/H", "CAH: cos=A/H", "TOA: tan=O/A"),
                    S($"{f}(θ) = {ans}"),
                    $"{f}(θ) = {ans}",
                    TextUtil.Mistakes("Confusing adjacent and opposite", "Mixing sin and cos"),
                    false, "None"
                );
            }
        });

        // 15
        t.Add(new Template {
            id="E_COMPLEMENTARY_ANGLES", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a = R(10, 80);
                int b = 90 - a;
                return Base(
                    "Complementary angles",
                    $"If one acute angle is {a}°, what is its complement?",
                    $"What angle adds with {a}° to make 90°?",
                    "Complementary angles sum to 90°.",
                    $"{b}°",
                    H("Complement = 90° − angle"),
                    S($"Complement = 90° − {a}° = {b}°"),
                    $"Complement = {b}°",
                    TextUtil.Mistakes("Using 180 instead of 90", "Subtracting wrong way"),
                    false, "None"
                );
            }
        });

        // 16
        t.Add(new Template {
            id="E_HEIGHT_FROM_TAN", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int dist = R(10, 51);
                int ang = new int[]{30,35,40,45,50,55,60}[R(0,7)];
                double h = Math.Tan(ToRad(ang)) * dist;
                return Base(
                    "Height (tan)",
                    $"From {dist} m away, angle of elevation to top is {ang}°. Find height (nearest tenth).",
                    $"How tall is it if you're {dist}m away and angle is {ang}°?",
                    "tan(θ) = height / distance.",
                    $"{Fmt(Round1(h))} m",
                    H("tan(θ)=O/A", "height = tan(θ) × distance"),
                    S($"height = tan({ang}°) × {dist}", $"≈ {Fmt(Round1(h))} m"),
                    $"Height ≈ {Fmt(Round1(h))} m",
                    TextUtil.Mistakes("Using sin or cos", "Not converting degrees correctly"),
                    true, "Draw right triangle: distance on ground, height vertical"
                );
            }
        });

        // 17
        t.Add(new Template {
            id="E_DISTANCE_FROM_TAN", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int h = R(5, 41);
                int ang = new int[]{25,30,35,40,45,50,55,60}[R(0,8)];
                double d = h / Math.Tan(ToRad(ang));
                return Base(
                    "Distance (tan)",
                    $"An object is {h} m tall. Angle of elevation is {ang}°. Find distance from object (nearest tenth).",
                    $"How far are you if height is {h}m and angle is {ang}°?",
                    "tan(θ) = height / distance.",
                    $"{Fmt(Round1(d))} m",
                    H("tan(θ)=height/distance", "distance = height / tan(θ)"),
                    S($"distance = {h} / tan({ang}°)", $"≈ {Fmt(Round1(d))} m"),
                    $"Distance ≈ {Fmt(Round1(d))} m",
                    TextUtil.Mistakes("Multiplying instead of dividing", "Using wrong trig ratio"),
                    true, "Draw right triangle with height and angle"
                );
            }
        });

        // 18
        t.Add(new Template {
            id="E_SIN_COS_RELATION", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                // sin(θ)=cos(90-θ)
                int ang = R(10, 81);
                int comp = 90 - ang;
                return Base(
                    "Co-function idea",
                    $"Fill in: sin({ang}°) = cos( ___ ° )",
                    $"What goes in the blank?",
                    "For acute angles, sin(θ) = cos(90°−θ).",
                    $"{comp}°",
                    H("sin(θ) = cos(90°−θ)"),
                    S($"90° − {ang}° = {comp}°"),
                    $"sin({ang}°) = cos({comp}°)",
                    TextUtil.Mistakes("Using 180°−θ", "Forgetting complement rule"),
                    false, "None"
                );
            }
        });

        // 19
        t.Add(new Template {
            id="E_FIND_HYPOTENUSE_FROM_SIN", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int opp = R(4, 18);
                int ang = new int[]{30,35,40,45,50,55,60}[R(0,7)];
                double hyp = opp / Math.Sin(ToRad(ang));
                return Base(
                    "Find hypotenuse (sin)",
                    $"Opposite = {opp}, angle θ = {ang}°. Find hypotenuse (nearest tenth).",
                    $"Find the longest side if opposite is {opp} and angle is {ang}°.",
                    "sin(θ) = opposite/hypotenuse.",
                    $"{Fmt(Round1(hyp))}",
                    H("sin(θ)=O/H", "H = O/sin(θ)"),
                    S($"H = {opp} / sin({ang}°)", $"≈ {Fmt(Round1(hyp))}"),
                    $"Hypotenuse ≈ {Fmt(Round1(hyp))}",
                    TextUtil.Mistakes("Multiplying by sin", "Using cos instead of sin"),
                    true, "Draw right triangle; label opposite and hypotenuse"
                );
            }
        });

        // 20
        t.Add(new Template {
            id="E_FIND_HYPOTENUSE_FROM_COS", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int adj = R(4, 18);
                int ang = new int[]{30,35,40,45,50,55,60}[R(0,7)];
                double hyp = adj / Math.Cos(ToRad(ang));
                return Base(
                    "Find hypotenuse (cos)",
                    $"Adjacent = {adj}, angle θ = {ang}°. Find hypotenuse (nearest tenth).",
                    $"Find the longest side if adjacent is {adj} and angle is {ang}°.",
                    "cos(θ) = adjacent/hypotenuse.",
                    $"{Fmt(Round1(hyp))}",
                    H("cos(θ)=A/H", "H = A/cos(θ)"),
                    S($"H = {adj} / cos({ang}°)", $"≈ {Fmt(Round1(hyp))}"),
                    $"Hypotenuse ≈ {Fmt(Round1(hyp))}",
                    TextUtil.Mistakes("Multiplying by cos", "Using sin instead of cos"),
                    true, "Draw right triangle; label adjacent and hypotenuse"
                );
            }
        });

        // ============================================================
        // MEDIUM (21..40): identities, inverse trig, quadrants, equations
        // ============================================================

        // 21
        t.Add(new Template {
            id="M_PYTHAGOREAN_IDENTITY_FILL", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                double sin = RD(0.2, 0.95);
                double cos = Math.Sqrt(Math.Max(0, 1 - sin*sin));
                return Base(
                    "Pythagorean identity",
                    $"If sin(θ) = {Fmt(sin)} and θ is acute, find cos(θ) (nearest hundredth).",
                    $"If sin is {Fmt(sin)}, what's cos?",
                    "Use sin²θ + cos²θ = 1.",
                    $"{Fmt(Round2(cos))}",
                    H("sin²θ + cos²θ = 1", "For acute θ, cos is positive"),
                    S($"cos²(θ) = 1 - sin²(θ) = 1 - ({Fmt(sin)})²",
                      $"cos(θ) = √{Fmt(1 - sin*sin)} ≈ {Fmt(Round2(cos))}"),
                    $"cos(θ) ≈ {Fmt(Round2(cos))}",
                    TextUtil.Mistakes("Forgetting square root", "Not squaring sin"),
                    false, "None"
                );
            }
        });

        // 22
        t.Add(new Template {
            id="M_TAN_FROM_SIN_COS", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                double sin = RD(0.2, 0.9);
                double cos = RD(0.2, 0.9);
                double tan = sin / cos;
                return Base(
                    "tan from sin & cos",
                    $"If sin(θ) = {Fmt(sin)} and cos(θ) = {Fmt(cos)}, find tan(θ) (nearest hundredth).",
                    $"Divide sin by cos to get tan.",
                    "tan(θ) = sin(θ)/cos(θ).",
                    $"{Fmt(Round2(tan))}",
                    H("tan = sin/cos"),
                    S($"tan(θ) = {Fmt(sin)}/{Fmt(cos)}", $"≈ {Fmt(Round2(tan))}"),
                    $"tan(θ) ≈ {Fmt(Round2(tan))}",
                    TextUtil.Mistakes("Multiplying instead of dividing", "Swapping numerator/denominator"),
                    false, "None"
                );
            }
        });

        // 23
        t.Add(new Template {
            id="M_INVERSE_SIN_ANGLE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                // pick a clean ratio
                int opp = R(3, 13);
                int hyp = R(opp+2, opp+20);
                double r = (double)opp / hyp;
                double ang = Math.Asin(r) * 180.0 / PI;
                return Base(
                    "Find angle (sin⁻¹)",
                    $"sin(θ) = {Fmt(r)}. Find θ in degrees (nearest tenth), 0° to 90°.",
                    $"What angle has sin = {Fmt(r)}?",
                    "θ = sin⁻¹(value).",
                    $"{Fmt(Round1(ang))}°",
                    H("Inverse trig finds the angle", "θ = sin⁻¹(sinθ)"),
                    S($"θ = sin⁻¹({Fmt(r)})", $"θ ≈ {Fmt(Round1(ang))}°"),
                    $"θ ≈ {Fmt(Round1(ang))}°",
                    TextUtil.Mistakes("Using cos⁻¹", "Forgetting degree mode"),
                    false, "None"
                );
            }
        });

        // 24
        t.Add(new Template {
            id="M_INVERSE_COS_ANGLE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int adj = R(3, 13);
                int hyp = R(adj+2, adj+20);
                double r = (double)adj / hyp;
                double ang = Math.Acos(r) * 180.0 / PI;
                return Base(
                    "Find angle (cos⁻¹)",
                    $"cos(θ) = {Fmt(r)}. Find θ in degrees (nearest tenth), 0° to 90°.",
                    $"What angle has cos = {Fmt(r)}?",
                    "θ = cos⁻¹(value).",
                    $"{Fmt(Round1(ang))}°",
                    H("θ = cos⁻¹(value)"),
                    S($"θ = cos⁻¹({Fmt(r)})", $"θ ≈ {Fmt(Round1(ang))}°"),
                    $"θ ≈ {Fmt(Round1(ang))}°",
                    TextUtil.Mistakes("Using sin⁻¹", "Not rounding correctly"),
                    false, "None"
                );
            }
        });

        // 25
        t.Add(new Template {
            id="M_INVERSE_TAN_ANGLE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                double r = RD(0.2, 3.0);
                double ang = Math.Atan(r) * 180.0 / PI;
                return Base(
                    "Find angle (tan⁻¹)",
                    $"tan(θ) = {Fmt(r)}. Find θ in degrees (nearest tenth), 0° to 90°.",
                    $"What angle has tan = {Fmt(r)}?",
                    "θ = tan⁻¹(value).",
                    $"{Fmt(Round1(ang))}°",
                    H("θ = tan⁻¹(value)"),
                    S($"θ = tan⁻¹({Fmt(r)})", $"θ ≈ {Fmt(Round1(ang))}°"),
                    $"θ ≈ {Fmt(Round1(ang))}°",
                    TextUtil.Mistakes("Using degrees/radians wrong", "Typing wrong value"),
                    false, "None"
                );
            }
        });

        // 26
        t.Add(new Template {
            id="M_QUADRANT_SIGN_SIN", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int q = R(1, 5);
                string sign = QuadrantSign("sin", q);
                return Base(
                    "Sign of sin",
                    $"In Quadrant {q}, is sin(θ) positive or negative?",
                    $"Is sin positive or negative in Quadrant {q}?",
                    "Use ASTC (quadrant sign rules).",
                    sign,
                    H("ASTC: Q1 all +, Q2 sin +, Q3 tan +, Q4 cos +"),
                    S($"Quadrant {q} ⇒ sin sign = {sign}"),
                    $"sin(θ) is {sign} in Quadrant {q}",
                    TextUtil.Mistakes("Mixing up quadrants", "Thinking all are positive"),
                    false, "None"
                );
            }
        });

        // 27
        t.Add(new Template {
            id="M_QUADRANT_SIGN_COS", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int q = R(1, 5);
                string sign = QuadrantSign("cos", q);
                return Base(
                    "Sign of cos",
                    $"In Quadrant {q}, is cos(θ) positive or negative?",
                    $"Is cos positive or negative in Quadrant {q}?",
                    "Use ASTC.",
                    sign,
                    H("ASTC quadrant rules"),
                    S($"Quadrant {q} ⇒ cos sign = {sign}"),
                    $"cos(θ) is {sign} in Quadrant {q}",
                    TextUtil.Mistakes("Swapping cos and sin signs", "Wrong quadrant numbering"),
                    false, "None"
                );
            }
        });

        // 28
        t.Add(new Template {
            id="M_QUADRANT_SIGN_TAN", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int q = R(1, 5);
                string sign = QuadrantSign("tan", q);
                return Base(
                    "Sign of tan",
                    $"In Quadrant {q}, is tan(θ) positive or negative?",
                    $"Is tan positive or negative in Quadrant {q}?",
                    "Use ASTC.",
                    sign,
                    H("ASTC quadrant rules"),
                    S($"Quadrant {q} ⇒ tan sign = {sign}"),
                    $"tan(θ) is {sign} in Quadrant {q}",
                    TextUtil.Mistakes("Assuming tan follows sin always", "Forgetting Q3 tan positive"),
                    false, "None"
                );
            }
        });

        // 29
        t.Add(new Template {
            id="M_SOLVE_SIN_EQUATION", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int[] a = {0,30,45,60,90};
                int deg = a[R(0,a.Length)];
                string v = ExactSinDeg(deg);
                return Base(
                    "Solve sin(θ)=value",
                    $"Solve for θ in 0° to 90°: sin(θ) = {v}.",
                    $"What θ makes sin(θ) equal {v}?",
                    "Match the special-angle sine values.",
                    $"{deg}°",
                    H("Use special angles table"),
                    S($"sin({deg}°) = {v}"),
                    $"θ = {deg}°",
                    TextUtil.Mistakes("Picking cos value instead", "Giving radian answer"),
                    false, "None"
                );
            }
        });

        // 30
        t.Add(new Template {
            id="M_SOLVE_COS_EQUATION", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int[] a = {0,30,45,60,90};
                int deg = a[R(0,a.Length)];
                string v = ExactCosDeg(deg);
                return Base(
                    "Solve cos(θ)=value",
                    $"Solve for θ in 0° to 90°: cos(θ) = {v}.",
                    $"What θ makes cos(θ) equal {v}?",
                    "Match special-angle cosine values.",
                    $"{deg}°",
                    H("Use special angles"),
                    S($"cos({deg}°) = {v}"),
                    $"θ = {deg}°",
                    TextUtil.Mistakes("Using sin instead of cos", "Swapping 30 and 60"),
                    false, "None"
                );
            }
        });

        // 31
        t.Add(new Template {
            id="M_SOLVE_TAN_EQUATION", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int[] a = {0,30,45,60};
                int deg = a[R(0,a.Length)];
                string v = ExactTanDeg(deg);
                return Base(
                    "Solve tan(θ)=value",
                    $"Solve for θ in 0° to 90°: tan(θ) = {v}.",
                    $"What θ makes tan(θ) equal {v}?",
                    "Match special-angle tangent values.",
                    $"{deg}°",
                    H("Use special angles"),
                    S($"tan({deg}°) = {v}"),
                    $"θ = {deg}°",
                    TextUtil.Mistakes("Using tan(60)=√3/3", "Confusing with sin/cos"),
                    false, "None"
                );
            }
        });

        // 32
        t.Add(new Template {
            id="M_SEC_FROM_COS", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double cos = RD(0.2, 0.95);
                double sec = 1.0 / cos;
                return Base(
                    "sec(θ) from cos(θ)",
                    $"If cos(θ) = {Fmt(cos)}, find sec(θ) (nearest hundredth).",
                    $"Sec is the reciprocal of cos.",
                    "sec(θ)=1/cos(θ).",
                    $"{Fmt(Round2(sec))}",
                    H("sec(θ)=1/cos(θ)"),
                    S($"sec(θ)=1/{Fmt(cos)}", $"≈ {Fmt(Round2(sec))}"),
                    $"sec(θ) ≈ {Fmt(Round2(sec))}",
                    TextUtil.Mistakes("Using 1/sin", "Not rounding"),
                    false, "None"
                );
            }
        });

        // 33
        t.Add(new Template {
            id="M_CSC_FROM_SIN", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double sin = RD(0.2, 0.95);
                double csc = 1.0 / sin;
                return Base(
                    "csc(θ) from sin(θ)",
                    $"If sin(θ) = {Fmt(sin)}, find csc(θ) (nearest hundredth).",
                    $"Cosecant is reciprocal of sine.",
                    "csc(θ)=1/sin(θ).",
                    $"{Fmt(Round2(csc))}",
                    H("csc(θ)=1/sin(θ)"),
                    S($"csc(θ)=1/{Fmt(sin)}", $"≈ {Fmt(Round2(csc))}"),
                    $"csc(θ) ≈ {Fmt(Round2(csc))}",
                    TextUtil.Mistakes("Using 1/cos", "Forgetting reciprocal"),
                    false, "None"
                );
            }
        });

        // 34
        t.Add(new Template {
            id="M_COT_FROM_TAN", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                double tan = RD(0.2, 3.0);
                double cot = 1.0 / tan;
                return Base(
                    "cot(θ) from tan(θ)",
                    $"If tan(θ) = {Fmt(tan)}, find cot(θ) (nearest hundredth).",
                    $"Cotangent is reciprocal of tangent.",
                    "cot(θ)=1/tan(θ).",
                    $"{Fmt(Round2(cot))}",
                    H("cot(θ)=1/tan(θ)"),
                    S($"cot(θ)=1/{Fmt(tan)}", $"≈ {Fmt(Round2(cot))}"),
                    $"cot(θ) ≈ {Fmt(Round2(cot))}",
                    TextUtil.Mistakes("Using tan again", "Flipping wrong"),
                    false, "None"
                );
            }
        });

        // 35
        t.Add(new Template {
            id="M_SIN_NEGATIVE_ANGLE", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int ang = new int[]{30,45,60}[R(0,3)];
                string exact = ExactSinDeg(ang);
                return Base(
                    "Odd/even: sin(-θ)",
                    $"Simplify: sin(-{ang}°)",
                    $"What is sin of a negative angle?",
                    "sin is an odd function: sin(-θ) = -sin(θ).",
                    $"-{exact}",
                    H("sin(-θ) = -sin(θ)"),
                    S($"sin(-{ang}°) = -sin({ang}°) = -({exact})"),
                    $"sin(-{ang}°) = -{exact}",
                    TextUtil.Mistakes("Keeping it positive", "Thinking sin is even"),
                    false, "None"
                );
            }
        });

        // 36
        t.Add(new Template {
            id="M_COS_NEGATIVE_ANGLE", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int ang = new int[]{30,45,60}[R(0,3)];
                string exact = ExactCosDeg(ang);
                return Base(
                    "Odd/even: cos(-θ)",
                    $"Simplify: cos(-{ang}°)",
                    $"What is cos of a negative angle?",
                    "cos is an even function: cos(-θ) = cos(θ).",
                    exact,
                    H("cos(-θ) = cos(θ)"),
                    S($"cos(-{ang}°) = cos({ang}°) = {exact}"),
                    $"cos(-{ang}°) = {exact}",
                    TextUtil.Mistakes("Making it negative", "Confusing with sin odd rule"),
                    false, "None"
                );
            }
        });

        // 37
        t.Add(new Template {
            id="M_TAN_NEGATIVE_ANGLE", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int ang = new int[]{30,45,60}[R(0,3)];
                string exact = ExactTanDeg(ang);
                return Base(
                    "Odd/even: tan(-θ)",
                    $"Simplify: tan(-{ang}°)",
                    $"What is tan of a negative angle?",
                    "tan is odd: tan(-θ) = -tan(θ).",
                    $"-{exact}",
                    H("tan(-θ) = -tan(θ)"),
                    S($"tan(-{ang}°) = -tan({ang}°) = -({exact})"),
                    $"tan(-{ang}°) = -{exact}",
                    TextUtil.Mistakes("Forgetting negative sign", "Mixing with cos rule"),
                    false, "None"
                );
            }
        });

        // 38
        t.Add(new Template {
            id="M_DOUBLE_ANGLE_COS_2X", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int ang = new int[]{30,45,60}[R(0,3)];
                // cos(2x) = 2cos^2 x - 1
                double c = Math.Cos(ToRad(ang));
                double val = 2*c*c - 1;
                return Base(
                    "Double-angle cos",
                    $"Find cos(2×{ang}°) (nearest hundredth).",
                    $"Compute cos of double angle.",
                    "Use cos(2x)=2cos²x−1.",
                    $"{Fmt(Round2(val))}",
                    H("cos(2x)=2cos²x−1"),
                    S($"cos({2*ang}°)=2cos²({ang}°)−1",
                      $"≈ 2×({Fmt(c)})² − 1 ≈ {Fmt(Round2(val))}"),
                    $"cos({2*ang}°) ≈ {Fmt(Round2(val))}",
                    TextUtil.Mistakes("Using sin formula", "Doubling the value instead of angle"),
                    false, "None"
                );
            }
        });

        // 39
        t.Add(new Template {
            id="M_IDENTITY_VERIFY_NUMERIC", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int ang = new int[]{30,45,60}[R(0,3)];
                double s = Math.Sin(ToRad(ang));
                double c = Math.Cos(ToRad(ang));
                double lhs = s*s + c*c;
                return Base(
                    "Verify identity",
                    $"Check numerically: sin²({ang}°) + cos²({ang}°) = ? (nearest hundredth).",
                    $"Compute sin² + cos².",
                    "Pythagorean identity says it equals 1.",
                    $"{Fmt(Round2(lhs))}",
                    H("sin²θ + cos²θ = 1"),
                    S($"sin({ang}°) ≈ {Fmt(s)} ⇒ sin² ≈ {Fmt(s*s)}",
                      $"cos({ang}°) ≈ {Fmt(c)} ⇒ cos² ≈ {Fmt(c*c)}",
                      $"Sum ≈ {Fmt(Round2(lhs))}"),
                    $"Result ≈ {Fmt(Round2(lhs))} (should be about 1)",
                    TextUtil.Mistakes("Not squaring", "Rounding too early"),
                    false, "None"
                );
            }
        });

        // 40
        t.Add(new Template {
            id="M_AREA_TRIANGLE_FROM_SAS", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int a = R(6, 16);
                int b = R(6, 16);
                int ang = new int[]{30,45,60,75,90}[R(0,5)];
                double area = 0.5 * a * b * Math.Sin(ToRad(ang));
                return Base(
                    "Triangle area (SAS)",
                    $"Triangle with sides {a} cm and {b} cm and included angle {ang}°. Find area (nearest hundredth).",
                    $"Find triangle area with two sides and the angle between them.",
                    "Area = ½ab sin(C).",
                    $"{Fmt(Round2(area))} cm²",
                    H("Area = ½ab sin(C)"),
                    S($"A = ½ × {a} × {b} × sin({ang}°)",
                      $"≈ 0.5 × {a*b} × {Fmt(Math.Sin(ToRad(ang)))}",
                      $"≈ {Fmt(Round2(area))} cm²"),
                    $"Area ≈ {Fmt(Round2(area))} cm²",
                    TextUtil.Mistakes("Using cos instead of sin", "Forgetting 1/2"),
                    true, "Draw triangle with included angle"
                );
            }
        });

        // ============================================================
        // HARD (41..50): law of sines/cosines, ambiguous-ish setups, trig graphs
        // ============================================================

        // 41
        t.Add(new Template {
            id="H_LAW_OF_SINES_FIND_SIDE", minDiff=QuestionDifficulty.Hard, weight=6,
            build=()=>{
                int A = new int[]{30,35,40,45,50,55,60}[R(0,7)];
                int B = new int[]{30,35,40,45,50,55,60}[R(0,7)];
                while (A + B >= 170) B = new int[]{30,35,40,45,50,55,60}[R(0,7)];
                int a = R(8, 21);
                // b = a * sin(B)/sin(A)
                double b = a * Math.Sin(ToRad(B)) / Math.Sin(ToRad(A));
                return Base(
                    "Law of Sines (side)",
                    $"In △ABC, angle A = {A}°, angle B = {B}°, side a = {a} cm. Find side b (nearest tenth).",
                    $"Use Law of Sines to find side b.",
                    "Law of Sines: a/sin(A) = b/sin(B).",
                    $"{Fmt(Round1(b))} cm",
                    H("Law of Sines: a/sin(A) = b/sin(B)"),
                    S($"b = a × sin(B)/sin(A)",
                      $"= {a} × sin({B}°)/sin({A}°)",
                      $"≈ {Fmt(Round1(b))} cm"),
                    $"b ≈ {Fmt(Round1(b))} cm",
                    TextUtil.Mistakes("Flipping sin(A) and sin(B)", "Using degrees/radians wrong"),
                    true, "Draw triangle with A,B and opposite sides a,b"
                );
            }
        });

        // 42
        t.Add(new Template {
            id="H_LAW_OF_SINES_FIND_ANGLE", minDiff=QuestionDifficulty.Hard, weight=6,
            build=()=>{
                int A = new int[]{25,30,35,40,45,50}[R(0,6)];
                int a = R(10, 21);
                int b = R(10, 24);
                // ensure solvable: sin(B) = b*sin(A)/a <= 0.95
                double sB = b * Math.Sin(ToRad(A)) / a;
                if (sB > 0.95) { a = b + R(4, 10); sB = b * Math.Sin(ToRad(A)) / a; }
                double B = Math.Asin(sB) * 180.0 / PI;
                return Base(
                    "Law of Sines (angle)",
                    $"In △ABC, angle A = {A}°, side a = {a} cm, side b = {b} cm. Find angle B (nearest tenth).",
                    $"Find an angle using Law of Sines.",
                    "sin(B)/b = sin(A)/a ⇒ sin(B)=b·sin(A)/a.",
                    $"{Fmt(Round1(B))}°",
                    H("Law of Sines", "Angle = sin⁻¹(value)"),
                    S($"sin(B) = {b}·sin({A}°)/{a}",
                      $"≈ {Fmt(sB)}",
                      $"B = sin⁻¹({Fmt(sB)}) ≈ {Fmt(Round1(B))}°"),
                    $"B ≈ {Fmt(Round1(B))}°",
                    TextUtil.Mistakes("Forgetting inverse sin", "Not checking if ratio > 1"),
                    true, "Draw triangle with sides a,b opposite A,B"
                );
            }
        });

        // 43
        t.Add(new Template {
            id="H_LAW_OF_COSINES_FIND_SIDE", minDiff=QuestionDifficulty.Hard, weight=6,
            build=()=>{
                int a = R(6, 16);
                int b = R(6, 16);
                int C = new int[]{60,75,90,105,120}[R(0,5)];
                double c = Math.Sqrt(a*a + b*b - 2*a*b*Math.Cos(ToRad(C)));
                return Base(
                    "Law of Cosines (side)",
                    $"In △ABC, a = {a} cm, b = {b} cm, angle C = {C}°. Find side c (nearest tenth).",
                    $"Find the third side using Law of Cosines.",
                    "c² = a² + b² − 2ab cos(C).",
                    $"{Fmt(Round1(c))} cm",
                    H("Law of Cosines: c²=a²+b²−2ab cos(C)"),
                    S($"c² = {a}² + {b}² − 2·{a}·{b}·cos({C}°)",
                      $"c ≈ {Fmt(Round1(c))} cm"),
                    $"c ≈ {Fmt(Round1(c))} cm",
                    TextUtil.Mistakes("Using sin instead of cos", "Forgetting minus sign"),
                    true, "Draw triangle with included angle C between sides a and b"
                );
            }
        });

        // 44
        t.Add(new Template {
            id="H_LAW_OF_COSINES_FIND_ANGLE", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int a = R(7, 18);
                int b = R(7, 18);
                int c = R(Math.Abs(a-b)+1, a+b); // triangle inequality-ish
                // cos(C) = (a^2+b^2-c^2)/(2ab)
                double cosC = (a*a + b*b - c*c) / (2.0*a*b);
                cosC = Math.Max(-1, Math.Min(1, cosC));
                double C = Math.Acos(cosC) * 180.0 / PI;
                return Base(
                    "Law of Cosines (angle)",
                    $"In △ABC, a = {a} cm, b = {b} cm, c = {c} cm. Find angle C (nearest tenth).",
                    $"Find an angle using Law of Cosines.",
                    "cos(C) = (a²+b²−c²)/(2ab).",
                    $"{Fmt(Round1(C))}°",
                    H("Law of Cosines (angle form)", "Angle = cos⁻¹(value)"),
                    S($"cos(C) = ({a}²+{b}²−{c}²)/(2·{a}·{b})",
                      $"≈ {Fmt(cosC)}",
                      $"C = cos⁻¹({Fmt(cosC)}) ≈ {Fmt(Round1(C))}°"),
                    $"C ≈ {Fmt(Round1(C))}°",
                    TextUtil.Mistakes("Using sin⁻¹", "Not clamping cosine to [-1,1]"),
                    true, "Draw triangle and label side c opposite angle C"
                );
            }
        });

        // 45
        t.Add(new Template {
            id="H_SIN_PERIOD", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                return Base(
                    "Period of sin",
                    "What is the period of y = sin(x)? (in radians)",
                    "How long until sin repeats?",
                    "Basic trig graph property.",
                    "2π",
                    H("sin(x) repeats every 2π radians"),
                    S("Period(sin x) = 2π"),
                    "The period is 2π.",
                    TextUtil.Mistakes("Answering π", "Using degrees"),
                    false, "None"
                );
            }
        });

        // 46
        t.Add(new Template {
            id="H_PERIOD_SIN_KX", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int k = R(2, 8);
                double period = (2*PI)/k;
                return Base(
                    "Period of sin(kx)",
                    $"Find the period of y = sin({k}x) (in radians).",
                    $"How long until sin({k}x) repeats?",
                    "Period = 2π/|k|.",
                    $"{Fmt(period)}",
                    H("Period(sin(kx)) = 2π/|k|"),
                    S($"Period = 2π/{k}", $"≈ {Fmt(period)}"),
                    $"Period = 2π/{k} ≈ {Fmt(period)}",
                    TextUtil.Mistakes("Multiplying by k", "Forgetting absolute value"),
                    false, "None"
                );
            }
        });

        // 47
        t.Add(new Template {
            id="H_AMPLITUDE_SIN_AX", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int a = R(2, 9);
                return Base(
                    "Amplitude",
                    $"Find the amplitude of y = {a}sin(x).",
                    $"What's the amplitude?",
                    "Amplitude is |a| for y = a sin(x).",
                    $"{a}",
                    H("Amplitude = |a|"),
                    S($"Amplitude = |{a}| = {a}"),
                    $"Amplitude = {a}",
                    TextUtil.Mistakes("Using 2π/a", "Confusing with period"),
                    false, "None"
                );
            }
        });

        // 48
        t.Add(new Template {
            id="H_PHASE_SHIFT_SIMPLE", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int h = R(1, 6);
                return Base(
                    "Phase shift",
                    $"For y = sin(x - {h}), what is the phase shift?",
                    $"Does the graph move left or right?",
                    "sin(x-h) shifts right by h.",
                    $"Right {h}",
                    H("y=sin(x-h) shifts right h"),
                    S($"x - {h} ⇒ shift right {h}"),
                    $"Phase shift: right {h}",
                    TextUtil.Mistakes("Saying left", "Mixing sign inside parentheses"),
                    false, "None"
                );
            }
        });

        // 49
        t.Add(new Template {
            id="H_HEIGHT_FROM_SIN", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int hyp = R(10, 51);
                int ang = new int[]{20,25,30,35,40,45,50,55,60}[R(0,9)];
                double opp = hyp * Math.Sin(ToRad(ang));
                return Base(
                    "Height using sin",
                    $"A ladder length is {hyp} m and it makes an angle {ang}° with the ground. How high up the wall does it reach? (nearest tenth)",
                    $"Find the height reached on the wall.",
                    "Height is opposite side: opposite = hypotenuse × sin(angle).",
                    $"{Fmt(Round1(opp))} m",
                    H("sin(θ)=opposite/hypotenuse", "opposite = hypotenuse × sin(θ)"),
                    S($"height = {hyp} × sin({ang}°)", $"≈ {Fmt(Round1(opp))} m"),
                    $"Height ≈ {Fmt(Round1(opp))} m",
                    TextUtil.Mistakes("Using cos instead of sin", "Using angle to wall instead of ground"),
                    true, "Draw ladder against wall triangle"
                );
            }
        });

        // 50
        t.Add(new Template {
            id="H_DISTANCE_FROM_COS", minDiff=QuestionDifficulty.Hard, weight=5,
            build=()=>{
                int hyp = R(10, 51);
                int ang = new int[]{20,25,30,35,40,45,50,55,60}[R(0,9)];
                double adj = hyp * Math.Cos(ToRad(ang));
                return Base(
                    "Distance using cos",
                    $"A ramp is {hyp} m long and makes an angle {ang}° with the ground. How far does it extend along the ground? (nearest tenth)",
                    $"Find the ground distance.",
                    "Ground distance is adjacent: adjacent = hypotenuse × cos(angle).",
                    $"{Fmt(Round1(adj))} m",
                    H("cos(θ)=adjacent/hypotenuse", "adjacent = hypotenuse × cos(θ)"),
                    S($"distance = {hyp} × cos({ang}°)", $"≈ {Fmt(Round1(adj))} m"),
                    $"Distance ≈ {Fmt(Round1(adj))} m",
                    TextUtil.Mistakes("Using sin instead of cos", "Rounding too early"),
                    true, "Draw ramp triangle"
                );
            }
        });

        return t;
    }
}
