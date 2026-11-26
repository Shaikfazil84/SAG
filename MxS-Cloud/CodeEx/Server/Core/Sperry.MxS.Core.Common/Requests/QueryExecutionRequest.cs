namespace Sperry.MxS.Core.Common.Requests
{
    public class QueryExecutionRequest
    {
        public string SqlQuery { get; set; }
        public string DatabaseSource { get; set; } = "main";
    }
}
