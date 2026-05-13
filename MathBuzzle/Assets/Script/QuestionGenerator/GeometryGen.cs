// =========================================================================
// GEOMETRY GENERATOR (50+ Problem Types)
// =========================================================================

using System;
using System.Collections.Generic;
using Script;

public class GeometryGen : IMathGenerator
{
    readonly QuestionDifficulty _diff;
    public GeometryGen() : this(QuestionDifficulty.Easy) { }
    public GeometryGen(QuestionDifficulty diff) { _diff = diff; }

    // -------- Helper methods --------
    static int R(int minInclusive, int maxExclusive) => UnityEngine.Random.Range(minInclusive, maxExclusive);
    static double RD(double min, double max) => UnityEngine.Random.Range((float)min, (float)max);
    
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
            topic = "Geometry",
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
        // EASY: Basic Shapes, Perimeter, Area
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "E_PERIMETER_SQUARE", minDiff = QuestionDifficulty.Easy, weight = 5,
            build = () => {
                int side = R(3, 11);
                int perimeter = 4 * side;
                return Base(
                    "Perimeter of Square",
                    $"Square side = {side} cm. Find perimeter.",
                    $"What's the distance around a square with side {side} cm?",
                    $"A square garden has side {side}m. Fencing needed?",
                    $"{perimeter} cm",
                    TextUtil.H("Perimeter = 4 × side", "All sides equal"),
                    TextUtil.S($"P = 4 × {side}", $"= {perimeter} cm"),
                    $"Perimeter = {perimeter} cm",
                    TextUtil.Mistakes("Using area formula", "Not multiplying by 4"),
                    true, "Draw square with equal sides"
                );
            }
        });

        t.Add(new Template {
            id = "E_AREA_SQUARE", minDiff = QuestionDifficulty.Easy, weight = 5,
            build = () => {
                int side = R(4, 13);
                int area = side * side;
                return Base(
                    "Area of Square",
                    $"Square side = {side} cm. Find area.",
                    $"How much space inside a square with side {side} cm?",
                    $"A square tile has side {side}cm. Area to paint?",
                    $"{area} cm²",
                    TextUtil.H("Area = side × side", "Square units"),
                    TextUtil.S($"A = {side} × {side}", $"= {area} cm²"),
                    $"Area = {area} cm²",
                    TextUtil.Mistakes("Using perimeter formula", "Forgetting to square units"),
                    true, "Draw square showing length×width"
                );
            }
        });

        t.Add(new Template {
            id = "E_PERIMETER_RECTANGLE", minDiff = QuestionDifficulty.Easy, weight = 5,
            build = () => {
                int length = R(5, 16);
                int width = R(3, 10);
                int perimeter = 2 * (length + width);
                return Base(
                    "Perimeter of Rectangle",
                    $"Rectangle: length = {length} cm, width = {width} cm. Find perimeter.",
                    $"Distance around rectangle {length}cm by {width}cm?",
                    $"A room is {length}m by {width}m. Baseboard needed?",
                    $"{perimeter} cm",
                    TextUtil.H("Perimeter = 2 × (length + width)", "Add all sides"),
                    TextUtil.S($"P = 2 × ({length} + {width})", $"= 2 × {length+width}", $"= {perimeter} cm"),
                    $"Perimeter = {perimeter} cm",
                    TextUtil.Mistakes("Adding only two sides", "Wrong formula"),
                    true, "Draw rectangle with dimensions"
                );
            }
        });

        t.Add(new Template {
            id = "E_AREA_RECTANGLE", minDiff = QuestionDifficulty.Easy, weight = 5,
            build = () => {
                int length = R(6, 15);
                int width = R(4, 10);
                int area = length * width;
                return Base(
                    "Area of Rectangle",
                    $"Rectangle: length = {length} cm, width = {width} cm. Find area.",
                    $"Space inside rectangle {length}cm by {width}cm?",
                    $"A carpet is {length}m by {width}m. Area to cover?",
                    $"{area} cm²",
                    TextUtil.H("Area = length × width", "Multiply dimensions"),
                    TextUtil.S($"A = {length} × {width}", $"= {area} cm²"),
                    $"Area = {area} cm²",
                    TextUtil.Mistakes("Adding instead of multiplying", "Wrong units"),
                    true, "Draw rectangle with grid"
                );
            }
        });

        t.Add(new Template {
            id = "E_AREA_TRIANGLE", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int baseLen = R(6, 15);
                int height = R(4, 12);
                double area = 0.5 * baseLen * height;
                return Base(
                    "Area of Triangle",
                    $"Triangle: base = {baseLen} cm, height = {height} cm. Find area.",
                    $"Space inside triangle with base {baseLen}cm, height {height}cm?",
                    $"A triangular flag has base {baseLen}cm, height {height}cm. Cloth needed?",
                    $"{Fmt(area)} cm²",
                    TextUtil.H("Area = ½ × base × height", "Height is perpendicular to base"),
                    TextUtil.S($"A = ½ × {baseLen} × {height}", $"= 0.5 × {baseLen*height}", $"= {Fmt(area)} cm²"),
                    $"Area = {Fmt(area)} cm²",
                    TextUtil.Mistakes("Forgetting ½", "Using wrong height"),
                    true, "Draw triangle with base and perpendicular height"
                );
            }
        });

        t.Add(new Template {
            id = "E_CIRCUMFERENCE", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int radius = R(3, 11);
                double circumference = 2 * PI * radius;
                return Base(
                    "Circumference",
                    $"Circle radius = {radius} cm. Find circumference.",
                    $"Distance around circle with radius {radius}cm?",
                    $"A circular track has radius {radius}m. Running one lap distance?",
                    $"{Fmt(circumference)} cm",
                    TextUtil.H("Circumference = 2πr", "π ≈ 3.14"),
                    TextUtil.S($"C = 2 × π × {radius}", $"≈ 2 × 3.14 × {radius}", $"≈ {Fmt(circumference)} cm"),
                    $"Circumference ≈ {Fmt(circumference)} cm",
                    TextUtil.Mistakes("Using diameter formula", "Wrong π value"),
                    true, "Draw circle showing radius"
                );
            }
        });

        t.Add(new Template {
            id = "E_AREA_CIRCLE", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int radius = R(3, 11);
                double area = PI * radius * radius;
                return Base(
                    "Area of Circle",
                    $"Circle radius = {radius} cm. Find area.",
                    $"Space inside circle with radius {radius}cm?",
                    $"A circular pizza has radius {radius}cm. Area of pizza?",
                    $"{Fmt(area)} cm²",
                    TextUtil.H("Area = πr²", "Square radius first"),
                    TextUtil.S($"A = π × {radius}²", $"≈ 3.14 × {radius*radius}", $"≈ {Fmt(area)} cm²"),
                    $"Area ≈ {Fmt(area)} cm²",
                    TextUtil.Mistakes("Using diameter", "Not squaring radius"),
                    true, "Draw circle divided into sectors"
                );
            }
        });

        t.Add(new Template {
            id = "E_VOLUME_CUBE", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int side = R(3, 9);
                int volume = side * side * side;
                return Base(
                    "Volume of Cube",
                    $"Cube side = {side} cm. Find volume.",
                    $"Space inside cube with side {side}cm?",
                    $"A cube box has side {side}cm. Volume it can hold?",
                    $"{volume} cm³",
                    TextUtil.H("Volume = side × side × side", "Cube: all edges equal"),
                    TextUtil.S($"V = {side} × {side} × {side}", $"= {volume} cm³"),
                    $"Volume = {volume} cm³",
                    TextUtil.Mistakes("Using area formula", "Forgetting three dimensions"),
                    true, "Draw 3D cube"
                );
            }
        });

        t.Add(new Template {
            id = "E_VOLUME_RECT_PRISM", minDiff = QuestionDifficulty.Easy, weight = 4,
            build = () => {
                int length = R(4, 10);
                int width = R(3, 8);
                int height = R(2, 7);
                int volume = length * width * height;
                return Base(
                    "Volume of Rectangular Prism",
                    $"Box: length = {length} cm, width = {width} cm, height = {height} cm. Find volume.",
                    $"Space inside box {length}×{width}×{height} cm?",
                    $"A fish tank is {length}cm long, {width}cm wide, {height}cm high. Water volume?",
                    $"{volume} cm³",
                    TextUtil.H("Volume = length × width × height", "Multiply all three dimensions"),
                    TextUtil.S($"V = {length} × {width} × {height}", $"= {volume} cm³"),
                    $"Volume = {volume} cm³",
                    TextUtil.Mistakes("Adding dimensions", "Using only two dimensions"),
                    true, "Draw rectangular prism with dimensions"
                );
            }
        });

        t.Add(new Template {
            id = "E_IDENTIFY_SHAPES", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                string[] shapes = {"triangle", "square", "rectangle", "circle"};
                string shape = shapes[R(0, shapes.Length)];
                return Base(
                    "Identify Shapes",
                    $"How many sides does a {shape} have?",
                    $"Count sides of a {shape}",
                    $"A {shape} has specific number of sides",
                    GetSides(shape),
                    TextUtil.H(GetShapeHint(shape)),
                    TextUtil.S(GetShapeSteps(shape)),
                    GetShapeAnswer(shape),
                    TextUtil.Mistakes("Confusing shapes", "Wrong counting"),
                    true, $"Draw {shape}"
                );
            }
        });

        t.Add(new Template {
            id = "E_ANGLES_TRIANGLE", minDiff = QuestionDifficulty.Easy, weight = 3,
            build = () => {
                int angle1 = R(30, 61);
                int angle2 = R(30, 61);
                int angle3 = 180 - angle1 - angle2;
                return Base(
                    "Triangle Angles",
                    $"Triangle has angles {angle1}° and {angle2}°. Find third angle.",
                    $"Third angle in triangle with angles {angle1}° and {angle2}°?",
                    "Sum of angles in triangle = 180°",
                    $"{angle3}°",
                    TextUtil.H("Sum of angles = 180°", "Subtract known angles from 180"),
                    TextUtil.S($"Angle sum = 180°", $"Third = 180° - {angle1}° - {angle2}°", $"= {angle3}°"),
                    $"Third angle = {angle3}°",
                    TextUtil.Mistakes("Adding angles", "Using 360° instead of 180°"),
                    true, "Draw triangle with two angles labeled"
                );
            }
        });

        // ------------------------------------------------------------
        // MEDIUM: Advanced Shapes, Pythagorean, Coordinate
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "M_AREA_TRAPEZOID", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int a = R(6, 12);
                int b = R(4, 10);
                int h = R(4, 9);
                double area = 0.5 * h * (a + b);
                return Base(
                    "Area of Trapezoid",
                    $"Trapezoid: bases = {a} cm and {b} cm, height = {h} cm. Find area.",
                    $"Area of trapezoid with parallel sides {a}cm, {b}cm, height {h}cm?",
                    $"A trapezoidal field has parallel sides {a}m, {b}m, distance {h}m between them.",
                    $"{Fmt(area)} cm²",
                    TextUtil.H("Area = ½ × height × (base1 + base2)", "Average bases × height"),
                    TextUtil.S($"A = ½ × {h} × ({a} + {b})", $"= 0.5 × {h} × {a+b}", $"= {Fmt(area)} cm²"),
                    $"Area = {Fmt(area)} cm²",
                    TextUtil.Mistakes("Using wrong height", "Not averaging bases"),
                    true, "Draw trapezoid with parallel bases and height"
                );
            }
        });

        t.Add(new Template {
            id = "M_AREA_PARALLELOGRAM", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int baseLen = R(7, 15);
                int height = R(4, 10);
                int area = baseLen * height;
                return Base(
                    "Area of Parallelogram",
                    $"Parallelogram: base = {baseLen} cm, height = {height} cm. Find area.",
                    $"Area of parallelogram with base {baseLen}cm, height {height}cm?",
                    $"A parallelogram-shaped tile has base {baseLen}cm, perpendicular height {height}cm.",
                    $"{area} cm²",
                    TextUtil.H("Area = base × height", "Height is perpendicular to base"),
                    TextUtil.S($"A = {baseLen} × {height}", $"= {area} cm²"),
                    $"Area = {area} cm²",
                    TextUtil.Mistakes("Using slanted side as height", "Wrong formula"),
                    true, "Draw parallelogram showing base and perpendicular height"
                );
            }
        });

        t.Add(new Template {
            id = "M_PYTHAGOREAN_FIND_HYPOTENUSE", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int a = R(3, 8);
                int b = R(3, 8);
                double c = Math.Sqrt(a*a + b*b);
                return Base(
                    "Pythagorean Theorem",
                    $"Right triangle: legs = {a} cm and {b} cm. Find hypotenuse.",
                    $"Find longest side of right triangle with sides {a}cm and {b}cm",
                    $"A ladder leans against wall. Base {a}m from wall, ladder reaches {b}m high. Ladder length?",
                    $"{Fmt(c)} cm",
                    TextUtil.H("a² + b² = c²", "Square legs, add, square root"),
                    TextUtil.S($"{a}² + {b}² = c²", $"{a*a} + {b*b} = c²", $"{a*a+b*b} = c²", $"c = √{a*a+b*b} ≈ {Fmt(c)}"),
                    $"Hypotenuse ≈ {Fmt(c)} cm",
                    TextUtil.Mistakes("Adding instead of using squares", "Wrong formula"),
                    true, "Draw right triangle labeled a, b, c"
                );
            }
        });

        t.Add(new Template {
            id = "M_PYTHAGOREAN_FIND_LEG", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int c = R(10, 17);
                int a = R(6, 10);
                double b = Math.Sqrt(c*c - a*a);
                return Base(
                    "Find Missing Leg",
                    $"Right triangle: hypotenuse = {c} cm, one leg = {a} cm. Find other leg.",
                    $"Find missing side of right triangle",
                    $"A right triangle has hypotenuse {c}cm, one side {a}cm.",
                    $"{Fmt(b)} cm",
                    TextUtil.H("a² + b² = c² → b² = c² - a²", "Square hypotenuse, subtract leg square"),
                    TextUtil.S($"{c}² - {a}² = b²", $"{c*c} - {a*a} = b²", $"{c*c-a*a} = b²", $"b = √{c*c-a*a} ≈ {Fmt(b)}"),
                    $"Missing leg ≈ {Fmt(b)} cm",
                    TextUtil.Mistakes("Wrong subtraction order", "Not taking square root"),
                    true, "Draw right triangle with hypotenuse labeled"
                );
            }
        });

        t.Add(new Template {
            id = "M_VOLUME_CYLINDER", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int radius = R(3, 8);
                int height = R(5, 12);
                double volume = PI * radius * radius * height;
                return Base(
                    "Volume of Cylinder",
                    $"Cylinder: radius = {radius} cm, height = {height} cm. Find volume.",
                    $"Space inside cylinder with radius {radius}cm, height {height}cm?",
                    $"A cylindrical can has radius {radius}cm, height {height}cm. Volume it holds?",
                    $"{Fmt(volume)} cm³",
                    TextUtil.H("Volume = πr²h", "Area of circular base × height"),
                    TextUtil.S($"V = π × {radius}² × {height}", $"≈ 3.14 × {radius*radius} × {height}", $"≈ {Fmt(volume)} cm³"),
                    $"Volume ≈ {Fmt(volume)} cm³",
                    TextUtil.Mistakes("Using diameter", "Wrong formula"),
                    true, "Draw cylinder with dimensions"
                );
            }
        });

        t.Add(new Template {
            id = "M_SURFACE_AREA_CUBE", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int side = R(4, 11);
                int surfaceArea = 6 * side * side;
                return Base(
                    "Surface Area of Cube",
                    $"Cube side = {side} cm. Find surface area.",
                    $"Total area of all faces of cube with side {side}cm?",
                    $"A cube-shaped gift has side {side}cm. Wrapping paper needed?",
                    $"{surfaceArea} cm²",
                    TextUtil.H("Surface area = 6 × side²", "6 equal square faces"),
                    TextUtil.S($"SA = 6 × {side}²", $"= 6 × {side*side}", $"= {surfaceArea} cm²"),
                    $"Surface area = {surfaceArea} cm²",
                    TextUtil.Mistakes("Using volume formula", "Not multiplying by 6"),
                    true, "Draw unfolded cube net"
                );
            }
        });

        t.Add(new Template {
            id = "M_SURFACE_AREA_RECT_PRISM", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int l = R(5, 10);
                int w = R(4, 8);
                int h = R(3, 7);
                int surfaceArea = 2*(l*w + l*h + w*h);
                return Base(
                    "Surface Area of Rectangular Prism",
                    $"Box: {l}×{w}×{h} cm. Find surface area.",
                    $"Total area of all faces of box {l}×{w}×{h}cm?",
                    $"A box needs wrapping. Dimensions: {l}×{w}×{h}cm.",
                    $"{surfaceArea} cm²",
                    TextUtil.H("SA = 2(lw + lh + wh)", "Sum areas of all 6 faces"),
                    TextUtil.S($"SA = 2[({l}×{w}) + ({l}×{h}) + ({w}×{h})]", $"= 2[{l*w} + {l*h} + {w*h}]", $"= 2×{l*w + l*h + w*h}", $"= {surfaceArea} cm²"),
                    $"Surface area = {surfaceArea} cm²",
                    TextUtil.Mistakes("Missing some faces", "Wrong formula"),
                    true, "Draw unfolded box net"
                );
            }
        });

        t.Add(new Template {
            id = "M_COORDINATE_DISTANCE", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int x1 = R(1, 6);
                int y1 = R(1, 6);
                int x2 = R(7, 12);
                int y2 = y1; // Horizontal distance only for simplicity
                int distance = Math.Abs(x2 - x1);
                return Base(
                    "Distance on Coordinate Plane",
                    $"Points: ({x1},{y1}) and ({x2},{y2}). Find distance.",
                    $"Distance between these points?",
                    $"Two points on same horizontal line",
                    $"{distance} units",
                    TextUtil.H("Horizontal distance = |x₂ - x₁|", "Same y-coordinate"),
                    TextUtil.S($"Distance = |{x2} - {x1}|", $"= |{x2-x1}|", $"= {distance}"),
                    $"Distance = {distance} units",
                    TextUtil.Mistakes("Adding coordinates", "Wrong subtraction"),
                    true, "Draw coordinate plane with points"
                );
            }
        });

        t.Add(new Template {
            id = "M_MIDPOINT", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int x1 = R(1, 6);
                int y1 = R(1, 6);
                int x2 = R(7, 12);
                int y2 = R(7, 12);
                double mx = (x1 + x2) / 2.0;
                double my = (y1 + y2) / 2.0;
                return Base(
                    "Midpoint",
                    $"Points: ({x1},{y1}) and ({x2},{y2}). Find midpoint.",
                    $"Point exactly halfway between these points?",
                    "Midpoint = average of x's, average of y's",
                    $"({Fmt(mx)}, {Fmt(my)})",
                    TextUtil.H("Midpoint = ((x₁+x₂)/2, (y₁+y₂)/2)", "Average coordinates"),
                    TextUtil.S($"M_x = ({x1} + {x2})/2 = {Fmt(mx)}", $"M_y = ({y1} + {y2})/2 = {Fmt(my)}"),
                    $"Midpoint = ({Fmt(mx)}, {Fmt(my)})",
                    TextUtil.Mistakes("Subtracting instead of adding", "Dividing only one coordinate"),
                    true, "Draw coordinate plane showing midpoint"
                );
            }
        });

        t.Add(new Template {
            id = "M_ANGLES_QUADRILATERAL", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int angle1 = R(40, 81);
                int angle2 = R(40, 81);
                int angle3 = R(40, 81);
                int angle4 = 360 - angle1 - angle2 - angle3;
                return Base(
                    "Quadrilateral Angles",
                    $"Quadrilateral has angles {angle1}°, {angle2}°, {angle3}°. Find fourth angle.",
                    $"Fourth angle in quadrilateral?",
                    "Sum of angles in quadrilateral = 360°",
                    $"{angle4}°",
                    TextUtil.H("Sum of angles = 360°", "Subtract known angles from 360"),
                    TextUtil.S($"Fourth = 360° - {angle1}° - {angle2}° - {angle3}°", $"= {angle4}°"),
                    $"Fourth angle = {angle4}°",
                    TextUtil.Mistakes("Using 180° instead of 360°", "Wrong arithmetic"),
                    true, "Draw quadrilateral with three angles labeled"
                );
            }
        });

        t.Add(new Template {
            id = "M_CIRCLE_AREA_FROM_DIAMETER", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int diameter = R(6, 16);
                double radius = diameter / 2.0;
                double area = PI * radius * radius;
                return Base(
                    "Circle Area from Diameter",
                    $"Circle diameter = {diameter} cm. Find area.",
                    $"Area of circle with diameter {diameter}cm?",
                    "First find radius (half of diameter)",
                    $"{Fmt(area)} cm²",
                    TextUtil.H("Radius = diameter ÷ 2", "Area = πr²"),
                    TextUtil.S($"Radius = {diameter} ÷ 2 = {radius} cm", $"A = π × {radius}²", $"≈ 3.14 × {radius*radius}", $"≈ {Fmt(area)} cm²"),
                    $"Area ≈ {Fmt(area)} cm²",
                    TextUtil.Mistakes("Using diameter directly in formula", "Not halving diameter"),
                    true, "Draw circle showing diameter and radius"
                );
            }
        });

        t.Add(new Template {
            id = "M_VOLUME_SPHERE", minDiff = QuestionDifficulty.Medium, weight = 4,
            build = () => {
                int radius = R(3, 8);
                double volume = (4.0/3.0) * PI * radius * radius * radius;
                return Base(
                    "Volume of Sphere",
                    $"Sphere radius = {radius} cm. Find volume.",
                    $"Space inside sphere with radius {radius}cm?",
                    $"A ball has radius {radius}cm. Volume?",
                    $"{Fmt(volume)} cm³",
                    TextUtil.H("Volume = (4/3)πr³", "Cube radius, multiply by π and 4/3"),
                    TextUtil.S($"V = (4/3) × π × {radius}³", $"≈ (4/3) × 3.14 × {radius*radius*radius}", $"≈ {Fmt(volume)} cm³"),
                    $"Volume ≈ {Fmt(volume)} cm³",
                    TextUtil.Mistakes("Using area formula", "Wrong formula"),
                    true, "Draw sphere"
                );
            }
        });

        t.Add(new Template {
            id = "M_AREA_COMPOSITE_SHAPE", minDiff = QuestionDifficulty.Medium, weight = 5,
            build = () => {
                int rectL = R(8, 15);
                int rectW = R(4, 8);
                int triangleH = R(3, 7);
                // Shape: rectangle with triangle on top
                int rectArea = rectL * rectW;
                int triArea = rectL * triangleH / 2;
                int totalArea = rectArea + triArea;
                return Base(
                    "Composite Shape Area",
                    $"Shape: rectangle {rectL}×{rectW} cm with triangle (base {rectL} cm, height {triangleH} cm) on top. Total area?",
                    $"Area of this L-shaped or combined shape?",
                    $"A house shape: rectangular base, triangular roof",
                    $"{totalArea} cm²",
                    TextUtil.H("Break into simple shapes", "Find area of each part", "Add areas"),
                    TextUtil.S($"Rectangle area = {rectL} × {rectW} = {rectArea}", $"Triangle area = ½ × {rectL} × {triangleH} = {triArea}", $"Total = {rectArea} + {triArea} = {totalArea}"),
                    $"Total area = {totalArea} cm²",
                    TextUtil.Mistakes("Overlapping areas", "Missing parts"),
                    true, "Draw composite shape divided into parts"
                );
            }
        });

        // ------------------------------------------------------------
        // HARD: Trigonometry, Similarity, Advanced 3D
        // ------------------------------------------------------------

        t.Add(new Template {
            id = "H_TRIG_SOHCAHTOA", minDiff = QuestionDifficulty.Hard, weight = 6,
            build = () => {
                int angle = 30; // or 45, 60
                string[] angles = {"30°", "45°", "60°"};
                string[] sinVals = {"1/2", "√2/2", "√3/2"};
                string[] cosVals = {"√3/2", "√2/2", "1/2"};
                int idx = R(0, 3);
                string trigFunc = R(0, 2) == 0 ? "sin" : "cos";
                string answer = trigFunc == "sin" ? sinVals[idx] : cosVals[idx];
                
                return Base(
                    "Trigonometric Ratios",
                    $"Find {trigFunc}({angles[idx]})",
                    $"Value of {trigFunc}({angles[idx]})?",
                    "Use special right triangles or unit circle",
                    answer,
                    TextUtil.H("SOH: sin = opposite/hypotenuse", "CAH: cos = adjacent/hypotenuse", "Special triangles: 30-60-90, 45-45-90"),
                    GetTrigSteps(trigFunc, angles[idx], answer),
                    $"{trigFunc}({angles[idx]}) = {answer}",
                    TextUtil.Mistakes("Confusing sin and cos", "Wrong triangle ratios"),
                    true, "Draw appropriate right triangle"
                );
            }
        });

        t.Add(new Template {
            id = "H_SIMILAR_TRIANGLES", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int scale = R(2, 4);
                int side1 = R(4, 9);
                int side2 = side1 * scale;
                return Base(
                    "Similar Triangles",
                    $"Triangle A has side {side1} cm. Similar triangle B has corresponding side {side2} cm. Scale factor?",
                    $"How many times larger is triangle B?",
                    "Scale factor = corresponding side ratio",
                    scale.ToString(),
                    TextUtil.H("Scale factor = new/original", "Corresponding sides proportional"),
                    TextUtil.S($"Scale = {side2} ÷ {side1}", $"= {scale}"),
                    $"Scale factor = {scale}",
                    TextUtil.Mistakes("Inverting ratio", "Using wrong sides"),
                    true, "Draw two similar triangles"
                );
            }
        });

        t.Add(new Template {
            id = "H_CIRCLE_ARC_LENGTH", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int radius = R(5, 11);
                int angle = 90; // or 60, 120, 180
                double arcLength = (angle / 360.0) * 2 * PI * radius;
                return Base(
                    "Arc Length",
                    $"Circle radius = {radius} cm, central angle = {angle}°. Find arc length.",
                    $"Length of arc with angle {angle}° in circle radius {radius}cm?",
                    "Arc length = (angle/360) × circumference",
                    $"{Fmt(arcLength)} cm",
                    TextUtil.H("Arc length = (θ/360) × 2πr", "Fraction of circumference"),
                    TextUtil.S($"Circumference = 2π{radius} ≈ {Fmt(2*PI*radius)}", $"Arc = ({angle}/360) × {Fmt(2*PI*radius)}", $"≈ {Fmt(arcLength)} cm"),
                    $"Arc length ≈ {Fmt(arcLength)} cm",
                    TextUtil.Mistakes("Using diameter", "Wrong fraction"),
                    true, "Draw circle showing arc and central angle"
                );
            }
        });

        t.Add(new Template {
            id = "H_CIRCLE_SECTOR_AREA", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int radius = R(6, 12);
                int angle = 90;
                double sectorArea = (angle / 360.0) * PI * radius * radius;
                return Base(
                    "Sector Area",
                    $"Circle radius = {radius} cm, central angle = {angle}°. Find sector area.",
                    $"Area of pizza slice with angle {angle}° from radius {radius}cm circle?",
                    "Sector area = (angle/360) × circle area",
                    $"{Fmt(sectorArea)} cm²",
                    TextUtil.H("Sector area = (θ/360) × πr²", "Fraction of circle area"),
                    TextUtil.S($"Circle area = π{radius}² ≈ {Fmt(PI*radius*radius)}", $"Sector = ({angle}/360) × {Fmt(PI*radius*radius)}", $"≈ {Fmt(sectorArea)} cm²"),
                    $"Sector area ≈ {Fmt(sectorArea)} cm²",
                    TextUtil.Mistakes("Using circumference", "Wrong fraction"),
                    true, "Draw circle sector"
                );
            }
        });

        t.Add(new Template {
            id = "H_SURFACE_AREA_CYLINDER", minDiff = QuestionDifficulty.Hard, weight = 5,
            build = () => {
                int radius = R(4, 9);
                int height = R(6, 15);
                double surfaceArea = 2*PI*radius*radius + 2*PI*radius*height;
                return Base(
                    "Surface Area of Cylinder",
                    $"Cylinder: radius = {radius} cm, height = {height} cm. Find total surface area.",
                    $"Area to paint entire cylinder?",
                    "SA = 2πr² (ends) + 2πrh (side)",
                    $"{Fmt(surfaceArea)} cm²",
                    TextUtil.H("SA = 2 × area of circles + area of rectangle (unrolled side)", "Side area = circumference × height"),
                                       TextUtil.S(
                        $"Ends: 2 × π{radius}² ≈ {Fmt(2*PI*radius*radius)}",
                        $"Side: 2π{radius} × {height} ≈ {Fmt(2*PI*radius*height)}",
                        $"Total SA ≈ {Fmt(surfaceArea)} cm²"
                    ),
                    $"Total surface area ≈ {Fmt(surfaceArea)} cm²",
                    TextUtil.Mistakes("Forgetting the two circles", "Using volume formula", "Using diameter instead of radius"),
                    true, "Draw cylinder; show 2 circles + unrolled rectangle"
                );
            }
        });

        // ------------------------------------------------------------
        // TODO: add more HARD templates here...
        // ------------------------------------------------------------

        return t;
    }

    // -------- Small helper functions used above --------
    static string GetSides(string shape)
    {
        switch (shape)
        {
            case "triangle": return "3";
            case "square": return "4";
            case "rectangle": return "4";
            case "circle": return "0";
            default: return "0";
        }
    }

    static string GetShapeHint(string shape)
    {
        switch (shape)
        {
            case "triangle": return "A triangle has 3 straight sides.";
            case "square": return "A square has 4 equal sides.";
            case "rectangle": return "A rectangle has 4 sides (opposite sides equal).";
            case "circle": return "A circle has no straight sides.";
            default: return "Think about the shape's sides.";
        }
    }

    static string[] GetShapeSteps(string shape)
    {
        // TextUtil.S(...) returns string[] in your project, so we mirror that style.
        switch (shape)
        {
            case "triangle": return TextUtil.S("A triangle has 3 corners (vertices).", "So it has 3 sides.");
            case "square": return TextUtil.S("A square has 4 corners.", "So it has 4 sides.");
            case "rectangle": return TextUtil.S("A rectangle has 4 corners.", "So it has 4 sides.");
            case "circle": return TextUtil.S("A circle is round.", "It has 0 straight sides.");
            default: return TextUtil.S("Identify the corners.", "Count the sides.");
        }
    }

    static string GetShapeAnswer(string shape)
    {
        if (shape == "circle") return "A circle has 0 sides.";
        return $"A {shape} has {GetSides(shape)} sides.";
    }

    static string[] GetTrigSteps(string trigFunc, string angle, string answer)
    {
        return TextUtil.S(
            $"Use special angles: {angle}.",
            $"{trigFunc}({angle}) = {answer}."
        );
    }
}
