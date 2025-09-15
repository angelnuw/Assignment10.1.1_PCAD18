namespace Assignment10._1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var s = new Student
            {
                Name = "Angel Nuw",
                Age = 27,
                GPA = 3.99
            };

            string json = StudentSerializer.ToJson(s);
            Console.WriteLine("JSON:\n" + json);

            var sFromJson = StudentSerializer.FromJson(json);
            Console.WriteLine($"\nFrom JSON -> Name: {sFromJson?.Name}, Age: {sFromJson?.Age}, GPA: {sFromJson?.GPA}");

            string xml = StudentSerializer.ToXml(s);
            Console.WriteLine("\nXML:\n" + xml);

            var sFromXml = StudentSerializer.FromXml(xml);
            Console.WriteLine($"\nFrom XML -> Name: {sFromXml?.Name}, Age: {sFromXml?.Age}, GPA: {sFromXml?.GPA}");
        }
    }
}
