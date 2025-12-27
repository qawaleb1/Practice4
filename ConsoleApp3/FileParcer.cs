using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice4
{
    public static class FileParcer
    {
        public static List<FieldInfo> Parse(string[] lines)
        {
            List<FieldInfo> fields = new List<FieldInfo>();
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                string[] parts = line.Split(';');
                string name = parts[0];
                string type = ConvertType(parts[1]);
                string access = parts[2];
                bool isReadOnly = (access == "RO");
                string paramsName = name.ToLower();
               
                FieldInfo field = new FieldInfo()
                {
                    Name = name,
                    ClassType = type,
                    IsReadOnly = isReadOnly,
                    ParamsName = paramsName
                };
                fields.Add(field);
            }
            return fields;
        }
        private static string ConvertType(string type)
        {
            return type switch
            {
                "Int" => "int",
                "Real" => "double",
                "Bool" => "bool",
                "String" => "string",
                _ => throw new ArgumentException("Вы ввели неправильный тип")
            };
        }
    }

}
