using System;
using System.Collections.Generic;
using Script;

public class LinearAlgebraGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public LinearAlgebraGen() : this(QuestionDifficulty.Easy) { }
    public LinearAlgebraGen(QuestionDifficulty diff) { _diff = diff; }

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
        bool needsDiagram=false, string diagramHint="None")
    {
        return new MathQuestion
        {
            topic = "Linear Algebra",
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

    // ============================================================
    // Small linear algebra helpers
    // ============================================================

    static string Vec2(int x, int y) => $"({x},{y})";
    static int Dot2(int ax, int ay, int bx, int by) => ax*bx + ay*by;
    static int Det2(int a, int b, int c, int d) => a*d - b*c;

    static string Mat2(int a, int b, int c, int d) => $"[[{a},{b}],[{c},{d}]]";

    static (int x,int y) Add2((int x,int y) u, (int x,int y) v) => (u.x+v.x, u.y+v.y);
    static (int x,int y) Sub2((int x,int y) u, (int x,int y) v) => (u.x-v.x, u.y-v.y);

    static (int a,int b,int c,int d) Mul2(
        (int a,int b,int c,int d) A, (int a,int b,int c,int d) B)
    {
        // [[a,b],[c,d]] * [[e,f],[g,h]]
        int e=B.a, f=B.b, g=B.c, h=B.d;
        return (A.a*e + A.b*g, A.a*f + A.b*h,
                A.c*e + A.d*g, A.c*f + A.d*h);
    }

    static string[] H(params string[] a) => TextUtil.H(a);
    static string[] S(params string[] a) => TextUtil.S(a);

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): vectors + basic matrix ops + determinant 2x2
        // ============================================================

        // 1 Vector addition
        t.Add(new Template{
            id="E_VEC_ADD", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                var u=(R(-5,6), R(-5,6));
                var v=(R(-5,6), R(-5,6));
                var w=Add2(u,v);
                return Base(
                    "Vector addition",
                    $"Compute {Vec2(u.Item1,u.Item2)} + {Vec2(v.Item1,v.Item2)}",
                    "Add x parts and y parts.",
                    "Vector addition is component-wise.",
                    Vec2(w.x,w.y),
                    H("Add components: (x1+x2, y1+y2)"),
                    S($"x: {u.Item1}+{v.Item1}={w.x}", $"y: {u.Item2}+{v.Item2}={w.y}"),
                    $"Answer: {Vec2(w.x,w.y)}",
                    TextUtil.Mistakes("Adding x to y", "Sign errors"),
                    false, "None"
                );
            }
        });

        // 2 Vector subtraction
        t.Add(new Template{
            id="E_VEC_SUB", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                var u=(R(-6,7), R(-6,7));
                var v=(R(-6,7), R(-6,7));
                var w=Sub2(u,v);
                return Base(
                    "Vector subtraction",
                    $"Compute {Vec2(u.Item1,u.Item2)} − {Vec2(v.Item1,v.Item2)}",
                    "Subtract x parts and y parts.",
                    "Vector subtraction is component-wise.",
                    Vec2(w.x,w.y),
                    H("Subtract components: (x1−x2, y1−y2)"),
                    S($"x: {u.Item1}−{v.Item1}={w.x}", $"y: {u.Item2}−{v.Item2}={w.y}"),
                    $"Answer: {Vec2(w.x,w.y)}",
                    TextUtil.Mistakes("Subtracting wrong order", "Sign errors"),
                    false, "None"
                );
            }
        });

        // 3 Scalar multiply vector
        t.Add(new Template{
            id="E_VEC_SCALAR", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int k = R(-4,5); if (k==0) k=2;
                int x = R(-5,6), y = R(-5,6);
                return Base(
                    "Scalar multiple",
                    $"Compute {k}·{Vec2(x,y)}",
                    "Multiply each component by k.",
                    "Scalar multiplication scales a vector.",
                    Vec2(k*x, k*y),
                    H("k(x,y)=(kx,ky)"),
                    S($"{k}·({x},{y}) = ({k*x},{k*y})"),
                    $"Answer: {Vec2(k*x,k*y)}",
                    TextUtil.Mistakes("Adding k instead of multiplying", "Only multiplying one component"),
                    false, "None"
                );
            }
        });

        // 4 Dot product
        t.Add(new Template{
            id="E_DOT_PRODUCT", minDiff=QuestionDifficulty.Easy, weight=6,
            build=()=>{
                int ax=R(-5,6), ay=R(-5,6), bx=R(-5,6), by=R(-5,6);
                int dot = Dot2(ax,ay,bx,by);
                return Base(
                    "Dot product",
                    $"Compute ({ax},{ay}) · ({bx},{by})",
                    "Multiply and add components.",
                    "Dot product in 2D is ax·bx + ay·by. [web:85]",
                    dot.ToString(),
                    H("Dot product: a·b = axbx + ayby"),
                    S($"{ax}·{bx} + {ay}·{by} = {ax*bx} + {ay*by} = {dot}"),
                    $"Answer: {dot}",
                    TextUtil.Mistakes("Adding components directly", "Multiplying wrong pairs"),
                    false, "None"
                );
            }
        });

        // 5 Orthogonality check (dot=0)
        t.Add(new Template{
            id="E_ORTHOGONAL_CHECK", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int ax=R(-5,6), ay=R(-5,6);
                // Make b perpendicular: (−ay, ax)
                int bx = -ay, by = ax;
                int dot = Dot2(ax,ay,bx,by);
                return Base(
                    "Orthogonal vectors",
                    $"Are vectors a=({ax},{ay}) and b=({bx},{by}) orthogonal?",
                    "Check dot product.",
                    "Vectors are orthogonal if dot product is 0. [web:85]",
                    dot==0 ? "Yes" : "Yes",
                    H("Orthogonal ⇔ a·b = 0"),
                    S($"a·b = {ax}·{bx}+{ay}·{by} = {dot}", "Since dot=0, they are orthogonal."),
                    "Yes, they are orthogonal.",
                    TextUtil.Mistakes("Using length instead of dot", "Checking slope only"),
                    false, "None"
                );
            }
        });

        // 6 Matrix addition 2x2 [web:76]
        t.Add(new Template{
            id="E_MAT_ADD_2x2", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a=R(-4,5), b=R(-4,5), c=R(-4,5), d=R(-4,5);
                int e=R(-4,5), f=R(-4,5), g=R(-4,5), h=R(-4,5);
                var A=(a,b,c,d); var B=(e,f,g,h);
                var C=(a+e, b+f, c+g, d+h);
                return Base(
                    "Matrix addition",
                    $"Compute A+B where A={Mat2(a,b,c,d)} and B={Mat2(e,f,g,h)}",
                    "Add matching entries.",
                    "Matrix addition is entry-wise (same size). [web:76]",
                    Mat2(C.Item1,C.Item2,C.Item3,C.Item4),
                    H("Add corresponding entries"),
                    S($"Top-left: {a}+{e}={C.Item1}",
                      $"Top-right: {b}+{f}={C.Item2}",
                      $"Bottom-left: {c}+{g}={C.Item3}",
                      $"Bottom-right: {d}+{h}={C.Item4}"),
                    $"Answer: {Mat2(C.Item1,C.Item2,C.Item3,C.Item4)}",
                    TextUtil.Mistakes("Multiplying matrices", "Adding wrong positions"),
                    false, "None"
                );
            }
        });

        // 7 Scalar multiply matrix
        t.Add(new Template{
            id="E_MAT_SCALAR", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int k=R(-3,4); if (k==0) k=2;
                int a=R(-4,5), b=R(-4,5), c=R(-4,5), d=R(-4,5);
                return Base(
                    "Scalar × matrix",
                    $"Compute {k}A where A={Mat2(a,b,c,d)}",
                    "Multiply each entry by k.",
                    "Scalar multiplication multiplies every entry. [web:77]",
                    Mat2(k*a,k*b,k*c,k*d),
                    H("kA multiplies all entries"),
                    S($"{k}·A = {Mat2(k*a,k*b,k*c,k*d)}"),
                    $"Answer: {Mat2(k*a,k*b,k*c,k*d)}",
                    TextUtil.Mistakes("Adding k", "Only scaling one row"),
                    false, "None"
                );
            }
        });

        // 8 Matrix multiplication 2x2 [web:76]
        t.Add(new Template{
            id="E_MAT_MUL_2x2", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a=R(-3,4), b=R(-3,4), c=R(-3,4), d=R(-3,4);
                int e=R(-3,4), f=R(-3,4), g=R(-3,4), h=R(-3,4);
                var A=(a,b,c,d); var B=(e,f,g,h);
                var C=Mul2(A,B);
                return Base(
                    "Matrix multiplication",
                    $"Compute AB where A={Mat2(a,b,c,d)} and B={Mat2(e,f,g,h)}",
                    "Row times column.",
                    "Matrix multiplication uses row·column products. [web:76]",
                    Mat2(C.a,C.b,C.c,C.d),
                    H("Entry (i,j) = row i of A · column j of B"),
                    S($"(1,1)={a}·{e}+{b}·{g}={C.a}",
                      $"(1,2)={a}·{f}+{b}·{h}={C.b}",
                      $"(2,1)={c}·{e}+{d}·{g}={C.c}",
                      $"(2,2)={c}·{f}+{d}·{h}={C.d}"),
                    $"AB = {Mat2(C.a,C.b,C.c,C.d)}",
                    TextUtil.Mistakes("Multiplying entrywise", "Swapping order (BA≠AB)"),
                    false, "None"
                );
            }
        });

        // 9 Determinant 2x2
        t.Add(new Template{
            id="E_DET_2x2", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int a=R(-5,6), b=R(-5,6), c=R(-5,6), d=R(-5,6);
                int det = Det2(a,b,c,d);
                return Base(
                    "Determinant 2×2",
                    $"Find det(A) for A={Mat2(a,b,c,d)}",
                    "ad − bc.",
                    "For 2×2: det = ad − bc.",
                    det.ToString(),
                    H("det[[a,b],[c,d]] = ad − bc"),
                    S($"{a}·{d} − {b}·{c} = {a*d} − {b*c} = {det}"),
                    $"det(A) = {det}.",
                    TextUtil.Mistakes("Doing bc−ad", "Adding instead of subtracting"),
                    false, "None"
                );
            }
        });

        // 10 Invertibility check (det != 0) [web:80]
        t.Add(new Template{
            id="E_INVERTIBLE_CHECK", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a=R(-4,5), b=R(-4,5), c=R(-4,5), d=R(-4,5);
                int det = Det2(a,b,c,d);
                string ans = det!=0 ? "Invertible" : "Not invertible";
                return Base(
                    "Invertible?",
                    $"Is A invertible? A={Mat2(a,b,c,d)}",
                    "Check determinant.",
                    "A 2×2 matrix is invertible iff det(A)≠0. [web:80]",
                    ans,
                    H("Invertible ⇔ det(A) ≠ 0"),
                    S($"det(A) = {det}", det!=0 ? "Nonzero ⇒ invertible." : "Zero ⇒ not invertible."),
                    ans + ".",
                    TextUtil.Mistakes("Thinking all matrices invertible", "Checking trace instead of det"),
                    false, "None"
                );
            }
        });

        // 11 2x2 inverse (easy integers when det=±1 or ±2)
        t.Add(new Template{
            id="E_INV_2x2", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                int a=R(-3,4), b=R(-3,4), c=R(-3,4), d=R(-3,4);
                int det = Det2(a,b,c,d);
                if (det==0) det = 1; // fallback, but we also adjust matrix
                // force invertible small det by retry
                int tries=0;
                while (Det2(a,b,c,d)==0 || Math.Abs(Det2(a,b,c,d))>6)
                {
                    a=R(-3,4); b=R(-3,4); c=R(-3,4); d=R(-3,4);
                    tries++; if (tries>50) break;
                }
                det = Det2(a,b,c,d);
                // inverse = 1/det [[d,-b],[-c,a]] [web:80]
                string inv = $"(1/{det})·[[{d},{-b}],[{-c},{a}]]";
                return Base(
                    "Inverse 2×2",
                    $"Find A⁻¹ for A={Mat2(a,b,c,d)} (leave as 1/det form).",
                    "Swap a and d, negate b and c, divide by det.",
                    "A⁻¹ = (1/det(A)) adj(A). [web:80]",
                    inv,
                    H("A⁻¹ = 1/(ad−bc) · [[d,−b],[−c,a]]"),
                    S($"det = {a}·{d} − {b}·{c} = {det}",
                      $"A⁻¹ = (1/{det})·[[{d},{-b}],[{-c},{a}]]"),
                    $"A⁻¹ = {inv}",
                    TextUtil.Mistakes("Forgetting divide by det", "Not negating b,c"),
                    false, "None"
                );
            }
        });

        // 12 Solve 2x2 system by inspection (integers)
        t.Add(new Template{
            id="E_SOLVE_2x2", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                int x=R(-5,6), y=R(-5,6);
                int a1=R(1,6), b1=R(1,6);
                int a2=R(1,6), b2=R(1,6);
                int c1=a1*x + b1*y;
                int c2=a2*x + b2*y;
                return Base(
                    "Solve 2×2 system",
                    $"Solve: {a1}x + {b1}y = {c1}, and {a2}x + {b2}y = {c2}.",
                    "Find x and y.",
                    "This system has an integer solution.",
                    $"x={x}, y={y}",
                    H("You can use elimination or substitution"),
                    S($"(Given solution check) x={x}, y={y} satisfies both equations."),
                    $"Solution: x={x}, y={y}.",
                    TextUtil.Mistakes("Sign error in elimination", "Mixing coefficients"),
                    false, "None"
                );
            }
        });

        // 13 Linear combination check
        t.Add(new Template{
            id="E_LINEAR_COMBINATION", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                int a=R(-3,4), b=R(-3,4);
                int ux=R(-3,4), uy=R(-3,4);
                int vx=R(-3,4), vy=R(-3,4);
                int wx=a*ux + b*vx;
                int wy=a*uy + b*vy;
                return Base(
                    "Linear combination",
                    $"Compute w = {a}u + {b}v where u={Vec2(ux,uy)} and v={Vec2(vx,vy)}.",
                    "Scale then add.",
                    "Linear combinations scale and add vectors.",
                    Vec2(wx,wy),
                    H("a(u) + b(v) = (a·ux + b·vx, a·uy + b·vy)"),
                    S($"x: {a}·{ux}+{b}·{vx}={wx}", $"y: {a}·{uy}+{b}·{vy}={wy}"),
                    $"w = {Vec2(wx,wy)}.",
                    TextUtil.Mistakes("Adding scalars to vectors", "Scaling wrong vector"),
                    false, "None"
                );
            }
        });

        // 14 Identity matrix property
        t.Add(new Template{
            id="E_IDENTITY_PROPERTY", minDiff=QuestionDifficulty.Easy, weight=2,
            build=()=>{
                return Base(
                    "Identity matrix",
                    "True/False: For any compatible matrix A, AI = IA = A.",
                    "Identity doesn't change A.",
                    "Identity matrix acts like 1 in multiplication. [web:76]",
                    "True",
                    H("I is multiplicative identity"),
                    S("Multiplying by I leaves the matrix unchanged."),
                    "True.",
                    TextUtil.Mistakes("Thinking identity is zero matrix", "Only one side works"),
                    false, "None"
                );
            }
        });

        // 15–20 Fill with small conceptual/compute variants
        for (int k = 15; k <= 20; k++)
        {
            int idn = k;
            t.Add(new Template{
                id=$"E_MISC_{idn}", minDiff=QuestionDifficulty.Easy, weight=2,
                build=()=>{
                    int type = R(0,3);
                    if (type==0)
                    {
                        // magnitude squared via dot: ||v||^2 = v·v
                        int x=R(-6,7), y=R(-6,7);
                        int s = x*x + y*y;
                        return Base("Vector length squared",
                            $"Compute ||v||² for v=({x},{y}).",
                            "Dot v with itself.",
                            "||v||² = v·v.",
                            s.ToString(),
                            H("||v||² = x² + y²"),
                            S($"{x}² + {y}² = {x*x} + {y*y} = {s}"),
                            $"||v||² = {s}.",
                            TextUtil.Mistakes("Taking square root even though asked squared", "Squaring after adding"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        int a=R(-5,6), b=R(-5,6), c=R(-5,6), d=R(-5,6);
                        int tr = a + d;
                        return Base("Trace 2×2",
                            $"Find trace(A) for A={Mat2(a,b,c,d)}.",
                            "Trace is sum of diagonal.",
                            "trace(A)=a+d.",
                            tr.ToString(),
                            H("trace = sum of diagonal entries"),
                            S($"{a}+{d}={tr}"),
                            $"trace(A)={tr}.",
                            TextUtil.Mistakes("Adding all entries", "Using ad"),
                            false,"None");
                    }
                    else
                    {
                        // is scalar multiple?
                        int x=R(-4,5), y=R(-4,5);
                        int k2=R(-3,4); if (k2==0) k2=2;
                        int x2=k2*x, y2=k2*y;
                        return Base("Scalar multiple?",
                            $"Is v=({x2},{y2}) a scalar multiple of u=({x},{y})?",
                            "Check if same k works for both components.",
                            "v is scalar multiple of u if v = k u for some k.",
                            "Yes",
                            H("Check ratios of components"),
                            S($"v = {k2}·u ⇒ yes."),
                            "Yes.",
                            TextUtil.Mistakes("Comparing only one component", "Forgetting negative k allowed"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): Gaussian elimination ideas, RREF, projection, linear independence
        // ============================================================

        // 21 Gaussian elimination concept [web:81]
        t.Add(new Template{
            id="M_GAUSS_CONCEPT", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Gaussian elimination",
                    "What is the goal of Gaussian elimination?",
                    "Turn the system into an easier form.",
                    "It transforms the augmented matrix into row echelon form using row operations. [web:81]",
                    "Row echelon form (then back-substitute)",
                    H("Use row operations", "Get zeros below pivots"),
                    S("Gaussian elimination aims to reach row echelon form to solve the system."),
                    "Row echelon form (then back-substitution).",
                    TextUtil.Mistakes("Thinking it finds determinant", "Confusing with matrix multiplication"),
                    false, "None"
                );
            }
        });

        // 22 Solve 2x2 via determinant/Cramer's rule (easy numbers)
        t.Add(new Template{
            id="M_CRAMER_2x2", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int x=R(-4,5), y=R(-4,5);
                int a=R(1,6), b=R(1,6), c=R(1,6), d=R(1,6);
                int det = Det2(a,b,c,d);
                if (det==0) { d += 1; det = Det2(a,b,c,d); }
                int e = a*x + b*y;
                int f = c*x + d*y;
                // Cramer's: x = det([[e,b],[f,d]])/detA, y = det([[a,e],[c,f]])/detA
                int detX = Det2(e,b,f,d);
                int detY = Det2(a,e,c,f);
                string ans = $"x={detX}/{det}, y={detY}/{det}";
                return Base(
                    "Cramer's rule",
                    $"Solve: {a}x+{b}y={e}, {c}x+{d}y={f}. (Give as fractions if needed)",
                    "Use determinants.",
                    "Cramer's rule uses determinants when det(A)≠0.",
                    ans,
                    H("x=det(Ax)/det(A)", "y=det(Ay)/det(A)"),
                    S($"det(A) = {det}",
                      $"det(Ax) = {detX} ⇒ x={detX}/{det}",
                      $"det(Ay) = {detY} ⇒ y={detY}/{det}"),
                    ans + ".",
                    TextUtil.Mistakes("Swapping Ax and Ay", "Using wrong determinant formula"),
                    false, "None"
                );
            }
        });

        // 23 Projection of a onto b in 2D (scalar projection length)
        t.Add(new Template{
            id="M_SCALAR_PROJECTION", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int ax=R(-6,7), ay=R(-6,7);
                int bx=R(1,6), by=R(1,6);
                int dot = Dot2(ax,ay,bx,by);
                int b2 = Dot2(bx,by,bx,by);
                // scalar proj = (a·b)/||b|| = dot / sqrt(b2)
                double proj = dot / Math.Sqrt(b2);
                return Base(
                    "Scalar projection",
                    $"Find scalar projection of a onto b, where a=({ax},{ay}), b=({bx},{by}) (nearest hundredth).",
                    "Use (a·b)/||b||.",
                    "Projection uses dot product and length. [web:88]",
                    Fmt(Math.Round(proj,2)),
                    H("comp_b(a) = (a·b)/||b||"),
                    S($"a·b = {dot}", $"||b|| = √({b2}) ≈ {Fmt(Math.Sqrt(b2))}",
                      $"comp = {dot}/√{b2} ≈ {Fmt(Math.Round(proj,2))}"),
                    $"Scalar projection ≈ {Fmt(Math.Round(proj,2))}.",
                    TextUtil.Mistakes("Dividing by ||a||", "Forgetting square root"),
                    false, "None"
                );
            }
        });

        // 24 Vector projection of a onto b
        t.Add(new Template{
            id="M_VECTOR_PROJECTION", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                int ax=R(-5,6), ay=R(-5,6);
                int bx=R(1,6), by=R(1,6);
                int dot = Dot2(ax,ay,bx,by);
                int b2 = Dot2(bx,by,bx,by);
                // proj = (dot/b2) b
                double k = (double)dot / b2;
                double px = k*bx, py = k*by;
                return Base(
                    "Vector projection",
                    $"Project a onto b: a=({ax},{ay}), b=({bx},{by}). Give proj_b(a) (nearest hundredth).",
                    "proj = (a·b)/(b·b) · b",
                    "Vector projection formula. [web:88]",
                    $"({Fmt(Math.Round(px,2))}, {Fmt(Math.Round(py,2))})",
                    H("proj_b(a) = (a·b)/(b·b) · b"),
                    S($"a·b={dot}, b·b={b2}, k={Fmt(k)}",
                      $"proj = k·b = ({Fmt(px)}, {Fmt(py)})"),
                    $"proj_b(a) ≈ ({Fmt(Math.Round(px,2))}, {Fmt(Math.Round(py,2))}).",
                    TextUtil.Mistakes("Using (b·a)/(a·a)", "Forgetting to multiply by b"),
                    false, "None"
                );
            }
        });

        // 25 Linear independence (2 vectors in R2)
        t.Add(new Template{
            id="M_INDEPENDENCE_R2", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int ax=R(-5,6), ay=R(-5,6);
                int k=R(-3,4); if (k==0) k=2;
                int bx = k*ax, by = k*ay;
                return Base(
                    "Linear independence",
                    $"Are vectors u=({ax},{ay}) and v=({bx},{by}) linearly independent?",
                    "If one is a scalar multiple, they are dependent.",
                    "In R2, two vectors are dependent if one is a scalar multiple of the other.",
                    "Dependent",
                    H("Dependent if v = k u"),
                    S($"v = {k}u ⇒ dependent."),
                    "They are linearly dependent.",
                    TextUtil.Mistakes("Thinking different numbers means independent", "Ignoring scalar multiples"),
                    false, "None"
                );
            }
        });

        // 26 Rank concept (RREF pivots) [web:84]
        t.Add(new Template{
            id="M_RANK_CONCEPT", minDiff=QuestionDifficulty.Medium, weight=2,
            build=()=>{
                return Base(
                    "Rank meaning",
                    "In RREF, what does the rank of a matrix equal?",
                    "Count pivots.",
                    "Rank equals the number of pivot (leading 1) columns. [web:84]",
                    "Number of pivot columns",
                    H("Rank = pivots"),
                    S("Count leading 1s (pivots) in RREF."),
                    "Number of pivot columns.",
                    TextUtil.Mistakes("Counting rows always", "Counting zeros rows as pivots"),
                    false, "None"
                );
            }
        });

        // 27–40: create 14 more medium templates (properties, transpose, symmetric, solve small systems)
        for (int i = 27; i <= 40; i++)
        {
            int idn = i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type = R(0,6);
                    if (type==0)
                    {
                        int a=R(-4,5), b=R(-4,5), c=R(-4,5), d=R(-4,5);
                        // transpose swaps off-diagonals
                        return Base("Transpose",
                            $"Find Aᵀ for A={Mat2(a,b,c,d)}.",
                            "Swap rows/columns.",
                            "Transpose swaps (1,2) and (2,1).",
                            Mat2(a,c,b,d),
                            H("Aᵀ flips across diagonal"),
                            S($"Aᵀ = [[{a},{c}],[{b},{d}]]"),
                            $"Aᵀ = {Mat2(a,c,b,d)}.",
                            TextUtil.Mistakes("Negating entries", "Swapping diagonal too"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        int a=R(-4,5), b=R(-4,5), c=b, d=R(-4,5);
                        return Base("Symmetric?",
                            $"Is A symmetric? A={Mat2(a,b,c,d)}",
                            "Check if A=Aᵀ.",
                            "A is symmetric if off-diagonals match.",
                            "Yes",
                            H("Symmetric ⇔ A = Aᵀ"),
                            S($"Here b=c={b} ⇒ symmetric."),
                            "Yes, it is symmetric.",
                            TextUtil.Mistakes("Checking determinant instead", "Requiring diagonal to be equal"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        int a=R(1,6), b=R(1,6), c=R(1,6);
                        // line equation through points? but keep LA: vector between points
                        int x1=R(-3,4), y1=R(-3,4), x2=R(-3,4), y2=R(-3,4);
                        return Base("Displacement vector",
                            $"Find vector from P({x1},{y1}) to Q({x2},{y2}).",
                            "Subtract coordinates: Q−P.",
                            "Displacement is Q−P.",
                            Vec2(x2-x1, y2-y1),
                            H("Q−P = (x2−x1, y2−y1)"),
                            S($"({x2}−{x1}, {y2}−{y1}) = ({x2-x1},{y2-y1})"),
                            $"Vector = {Vec2(x2-x1, y2-y1)}.",
                            TextUtil.Mistakes("Doing P−Q", "Mixing x/y"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // solve 3x3 triangular system quick
                        int z=R(-4,5), y=R(-4,5), x=R(-4,5);
                        int a11=R(1,6), a22=R(1,6), a33=R(1,6);
                        int b1=a11*x, b2=a22*y, b3=a33*z;
                        return Base("Upper-triangular solve",
                            $"Solve: {a11}x={b1}, {a22}y={b2}, {a33}z={b3}.",
                            "Each equation is separate.",
                            "Diagonal system: divide each equation.",
                            $"x={x}, y={y}, z={z}",
                            H("Divide both sides by the coefficient"),
                            S($"x={b1}/{a11}={x}", $"y={b2}/{a22}={y}", $"z={b3}/{a33}={z}"),
                            $"Solution: x={x}, y={y}, z={z}.",
                            TextUtil.Mistakes("Mixing variables", "Not dividing"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // Matrix-vector multiply 2x2 times 2x1
                        int a=R(-3,4), b=R(-3,4), c=R(-3,4), d=R(-3,4);
                        int x=R(-3,4), y=R(-3,4);
                        int u=a*x + b*y;
                        int v=c*x + d*y;
                        return Base("Matrix × vector",
                            $"Compute A v where A={Mat2(a,b,c,d)} and v=({x},{y}).",
                            "Row·vector.",
                            "Multiply matrix by vector using row dot products.",
                            Vec2(u,v),
                            H("Result = (a x + b y, c x + d y)"),
                            S($"First: {a}·{x}+{b}·{y}={u}", $"Second: {c}·{x}+{d}·{y}={v}"),
                            $"Answer: {Vec2(u,v)}.",
                            TextUtil.Mistakes("Multiplying entrywise", "Swapping x and y"),
                            false,"None");
                    }
                    else
                    {
                        // determinant sign for swapped rows (concept)
                        return Base("Determinant row swap",
                            "True/False: Swapping two rows of a matrix multiplies the determinant by −1.",
                            "Row swap flips sign.",
                            "Row swap changes determinant sign (multiplies by −1).",
                            "True",
                            H("Row swap ⇒ det changes sign"),
                            S("After one row swap, determinant is negated."),
                            "True.",
                            TextUtil.Mistakes("Thinking determinant stays same", "Thinking it becomes 0"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): eigenvalues (2x2), diagonalization concept, least squares concept, null space concept
        // ============================================================

        // 41 Eigenvalues of diagonal 2x2
        t.Add(new Template{
            id="H_EIGEN_DIAGONAL", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                int a=R(-5,6), d=R(-5,6);
                return Base(
                    "Eigenvalues (diagonal)",
                    $"Find eigenvalues of A=[[{a},0],[0,{d}]].",
                    "Diagonal entries are eigenvalues.",
                    "For diagonal matrices, eigenvalues are the diagonal entries.",
                    $"{a}, {d}",
                    H("Diagonal matrix eigenvalues = diagonal entries"),
                    S($"λ₁={a}, λ₂={d}"),
                    $"Eigenvalues: {a} and {d}.",
                    TextUtil.Mistakes("Multiplying a and d", "Using trace only"),
                    false, "None"
                );
            }
        });

        // 42 Eigenvalues for simple 2x2 with easy characteristic
        t.Add(new Template{
            id="H_EIGEN_SIMPLE", minDiff=QuestionDifficulty.Hard, weight=4,
            build=()=>{
                // Use matrix [[p,1],[0,q]] eigenvalues p,q
                int p=R(-4,5), q=R(-4,5);
                return Base(
                    "Eigenvalues (triangular)",
                    $"Find eigenvalues of A=[[{p},1],[0,{q}]].",
                    "Triangular ⇒ eigenvalues are diagonal.",
                    "Eigenvalues of triangular matrix are diagonal entries.",
                    $"{p}, {q}",
                    H("Triangular matrix eigenvalues = diagonal entries"),
                    S($"Diagonal entries: {p} and {q}"),
                    $"Eigenvalues: {p} and {q}.",
                    TextUtil.Mistakes("Solving wrong polynomial", "Thinking the 1 changes eigenvalues"),
                    false, "None"
                );
            }
        });

        // 43 Null space concept
        t.Add(new Template{
            id="H_NULLSPACE_CONCEPT", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Null space",
                    "What is the null space of a matrix A?",
                    "All vectors that map to zero.",
                    "Null space is the set of vectors x such that Ax=0.",
                    "{ x : Ax = 0 }",
                    H("Null space = solutions to Ax=0"),
                    S("It contains all vectors sent to the zero vector by A."),
                    "It is {x | Ax=0}.",
                    TextUtil.Mistakes("Calling it the column space", "Thinking it is always {0}"),
                    false, "None"
                );
            }
        });

        // 44 Column space concept
        t.Add(new Template{
            id="H_COLSPACE_CONCEPT", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Column space",
                    "What is the column space of a matrix A?",
                    "All linear combinations of columns.",
                    "Column space is the span of the columns of A.",
                    "Span of A's columns",
                    H("Column space = span(columns)"),
                    S("It is all vectors you can make as linear combinations of the columns."),
                    "Span of the columns of A.",
                    TextUtil.Mistakes("Mixing with null space", "Thinking it is rows"),
                    false, "None"
                );
            }
        });

        // 45 Least squares idea (concept)
        t.Add(new Template{
            id="H_LEAST_SQUARES_CONCEPT", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Least squares",
                    "When do we use least squares in Ax≈b?",
                    "When no exact solution exists.",
                    "Least squares finds x minimizing ||Ax−b|| when system is overdetermined.",
                    "To minimize ||Ax−b|| when no exact solution",
                    H("Overdetermined/inconsistent systems", "Minimize error"),
                    S("If no exact solution, choose x that makes Ax as close as possible to b."),
                    "To minimize ||Ax−b|| when no exact solution exists.",
                    TextUtil.Mistakes("Using it only for square matrices", "Thinking it gives exact Ax=b"),
                    false, "None"
                );
            }
        });

        // 46–50: a few hard compute/concept mixes
        for (int i = 46; i <= 50; i++)
        {
            int idn = i;
            t.Add(new Template{
                id=$"H_MISC_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type = R(0,4);
                    if (type==0)
                    {
                        // verify orthogonality of residual to b in projection (concept)
                        return Base("Projection property",
                            "True/False: In projection of a onto b, the error vector (a − proj_b(a)) is orthogonal to b.",
                            "Error is perpendicular to b.",
                            "Projection leaves residual orthogonal to the direction vector. [web:88]",
                            "True",
                            H("Residual is orthogonal to b"),
                            S("a = proj + residual, and residual ⟂ b."),
                            "True.",
                            TextUtil.Mistakes("Saying false", "Confusing with parallel"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // determinant of triangular matrix = product of diagonal
                        int p=R(-4,5), q=R(-4,5);
                        int det = p*q;
                        return Base("Determinant (triangular)",
                            $"Find det(A) for A=[[{p},2],[0,{q}]].",
                            "Product of diagonal.",
                            "Determinant of triangular matrix is product of diagonal entries.",
                            det.ToString(),
                            H("Triangular det = product of diagonal"),
                            S($"{p}·{q} = {det}"),
                            $"det = {det}.",
                            TextUtil.Mistakes("Including the 2", "Adding diagonal instead of multiplying"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // matrix is singular if rows proportional
                        int r1a=R(-3,4), r1b=R(-3,4);
                        int k=R(-3,4); if (k==0) k=2;
                        int r2a=k*r1a, r2b=k*r1b;
                        return Base("Singular by rows",
                            $"Is A singular? A=[[{r1a},{r1b}],[{r2a},{r2b}]]",
                            "If one row is multiple of another, det=0.",
                            "Proportional rows ⇒ determinant 0 ⇒ singular.",
                            "Singular",
                            H("If rows are multiples, det=0"),
                            S($"Row2 = {k}·Row1 ⇒ det=0"),
                            "Singular (not invertible).",
                            TextUtil.Mistakes("Thinking any zero entry makes singular", "Checking trace"),
                            false,"None");
                    }
                    else
                    {
                        // change-of-basis 2D (very light concept)
                        return Base("Basis",
                            "True/False: A basis of R² must have exactly two linearly independent vectors.",
                            "R² needs 2 independent directions.",
                            "A basis for R² has 2 linearly independent vectors.",
                            "True",
                            H("dim(R²)=2"),
                            S("You need 2 independent vectors to span R²."),
                            "True.",
                            TextUtil.Mistakes("Saying any two vectors work", "Thinking 3 vectors required"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }
}
