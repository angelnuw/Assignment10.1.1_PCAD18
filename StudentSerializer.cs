using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Assignment10._1._1
{
    public static class StudentSerializer
    {

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static string ToJson(Student s)
            => JsonSerializer.Serialize(s, JsonOptions);

        public static Student? FromJson(string json)
            => JsonSerializer.Deserialize<Student>(json, JsonOptions);

        public static void ToJsonFile(Student s, string path)
            => File.WriteAllText(path, ToJson(s), Encoding.UTF8);

        public static Student? FromJsonFile(string path)
            => FromJson(File.ReadAllText(path, Encoding.UTF8));

        public static string ToXml(Student s)
        {
            var serializer = new XmlSerializer(typeof(Student));
            using var sw = new StringWriter();
            serializer.Serialize(sw, s);
            return sw.ToString();
        }

        public static Student? FromXml(string xml)
        {
            var serializer = new XmlSerializer(typeof(Student));
            using var sr = new StringReader(xml);
            return serializer.Deserialize(sr) as Student;
        }

        public static void ToXmlFile(Student s, string path)
        {
            var serializer = new XmlSerializer(typeof(Student));
            using var fs = File.Create(path);
            serializer.Serialize(fs, s);
        }

        public static Student? FromXmlFile(string path)
        {
            var serializer = new XmlSerializer(typeof(Student));
            using var fs = File.OpenRead(path);
            return serializer.Deserialize(fs) as Student;
        }
    }
}
