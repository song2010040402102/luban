using Luban.Cpp.TypeVisitors;
using Luban.Types;
using Scriban.Runtime;

namespace Luban.Cpp.TemplateExtensions;

public class CppSharedptrJsonTemplateExtension : ScriptObject
{
    public static string Deserialize(string jsonVar, string fieldName, TType type)
    {
        if (type.IsNullable)
        {
            return $"{{if ({jsonVar}.is_null()) {{ {fieldName}.reset(); }} else {{ {fieldName}.reset({(type.IsBean ? "" : $"new {type.Apply(CppSharedptrJsonDeclaringTypeNameVisitor.Ins)}()")}); {type.Apply(CppSharedptrJsonUnderlyingDeserializeVisitor.Ins, jsonVar, $"{(type.IsBean ? "" : "*")}{fieldName}", 0, CppSharedptrJsonDeclaringTypeNameVisitor.Ins)} }} }}";
        }
        else
        {
            return type.Apply(CppSharedptrJsonUnderlyingDeserializeVisitor.Ins, jsonVar, fieldName, 0, CppSharedptrJsonDeclaringTypeNameVisitor.Ins);
        }
    }

    public static string DeserializeField(string fieldName, string jsonVar, string jsonFieldName, TType type)
    {
        if (type.IsNullable)
        {
            return $"{{auto _j = {jsonVar}.find(\"{jsonFieldName}\"); if (_j != {jsonVar}.end() && !_j->is_null()) {{ {fieldName}.reset({(type.IsBean ? "" : $"new {type.Apply(CppSharedptrJsonDeclaringTypeNameVisitor.Ins)}()")}); {type.Apply(CppSharedptrJsonUnderlyingDeserializeVisitor.Ins, "*_j", $"{(type.IsBean ? "" : "*")}{fieldName}", 0, CppSharedptrJsonDeclaringTypeNameVisitor.Ins)} }} else {{ {fieldName}.reset(); }} }}";
        }
        else
        {
            return $"{{auto _j = {jsonVar}.find(\"{jsonFieldName}\"); if (_j != {jsonVar}.end()) {{ {type.Apply(CppSharedptrJsonUnderlyingDeserializeVisitor.Ins, "*_j", fieldName, 0, CppSharedptrJsonDeclaringTypeNameVisitor.Ins)} }} }}";
        }
    }

    public static string DeclaringTypeName(TType type)
    {
        return type.Apply(CppSharedptrJsonDeclaringTypeNameVisitor.Ins);
    }
}
