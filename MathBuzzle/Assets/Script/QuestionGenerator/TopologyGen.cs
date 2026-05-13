using System;
using System.Collections.Generic;
using Script;

public class TopologyGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public TopologyGen() : this(QuestionDifficulty.Easy) { }
    public TopologyGen(QuestionDifficulty diff) { _diff = diff; }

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
        bool needsDiagram=false, string diagramHint="None")
    {
        return new MathQuestion
        {
            topic = "Topology",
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

    // Formatting helpers for R with usual topology problems
    static string IntervalOpen(int a, int b) => $"({a},{b})";
    static string IntervalClosed(int a, int b) => $"[{a},{b}]";
    static string IntervalHalf(int a, int b, bool leftClosed) => leftClosed ? $"[{a},{b})" : $"({a},{b}]";

    List<Template> BuildBank()
    {
        var t = new List<Template>(80);

        // ============================================================
        // EASY (1..20): core definitions + basic interior/closure/boundary in R
        // ============================================================

        // 1 Definition: open set axioms
        t.Add(new Template{
            id="E_OPEN_AXIOMS", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Topology axioms",
                    "Which conditions define a topology (collection of open sets) on X?",
                    "Empty, whole set, unions, finite intersections.",
                    "A topology contains ∅ and X, is closed under arbitrary unions and finite intersections.",
                    "∅ and X included; arbitrary unions; finite intersections",
                    H("Topologies are about which sets are open"),
                    S("1) ∅, X are open", "2) union of open sets is open", "3) finite intersection of open sets is open"),
                    "Those three axioms define a topology.",
                    TextUtil.Mistakes("Using finite unions only", "Requiring arbitrary intersections"),
                    false, "None"
                );
            }
        });

        // 2 Open vs closed (concept)
        t.Add(new Template{
            id="E_OPEN_CLOSED_NOTE", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Open vs closed",
                    "True/False: A set can be both open and closed (clopen).",
                    "Yes (examples exist).",
                    "In a topological space, some sets can be both open and closed (e.g., ∅ and X).",
                    "True",
                    H("∅ and X are always both open and closed"),
                    S("∅ and X are clopen in any topology."),
                    "True.",
                    TextUtil.Mistakes("Saying impossible", "Thinking only ∅ can be both"),
                    false, "None"
                );
            }
        });

        // 3 Continuity definition [web:141]
        t.Add(new Template{
            id="E_CONTINUOUS_DEF", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Continuity (topology)",
                    "Complete: f:X→Y is continuous iff for every open set U in Y, ____ is open in X.",
                    "Take preimage.",
                    "Topological continuity: preimage of every open set is open. [web:141]",
                    "f⁻¹(U)",
                    H("Continuity uses preimages of opens"),
                    S("U open in Y ⇒ f⁻¹(U) open in X."),
                    "Answer: f⁻¹(U).",
                    TextUtil.Mistakes("Using image f(U)", "Using inverse function f^{-1} instead of preimage"),
                    false, "None"
                );
            }
        });

        // 4 Homeomorphism definition [web:148]
        t.Add(new Template{
            id="E_HOMEOMORPHISM_DEF", minDiff=QuestionDifficulty.Easy, weight=5,
            build=()=>{
                return Base(
                    "Homeomorphism",
                    "What is a homeomorphism between topological spaces X and Y?",
                    "Continuous bijection with continuous inverse.",
                    "Homeomorphism: bijection f that is continuous and whose inverse is continuous. [web:148]",
                    "A continuous bijection with continuous inverse",
                    H("Same 'shape' in topology"),
                    S("Need: bijection + f continuous + f^{-1} continuous."),
                    "A continuous bijection with continuous inverse.",
                    TextUtil.Mistakes("Any bijection", "Continuous but inverse not continuous"),
                    false, "None"
                );
            }
        });

        // 5 Subspace topology definition [web:142]
        t.Add(new Template{
            id="E_SUBSPACE_DEF", minDiff=QuestionDifficulty.Easy, weight=4,
            build=()=>{
                return Base(
                    "Subspace topology",
                    "If Y⊆X, what are the open sets in the subspace topology on Y?",
                    "Intersections with open sets of X.",
                    "In subspace topology, U⊆Y is open iff U=Y∩V for some open V in X. [web:142]",
                    "Sets of form Y ∩ V where V is open in X",
                    H("Restrict opens from X to Y"),
                    S("Open in Y ⇔ intersection with an open set of X."),
                    "Open sets are Y∩V with V open in X.",
                    TextUtil.Mistakes("Using unions only", "Saying every subset of Y is open"),
                    false, "None"
                );
            }
        });

        // 6 Interior / closure / boundary relation (closure = set + boundary) [web:138]
        t.Add(new Template{
            id="E_CLOSURE_BOUNDARY_REL", minDiff=QuestionDifficulty.Easy, weight=3,
            build=()=>{
                return Base(
                    "Closure and boundary",
                    "True/False: For a set A, cl(A) = A ∪ ∂A.",
                    "Yes (common identity).",
                    "Closure equals the set union its boundary. [web:138]",
                    "True",
                    H("Boundary points are the 'edge' points"),
                    S("cl(A) adds all boundary points (and limit points) to A."),
                    "True.",
                    TextUtil.Mistakes("Saying cl(A)=A only", "Confusing boundary with complement"),
                    false, "None"
                );
            }
        });

        // 7–20: compute interior/closure/boundary in R (usual topology)
        // We keep these deterministic by using standard interval facts.
        for (int i=7;i<=20;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"E_R_INTERVAL_{idn}", minDiff=QuestionDifficulty.Easy, weight=3,
                build=()=>{
                    int a=R(-5,3);
                    int b=R(a+2,a+9);
                    int type=R(0,4);

                    if (type==0)
                    {
                        // A=(a,b)
                        return Base("Interior in R",
                            $"In ℝ with the usual topology, let A={IntervalOpen(a,b)}. Find int(A).",
                            "Open interval is already open.",
                            "Interior of an open set is itself.",
                            IntervalOpen(a,b),
                            H("Interior = largest open set inside A"),
                            S("A is open ⇒ int(A)=A."),
                            $"int(A) = {IntervalOpen(a,b)}.",
                            TextUtil.Mistakes("Answering [a,b]", "Answering empty set"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        // A=[a,b]
                        return Base("Interior in R",
                            $"In ℝ with the usual topology, let A={IntervalClosed(a,b)}. Find int(A).",
                            "Endpoints are not interior points.",
                            "Interior of [a,b] is (a,b).",
                            IntervalOpen(a,b),
                            H("Remove endpoints for interior"),
                            S("Only points strictly between a and b have a neighborhood inside A."),
                            $"int(A) = {IntervalOpen(a,b)}.",
                            TextUtil.Mistakes("Answering [a,b]", "Answering {a,b}"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // A=(a,b]
                        return Base("Closure in R",
                            $"In ℝ with the usual topology, let A={IntervalHalf(a,b,false)}. Find cl(A).",
                            "Closure adds missing endpoint a.",
                            "Closure of (a,b] is [a,b].",
                            IntervalClosed(a,b),
                            H("Closure adds limit points"),
                            S("Points approaching a from the right are in A, so a is in closure."),
                            $"cl(A) = {IntervalClosed(a,b)}.",
                            TextUtil.Mistakes("Answering (a,b]", "Answering (a,b)"),
                            false,"None");
                    }
                    else
                    {
                        // boundary of (a,b)
                        return Base("Boundary in R",
                            $"In ℝ with the usual topology, let A={IntervalOpen(a,b)}. Find ∂A.",
                            "Endpoints.",
                            "Boundary of an open interval is {a,b}. [web:143]",
                            $"{{{a},{b}}}",
                            H("Boundary points: every neighborhood meets A and its complement"),
                            S("Near a and b, you can touch inside and outside the interval."),
                            $"∂A = {{{a},{b}}}.",
                            TextUtil.Mistakes("Answering (a,b)", "Answering [a,b]"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // MEDIUM (21..40): connectedness/compactness/Hausdorff, basis, product, quotient (light)
        // ============================================================

        // 21 Connected definition (no separation) [web:146]
        t.Add(new Template{
            id="M_CONNECTED_DEF", minDiff=QuestionDifficulty.Medium, weight=4,
            build=()=>{
                return Base(
                    "Connected",
                    "A topological space X is connected iff it cannot be written as ____.",
                    "Two nonempty separated open sets.",
                    "Connected iff no partition into two disjoint nonempty open sets. [web:146]",
                    "A union of two disjoint nonempty open sets",
                    H("Connected = not separable into two open pieces"),
                    S("No separation X=U∪V with U,V open, disjoint, nonempty."),
                    "It cannot be written as two disjoint nonempty open sets.",
                    TextUtil.Mistakes("Using closed sets only", "Thinking connected means path-connected"),
                    false, "None"
                );
            }
        });

        // 22 Compactness in R: [a,b] compact (Heine–Borel; stated informally)
        t.Add(new Template{
            id="M_COMPACT_R", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                int a=R(-5,1);
                int b=R(a+1,a+7);
                return Base(
                    "Compact subset of R",
                    $"In ℝ (usual topology), is {IntervalClosed(a,b)} compact?",
                    "Closed and bounded intervals are compact in R.",
                    "In ℝ, closed and bounded sets are compact (Heine–Borel).",
                    "Yes",
                    H("In R, [a,b] is compact"),
                    S($"{IntervalClosed(a,b)} is closed and bounded ⇒ compact."),
                    "Yes, it is compact.",
                    TextUtil.Mistakes("Saying no because infinite points", "Thinking only finite sets compact"),
                    false, "None"
                );
            }
        });

        // 23 Basis definition (light)
        t.Add(new Template{
            id="M_BASIS_DEF", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Basis for topology",
                    "What does it mean for a collection B of open sets to be a basis for a topology?",
                    "Every open set is a union of basis elements.",
                    "A basis generates opens by unions (and covers each point with refinement property).",
                    "Every open set is a union of basis elements",
                    H("Bases generate topologies"),
                    S("Open sets are unions of basis sets."),
                    "Every open set is a union of basis elements.",
                    TextUtil.Mistakes("Thinking basis must be finite", "Thinking basis sets must be disjoint"),
                    false, "None"
                );
            }
        });

        // 24 Continuity via closed sets (equivalent condition) [web:141]
        t.Add(new Template{
            id="M_CONTINUOUS_CLOSED", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Continuity (closed sets)",
                    "True/False: f is continuous iff the preimage of every closed set is closed.",
                    "Equivalent statement.",
                    "Continuity is equivalent to preimages of closed sets being closed. [web:141]",
                    "True",
                    H("Open-set definition ⇔ closed-set definition"),
                    S("Closed sets are complements of open sets; preimages respect complements."),
                    "True.",
                    TextUtil.Mistakes("Saying false", "Confusing image vs preimage"),
                    false, "None"
                );
            }
        });

        // 25 Hausdorff definition
        t.Add(new Template{
            id="M_HAUSDORFF_DEF", minDiff=QuestionDifficulty.Medium, weight=3,
            build=()=>{
                return Base(
                    "Hausdorff",
                    "Define: A space X is Hausdorff if for any two distinct points x≠y, ____.",
                    "Separate by disjoint open sets.",
                    "Hausdorff means points can be separated by disjoint neighborhoods.",
                    "There exist disjoint open sets U,V with x∈U and y∈V",
                    H("T2 separation axiom"),
                    S("Pick x≠y ⇒ find disjoint open neighborhoods around each."),
                    "There exist disjoint open sets around the two points.",
                    TextUtil.Mistakes("Using closed sets only", "Requiring one neighborhood"),
                    false, "None"
                );
            }
        });

        // 26–40 medium mix
        for (int i=26;i<=40;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"M_MISC_{idn}", minDiff=QuestionDifficulty.Medium, weight=2,
                build=()=>{
                    int type=R(0,7);
                    if (type==0)
                    {
                        return Base("Continuous composition",
                            "True/False: The composition of continuous maps is continuous.",
                            "Yes.",
                            "Composition of continuous functions is continuous (preimage property composes).",
                            "True",
                            H("Preimage of open under composition"),
                            S("(g∘f)^{-1}(U)=f^{-1}(g^{-1}(U)), open if both are continuous."),
                            "True.",
                            TextUtil.Mistakes("Saying depends on bijection", "Confusing with inverse continuity"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        return Base("Homeomorphism invariant",
                            "True/False: Connectedness is preserved under homeomorphism.",
                            "Yes, it's a topological invariant.",
                            "Homeomorphisms preserve topological properties like connectedness.",
                            "True",
                            H("Homeomorphism preserves open-set structure"),
                            S("If X≅Y, they have the same connectedness behavior."),
                            "True.",
                            TextUtil.Mistakes("Saying false", "Confusing with metric properties like distance"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        // subspace open set example
                        int a=R(-4,1), b=R(a+2,a+8);
                        return Base("Subspace open set",
                            $"Let Y={IntervalClosed(a,b)} as a subspace of ℝ. Is U={IntervalOpen(a,b)} open in Y?",
                            "U = Y ∩ (a,b) where (a,b) is open in R.",
                            "In subspace, opens are intersections with open sets of ambient space. [web:142]",
                            "Yes",
                            H("U open in Y if U=Y∩V for some open V in R"),
                            S($"Take V={IntervalOpen(a,b)} in ℝ, then Y∩V = {IntervalOpen(a,b)}."),
                            "Yes.",
                            TextUtil.Mistakes("Saying no because endpoints excluded", "Confusing open in R vs open in Y"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        // clopen characterization in connected spaces
                        return Base("Clopen in connected space",
                            "If X is connected, what are the only clopen (open and closed) subsets of X?",
                            "Empty and whole space.",
                            "Connected spaces have no nontrivial clopen sets.",
                            "∅ and X",
                            H("Clopen set gives a separation"),
                            S("If U is nontrivial clopen, then U and X\\U separate X."),
                            "Only ∅ and X.",
                            TextUtil.Mistakes("Thinking any open set is clopen", "Forgetting complements"),
                            false,"None");
                    }
                    if (type==4)
                    {
                        // boundary relation ∂A = cl(A) \ int(A)
                        return Base("Boundary formula",
                            "Fill in: ∂A = cl(A) \\ ____.",
                            "Subtract interior.",
                            "Boundary equals closure minus interior.",
                            "int(A)",
                            H("Boundary = closure minus interior"),
                            S("∂A = cl(A) \\ int(A)."),
                            "Answer: int(A).",
                            TextUtil.Mistakes("Using complement of A", "Using cl(A)\\A"),
                            false,"None");
                    }
                    if (type==5)
                    {
                        // closure monotonicity
                        return Base("Closure monotone",
                            "True/False: If A⊆B then cl(A)⊆cl(B).",
                            "Yes.",
                            "Closure is monotone with respect to inclusion.",
                            "True",
                            H("Adding points can't shrink closure"),
                            S("Any limit point of A is also a limit point of B if A⊆B."),
                            "True.",
                            TextUtil.Mistakes("Saying false", "Reversing inclusion"),
                            false,"None");
                    }
                    else
                    {
                        // product topology idea (concept)
                        return Base("Product topology",
                            "In the product topology on X×Y, what form do basic open sets take?",
                            "U×V with U open in X and V open in Y.",
                            "A standard basis is {U×V : U open in X, V open in Y}.",
                            "U×V",
                            H("Rectangles generate the product topology"),
                            S("Finite intersections/unions of such rectangles generate all opens."),
                            "Basic opens are U×V.",
                            TextUtil.Mistakes("Using U∪V", "Using only singletons"),
                            false,"None");
                    }
                }
            });
        }

        // ============================================================
        // HARD (41..50): compactness/connectedness invariants, embeddings, quotient idea (light), separation
        // ============================================================

        // 41 Homeomorphism implies compactness preserved
        t.Add(new Template{
            id="H_COMPACT_INVARIANT", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Compactness invariant",
                    "True/False: If X and Y are homeomorphic and X is compact, then Y is compact.",
                    "Yes, invariant under homeomorphism.",
                    "Homeomorphisms preserve compactness.",
                    "True",
                    H("Homeomorphism preserves open covers structure"),
                    S("Open cover pulls back to open cover; finite subcover transfers."),
                    "True.",
                    TextUtil.Mistakes("Saying depends on metric", "Confusing with completeness"),
                    false, "None"
                );
            }
        });

        // 42 Connected image under continuous map
        t.Add(new Template{
            id="H_CONNECTED_IMAGE", minDiff=QuestionDifficulty.Hard, weight=3,
            build=()=>{
                return Base(
                    "Connected image",
                    "True/False: The continuous image of a connected space is connected.",
                    "True.",
                    "A continuous function maps connected sets/spaces to connected images.",
                    "True",
                    H("Continuous maps preserve connectedness of images"),
                    S("A separation of image would pull back to a separation of domain."),
                    "True.",
                    TextUtil.Mistakes("Saying false", "Mixing with bijections"),
                    false, "None"
                );
            }
        });

        // 43 Subspace of Hausdorff is Hausdorff (concept)
        t.Add(new Template{
            id="H_SUBSPACE_HAUSDORFF", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Hausdorff subspace",
                    "True/False: Any subspace of a Hausdorff space is Hausdorff.",
                    "True.",
                    "Subspaces inherit separation by intersecting neighborhoods with the subspace.",
                    "True",
                    H("Intersect separating open sets with subspace"),
                    S("If x≠y in subspace, separate them in X by disjoint opens, then intersect with subspace."),
                    "True.",
                    TextUtil.Mistakes("Saying false", "Thinking you need closed subspace"),
                    false, "None"
                );
            }
        });

        // 44 Quotient map idea (very light)
        t.Add(new Template{
            id="H_QUOTIENT_DEF_LITE", minDiff=QuestionDifficulty.Hard, weight=2,
            build=()=>{
                return Base(
                    "Quotient topology",
                    "In a quotient topology on Y from a surjection q:X→Y, when is a set U⊆Y declared open?",
                    "When q^{-1}(U) is open in X.",
                    "Quotient topology: U open in Y iff q^{-1}(U) open in X (and q is quotient map by definition).",
                    "U is open iff q⁻¹(U) is open in X",
                    H("Quotients push topology through a map"),
                    S("Define opens by preimages under q."),
                    "U open iff q⁻¹(U) is open in X.",
                    TextUtil.Mistakes("Using q(U) open", "Using images instead of preimages"),
                    false, "None"
                );
            }
        });

        // 45–50 hard mix
        for (int i=45;i<=50;i++)
        {
            int idn=i;
            t.Add(new Template{
                id=$"H_MISC_{idn}", minDiff=QuestionDifficulty.Hard, weight=2,
                build=()=>{
                    int type=R(0,5);
                    if (type==0)
                    {
                        return Base("Embedding term",
                            "What is a topological embedding (informally)?",
                            "Homeomorphism onto its image (with subspace topology).",
                            "An embedding is a map that is a homeomorphism between X and its image (with subspace topology). [web:142]",
                            "A homeomorphism onto its image (with subspace topology)",
                            H("Think: injective + topology matches image"),
                            S("Topology on X matches the subspace topology on f(X)."),
                            "A homeomorphism onto its image (with subspace topology).",
                            TextUtil.Mistakes("Any injection", "Any continuous map"),
                            false,"None");
                    }
                    if (type==1)
                    {
                        return Base("Closure definition",
                            "Which points are in the closure cl(A) of a set A?",
                            "Points whose every neighborhood meets A.",
                            "Closure consists of points where every open neighborhood intersects A.",
                            "Points where every neighborhood intersects A",
                            H("Neighborhood test"),
                            S("If every open set around x meets A, then x∈cl(A)."),
                            "Points whose every neighborhood meets A.",
                            TextUtil.Mistakes("Only points in A", "Only boundary points"),
                            false,"None");
                    }
                    if (type==2)
                    {
                        return Base("Interior definition",
                            "Which points are in the interior int(A) of a set A?",
                            "Points with a neighborhood contained in A.",
                            "Interior points have an open neighborhood fully inside A.",
                            "Points with an open neighborhood contained in A",
                            H("Interior = points safely inside"),
                            S("x∈int(A) iff ∃ open U with x∈U⊆A."),
                            "Points with an open neighborhood contained in A.",
                            TextUtil.Mistakes("Any point of A", "Boundary points included"),
                            false,"None");
                    }
                    if (type==3)
                    {
                        return Base("Homeomorphism inverse",
                            "True/False: A continuous bijection is always a homeomorphism.",
                            "Not always; inverse may fail to be continuous.",
                            "Homeomorphism requires inverse to be continuous, not just bijection + continuity. [web:148]",
                            "False",
                            H("Need continuity of inverse too"),
                            S("There are continuous bijections whose inverses are not continuous."),
                            "False.",
                            TextUtil.Mistakes("Saying true", "Forgetting inverse continuity"),
                            false,"None");
                    }
                    else
                    {
                        // Dense set definition
                        return Base("Dense set",
                            "A subset A of X is dense in X iff ____.",
                            "Its closure is all of X.",
                            "A is dense iff cl(A)=X.",
                            "cl(A)=X",
                            H("Dense means it comes arbitrarily close to every point"),
                            S("cl(A)=X is the definition."),
                            "cl(A)=X.",
                            TextUtil.Mistakes("Thinking dense means infinite", "Thinking dense means open"),
                            false,"None");
                    }
                }
            });
        }

        return t;
    }
}
