using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.ChartDrawing;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using System.Net.Http.Headers;

namespace Check_SaveWell
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter number of wells to test : ");
                int testcount = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Time taken to save {testcount} is {SaveWell(testcount)} seconds");
            }
        }

        public static int SaveWell(int testcount)
        {
            try
            {
                string token = File.ReadAllText(@"Resources\token.json");
                Well Owell = EmbeddedResourceHelper.ReadResource<Well>("WellData.json");

                List<Well> WellList = new List<Well>();
                for (int i = 0; i < testcount; i++)
                {
                    Well well = new Well();
                    well = Owell.DeepClone(); 
                    well.Id = Guid.NewGuid();
                    well.Name = well.Name + $"Date : {DateTime.Now}" + i.ToString();
                    well.AddForeignKey();
                    WellList.Add(well);
                }


                List<Task> TaskList = new List<Task>();

                foreach (var item in WellList)
                {
                    Task task = new Task(() =>
                    {

                        HttpClient client = new HttpClient();
                        client.Timeout = new TimeSpan(0, 5, 0);
                        var newWell = item;
                        byte[] data = GZipCompression.SerializeAndCompress(newWell);

                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        var request = new HttpRequestMessage(HttpMethod.Post, "https://dev.maxsurvey-api.ienergy.halliburton.com/api/v3/wells/save/compress");

                        var content = new MultipartFormDataContent();
                        content.Add(new ByteArrayContent(data), newWell.Id.ToString(), "well");
                        request.Content = content;

                        var response = client.SendAsync(request).Result;
                        Console.WriteLine($"{newWell.Name} = {response.StatusCode}");

                    });
                    TaskList.Add(task);
                }
                DateTime starttime = DateTime.Now;
                TaskList.ForEach(task => { task.Start(); });
                var t = Task.WhenAll(TaskList.ToArray());
                t.Wait();
                return (int)(DateTime.Now - starttime).TotalSeconds;
            }
            catch (Exception ex)
            {

            }
            return 0;
        }
    }
}