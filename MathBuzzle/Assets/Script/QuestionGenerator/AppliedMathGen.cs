using System;
using System.Collections.Generic;
using Script;

public class AppliedMathGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public AppliedMathGen() : this(QuestionDifficulty.Easy) { }
    public AppliedMathGen(QuestionDifficulty diff) { _diff = diff; }

    // ---------- Helpers ----------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive); // int max exclusive [web:3]
    static float RF(float min, float max) => UnityEngine.Random.Range(min, max);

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
            topic = "Applied Mathematics",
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

    static string F2(double x) => x.ToString("0.##");
    static int Gcd(int a, int b) { a=Math.Abs(a); b=Math.Abs(b); while (b!=0){int t=a%b; a=b; b=t;} return a==0?1:a; }

    // Money helper: round to 2 decimals
    static double Round2(double x) => Math.Round(x, 2, MidpointRounding.AwayFromZero);

    List<Template> BuildBank()
    {
        var t = new List<Template>(100);

        // ============================================================
        // EASY (1..20): percentages, unit rate, simple distance, simple interest, basic conversions
        // ============================================================

        // 1 Percentage increase
        t.Add(new Template{
            id="E_PERCENT_INC", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int price = R(50, 501);
                int pct = R(5, 31);
                double newP = Round2(price * (1.0 + pct/100.0));
                return Base("Percent increase",
                    $"A price is {price} and increases by {pct}%. What is the new price?",
                    "Multiply by (1+p/100).",
                    "Percent increase multiplies by (1 + p/100).",
                    newP.ToString("0.00"),
                    H("New = old × (1 + p/100)"),
                    S($"{price} × (1 + {pct}/100) = {newP:0.00}"),
                    $"New price = {newP:0.00}.",
                    TextUtil.Mistakes("Adding {pct} instead of percent", "Using (1 - p/100)"),
                    false,"None");
            }
        });

        // 2 Discount
        t.Add(new Template{
            id="E_DISCOUNT", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int price = R(100, 1501);
                int pct = R(5, 51);
                double newP = Round2(price * (1.0 - pct/100.0));
                return Base("Discount",
                    $"An item costs {price}. It is discounted by {pct}%. What is the sale price?",
                    "Multiply by (1−p/100).",
                    "Discount reduces by p%.",
                    newP.ToString("0.00"),
                    H("Sale = original × (1 − p/100)"),
                    S($"{price} × (1 − {pct}/100) = {newP:0.00}"),
                    $"Sale price = {newP:0.00}.",
                    TextUtil.Mistakes("Subtracting {pct} directly", "Adding instead of subtracting"),
                    false,"None");
            }
        });

        // 3 Speed-distance-time
        t.Add(new Template{
            id="E_SDT", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int speed = R(20, 81);   // km/h
                int time = R(1, 6);      // hours
                int dist = speed * time;
                return Base("Distance = speed×time",
                    $"A car travels at {speed} km/h for {time} hours. How far does it go?",
                    "Distance = speed × time.",
                    "Use d = vt.",
                    dist + " km",
                    H("d = v × t"),
                    S($"{speed} × {time} = {dist}"),
                    $"{dist} km.",
                    TextUtil.Mistakes("Dividing instead of multiplying", "Mixing units"),
                    false,"None");
            }
        });

        // 4 Simple interest
        t.Add(new Template{
            id="E_SIMPLE_INTEREST", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int P = R(1000, 10001);
                int r = R(2, 16);
                int tY = R(1, 6);
                double I = Round2(P * (r/100.0) * tY);
                return Base("Simple interest",
                    $"Principal = {P}, rate = {r}% per year, time = {tY} years. Find simple interest.",
                    "I = P r t.",
                    "Simple interest uses I = P·r·t (with r as a decimal).",
                    I.ToString("0.00"),
                    H("Convert r% to decimal", "Multiply P×r×t"),
                    S($"I = {P} × {r}/100 × {tY} = {I:0.00}"),
                    $"Interest = {I:0.00}.",
                    TextUtil.Mistakes("Using compound interest", "Not dividing r by 100"),
                    false,"None");
            }
        });

        // 5 Unit conversion (minutes to seconds)
        t.Add(new Template{
            id="E_MIN_TO_SEC", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int m = R(1, 16);
                int s = 60*m;
                return Base("Unit conversion",
                    $"Convert {m} minutes to seconds.",
                    "Multiply by 60.",
                    "1 minute = 60 seconds.",
                    s.ToString(),
                    H("1 min = 60 s"),
                    S($"{m}×60={s}"),
                    $"{s} seconds.",
                    TextUtil.Mistakes("Dividing by 60", "Multiplying by 100"),
                    false,"None");
            }
        });

        // 6 Average speed (equal times)
        t.Add(new Template{
            id="E_AVG_SPEED_EQUAL_TIME", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int v1 = R(20, 71);
                int v2 = R(20, 71);
                double avg = Round2((v1 + v2)/2.0);
                return Base("Average speed",
                    $"A person travels for 1 hour at {v1} km/h and 1 hour at {v2} km/h. What is the average speed?",
                    "Equal time means average the speeds.",
                    "For equal time intervals, average speed is arithmetic mean of speeds.",
                    avg.ToString("0.00") + " km/h",
                    H("Equal time ⇒ average speed = (v1+v2)/2"),
                    S($"({v1}+{v2})/2 = {avg:0.00}"),
                    $"{avg:0.00} km/h.",
                    TextUtil.Mistakes("Using harmonic mean here", "Adding times wrong"),
                    false,"None");
            }
        });

        // 7–20: easy fillers (ratios, proportions, scale, direct variation)
        for (int i=7;i<=20;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"E_MISC_{idn}", minDiff=QuestionDifficulty.Easy, weight=2,
                build=()=>{
                    int type=R(0,6);
                    if (type==0)
                    {
                        int a=R(2,21), b=R(2,21);
                        int g=Gcd(a,b);
                        return Base("Simplify ratio",
                            $"Simplify the ratio {a}:{b}.",
                            "Divide both by gcd.",
                            "Reduce ratios by greatest common divisor.",
                            $"{a/g}:{b/g}",
                            H("Find gcd", "Divide both parts"),
                            S($"gcd({a},{b})={g}", $"{a}/{g}:{b}/{g} = {a/g}:{b/g}"),
                            $"{a/g}:{b/g}.",
                            TextUtil.Mistakes("Subtracting instead of dividing", "Reducing only one side"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        int x=R(2,13), y=R(2,13);
                        int k=R(2,11);
                        return Base("Direct variation",
                            $"If y varies directly as x and y={y} when x={x}, find y when x={k*x}.",
                            "Direct: y=kx.",
                            "Direct variation means y/x is constant.",
                            (y*k).ToString(),
                            H("Compute constant c=y/x", "Scale x by same factor"),
                            S("y is proportional to x", $"If x multiplies by {k}, y multiplies by {k}"),
                            $"{y*k}.",
                            TextUtil.Mistakes("Adding instead of multiplying", "Using inverse variation"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        int total=R(20,101);
                        int part=R(1,total);
                        double pct = Round2(100.0*part/total);
                        return Base("Percent of total",
                            $"What percent is {part} of {total}?",
                            "Part/total × 100.",
                            "Percent = (part/total)×100.",
                            pct.ToString("0.00")+"%",
                            H("part ÷ total", "×100"),
                            S($"{part}/{total}×100 = {pct:0.00}%"),
                            $"{pct:0.00}%.",
                            TextUtil.Mistakes("total/part", "Forgetting ×100"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        int dist=R(50,401);
                        int speed=R(20,81);
                        double time = Round2(dist/(double)speed);
                        return Base("Time = distance/speed",
                            $"A bike covers {dist} km at {speed} km/h. How many hours does it take?",
                            "t = d/v.",
                            "Use t = d/v.",
                            time.ToString("0.00")+" hours",
                            H("Divide distance by speed"),
                            S($"{dist}/{speed} = {time:0.00}"),
                            $"{time:0.00} hours.",
                            TextUtil.Mistakes("Multiplying d×v", "Mixing km/h with minutes"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        int P=R(1000,10001);
                        int r=R(2,13);
                        int tY=R(1,6);
                        double A = Round2(P*(1.0 + (r/100.0)*tY));
                        return Base("Amount (simple interest)",
                            $"Principal {P} at {r}% simple interest for {tY} years. Find total amount.",
                            "A = P(1+rt).",
                            "Total amount = principal + simple interest.",
                            A.ToString("0.00"),
                            H("Compute interest then add to P"),
                            S($"A = {P}(1 + {r}/100×{tY}) = {A:0.00}"),
                            $"{A:0.00}.",
                            TextUtil.Mistakes("Using compounding", "Not dividing r by 100"),
                            false,"None");
                    }
                    else
                    {
                        int x=R(2,11), y=R(2,11);
                        int prod=x*y;
                        return Base("Area (rectangle)",
                            $"A rectangle has length {x} m and width {y} m. Find its area.",
                            "Area = l×w.",
                            "Rectangle area = length × width.",
                            prod + " m²",
                            H("Multiply length and width"),
                            S($"{x}×{y}={prod}"),
                            $"{prod} m².",
                            TextUtil.Mistakes("Adding sides", "Using perimeter formula"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): mixtures, work rates, compound interest, kinematics, break-even
        // ============================================================

        // 21 Mixture (weighted average)
        t.Add(new Template{
            id="M_MIXTURE", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int a = R(10, 41); // %
                int b = R(a+10, 91);
                int m1 = R(1, 11);
                int m2 = R(1, 11);
                double pct = Round2((a*m1 + b*m2) / (double)(m1+m2));
                return Base("Mixture concentration",
                    $"You mix {m1} L of a {a}% solution with {m2} L of a {b}% solution. What is the final concentration (%)?",
                    "Use weighted average.",
                    "Final % is total solute / total mixture × 100.",
                    pct.ToString("0.00")+"%",
                    H("Compute solute amount in each part", "Divide by total volume"),
                    S($"Solute = {a}%×{m1} + {b}%×{m2}", $"Percent = ({a}·{m1}+{b}·{m2})/({m1+m2}) = {pct:0.00}%"),
                    $"{pct:0.00}%.",
                    TextUtil.Mistakes("Averaging (a+b)/2 when volumes differ", "Forgetting to divide by total"),
                    false,"None");
            }
        });

        // 22 Work rates (two people)
        t.Add(new Template{
            id="M_WORK_RATES", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int t1 = R(2, 11);
                int t2 = R(2, 11);
                while (t2==t1) t2 = R(2,11);
                double rate = (1.0/t1) + (1.0/t2);
                double time = Round2(1.0/rate);
                return Base("Work (combined rate)",
                    $"A can finish a job in {t1} days and B in {t2} days. How long to finish together (days)?",
                    "Add rates then invert.",
                    "Combined rate = 1/t1 + 1/t2, time = 1/(combined rate).",
                    time.ToString("0.00") + " days",
                    H("Rate adds", "Time is reciprocal of rate"),
                    S($"Rate = 1/{t1} + 1/{t2} = {Round2(rate):0.00} jobs/day", $"Time = 1/rate = {time:0.00} days"),
                    $"{time:0.00} days.",
                    TextUtil.Mistakes("Averaging times", "Adding times directly"),
                    false,"None");
            }
        });

        // 23 Compound interest [web:215]
        t.Add(new Template{
            id="M_COMPOUND", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int P=R(1000, 20001);
                double r = R(1, 13) / 100.0;
                int n = new int[]{1,2,4,12}[R(0,4)];
                int tY = R(1, 6);
                double A = Round2(P * Math.Pow(1.0 + r/n, n*tY));
                return Base("Compound interest",
                    $"Find A if P={P}, annual rate r={r*100:0.#}%, compounded n={n} times/year for t={tY} years.",
                    "Use A=P(1+r/n)^(nt).",
                    "Compound interest formula: A = P(1 + r/n)^(nt). [web:215]",
                    A.ToString("0.00"),
                    H("Convert r% to decimal", "Compute (1+r/n)^(n·t)"),
                    S($"A = {P}(1+{r:0.####}/{n})^({n}·{tY})", $"A ≈ {A:0.00}"),
                    $"{A:0.00}.",
                    TextUtil.Mistakes("Using simple interest", "Using nt = n+t"),
                    false,"None");
            }
        });

        // 24 Kinematics: v = u + at [web:216]
        t.Add(new Template{
            id="M_KIN_V", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int u=R(0, 21);
                int a=R(1, 6);
                int tS=R(2, 11);
                int v=u + a*tS;
                return Base("Kinematics (v=u+at)",
                    $"An object starts with speed u={u} m/s and accelerates at a={a} m/s² for t={tS} s. Find final speed v.",
                    "Use v=u+at.",
                    "For constant acceleration, v = u + at. [web:216]",
                    v + " m/s",
                    H("Multiply a×t then add u"),
                    S($"v = {u} + {a}×{tS} = {v}"),
                    $"{v} m/s.",
                    TextUtil.Mistakes("Using v=u−at", "Multiplying u×a×t"),
                    false,"None");
            }
        });

        // 25 Kinematics: s = ut + 1/2 at^2 [web:216]
        t.Add(new Template{
            id="M_KIN_S", minDiff=QuestionDifficulty.Medium, weight=5,
            build=()=>{
                int u=R(0, 21);
                int a=R(1, 6);
                int tS=R(2, 11);
                double s = Round2(u*tS + 0.5*a*tS*tS);
                return Base("Kinematics (s=ut+½at²)",
                    $"An object has u={u} m/s, a={a} m/s², t={tS} s. Find displacement s.",
                    "Use s=ut+0.5at².",
                    "For constant acceleration, s = ut + 1/2 at². [web:216]",
                    s.ToString("0.00") + " m",
                    H("Compute ut", "Compute ½at²", "Add them"),
                    S($"s = {u}·{tS} + 0.5·{a}·{tS}² = {s:0.00}"),
                    $"{s:0.00} m.",
                    TextUtil.Mistakes("Forgetting 1/2", "Using (u+a)t"),
                    false,"None");
            }
        });

        // 26–40 medium mix
        for (int i=26;i<=40;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type=R(0,8);
                    if (type==0)
                    {
                        // Break-even: revenue=price*q, cost=fixed+var*q
                        int price=R(50,301);
                        int fixedC=R(500,3001);
                        int varC=R(10, price);
                        int q = (int)Math.Ceiling(fixedC / (double)(price-varC));
                        return Base("Break-even",
                            $"A product sells for {price} per unit. Fixed cost is {fixedC} and variable cost is {varC} per unit. Find break-even quantity (units).",
                            "Solve price·q = fixed + var·q.",
                            "Break-even when revenue equals total cost.",
                            q.ToString(),
                            H("Revenue = p·q", "Cost = fixed + v·q", "Solve for q"),
                            S($"{price}q = {fixedC} + {varC}q", $"{(price-varC)}q = {fixedC}", $"q = {q} (round up)"),
                            $"{q} units.",
                            TextUtil.Mistakes("Not rounding up", "Using price+varC"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // Simple optimization: rectangle with fixed perimeter, max area when square
                        int P=R(20, 81); if (P%2==1) P++;
                        int side=P/4;
                        int area=side*side;
                        return Base("Optimization (max area)",
                            $"A rectangle has perimeter {P} m. What is the maximum possible area (m²)?",
                            "Max area occurs for a square.",
                            "With fixed perimeter, rectangle area is maximized by a square.",
                            area.ToString()+" m²",
                            H("Square has largest area for fixed perimeter"),
                            S($"Square side = P/4 = {side}", $"Area = {side}×{side} = {area}"),
                            $"{area} m².",
                            TextUtil.Mistakes("Using P/2 as side", "Thinking long thin rectangle gives more area"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // Weighted average grade
                        int s1=R(40,101), s2=R(40,101);
                        int w1=R(20,81); int w2=100-w1;
                        double avg=Round2((w1*s1 + w2*s2)/100.0);
                        return Base("Weighted average",
                            $"A score {s1} counts {w1}% and a score {s2} counts {w2}%. What is the weighted average?",
                            "Multiply by weights and add.",
                            "Weighted average = Σ(weight×value).",
                            avg.ToString("0.00"),
                            H("Convert % to fractions", "Sum weighted scores"),
                            S($"{w1}%·{s1} + {w2}%·{s2} = {avg:0.00}"),
                            $"{avg:0.00}.",
                            TextUtil.Mistakes("Averaging (s1+s2)/2", "Using weights as whole numbers without /100"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // Unit price
                        int cost=R(50,501);
                        int qty=R(2,21);
                        double unit=Round2(cost/(double)qty);
                        return Base("Unit rate",
                            $"A pack costs {cost} for {qty} items. What is the cost per item?",
                            "Divide total by count.",
                            "Unit rate is total ÷ quantity.",
                            unit.ToString("0.00"),
                            H("cost/qty"),
                            S($"{cost}/{qty} = {unit:0.00}"),
                            $"{unit:0.00}.",
                            TextUtil.Mistakes("Multiplying", "Dividing qty/cost"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // Constant acceleration: find a from v=u+at
                        int u=R(0,21), v=R(10,41), tS=R(2,11);
                        int a=(v-u)/tS;
                        return Base("Kinematics (solve a)",
                            $"An object changes speed from u={u} m/s to v={v} m/s in t={tS} s (constant acceleration). Find a (m/s²).",
                            "a=(v−u)/t.",
                            "From v = u + at, a = (v−u)/t. [web:216]",
                            a + " m/s²",
                            H("Subtract u then divide by t"),
                            S($"a = ({v}−{u})/{tS} = {a}"),
                            $"{a} m/s².",
                            TextUtil.Mistakes("Using (u−v)/t", "Multiplying by t"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        // Basic LP corner evaluation (simple)
                        // Max Z = ax + by subject to x>=0,y>=0, x<=X, y<=Y
                        int a=R(2,11), b=R(2,11);
                        int X=R(3,11), Y=R(3,11);
                        int z00=0;
                        int zX0=a*X;
                        int z0Y=b*Y;
                        int zXY=a*X + b*Y;
                        int zmax=Math.Max(Math.Max(z00,zX0), Math.Max(z0Y,zXY));
                        string best = (zmax==zXY) ? $"(x,y)=({X},{Y})" : (zmax==zX0 ? $"(x,y)=({X},0)" : (zmax==z0Y ? $"(x,y)=(0,{Y})" : "(0,0)"));
                        return Base("Linear programming (corners)",
                            $"Maximize Z={a}x+{b}y subject to 0≤x≤{X}, 0≤y≤{Y}. What is the maximum Z?",
                            "Check corner points.",
                            "In linear programming, the optimum occurs at a corner (vertex) of the feasible region. [web:214]",
                            zmax.ToString(),
                            H("Evaluate at corners (0,0), (X,0), (0,Y), (X,Y)"),
                            S($"Z(0,0)={z00}", $"Z({X},0)={zX0}", $"Z(0,{Y})={z0Y}", $"Z({X},{Y})={zXY}", $"Max is {zmax} at {best}"),
                            $"{zmax}.",
                            TextUtil.Mistakes("Checking random interior point", "Forgetting boundary limits"),
                            false,"None");
                    }
                    else
                    {
                        // Compound interest compare (one-step)
                        int P=R(1000,10001);
                        double r=R(2,11)/100.0;
                        int n=12;
                        int tY=R(1,6);
                        double A=Round2(P*Math.Pow(1+r/n,n*tY));
                        return Base("Compound interest (monthly)",
                            $"Monthly compounding: P={P}, r={r*100:0.#}%, t={tY} years. Find A.",
                            "A=P(1+r/12)^(12t).",
                            "Compound interest uses A=P(1+r/n)^(nt). [web:215]",
                            A.ToString("0.00"),
                            H("Use n=12"),
                            S($"A = {P}(1+{r:0.####}/12)^(12·{tY}) ≈ {A:0.00}"),
                            $"{A:0.00}.",
                            TextUtil.Mistakes("Using 1+r·t", "Using exponent 12+t"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): multi-step applications (relative speed, mixture solve, compound interest solve for t), more LP
        // ============================================================

        // 41 Relative speed (opposite direction)
        t.Add(new Template{
            id="H_REL_SPEED", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int v1=R(30,91), v2=R(30,91);
                int dist=R(100,401);
                double tH=Round2(dist/(double)(v1+v2));
                return Base("Relative speed",
                    $"Two cars start {dist} km apart and drive toward each other at {v1} km/h and {v2} km/h. When do they meet (hours)?",
                    "Use relative speed v1+v2.",
                    "When moving toward each other, closing speed is v1+v2.",
                    tH.ToString("0.00"),
                    H("Time = distance / (v1+v2)"),
                    S($"{dist}/({v1}+{v2}) = {tH:0.00}"),
                    $"{tH:0.00} hours.",
                    TextUtil.Mistakes("Using |v1−v2|", "Multiplying speeds"),
                    false,"None");
            }
        });

        // 42 Solve for time in compound interest [web:215]
        t.Add(new Template{
            id="H_COMPOUND_SOLVE_T", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int P=R(1000, 10001);
                double r=R(2,11)/100.0;
                int n=12;
                double targetMult = new double[]{1.2, 1.5, 2.0}[R(0,3)];
                double A=Round2(P*targetMult);
                // t = ln(A/P) / (n ln(1+r/n))
                double tY = Math.Log(A/P) / (n*Math.Log(1.0 + r/n));
                tY = Round2(tY);
                return Base("Compound interest (solve time)",
                    $"Monthly compounding: P={P}, r={r*100:0.#}%. Approximately how many years to reach A={A:0.00}?",
                    "Use logs to solve exponent.",
                    "From A=P(1+r/n)^(nt), solve t using logarithms. [web:215]",
                    tY.ToString("0.00") + " years",
                    H("Divide by P", "Take ln both sides", "Solve for t"),
                    S($"A/P = (1+r/n)^(n t)", $"t = ln(A/P) / (n ln(1+r/n)) ≈ {tY:0.00}"),
                    $"{tY:0.00} years (approx).",
                    TextUtil.Mistakes("Using base-10 without consistency", "Forgetting to divide by n"),
                    false,"None");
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
                        // Mixture: solve liters to add (simple algebra)
                        int V=R(5,21);
                        int p=R(10,41);
                        int q=R(p+10, 91);
                        int target=R(p+1,q);
                        // need x liters of q% to add to V liters of p% to reach target:
                        // (pV + qx)/(V+x) = target => pV + qx = target V + target x
                        // x(q-target)=V(target-p)
                        double x = Round2(V*(target-p)/(double)(q-target));
                        return Base("Mixture (solve amount)",
                            $"You have {V} L of a {p}% solution. How many liters of a {q}% solution must be added to get a {target}% mixture?",
                            "Set up weighted average equation.",
                            "Use (pV + qx)/(V+x) = target.",
                            x.ToString("0.00")+" L",
                            H("Write equation for concentration", "Solve for x"),
                            S($"( {p}·{V} + {q}·x )/( {V}+x ) = {target}",
                              $"x({q}-{target}) = {V}({target}-{p})",
                              $"x = {x:0.00}"),
                            $"{x:0.00} L.",
                            TextUtil.Mistakes("Swapping q and target", "Forgetting to multiply by volumes"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // Work with adding a third person
                        int t1=R(3,11), t2=R(3,11), t3=R(3,11);
                        double rate = 1.0/t1 + 1.0/t2 + 1.0/t3;
                        double time = Round2(1.0/rate);
                        return Base("Work rates (3 people)",
                            $"A, B, C can finish a job alone in {t1}, {t2}, {t3} days. How long together?",
                            "Add rates.",
                            "Combined work rate adds for independent workers.",
                            time.ToString("0.00")+" days",
                            H("Rate = 1/t1 + 1/t2 + 1/t3", "Invert"),
                            S($"Rate={Round2(rate):0.00} jobs/day", $"Time=1/rate={time:0.00}"),
                            $"{time:0.00} days.",
                            TextUtil.Mistakes("Adding times", "Averaging times"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // Kinematics: v^2 = u^2 + 2as (solve s) [web:216 mentions SUVAT set]
                        int u=R(0,21);
                        int v=R(u+5,u+31);
                        int a=R(1,6);
                        double s = Round2((v*v - u*u)/(2.0*a));
                        return Base("Kinematics (v²=u²+2as)",
                            $"An object has u={u} m/s, v={v} m/s, a={a} m/s² (constant). Find displacement s.",
                            "Use v²=u²+2as.",
                            "SUVAT equation: v² = u² + 2as. [web:216]",
                            s.ToString("0.00")+" m",
                            H("Rearrange to s=(v²−u²)/(2a)"),
                            S($"s = ({v}²−{u}²)/(2·{a}) = {s:0.00}"),
                            $"{s:0.00} m.",
                            TextUtil.Mistakes("Using (v−u)²", "Forgetting 2a in denominator"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // Simple LP with one constraint line: max at a corner
                        int a=R(1,7), b=R(1,7);
                        int c1=R(6,16), c2=R(6,16), rhs=R(12,31);
                        // feasible: x>=0,y>=0,c1 x + c2 y <= rhs
                        // corners: (0,0), (rhs/c1,0), (0,rhs/c2)
                        double xInt = rhs/(double)c1;
                        double yInt = rhs/(double)c2;
                        double zX = a*xInt;
                        double zY = b*yInt;
                        double zMax = Math.Max(0, Math.Max(zX, zY));
                        string best = (zMax==zX) ? $"(x,y)=({F2(xInt)},0)" : $"(x,y)=(0,{F2(yInt)})";
                        return Base("Linear programming (1 constraint)",
                            $"Maximize Z={a}x+{b}y subject to x≥0, y≥0, {c1}x+{c2}y ≤ {rhs}. Approximate max Z.",
                            "Check intercept corners.",
                            "Optimum occurs at a corner point in LP. [web:214]",
                            F2(zMax),
                            H("Corner points: (0,0), (rhs/c1,0), (0,rhs/c2)"),
                            S($"x-intercept = {rhs}/{c1} = {F2(xInt)}", $"y-intercept = {rhs}/{c2} = {F2(yInt)}",
                              $"Z at x-intercept = {a}·{F2(xInt)} = {F2(zX)}",
                              $"Z at y-intercept = {b}·{F2(yInt)} = {F2(zY)}",
                              $"Max ≈ {F2(zMax)} at {best}"),
                            $"{F2(zMax)} (approx).",
                            TextUtil.Mistakes("Checking non-corner point only", "Forgetting x,y ≥ 0"),
                            false,"None");
                    }
                    else
                    {
                        // Percent change (decrease then increase)
                        int p=R(10,41);
                        int q=R(10,41);
                        double factor = (1.0 - p/100.0)*(1.0 + q/100.0);
                        double net = Round2((factor - 1.0)*100.0);
                        return Base("Net percent change",
                            $"A value decreases by {p}% then increases by {q}%. What is the net percent change?",
                            "Multiply factors, then convert back to percent.",
                            "Successive percent changes multiply factors (1−p/100)(1+q/100).",
                            net.ToString("0.00")+"%",
                            H("Use multiplicative factors"),
                            S($"Factor = (1−{p}/100)(1+{q}/100) = {factor:0.####}", $"Net % = ({factor:0.####}−1)×100 = {net:0.00}%"),
                            $"{net:0.00}%.",
                            TextUtil.Mistakes("Doing q−p", "Adding percents directly"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }
}
