using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;

namespace FindMissingObjectsInWell
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string well1 = File.ReadAllText(@"C:\Work\JsonFiles\Well5.Json");
            Well? MxsWell = JsonConvert.DeserializeObject<Well>(well1);

            string well2 = File.ReadAllText(@"C:\Work\JsonFiles\NewWell5.Json");
            Well? MxsCloudWell = JsonConvert.DeserializeObject<Well>(well2);
           
        }
    }
}