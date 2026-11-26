using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;

namespace CompareWells
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                string well1 = File.ReadAllText(@"C:\Users\Naveen.Kumarnd\Downloads\GetWell.json");
                ResultObject<Well>? MxsCloudWell = JsonConvert.DeserializeObject<ResultObject<Well>>(well1);

                string well2 = File.ReadAllText(@"C:\Users\Naveen.Kumarnd\Downloads\GetWells.json");
                ResultObject<Well>? MxsWell = JsonConvert.DeserializeObject<ResultObject<Well>>(well2);

                CompareWellObjects.WellsAreEqual(MxsWell.Data, MxsCloudWell.Data);
            }
            catch (Exception ex)
            {
                throw;
            }          
        }
    }
}