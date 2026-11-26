using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Repository.Configurations
{
    internal class WellboreSurveysConfigurations : IEntityTypeConfiguration<WellboreSurveyTable>
    {
        public void Configure(EntityTypeBuilder<WellboreSurveyTable> builder)
        {
            builder.HasKey(ws => ws.Id); 

            builder.Property(ws => ws.Id)
                .ValueGeneratedNever(); 
        }
    }
}
