using Luban.Cpp.TemplateExtensions;
using Luban.Types;
using Luban.TypeVisitors;

namespace Luban.Cpp.TypeVisitors;

public class CppSharedptrJsonUnderlyingDeserializeVisitor : ITypeFuncVisitor<string, string, int, ITypeFuncVisitor<string>, string>
{
    public static CppSharedptrJsonUnderlyingDeserializeVisitor Ins { get; } = new CppSharedptrJsonUnderlyingDeserializeVisitor();

    public string Accept(TBool type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<bool>();";
    }

    public string Accept(TByte type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<uint8_t>();";
    }

    public string Accept(TShort type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<int16_t>();";
    }

    public string Accept(TInt type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<int32_t>();";
    }

    public string Accept(TLong type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<int64_t>();";
    }

    public string Accept(TFloat type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<float>();";
    }

    public string Accept(TDouble type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<double>();";
    }

    public string Accept(TEnum type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {CppTemplateExtension.MakeTypeCppName(type.DefEnum)}({json}.get<int32_t>());";
    }

    public string Accept(TString type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<std::string>();";
    }

    public string Accept(TDateTime type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{x} = {json}.get<int64_t>();";
    }

    public string Accept(TBean type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        return $"{{auto _bean{depth} = {json}.get_ptr<{CppTemplateExtension.MakeTypeCppName(type.DefBean)}>(); if (!_bean{depth}) {{ return false; }} {x}.reset(_bean{depth}); }}";
    }

    public string Accept(TArray type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        var suffix = depth == 0 ? "" : "_" + depth;
        var jsonVar = $"_json{suffix}";
        var indexVar = $"i{suffix}";
        var elementVar = $"_e{suffix}";
        var elementTypeName = type.ElementType.Apply(typeVisitor);
        var jsonAccess = jsonVar + "[" + indexVar + "]";
        var deserializeCall = type.ElementType.Apply(this, jsonAccess, elementVar, depth + 1, typeVisitor);
        return $"{{auto {jsonVar} = {json}.as_array(); int n{suffix} = {jsonVar}.size(); {x}.reserve(n{suffix}); for(int {indexVar} = 0; {indexVar} < n{suffix}; {indexVar}++) {{ {elementTypeName} {elementVar}; {deserializeCall} {x}.push_back({elementVar}); }} }}";
    }

    public string Accept(TList type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        var suffix = depth == 0 ? "" : "_" + depth;
        var jsonVar = $"_json{suffix}";
        var indexVar = $"i{suffix}";
        var elementVar = $"_e{suffix}";
        var elementTypeName = type.ElementType.Apply(typeVisitor);
        var jsonAccess = jsonVar + "[" + indexVar + "]";
        var deserializeCall = type.ElementType.Apply(this, jsonAccess, elementVar, depth + 1, typeVisitor);
        return $"{{auto {jsonVar} = {json}.as_array(); int n{suffix} = {jsonVar}.size(); {x}.reserve(n{suffix}); for(int {indexVar} = 0; {indexVar} < n{suffix}; {indexVar}++) {{ {elementTypeName} {elementVar}; {deserializeCall} {x}.push_back({elementVar}); }} }}";
    }

    public string Accept(TSet type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        var suffix = depth == 0 ? "" : "_" + depth;
        var jsonVar = $"_json{suffix}";
        var indexVar = $"i{suffix}";
        var elementVar = $"_e{suffix}";
        var elementTypeName = type.ElementType.Apply(typeVisitor);
        var jsonAccess = jsonVar + "[" + indexVar + "]";
        var deserializeCall = type.ElementType.Apply(this, jsonAccess, elementVar, depth + 1, typeVisitor);
        return $"{{auto {jsonVar} = {json}.as_array(); int n{suffix} = {jsonVar}.size(); {x}.reserve(n{suffix} * 3 / 2); for(int {indexVar} = 0; {indexVar} < n{suffix}; {indexVar}++) {{ {elementTypeName} {elementVar}; {deserializeCall} {x}.insert({elementVar}); }} }}";
    }

    public string Accept(TMap type, string json, string x, int depth, ITypeFuncVisitor<string> typeVisitor)
    {
        var suffix = depth == 0 ? "" : "_" + depth;
        var jsonVar = $"_json{suffix}";
        var indexVar = $"i{suffix}";
        var entryVar = $"_entry{suffix}";
        var keyVar = $"_k{suffix}";
        var valueVar = $"_v{suffix}";
        var keyTypeName = type.KeyType.Apply(typeVisitor);
        var valueTypeName = type.ValueType.Apply(typeVisitor);
        var keyJsonAccess = entryVar + "[0]";
        var valueJsonAccess = entryVar + "[1]";
        var keyDeserializeCall = type.KeyType.Apply(this, keyJsonAccess, keyVar, depth + 1, typeVisitor);
        var valueDeserializeCall = type.ValueType.Apply(this, valueJsonAccess, valueVar, depth + 1, typeVisitor);
        return $"{{auto {jsonVar} = {json}.as_array(); int n{suffix} = {jsonVar}.size(); {x}.reserve(n{suffix} * 3 / 2); for(int {indexVar} = 0; {indexVar} < n{suffix}; {indexVar}++) {{ auto {entryVar} = {jsonVar}[{indexVar}].as_array(); {keyTypeName} {keyVar}; {keyDeserializeCall} {valueTypeName} {valueVar}; {valueDeserializeCall} {x}[{keyVar}] = {valueVar}; }} }}";
    }
}
