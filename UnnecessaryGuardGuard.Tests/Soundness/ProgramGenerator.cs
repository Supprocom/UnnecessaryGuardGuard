using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Makes small programs: a loop over float or double arrays with one to three operations of the operation table and
    /// one to three guards whose conditions have several <c>||</c> parts (spec section 16, soundness by execution).
    /// </summary>
    internal sealed class ProgramGenerator
    {
        private static readonly string[] UnaryFunctions = { "Abs", "Sqrt", "Log", "Exp", "Floor", "Round", "Sin", "Cos", "Atan", "Tanh", "Cbrt", "Asinh" };
        private static readonly string[] BinaryFunctions = { "Pow", "Min", "Max" };
        private static readonly string[] Operators = { "+", "-", "*", "/", "%" };
        private static readonly string[] Constants = { "0", "1", "2", "0.5", "-1", "10", "100" };
        private static readonly string[] Comparisons = { "<", ">", "<=", ">=", "==" };
        private static readonly int[] Opcodes = { 2, 26, 47, 9 };
        private static readonly string[] SmallNumbers = { "0", "1", "5" };
        private static readonly string[] CastTypes = { "double", "int", "long" };

        private readonly SoundnessRandom _random;
        private readonly ShapeGenerator _shapes;
        private int _counter;

        public ProgramGenerator(SoundnessRandom random)
        {
            _random = random;
            _shapes = new ShapeGenerator(random);
        }

        public ProgramSpec Next()
        {
            _counter++;
            string name = "P" + _counter.ToString(CultureInfo.InvariantCulture);
            string type = _random.Chance(0.5) ? "float" : "double";
            if (_random.Chance(0.55))
            {
                return _shapes.Next(name, type, _random.Next(_shapes.Names.Count));
            }

            return _random.Chance(0.3) ? Opcode(name, type) : Plain(name, type);
        }

        private ProgramSpec Plain(string name, string type)
        {
            var items = new List<ProgramItem>();
            var variables = new List<string> { "a[i]", "b[i]" };
            int operations = 1 + _random.Next(3);
            for (int index = 1; index <= operations; index++)
            {
                string local = "v" + index.ToString(CultureInfo.InvariantCulture);
                items.Add(new DeclareItem(local, Expression(type, variables, depth: 1 + _random.Next(2))));
                variables.Add(local);
            }

            if (_random.Chance(0.3))
            {
                AddClamp(items, variables, type);
            }

            string last = variables[variables.Count - 1];
            int guards = 1 + _random.Next(3);
            string action = Action(type, variables);
            bool stored = false;
            for (int index = 0; index < guards; index++)
            {
                if (!stored && _random.Chance(0.4))
                {
                    items.Add(new StoreItem(last));
                    stored = true;
                }

                items.Add(new GuardItem(Parts(type, variables), _random.Chance(0.7) ? action : Action(type, variables)));
            }

            if (!stored)
            {
                items.Add(new StoreItem(last));
            }

            return new ProgramSpec(name, type, items) { Shape = items.OfType<ClampItem>().Any() ? "operations-and-clamps" : "operations" };
        }

        // A clamp at an extreme: of the type's own range (never changes a value, or only an infinity), or of another type.
        private void AddClamp(List<ProgramItem> items, List<string> variables, string type)
        {
            string math = string.Equals(type, "float", System.StringComparison.Ordinal) ? "MathF" : "Math";
            string operand = _random.Pick(variables);
            string name = "c" + (items.Count + 1).ToString(CultureInfo.InvariantCulture);
            int shape = _random.Next(10);
            string clamp;
            string declared = type;
            string bridge = name;
            if (shape < 2)
            {
                clamp = math + ".Min(" + operand + ", " + type + ".PositiveInfinity)";
            }
            else if (shape < 4)
            {
                clamp = math + ".Max(" + operand + ", " + type + ".NegativeInfinity)";
            }
            else if (shape < 5)
            {
                clamp = "Math.Clamp(" + operand + ", " + type + ".NegativeInfinity, " + type + ".PositiveInfinity)";
            }
            else if (shape < 6)
            {
                clamp = math + ".Min(" + operand + ", " + type + ".MaxValue)";
            }
            else if (shape < 7)
            {
                clamp = math + ".Max(" + operand + ", -" + type + ".MaxValue)";
            }
            else if (shape < 8)
            {
                clamp = "Math.Clamp(" + operand + ", -" + type + ".MaxValue, " + type + ".MaxValue)";
            }
            else if (shape < 9)
            {
                declared = "int";
                operand = "k[i]";
                clamp = _random.Chance(0.5) ? "Math.Min(k[i], int.MaxValue)" : "Math.Max(k[i], int.MinValue)";
                bridge = "(" + type + ")" + name;
            }
            else
            {
                declared = "long";
                operand = "(long)k[i]";
                clamp = "Math.Min((long)k[i], int.MaxValue)";
                bridge = "(" + type + ")" + name;
            }

            items.Add(shape is 4 or 7
                ? new ClampItem(declared, name, clamp, operand, withoutLower: math + ".Min(" + operand + ", " + ClampBound(type, shape, upper: true) + ")", withoutUpper: math + ".Max(" + operand + ", " + ClampBound(type, shape, upper: false) + ")")
                : new ClampItem(declared, name, clamp, operand));
            if (!string.Equals(declared, type, System.StringComparison.Ordinal))
            {
                string local = "w" + items.Count.ToString(CultureInfo.InvariantCulture);
                items.Add(new DeclareItem(local, bridge));
                variables.Add(local);
            }
            else
            {
                variables.Add(name);
            }
        }

        private static string ClampBound(string type, int shape, bool upper)
        {
            if (shape == 4)
            {
                return type + (upper ? ".PositiveInfinity" : ".NegativeInfinity");
            }

            return (upper ? string.Empty : "-") + type + ".MaxValue";
        }

        private ProgramSpec Opcode(string name, string type)
        {
            var items = new List<ProgramItem>();
            var variables = new List<string> { "a[i]", "b[i]" };
            int arms = 2 + _random.Next(3);
            var codes = new List<int>(Opcodes);
            var chosen = new List<int>();
            var expressions = new List<string>();
            for (int arm = 0; arm < arms && codes.Count > 0; arm++)
            {
                int position = _random.Next(codes.Count);
                chosen.Add(codes[position]);
                codes.RemoveAt(position);
                expressions.Add(Expression(type, variables, depth: 1));
            }

            items.Add(new OpcodeItem("v1", chosen, expressions));
            variables.Add("v1");
            items.Add(new StoreItem("v1"));
            int guards = 1 + _random.Next(2);
            string action = Action(type, variables);
            for (int index = 0; index < guards; index++)
            {
                items.Add(new GuardItem(Parts(type, variables), action));
            }

            return new ProgramSpec(name, type, items) { Shape = "opcode-switch" };
        }

        private string Action(string type, List<string> variables)
        {
            int pick = _random.Next(10);
            if (pick < 5)
            {
                return "valid = 0;";
            }

            if (pick < 7)
            {
                return "continue;";
            }

            if (pick < 8)
            {
                return "throw new InvalidOperationException();";
            }

            return variables.Count > 2 ? variables[2 + _random.Next(variables.Count - 2)] + " = (" + type + ")0;" : "valid = 0;";
        }

        private List<string> Parts(string type, List<string> variables)
        {
            var parts = new List<string>();
            int count = 1 + _random.Next(4);
            for (int index = 0; index < count; index++)
            {
                parts.Add(Part(type, variables));
            }

            return parts;
        }

        private string Part(string type, List<string> variables)
        {
            if (_random.Chance(0.1))
            {
                return "k[i] " + _random.Pick(Comparisons) + " " + _random.Pick(SmallNumbers);
            }

            string operand = _random.Pick(variables);
            int shape = _random.Next(20);
            if (shape < 9)
            {
                return "!" + type + ".IsFinite(" + operand + ")";
            }

            if (shape < 11)
            {
                return type + ".IsNaN(" + operand + ")";
            }

            if (shape < 13)
            {
                return type + ".IsInfinity(" + operand + ")";
            }

            return operand + " " + _random.Pick(Comparisons) + " " + Literal(type, _random.Pick(Constants));
        }

        private string Expression(string type, List<string> variables, int depth)
        {
            if (depth <= 0 || _random.Chance(0.3))
            {
                return Leaf(type, variables);
            }

            string math = string.Equals(type, "float", System.StringComparison.Ordinal) ? "MathF" : "Math";
            int pick = _random.Next(20);
            if (pick < 10)
            {
                return "(" + Expression(type, variables, depth - 1) + " " + _random.Pick(Operators) + " " + Expression(type, variables, depth - 1) + ")";
            }

            if (pick < 14)
            {
                return math + "." + _random.Pick(UnaryFunctions) + "(" + Expression(type, variables, depth - 1) + ")";
            }

            if (pick < 18)
            {
                string function = _random.Pick(BinaryFunctions);
                bool arithmetic = function is "Min" or "Max";
                return math + "." + function + "(" + Operand(type, variables, depth - 1, arithmetic) + ", " + Operand(type, variables, depth - 1, arithmetic) + ")";
            }

            string cast = _random.Pick(CastTypes);
            return "unchecked((" + type + ")(" + cast + ")(" + Expression(type, variables, depth - 1) + "))";
        }

        // Min and Max with a compile-time constant argument are clamps (spec 2.2), which are guards: the generator keeps
        // its arithmetic Min and Max free of constants, so every report is at a part it wrote.
        private string Operand(string type, List<string> variables, int depth, bool needsVariable)
        {
            for (int attempt = 0; attempt < 6; attempt++)
            {
                string expression = Expression(type, variables, depth);
                if (!needsVariable || expression.Contains("[i]", System.StringComparison.Ordinal) || expression.Any(character => character == (char)118))
                {
                    return expression;
                }
            }

            return "a[i]";
        }

        private string Leaf(string type, List<string> variables)
        {
            int pick = _random.Next(10);
            if (pick < 7)
            {
                return _random.Pick(variables);
            }

            return pick < 8 ? "((" + type + ")k[i])" : Literal(type, _random.Pick(Constants));
        }

        private static string Literal(string type, string constant) => "(" + constant + (string.Equals(type, "float", System.StringComparison.Ordinal) ? "f" : "d") + ")";
    }
}
