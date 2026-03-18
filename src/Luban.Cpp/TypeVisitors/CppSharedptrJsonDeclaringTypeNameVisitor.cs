using Luban.Types;
using Luban.TypeVisitors;

namespace Luban.Cpp.TypeVisitors;

public class CppSharedptrJsonDeclaringTypeNameVisitor : DecoratorFuncVisitor<string>
{
    public static CppSharedptrJsonDeclaringTypeNameVisitor Ins { get; } = new CppSharedptrJsonDeclaringTypeNameVisitor();

    public override string DoAccept(TType type)
    {
        return type.IsNullable ? $"::luban::SharedPtr<{type.Apply(CppSharedptrUnderlyingDeclaringTypeNameVisitor.Ins)}>" : type.Apply(CppSharedptrUnderlyingDeclaringTypeNameVisitor.Ins);
    }

    public override string Accept(TBean type)
    {
        return type.Apply(CppSharedptrUnderlyingDeclaringTypeNameVisitor.Ins);
    }
}
