using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.ImportSurveys;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ResultSurveyValueConfiguration:IEntityTypeConfiguration<ResultSurveyValue>
    {
        public void Configure(EntityTypeBuilder<ResultSurveyValue> builder)
        {
            builder.Ignore(result => result.Value);

            builder.HasNoKey();
        }
    }
}
