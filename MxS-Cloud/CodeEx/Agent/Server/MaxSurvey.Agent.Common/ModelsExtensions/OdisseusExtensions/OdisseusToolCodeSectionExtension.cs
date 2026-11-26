using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models.Odisseus
{
    public static class OdisseusToolCodeSectionExtension
    {
        //public static void DecideBeforeSetEndDepth(this OdisseusToolCodeSection odisseusToolCodeSection, double value)
        //{
        //    odisseusToolCodeSection.ShowEnd=value == MxSConstant.MaximumDepth;

        //    if (odisseusToolCodeSection.EndDepth != MxSConstant.MaximumDepth && odisseusToolCodeSection.EndDepth != 0)
        //    {
        //        odisseusToolCodeSection.PreviousWpEndDepth = odisseusToolCodeSection.EndDepth;
        //    }
        //}
        public static void AddForeignKey(this OdisseusToolCodeSection odisseusToolCodeSection, Well well)
        {
            odisseusToolCodeSection.WellId = well.Id;
        }

    }
}
