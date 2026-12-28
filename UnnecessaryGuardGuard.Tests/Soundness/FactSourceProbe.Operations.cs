using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    internal sealed partial class FactSourceProbe
    {
        private readonly HashSet<ITypeSymbol> _newRefArrays = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeSymbol> _elementReads = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeSymbol> _structsWithRefField = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeSymbol> _defaults = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeSymbol> _news = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeSymbol> _structArrays = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, int> _callSites = new(SymbolEqualityComparer.Default);
        private readonly HashSet<IFieldSymbol> _readonlyFields = new(SymbolEqualityComparer.Default);
        private readonly HashSet<IFieldSymbol> _assignedFields = new(SymbolEqualityComparer.Default);
        private bool _userCall;
        private bool _fieldRead;
        private bool _jsonCall;
        private bool _jsonPropertyRead;

        private static bool IsNonNullReference(ITypeSymbol? type) =>
            type is { IsReferenceType: true, NullableAnnotation: NullableAnnotation.NotAnnotated } && type.SpecialType != SpecialType.System_Void;

        private static ValueKind KindOf(ITypeSymbol? type)
        {
            ITypeSymbol? current = type;
            if (current is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
            {
                current = nullable.TypeArguments[0];
            }

            if (current is INamedTypeSymbol { EnumUnderlyingType: not null })
            {
                return ValueKind.Enum;
            }

            return current?.SpecialType switch
            {
                SpecialType.System_Single or SpecialType.System_Double => ValueKind.Float,
                SpecialType.System_Boolean => ValueKind.Bool,
                SpecialType.System_String => ValueKind.String,
                SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Int32
                    or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Char => ValueKind.Int,
                _ => ValueKind.Other,
            };
        }

        private static string KindName(ValueKind kind) =>
            kind switch
            {
                ValueKind.Float => "float",
                ValueKind.Int => "int",
                ValueKind.Bool => "bool",
                ValueKind.Enum => "enum",
                ValueKind.String => "string",
                _ => "other",
            };

        private static IOperation Strip(IOperation operation)
        {
            IOperation current = operation;
            while (current is IConversionOperation conversion && !conversion.Conversion.IsUserDefined)
            {
                current = conversion.Operand;
            }

            return current;
        }

        private static IEnumerable<IOperation> AncestorsOf(IOperation operation)
        {
            for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                yield return parent;
            }
        }

        private static bool IsConstant(IOperation operation) => operation.ConstantValue.HasValue || Strip(operation).ConstantValue.HasValue;

        private static bool IsNullLiteral(IOperation operation) => Strip(operation) is { ConstantValue: { HasValue: true, Value: null } };

        private static bool IsLengthLike(IOperation operation) => Strip(operation) is IPropertyReferenceOperation { Property.Name: "Length" or "Count" };

        private static bool InSource(IMethodSymbol method) => method.Locations.Any(static location => location.IsInSource);

        private static bool InSystem(ISymbol symbol)
        {
            string? name = symbol.ContainingNamespace?.ToDisplayString();
            return name is not null && (string.Equals(name, "System", StringComparison.Ordinal) || name.StartsWith("System.", StringComparison.Ordinal));
        }

        private static bool HasInitializer(IFieldSymbol field) =>
            field.DeclaringSyntaxReferences.Any(static reference => reference.GetSyntax() is VariableDeclaratorSyntax { Initializer: not null });

        private void Classify(IOperation op, ISymbol? method)
        {
            switch (op)
            {
                case IBinaryOperation binary:
                    ClassifyBinary(binary);
                    break;
                case IUnaryOperation unary:
                    ClassifyUnary(unary);
                    break;
                case IInvocationOperation invocation:
                    ClassifyInvocation(invocation, method);
                    break;
                case IConversionOperation conversion:
                    ClassifyConversion(conversion);
                    break;
                case IPropertyReferenceOperation property:
                    ClassifyProperty(property);
                    break;
                case IFieldReferenceOperation field:
                    NoteReadonlyField(field.Field);
                    ClassifyField(field);
                    break;
                case IArrayElementReferenceOperation element:
                    ClassifyElement(element);
                    break;
                case IArrayCreationOperation or IObjectCreationOperation or IDefaultValueOperation:
                    ClassifyCreation(op);
                    break;
                case IConditionalOperation or ISwitchOperation or ISwitchExpressionOperation:
                    ClassifyBranch(op);
                    break;
                case IPatternOperation or IIsTypeOperation:
                    ClassifyPattern(op);
                    break;
                case IVariableDeclaratorOperation or ISimpleAssignmentOperation or ICompoundAssignmentOperation or IIncrementOrDecrementOperation:
                    NoteAssignedField(op);
                    ClassifyWrite(op);
                    break;
                default:
                    ClassifyOther(op);
                    break;
            }
        }

        private void ClassifyBinary(IBinaryOperation binary)
        {
            BinaryOperatorKind kind = binary.OperatorKind;
            ValueKind family = KindOf(binary.Type);
            if (family == ValueKind.Bool && kind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And)
            {
                Add("logic:and");
            }
            else if (family == ValueKind.Bool && kind is BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.Or)
            {
                Add("logic:or");
            }
            else if (kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)
            {
                ClassifyComparison(binary);
            }
            else if (!binary.ConstantValue.HasValue)
            {
                string name = kind switch
                {
                    BinaryOperatorKind.Add => "add",
                    BinaryOperatorKind.Subtract => "sub",
                    BinaryOperatorKind.Multiply => "mul",
                    BinaryOperatorKind.Divide => "div",
                    BinaryOperatorKind.Remainder => "rem",
                    BinaryOperatorKind.And => "and",
                    BinaryOperatorKind.Or => "or",
                    BinaryOperatorKind.ExclusiveOr => "xor",
                    BinaryOperatorKind.LeftShift => "shl",
                    BinaryOperatorKind.RightShift => "shr",
                    _ => string.Empty,
                };
                if (name.Length > 0)
                {
                    Add("op:" + KindName(family) + ":" + name);
                }
            }
        }

        private void ClassifyComparison(IBinaryOperation binary)
        {
            if (binary.Syntax.Parent is ForStatementSyntax)
            {
                return;
            }

            IOperation left = Strip(binary.LeftOperand);
            IOperation right = Strip(binary.RightOperand);
            bool anyConstant = IsConstant(binary.LeftOperand) || IsConstant(binary.RightOperand);
            if (IsNullLiteral(binary.LeftOperand) || IsNullLiteral(binary.RightOperand))
            {
                Add("cmp:null");
                NoteNullOperand(IsNullLiteral(binary.LeftOperand) ? right : left);
                return;
            }

            switch (KindOf(left.Type))
            {
                case ValueKind.Float:
                    Add(anyConstant ? "cmp:float-const" : "cmp:float-pair");
                    break;
                case ValueKind.Enum:
                    Add("cmp:enum");
                    break;
                case ValueKind.Bool:
                    Add("cmp:bool");
                    break;
                case ValueKind.String:
                    Add("cmp:string");
                    break;
                case ValueKind.Int:
                    ClassifyIntegerComparison(binary, left, right, anyConstant);
                    break;
                default:
                    break;
            }
        }

        private void ClassifyIntegerComparison(IBinaryOperation binary, IOperation left, IOperation right, bool anyConstant)
        {
            if (IsLengthLike(left) || IsLengthLike(right))
            {
                Add("cmp:length");
            }

            if (!anyConstant)
            {
                Add("cmp:int-pair");
                return;
            }

            Add("cmp:int-const");
            if (binary.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)
            {
                Add("cmp:int-eq-const");
            }
        }

        private void NoteNullOperand(IOperation operand)
        {
            string? kind = operand switch
            {
                ILocalReferenceOperation local when IsNonNullReference(local.Local.Type) => "decl:nonnull-local",
                IParameterReferenceOperation parameter when IsNonNullReference(parameter.Parameter.Type) => "decl:nonnull-parameter",
                IFieldReferenceOperation field when IsNonNullReference(field.Field.Type) => "decl:nonnull-field",
                IPropertyReferenceOperation property when IsNonNullReference(property.Property.Type) => "decl:nonnull-field",
                IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol array } when IsNonNullReference(array.ElementType) => "decl:nonnull-local",
                _ => null,
            };
            if (kind is not null)
            {
                Add(kind);
            }
        }

        private void ClassifyUnary(IUnaryOperation unary)
        {
            ValueKind family = KindOf(unary.Type);
            if (unary.ConstantValue.HasValue)
            {
                return;
            }

            if (unary.OperatorKind == UnaryOperatorKind.Minus)
            {
                Add("op:" + KindName(family) + ":neg");
            }
            else if (unary.OperatorKind == UnaryOperatorKind.Plus)
            {
                Add("op:unary-plus");
            }
            else if (unary.OperatorKind == UnaryOperatorKind.Not && family == ValueKind.Bool)
            {
                Add("logic:not");
                if (Strip(unary.Operand) is ILocalReferenceOperation)
                {
                    Add("cond:bool-local");
                }
            }
        }

        private void ClassifyConversion(IConversionOperation conversion)
        {
            if (conversion.ConstantValue.HasValue || conversion.Conversion.IsUserDefined || conversion.Conversion.IsIdentity || conversion.Operand.ConstantValue.HasValue)
            {
                return;
            }

            ValueKind from = KindOf(conversion.Operand.Type);
            ValueKind to = KindOf(conversion.Type);
            if (from == ValueKind.Int && to == ValueKind.Int)
            {
                Add("conv:int->int");
            }
            else if (from == ValueKind.Int && to == ValueKind.Float)
            {
                Add("conv:int->float");
            }
            else if (from == ValueKind.Float && to == ValueKind.Int)
            {
                Add("conv:float->int");
            }
            else if (from == ValueKind.Float && to == ValueKind.Float && conversion.Operand.Type?.SpecialType != conversion.Type?.SpecialType)
            {
                Add(conversion.Type?.SpecialType == SpecialType.System_Single ? "conv:float->float-narrow" : "conv:float->float-widen");
            }
        }

        private void ClassifyCreation(IOperation op)
        {
            switch (op)
            {
                case IArrayCreationOperation { Type: IArrayTypeSymbol arrayType }:
                    Add("new:array");
                    if (IsNonNullReference(arrayType.ElementType))
                    {
                        _newRefArrays.Add(arrayType.ElementType);
                    }

                    if (arrayType.ElementType is { IsValueType: true, TypeKind: TypeKind.Struct, SpecialType: SpecialType.None })
                    {
                        _structArrays.Add(arrayType.ElementType);
                    }

                    break;
                case IObjectCreationOperation { Type: { IsValueType: true, TypeKind: TypeKind.Struct, SpecialType: SpecialType.None } structType, Arguments.IsEmpty: true }:
                    Add("new:struct-default");
                    _news.Add(structType);
                    break;
                case IObjectCreationOperation { Type.IsReferenceType: true }:
                    Add("new:object");
                    break;
                case IDefaultValueOperation { Type: { } defaultType }:
                    Add("default:value");
                    _defaults.Add(defaultType);
                    break;
                default:
                    break;
            }
        }

        private void ClassifyBranch(IOperation op)
        {
            switch (op)
            {
                case IConditionalOperation conditional:
                    if (conditional.Syntax is ConditionalExpressionSyntax)
                    {
                        Add("cond:ternary");
                    }

                    if (Strip(conditional.Condition) is ILocalReferenceOperation { Type.SpecialType: SpecialType.System_Boolean })
                    {
                        Add("cond:bool-local");
                    }

                    break;
                case ISwitchOperation switchOperation:
                    Add("switch:statement");
                    if (KindOf(switchOperation.Value.Type) == ValueKind.Enum)
                    {
                        Add("switch:enum");
                    }

                    break;
                case ISwitchExpressionOperation switchExpression:
                    Add("switch:expression");
                    if (KindOf(switchExpression.Value.Type) == ValueKind.Enum)
                    {
                        Add("switch:enum");
                    }

                    break;
                default:
                    break;
            }
        }

        private void ClassifyPattern(IOperation op)
        {
            switch (op)
            {
                case IConstantPatternOperation constant:
                    Add(IsNullLiteral(constant.Value) ? "pat:null" : "pat:constant");
                    break;
                case IRelationalPatternOperation:
                    Add("pat:relational");
                    break;
                case INegatedPatternOperation:
                    Add("pat:negated");
                    break;
                case IBinaryPatternOperation:
                    Add("pat:binary");
                    break;
                case ITypePatternOperation:
                    Add("pat:type");
                    break;
                case IDeclarationPatternOperation:
                    Add("pat:declaration");
                    break;
                case IIsTypeOperation:
                    Add("pat:is-type");
                    break;
                default:
                    break;
            }
        }

        private void ClassifyOther(IOperation op)
        {
            switch (op)
            {
                case IConditionalAccessOperation:
                    Add("null-conditional");
                    break;
                case ICoalesceOperation:
                    Add("coalesce");
                    break;
                case IInterpolatedStringOperation:
                    Add("interpolated");
                    break;
                case IAwaitOperation:
                    Add("kill:await");
                    break;
                case ILockOperation:
                    Add("kill:lock");
                    break;
                case ITryOperation:
                    Add("flow:try");
                    break;
                case IAnonymousFunctionOperation:
                    Add("flow:lambda");
                    break;
                case ILocalFunctionOperation:
                    Add("flow:local-function");
                    break;
                case IAddressOfOperation:
                    Add("kill:ref-local");
                    break;
                case IArgumentOperation argument:
                    ClassifyArgument(argument);
                    break;
                case IMethodReferenceOperation { Method: { MethodKind: MethodKind.Ordinary } referenced, Parent: IDelegateCreationOperation } when InSource(referenced):
                    Add("param:escaped");
                    break;
                case ILoopOperation loop:
                    ClassifyLoop(loop);
                    break;
                default:
                    break;
            }
        }

        private void ClassifyArgument(IArgumentOperation argument)
        {
            if (argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out })
            {
                Add("arg:ref-out");
                if (Strip(argument.Value) is IFieldReferenceOperation field)
                {
                    _assignedFields.Add(field.Field.OriginalDefinition);
                }
            }

            bool arrayReference = Strip(argument.Value) is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation && argument.Value.Type is IArrayTypeSymbol;
            if (arrayReference && argument.Parent is IInvocationOperation { TargetMethod.Name: not "IndexOf" })
            {
                Add("kill:array-passed");
            }
        }

        private void ClassifyLoop(ILoopOperation loop)
        {
            var written = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            foreach (IOperation inner in loop.Body.DescendantsAndSelf())
            {
                IOperation? target = inner switch
                {
                    ISimpleAssignmentOperation assignment => assignment.Target,
                    ICompoundAssignmentOperation compound => compound.Target,
                    IIncrementOrDecrementOperation increment => increment.Target,
                    _ => null,
                };
                if (target is not null && Strip(target) is ILocalReferenceOperation local
                    && !local.Local.DeclaringSyntaxReferences.Any(reference => loop.Syntax.Span.Contains(reference.Span)))
                {
                    written.Add(local.Local);
                }
            }

            bool read = loop.Body.DescendantsAndSelf().OfType<IConditionalOperation>()
                .Any(conditional => conditional.Condition.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(reference => written.Contains(reference.Local)));
            if (read)
            {
                Add("flow:loop-carried");
            }
        }

        // Called after every program of the batch is read.
        private void Finish()
        {
            if (_newRefArrays.Overlaps(_elementReads))
            {
                Add("null:new-ref-array-element-read");
            }

            foreach (ITypeSymbol type in _structsWithRefField)
            {
                NoteStruct(type);
            }

            if (_jsonCall && _jsonPropertyRead)
            {
                Add("null:json-property");
            }

            if (_callSites.Values.Any(count => count >= 2))
            {
                Add("param:callers-multi");
            }

            if (_userCall && _fieldRead)
            {
                Add("kill:call-field");
            }

            if (_readonlyFields.Any(field => !_assignedFields.Contains(field)))
            {
                Add("field:default-readonly");
            }
        }

        private void NoteStruct(ITypeSymbol type)
        {
            if (_defaults.Contains(type))
            {
                Add("null:struct-field-default");
            }

            if (_news.Contains(type))
            {
                Add("null:struct-field-new");
            }

            if (_structArrays.Contains(type))
            {
                Add("null:struct-field-array");
            }
        }

        private void NoteReadonlyField(IFieldSymbol field)
        {
            IFieldSymbol definition = field.OriginalDefinition;
            if (definition.IsReadOnly && !definition.IsStatic && !definition.IsConst && !definition.IsImplicitlyDeclared
                && definition.Locations.Any(static location => location.IsInSource)
                && !_assignedFields.Contains(definition) && !HasInitializer(definition))
            {
                _readonlyFields.Add(definition);
            }
        }

        private void NoteAssignedField(IOperation operation)
        {
            IOperation? target = operation switch
            {
                ISimpleAssignmentOperation assignment => assignment.Target,
                ICompoundAssignmentOperation compound => compound.Target,
                IIncrementOrDecrementOperation increment => increment.Target,
                _ => null,
            };
            if (target is not null && Strip(target) is IFieldReferenceOperation field)
            {
                _assignedFields.Add(field.Field.OriginalDefinition);
            }
        }
    }
}
