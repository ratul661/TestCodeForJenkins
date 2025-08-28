namespace ConsoleAppJenkins
{
    internal class Program
    {
        public static string _ColValue = "demo2.brandshare.net";
        public static Dictionary<string, string> ExcelFileName = new Dictionary<string, string>
 {
     { "dell", "DellData.xlsx" },
            { "ford", "FordData.xlsx" },
            { "nestle", "NestleData.xlsx" },
            { "nespresso", "NespressoData.xlsx" },
            { "hogarth", "HogarthData.xlsx" },
            { "demo2", "Demo2Data.xlsx" },
            { "demo", "DemoData.xlsx" }

 };
        static void Main(string[] args)
        {
            string externalFileInfo = ExcelFileName.Where(portal => _ColValue.Contains(portal.Key)).Select(portal => portal.Value).FirstOrDefault() ?? ExcelFileName["dell"];
            Console.WriteLine(externalFileInfo);
        }
    }
}
