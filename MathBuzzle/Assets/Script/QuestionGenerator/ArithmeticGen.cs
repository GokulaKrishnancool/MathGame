// =========================================================================
// EXTENDED ARITHMETIC GENERATOR (Competition/Exam Style)
// =========================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Script;

public class ArithmeticGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public ArithmeticGen() : this(QuestionDifficulty.Easy) { }
    public ArithmeticGen(QuestionDifficulty diff) { _diff = diff; }

    // -------- Helper methods (same as before) --------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive);
    static float RF(float min, float max) => UnityEngine.Random.Range(min, max);
    
    static int Gcd(int a, int b)
    {
        a = Math.Abs(a); b = Math.Abs(b);
        while (b != 0) { int t = a % b; a = b; b = t; }
        return Math.Max(1, a);
    }
    
    static int Lcm(int a, int b) => (a / Gcd(a, b)) * b;
    
    static string Fmt2(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    
    static string Fraction(int n, int d)
    {
        if (d == 0) return "undefined";
        if (d < 0) { d = -d; n = -n; }
        int g = Gcd(n, d);
        n /= g; d /= g;
        return $"{n}/{d}";
    }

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
            topic = "Arithmetic",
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
        var t = new List<Template>(200);

        // ------------------------------------------------------------
        // NEW EASY TEMPLATES
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "E_MULTIPLES_IDENTIFY", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int baseNum = R(2, 13);
                int multiple = baseNum * R(3, 8);
                int nonMultiple = multiple + R(1, baseNum - 1);
                return Base(
                    "Identify Multiples",
                    $"Which number is a multiple of {baseNum}: {multiple} or {nonMultiple}?",
                    $"Which one can be divided evenly by {baseNum}?",
                    $"Find which number can be split into {baseNum} equal groups without leftovers.",
                    multiple.ToString(),
                    TextUtil.H("Divide each number by " + baseNum, "Check for remainder"),
                    TextUtil.S($"{multiple} ÷ {baseNum} = {multiple/baseNum} exactly", 
                               $"{nonMultiple} ÷ {baseNum} = {nonMultiple/baseNum} remainder {nonMultiple%baseNum}"),
                    $"{multiple} is divisible by {baseNum}",
                    TextUtil.Mistakes("Confusing factors with multiples")
                );
            }
        });

        t.Add(new Template {
            id = "E_PLACE_VALUE_IDENTIFY", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int num = R(100, 1000);
                int digit = R(0, 3);
                string[] places = {"ones", "tens", "hundreds"};
                int value = (num / (int)Math.Pow(10, digit)) % 10;
                return Base(
                    "Place Value",
                    $"In {num}, what is the {places[digit]} digit?",
                    $"What digit is in the {places[digit]} place?",
                    $"Identify the digit at {places[digit]} position",
                    value.ToString(),
                    TextUtil.H("Rightmost is ones", "Next is tens", "Next is hundreds"),
                    TextUtil.S($"{num} = {num/100} hundreds, {(num/10)%10} tens, {num%10} ones"),
                    $"The {places[digit]} digit is {value}",
                    TextUtil.Mistakes("Counting from left instead of right")
                );
            }
        });

        t.Add(new Template {
            id = "E_PATTERN_NEXT_NUMBER", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int start = R(10, 50);
                int diff = R(2, 6);
                string pattern = $"{start}, {start+diff}, {start+2*diff}, ?";
                return Base(
                    "Number Patterns",
                    $"What comes next: {pattern}",
                    $"Find the next number in the sequence",
                    "Pattern adds the same amount each time",
                    (start+3*diff).ToString(),
                    TextUtil.H("Find difference between numbers", "Add that difference to last number"),
                    TextUtil.S($"Difference = {diff}", $"Last: {start+2*diff} + {diff} = {start+3*diff}"),
                    $"Next number is {start+3*diff}",
                    TextUtil.Mistakes("Seeing multiplication instead of addition")
                );
            }
        });

        t.Add(new Template {
            id = "E_ODD_EVEN_SUM", minDiff = QuestionDifficulty.Easy, weight = 2,
            build = () => {
                int odd1 = R(1, 20)*2 - 1;
                int odd2 = R(1, 20)*2 - 1;
                int sum = odd1 + odd2;
                return Base(
                    "Odd/Even Properties",
                    $"Is {odd1} + {odd2} odd or even?",
                    $"Odd + Odd = Odd or Even?",
                    "Two odd numbers added together",
                    "Even",
                    TextUtil.H("Odd + Odd = Even", "Even + Even = Even", "Odd + Even = Odd"),
                    TextUtil.S($"{odd1} + {odd2} = {sum}", $"{sum} is even"),
                    "Sum of two odds is always even",
                    TextUtil.Mistakes("Thinking odd+odd=odd")
                );
            }
        });

        // ------------------------------------------------------------
        // NEW MEDIUM TEMPLATES
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "M_SIMPLIFY_FRACTION", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int num = R(10, 50);
                int den = R(10, 50);
                int g = Gcd(num, den);
                return Base(
                    "Simplify Fraction",
                    $"Simplify {num}/{den}",
                    $"Reduce {num}/{den} to lowest terms",
                    "Find greatest common divisor",
                    Fraction(num/g, den/g),
                    TextUtil.H("Find GCD of numerator and denominator", "Divide both by GCD"),
                    TextUtil.S($"GCD({num},{den}) = {g}", $"{num}÷{g}={num/g}, {den}÷{g}={den/g}"),
                    $"Simplified: {Fraction(num/g, den/g)}",
                    TextUtil.Mistakes("Dividing only numerator or only denominator")
                );
            }
        });

        t.Add(new Template {
            id = "M_FRACTION_TO_DECIMAL", minDiff = QuestionDifficulty.Medium, weight = 3,
            build = () => {
                int den = R(2, 13);
                int num = R(1, den);
                decimal result = (decimal)num / den;
                return Base(
                    "Fraction to Decimal",
                    $"Convert {num}/{den} to decimal",
                    $"What is {num} divided by {den} as decimal?",
                    "Divide numerator by denominator",
                    Fmt2((double)result),
                    TextUtil.H("Divide numerator by denominator", "Use long division if needed"),
                    TextUtil.S($"{num} ÷ {den} = {Fmt2((double)result)}"),
                    $"{num}/{den} = {Fmt2((double)result)}",
                    TextUtil.Mistakes("Putting decimal point in wrong place")
                );
            }
        });

        t.Add(new Template {
            id = "M_DECIMAL_TO_FRACTION", minDiff = QuestionDifficulty.Medium, weight = 3,
            build = () => {
                decimal[] decimals = {0.25m, 0.5m, 0.75m, 0.2m, 0.4m, 0.6m, 0.8m, 0.125m};
                int idx = R(0, decimals.Length);
                decimal d = decimals[idx];
                string[] fractions = {"1/4", "1/2", "3/4", "1/5", "2/5", "3/5", "4/5", "1/8"};
                return Base(
                    "Decimal to Fraction",
                    $"Convert {d} to fraction",
                    $"What fraction equals {d}?",
                    "Recognize common decimal equivalents",
                    fractions[idx],
                    TextUtil.H("0.25 = 1/4", "0.5 = 1/2", "0.75 = 3/4", "0.2 = 1/5"),
                    TextUtil.S($"{d} = {fractions[idx]}"),
                    $"{d} = {fractions[idx]}",
                    TextUtil.Mistakes("Confusing 0.2 with 1/2")
                );
            }
        });

        t.Add(new Template {
            id = "M_PERCENT_INCREASE", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int original = R(50, 200);
                int increase = R(10, 51);
                int newVal = original + increase;
                int pct = (int)Math.Round(increase * 100.0 / original);
                return Base(
                    "Percent Increase",
                    $"From {original} to {newVal}, find % increase",
                    $"What percent increase from {original} to {newVal}?",
                    "Increase amount ÷ original × 100",
                    pct.ToString() + "%",
                    TextUtil.H("Increase = New - Original", "% = Increase ÷ Original × 100"),
                    TextUtil.S($"Increase = {newVal} - {original} = {increase}",
                               $"% = {increase} ÷ {original} × 100 = {pct}%"),
                    $"{pct}% increase",
                    TextUtil.Mistakes("Dividing by new value instead of original")
                );
            }
        });

        t.Add(new Template {
            id = "M_DIVISIBILITY_COMBINED", minDiff = QuestionDifficulty.Medium, weight = 3,
            build = () => {
                int num = R(100, 1000);
                int[] divisors = {2, 3, 4, 5, 6, 9, 10};
                int div1 = divisors[R(0, divisors.Length)];
                int div2 = divisors[R(0, divisors.Length)];
                while (div2 == div1) div2 = divisors[R(0, divisors.Length)];
                
                bool divBy1 = (div1 == 2 && num%2==0) || (div1 == 3 && (num%10+num/10%10+num/100)%3==0) 
                            || (div1 == 4 && (num%100)%4==0) || (div1 == 5 && num%5==0)
                            || (div1 == 6 && num%2==0 && ((num%10+num/10%10+num/100)%3==0))
                            || (div1 == 9 && ((num%10+num/10%10+num/100)%9==0))
                            || (div1 == 10 && num%10==0);
                bool divBy2 = (div2 == 2 && num%2==0) || (div2 == 3 && (num%10+num/10%10+num/100)%3==0) 
                            || (div2 == 4 && (num%100)%4==0) || (div2 == 5 && num%5==0)
                            || (div2 == 6 && num%2==0 && ((num%10+num/10%10+num/100)%3==0))
                            || (div2 == 9 && ((num%10+num/10%10+num/100)%9==0))
                            || (div2 == 10 && num%10==0);
                
                return Base(
                    "Divisibility Tests",
                    $"Is {num} divisible by {div1} and {div2}? (yes/no)",
                    $"Can {num} be divided by both {div1} and {div2}?",
                    "Apply divisibility rules for both numbers",
                    (divBy1 && divBy2) ? "yes" : "no",
                    TextUtil.H($"For {div1}: {GetDivRule(div1)}", $"For {div2}: {GetDivRule(div2)}"),
                    TextUtil.S($"Check {div1}: {divBy1}", $"Check {div2}: {divBy2}"),
                    $"Answer: {(divBy1 && divBy2 ? "yes" : "no")}",
                    TextUtil.Mistakes("Applying wrong divisibility rule")
                );
            }
        });

        t.Add(new Template {
            id = "M_FIND_PRIME", minDiff = QuestionDifficulty.Medium, weight = 3,
            build = () => {
                int[] primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37};
                int[] nonPrimes = {4, 6, 8, 9, 10, 12, 14, 15, 16, 18, 20, 21};
                int choice = R(0, 2);
                int num = choice == 0 ? primes[R(0, primes.Length)] : nonPrimes[R(0, nonPrimes.Length)];
                return Base(
                    "Prime Numbers",
                    $"Is {num} prime? (yes/no)",
                    $"Can {num} only be divided by 1 and itself?",
                    "Prime has exactly 2 factors",
                    (Array.IndexOf(primes, num) >= 0) ? "yes" : "no",
                    TextUtil.H("Check divisibility by 2,3,5,7", "Prime >1 with no factors except 1 and itself"),
                    TextUtil.S(IsPrimeSteps(num)),
                    $"{num} is {(Array.IndexOf(primes, num) >= 0 ? "prime" : "not prime")}",
                    TextUtil.Mistakes("1 is not prime", "Even numbers >2 are not prime")
                );
            }
        });

        t.Add(new Template {
            id = "M_AVERAGE_REVERSE", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int avg = R(20, 51);
                int count = R(3, 7);
                int total = avg * count;
                int[] known = new int[count-1];
                int knownSum = 0;
                for (int i = 0; i < known.Length; i++) {
                    known[i] = R(avg-10, avg+11);
                    knownSum += known[i];
                }
                int missing = total - knownSum;
                return Base(
                    "Find Missing for Average",
                    $"Average of {count} numbers is {avg}. First {count-1} are: {string.Join(", ", known)}. Find last number.",
                    $"Find the missing number to get average {avg}",
                    "Total = Average × Count",
                    missing.ToString(),
                    TextUtil.H("Find total needed", "Subtract known sum"),
                    TextUtil.S($"Total needed = {avg} × {count} = {total}",
                               $"Known sum = {string.Join("+", known)} = {knownSum}",
                               $"Missing = {total} - {knownSum} = {missing}"),
                    $"Missing number is {missing}",
                    TextUtil.Mistakes("Adding instead of subtracting", "Wrong multiplication")
                );
            }
        });

        t.Add(new Template {
            id = "M_RATIO_SIMPLIFY", minDiff = QuestionDifficulty.Medium, weight = 3,
            build = () => {
                int a = R(10, 51);
                int b = R(10, 51);
                int g = Gcd(a, b);
                return Base(
                    "Simplify Ratio",
                    $"Simplify ratio {a}:{b}",
                    $"Reduce {a}:{b} to simplest form",
                    "Divide both parts by their GCD",
                    $"{a/g}:{b/g}",
                    TextUtil.H("Find GCD of both numbers", "Divide each by GCD"),
                    TextUtil.S($"GCD({a},{b}) = {g}", $"{a}÷{g}={a/g}, {b}÷{g}={b/g}"),
                    $"Simplified: {a/g}:{b/g}",
                    TextUtil.Mistakes("Subtracting instead of dividing")
                );
            }
        });

        t.Add(new Template {
            id = "M_PERCENT_DECIMAL_CONVERT", minDiff = QuestionDifficulty.Medium, weight = 3,
            build = () => {
                int pct = R(5, 101);
                decimal dec = pct / 100m;
                return Base(
                    "Percent-Decimal Conversion",
                    $"Convert {pct}% to decimal",
                    $"Write {pct} percent as decimal",
                    "Percent means per hundred",
                    dec.ToString("0.##"),
                    TextUtil.H("Divide by 100", "Move decimal point 2 places left"),
                    TextUtil.S($"{pct}% = {pct} ÷ 100 = {dec}"),
                    $"{pct}% = {dec}",
                    TextUtil.Mistakes("Moving decimal wrong direction")
                );
            }
        });

        // ------------------------------------------------------------
        // NEW HARD TEMPLATES
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "H_AGE_PROBLEM", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int diff = R(5, 16);
                int ratioNum = R(2, 6);
                int ratioDen = R(ratioNum+1, ratioNum+4);
                // Current ages: A/B = ratioNum/ratioDen, B-A = diff
                // Solve: A/B = n/d, B-A = diff => A = n*x, B = d*x, (d-n)*x = diff
                int x = diff / (ratioDen - ratioNum);
                int ageA = ratioNum * x;
                int ageB = ratioDen * x;
                int years = R(5, 16);
                int futureRatioNum = R(1, 4);
                int futureRatioDen = R(futureRatioNum+1, futureRatioNum+4);
                // (A+y)/(B+y) = futureRatioNum/futureRatioDen
                // But let's make it simpler: find sum
                return Base(
                    "Age Problem",
                    $"A is {ageA} years, B is {ageB}. In {years} years, what will be their total age?",
                    $"Find combined age after {years} years",
                    "Each person ages same amount",
                    (ageA + ageB + 2*years).ToString(),
                    TextUtil.H("Add years to each", "Then sum"),
                    TextUtil.S($"A future: {ageA} + {years} = {ageA+years}",
                               $"B future: {ageB} + {years} = {ageB+years}",
                               $"Total: {ageA+years} + {ageB+years} = {ageA+ageB+2*years}"),
                    $"Total future age: {ageA+ageB+2*years}",
                    TextUtil.Mistakes("Adding years only once", "Wrong addition")
                );
            }
        });

        t.Add(new Template {
            id = "H_PARTNERSHIP", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int investA = R(1000, 5001);
                int investB = R(1000, 5001);
                int timeA = R(1, 5);
                int timeB = R(1, 5);
                int profit = R(2000, 10001);
                // Ratio = investA*timeA : investB*timeB
                int ratio1 = investA * timeA;
                int ratio2 = investB * timeB;
                int g = Gcd(ratio1, ratio2);
                ratio1 /= g; ratio2 /= g;
                int totalParts = ratio1 + ratio2;
                int shareA = profit * ratio1 / totalParts;
                int shareB = profit * ratio2 / totalParts;
                return Base(
                    "Partnership Profit",
                    $"A invests ₹{investA} for {timeA} months, B invests ₹{investB} for {timeB} months. Profit = ₹{profit}. Find A's share.",
                    $"How much profit does A get?",
                    "Profit sharing ratio = investment × time",
                    $"₹{shareA}",
                    TextUtil.H("Ratio = Investment × Time", "Share = (Ratio part / Total ratio) × Profit"),
                    TextUtil.S($"A's ratio = {investA}×{timeA} = {investA*timeA}",
                               $"B's ratio = {investB}×{timeB} = {investB*timeB}",
                               $"Simplified ratio: {ratio1}:{ratio2}",
                               $"A's share = ({ratio1}/{totalParts}) × {profit} = {shareA}"),
                    $"A gets ₹{shareA}",
                    TextUtil.Mistakes("Ignoring time factor", "Wrong ratio calculation")
                );
            }
        });

        t.Add(new Template {
            id = "H_TRAIN_SPEED", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int length = R(100, 301);
                int time = R(10, 31);
                // Speed in m/s
                double speedMs = (double)length / time;
                // Convert to km/h: × 3.6
                double speedKmh = speedMs * 3.6;
                return Base(
                    "Train Speed",
                    $"A train {length}m long passes a pole in {time} seconds. Speed in km/h?",
                    $"Find speed of train",
                    "Speed = Distance/Time, convert units",
                    Fmt2(speedKmh),
                    TextUtil.H("Distance = train length", "Convert m/s to km/h: × 3.6"),
                    TextUtil.S($"Speed (m/s) = {length}m / {time}s = {Fmt2(speedMs)} m/s",
                               $"Speed (km/h) = {Fmt2(speedMs)} × 3.6 = {Fmt2(speedKmh)}"),
                    $"Speed = {Fmt2(speedKmh)} km/h",
                    TextUtil.Mistakes("Not converting units", "Wrong distance")
                );
            }
        });

        t.Add(new Template {
            id = "H_MIXTURE_REPLACEMENT", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int total = R(20, 51);
                int initialPct = R(20, 51);
                int removed = R(5, 16);
                int waterAdded = removed;
                // After removal: remaining = total - removed
                // Milk left = (initialPct% of (total-removed))
                // Then add water: milk amount same, total back to original
                double milkLeft = (total - removed) * (initialPct / 100.0);
                double finalPct = (milkLeft / total) * 100;
                return Base(
                    "Mixture Replacement",
                    $"{total}L mixture has {initialPct}% milk. {removed}L removed, replaced with water. New milk %?",
                    $"Find milk percentage after replacement",
                    "Some milk removed, water added",
                    Fmt2(finalPct),
                    TextUtil.H("Find milk remaining after removal", "Total volume stays same"),
                    TextUtil.S($"Initial milk = {initialPct}% of {total} = {total*initialPct/100}L",
                               $"After removing {removed}L, milk left = {initialPct}% of {total-removed} = {Fmt2(milkLeft)}L",
                               $"New % = ({Fmt2(milkLeft)} / {total}) × 100 = {Fmt2(finalPct)}%"),
                    $"Final milk percentage = {Fmt2(finalPct)}%",
                    TextUtil.Mistakes("Subtracting percentages", "Wrong milk calculation")
                );
            }
        });

        t.Add(new Template {
            id = "H_CLOCK_ANGLES", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int hour = R(1, 13);
                int minute = 0;
                // Angle formula: |30H - 5.5M|
                double angle = Math.Abs(30 * hour - 5.5 * minute);
                if (angle > 180) angle = 360 - angle;
                return Base(
                    "Clock Angles",
                    $"Angle between hands at {hour}:00?",
                    $"Find angle between hour and minute hands",
                    "Hour hand moves 0.5° per minute",
                    angle.ToString("0°"),
                    TextUtil.H("Hour hand: 30° per hour + 0.5° per minute", "Minute hand: 6° per minute"),
                    TextUtil.S($"At {hour}:00, hour at {hour*30}°, minute at 0°",
                               $"Difference = {hour*30}°",
                               $"Smaller angle = {angle}°"),
                    $"Angle = {angle}°",
                    TextUtil.Mistakes("Using 360° instead of smaller angle", "Wrong hour hand position")
                );
            }
        });

        t.Add(new Template {
            id = "H_WORK_EFFICIENCY", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int aDays = R(6, 16);
                int bDays = R(6, 16);
                int togetherDays = (aDays * bDays) / (aDays + bDays);
                // Make it integer friendly
                aDays = togetherDays * R(2, 4);
                bDays = togetherDays * R(2, 4);
                while (Gcd(aDays, bDays) != togetherDays) {
                    aDays++; bDays++;
                }
                return Base(
                    "Work Efficiency",
                    $"A takes {aDays} days, B takes {bDays} days. A works twice as efficiently after some days... Actually, find time if both work together.",
                    $"Time when working together",
                    "Combined work rate",
                    togetherDays.ToString() + " days",
                    TextUtil.H("A's rate = 1/A days", "B's rate = 1/B days", "Together rate = 1/A + 1/B"),
                    TextUtil.S($"Together rate = 1/{aDays} + 1/{bDays} = {Fraction(aDays+bDays, aDays*bDays)}",
                               $"Time = 1 / rate = {Fraction(aDays*bDays, aDays+bDays)} days = {togetherDays} days"),
                    $"Together: {togetherDays} days",
                    TextUtil.Mistakes("Adding days directly", "Wrong rate calculation")
                );
            }
        });

        t.Add(new Template {
            id = "H_NUMBER_SYSTEM_CONVERSION", minDiff = QuestionDifficulty.Hard, weight = 3,
            build = () => {
                int dec = R(10, 101);
                string binary = Convert.ToString(dec, 2);
                return Base(
                    "Number System",
                    $"Convert {dec} to binary",
                    $"Write {dec} in binary (base 2)",
                    "Repeated division by 2",
                    binary,
                    TextUtil.H("Divide by 2, record remainders", "Read remainders backwards"),
                    TextUtil.S(GetBinarySteps(dec)),
                    $"{dec} = {binary} in binary",
                    TextUtil.Mistakes("Reading remainders forwards", "Wrong division")
                );
            }
        });

        t.Add(new Template {
            id = "H_SERIES_SUM", minDiff = QuestionDifficulty.Hard, weight = 4,
            build = () => {
                int n = R(5, 16);
                int sum = n * (n + 1) / 2;
                return Base(
                    "Series Sum",
                    $"Sum of first {n} natural numbers",
                    $"1 + 2 + 3 + ... + {n} = ?",
                    "Use formula n(n+1)/2",
                    sum.ToString(),
                    TextUtil.H("Formula: n(n+1)/2", "Pair first+last, second+second-last, etc."),
                    TextUtil.S($"Sum = {n}×{n+1}÷2 = {sum}"),
                    $"Sum = {sum}",
                    TextUtil.Mistakes("Using n² instead of n(n+1)/2")
                );
            }
        });

        t.Add(new Template {
            id = "H_PERCENTAGE_CHAIN", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int original = R(200, 801);
                int inc1 = R(10, 31);
                int dec1 = R(5, 26);
                // Increase then decrease
                double afterInc = original * (1 + inc1/100.0);
                double final = afterInc * (1 - dec1/100.0);
                double netChange = ((final - original) / original) * 100;
                return Base(
                    "Percentage Chain",
                    $"Number {original} increased by {inc1}%, then decreased by {dec1}%. Net % change?",
                    $"Find overall percentage change",
                    "Apply changes sequentially",
                    Fmt2(netChange) + "%",
                    TextUtil.H("First multiply by (1+inc/100)", "Then multiply by (1-dec/100)", "Compare to original"),
                    TextUtil.S($"After {inc1}% increase: {original} × 1.{inc1} = {Fmt2(afterInc)}",
                               $"After {dec1}% decrease: {Fmt2(afterInc)} × 0.{100-dec1} = {Fmt2(final)}",
                               $"Net change = ({Fmt2(final)} - {original})/{original} × 100 = {Fmt2(netChange)}%"),
                    $"Net change = {Fmt2(netChange)}%",
                    TextUtil.Mistakes("Adding percentages", "Wrong order of operations")
                );
            }
        });

        // ------------------------------------------------------------
        // NEW ADVANCED TEMPLATES
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "A_TIME_WORK_ALTERNATE", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int aDays = R(4, 10);
                int bDays = R(6, 15);
                int cDays = R(8, 20);
                // A and B start, C joins later, etc. Let's do simpler: A works for 2 days, B for 3 days
                int totalWork = Lcm(Lcm(aDays, bDays), cDays);
                int aRate = totalWork / aDays;
                int bRate = totalWork / bDays;
                int cRate = totalWork / cDays;
                int workDone = 2*aRate + 3*bRate + 1*cRate;
                int days = (int)Math.Ceiling(totalWork / (double)(aRate + bRate + cRate));
                return Base(
                    "Alternate Working",
                    $"A can do work in {aDays} days, B in {bDays}, C in {cDays}. All work together. Days needed?",
                    $"Time when all three work together",
                    "Add their work rates",
                    days.ToString() + " days",
                    TextUtil.H("Find LCM for total work", "Calculate individual rates", "Add rates"),
                    TextUtil.S($"Total work = LCM({aDays},{bDays},{cDays}) = {totalWork} units",
                               $"A's rate = {totalWork}/{aDays} = {aRate} per day",
                               $"B's rate = {totalWork}/{bDays} = {bRate} per day",
                               $"C's rate = {totalWork}/{cDays} = {cRate} per day",
                               $"Together rate = {aRate}+{bRate}+{cRate} = {aRate+bRate+cRate}",
                               $"Days = {totalWork} / {aRate+bRate+cRate} ≈ {days}"),
                    $"Approximately {days} days",
                    TextUtil.Mistakes("Wrong LCM", "Rate calculation error")
                );
            }
        });

        t.Add(new Template {
            id = "A_PIPES_CISTERN_LEAK", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int fill = R(6, 16);
                int leak = R(10, 31);
                // Net rate = 1/fill - 1/leak
                int lcm = Lcm(fill, leak);
                int netNum = lcm/leak - lcm/fill; // positive
                int time = lcm / netNum;
                return Base(
                    "Pipes with Leak",
                    $"Pipe fills in {fill} hours. Leak empties full in {leak} hours. Time to fill with both?",
                    $"Net time with filling and leaking",
                    "Subtract leak rate from fill rate",
                    time.ToString() + " hours",
                    TextUtil.H("Fill rate = 1/fill", "Leak rate = 1/leak", "Net = fill - leak"),
                    TextUtil.S($"Net rate = 1/{fill} - 1/{leak} = {Fraction(leak-fill, fill*leak)}",
                               $"Time = 1 / rate = {Fraction(fill*leak, leak-fill)} = {time} hours"),
                    $"Time = {time} hours",
                    TextUtil.Mistakes("Adding rates instead of subtracting", "Wrong LCM")
                );
            }
        });

        t.Add(new Template {
            id = "A_COMPOUND_INTEREST_HALF_YEARLY", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int P = R(1000, 5001);
                int r = R(10, 21);
                int t = R(2, 5);
                // Half-yearly: rate = r/2, periods = 2t
                double ratePerPeriod = r / 200.0;
                int periods = 2 * t;
                double A = P * Math.Pow(1 + ratePerPeriod, periods);
                int amount = (int)Math.Round(A);
                int CI = amount - P;
                return Base(
                    "Compound Interest Half-Yearly",
                    $"P={P}, R={r}% p.a., T={t} years, compounded half-yearly. Find CI.",
                    $"Compound interest with half-yearly compounding",
                    "Half-yearly: rate halved, periods doubled",
                    CI.ToString(),
                    TextUtil.H("Half-yearly: n=2", "Rate per period = R/2", "Periods = 2T"),
                    TextUtil.S($"Rate per half-year = {r}/2 = {r/2}%",
                               $"Periods = 2×{t} = {periods}",
                               $"Amount = {P}×(1+{r/200.0})^{periods} ≈ {amount}",
                               $"CI = {amount} - {P} = {CI}"),
                    $"Compound Interest ≈ {CI}",
                    TextUtil.Mistakes("Using yearly compounding", "Wrong period count")
                );
            }
        });

        t.Add(new Template {
            id = "A_ALLIGATION_MIXTURE", minDiff = QuestionDifficulty.Advanced, weight = 5,
            build = () => {
                int price1 = R(20, 51);
                int price2 = R(60, 101);
                int meanPrice = R(price1+5, price2-5);
                // Alligation rule: (mean-cheaper):(dearer-mean) = quantity2:quantity1
                int diff1 = meanPrice - price1;
                int diff2 = price2 - meanPrice;
                int g = Gcd(diff1, diff2);
                diff1 /= g; diff2 /= g;
                return Base(
                    "Alligation Mixture",
                    $"Two items cost ₹{price1}/kg and ₹{price2}/kg. Mixed to get ₹{meanPrice}/kg. Ratio?",
                    $"Find mixing ratio",
                    "Alligation rule: (mean-cheaper):(dearer-mean)",
                    $"{diff2}:{diff1}",
                    TextUtil.H("Alligation: (Mean - Cheaper) : (Dearer - Mean)"),
                    TextUtil.S($"Cheaper: {price1}, Dearer: {price2}, Mean: {meanPrice}",
                               $"Ratio = ({meanPrice}-{price1}):({price2}-{meanPrice}) = {diff1}:{diff2}",
                               $"Invert for actual mixing: {diff2}:{diff1}"),
                    $"Mix in ratio {diff2}:{diff1}",
                    TextUtil.Mistakes("Wrong subtraction order", "Not inverting ratio")
                );
            }
        });

        t.Add(new Template {
            id = "A_PROGRESSION_SUM", minDiff = QuestionDifficulty.Advanced, weight = 4,
            build = () => {
                int a = R(2, 11);
                int d = R(2, 11);
                int n = R(5, 16);
                int last = a + (n-1)*d;
                int sum = n * (a + last) / 2;
                return Base(
                    "Arithmetic Progression",
                    $"Sum of AP: first term={a}, common difference={d}, {n} terms",
                    $"Find sum of the arithmetic progression",
                    "Sum = n/2 × (first + last)",
                    sum.ToString(),
                    TextUtil.H("Last term = a + (n-1)d", "Sum = n/2 × (first + last)"),
                    TextUtil.S($"Last term = {a} + ({n-1})×{d} = {last}",
                               $"Sum = {n}/2 × ({a} + {last}) = {sum}"),
                    $"Sum = {sum}",
                    TextUtil.Mistakes("Using n² formula", "Wrong last term")
                );
            }
        });

        return t;
    }

    // Helper methods for template steps
    private static string GetDivRule(int n)
    {
        switch(n)
        {
            case 2: return "Last digit even";
            case 3: return "Sum of digits divisible by 3";
            case 4: return "Last 2 digits divisible by 4";
            case 5: return "Ends with 0 or 5";
            case 6: return "Divisible by 2 and 3";
            case 9: return "Sum of digits divisible by 9";
            case 10: return "Ends with 0";
            default: return "Check division";
        }
    }

    private static string[] IsPrimeSteps(int n)
    {
        var steps = new List<string>();
        steps.Add($"Check if {n} > 1");
        if (n <= 1) return new[]{"1 is not prime"};
        
        steps.Add($"Check divisibility by 2: {n%2==0}");
        if (n%2==0 && n>2) return new[]{"Even number >2 not prime"};
        
        steps.Add($"Check divisibility by 3: sum digits = {n.ToString().Sum(c=>c-'0')}, divisible? {(n.ToString().Sum(c=>c-'0')%3==0)}");
        if (n%3==0 && n>3) return new[]{"Divisible by 3, not prime"};
        
        steps.Add($"Check divisibility by 5: ends with {n%10}");
        if (n%5==0 && n>5) return new[]{"Ends with 0 or 5, not prime"};
        
        steps.Add($"Check up to √{n} ≈ {Math.Sqrt(n):0}");
        steps.Add($"{n} is prime");
        return steps.ToArray();
    }

    private static string[] GetBinarySteps(int n)
    {
        var steps = new List<string>();
        int temp = n;
        var remainders = new List<int>();
        while (temp > 0)
        {
            steps.Add($"{temp} ÷ 2 = {temp/2} remainder {temp%2}");
            remainders.Add(temp % 2);
            temp /= 2;
        }
        remainders.Reverse();
        steps.Add($"Remainders read backwards: {string.Join("", remainders)}");
        return steps.ToArray();
    }
}

// TextUtil helper (if not already defined)
public static class TextUtil
{
    public static string[] H(params string[] hints) => hints;
    public static string[] S(params string[] steps) => steps;
    public static string[] Mistakes(params string[] mistakes) => mistakes;
}