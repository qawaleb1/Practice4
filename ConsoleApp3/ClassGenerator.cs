using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice4
{
    public static class ClassGenerator
    {
        public static string Generate(string className, List<FieldInfo> fields)
        {
            StringBuilder code = new StringBuilder();
            code.AppendLine($"public class {className}");
            code.AppendLine("{");
            foreach (FieldInfo field in fields)
            {
                string property = GenerateProperty(field);
                code.AppendLine(property);
            }
            code.AppendLine();
            string constructor = GenerateConstructor(className, fields);
            code.AppendLine(constructor);
            code.AppendLine("}");
            return code.ToString();
        }
        private static string GenerateProperty(FieldInfo field)
        {
            string setter = field.IsReadOnly ? "" : " set;";
            return $"  public {field.ClassType} {field.Name} {{ get;{setter} }}";
        }

        private static string GenerateConstructor(string className, List<FieldInfo> fields)
        {
            StringBuilder constructor = new StringBuilder();
            List<string> parameters = new List<string>();
            foreach (FieldInfo field in fields)
            {
                parameters.Add($"{field.ClassType} {field.ParamsName}");
            }
            constructor.AppendLine($"  public {className}({string.Join(", ", parameters)})");
            constructor.AppendLine("  {");
            foreach (FieldInfo field in fields)
            {
                constructor.AppendLine($"    {field.Name} = {field.ParamsName};");
            }
            constructor.Append("  }");
            return constructor.ToString();
        }
    }
}
