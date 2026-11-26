using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure.Interfaces;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Core.Infrastructure.Results;

namespace Sperry.TempMgr.App.Utilities
{
    public class SearchTemplateHelper
    {
        private List<TemplateWellInformation> _serverTemplateWellInformationList;
        private TemplateType _templateType;

        public SearchTemplateHelper(TemplateType templateType, List<TemplateWellInformation> serverTemplateWellInformationList)
        {
            _templateType = templateType;
            _serverTemplateWellInformationList = serverTemplateWellInformationList;
        }

         public List<TemplateDisplayInformation> GetSearchCriteriaFilterList(string searchCriteria, List<TemplateDisplayInformation> unfilteredList)
        {
            if (string.IsNullOrEmpty(searchCriteria))
            {
                return unfilteredList;
            }

            return unfilteredList.Where((TemplateDisplayInformation u) => u.TemplateName.IndexOf(searchCriteria, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public List<TemplateDisplayInformation> GetROCFilterList(string selectedRoc, List<TemplateDisplayInformation> unfilteredList)
        {
            if (selectedRoc.Equals("All"))
            {
                return unfilteredList;
            }

            return unfilteredList.Where((TemplateDisplayInformation u) => u.ROC.Equals(selectedRoc, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public IEnumerable<string> BuildRocOptions()
        {
            string[] names = Enum.GetNames(typeof(ROCOptions));
            List<string> list = new List<string> { "All" };
            list.AddRange(names);

            list.ForEach(item =>
            {
                Console.WriteLine("BuildRocOptions()::item name::"+item);
            });

            return list;
        }

        public IEnumerable<string> BuildDisplayOptions()
        {
            return new List<string> { "All Wells", "Wells pinned to my dashboard", "Wells not pinned to my dashboard" };
        }

    }
}
