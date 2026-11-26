using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Sperry.Survey.QC.Common.Helper
{
    public static class WellboreInfoMapper
    {
        public static WellboreInfoTable ToTableEntity(this WellboreInfo info)
        {
            return new WellboreInfoTable
            {
                Id = info.Id,
                WellId = info.WellId.Value,
                WellboreId = info.WellboreId.Value,
                CustomerName = info.CustomerName.Value,
                Latitude = info.Latitude.Value,
                Longitude = info.Longitude.Value,
                ServiceCompanyInfos = MapToDatabaseModel(info.ServiceCompanyInfos,info.Id)
            };
        }

        public static List<WellboreServiceCompanyInfoTable> MapToDatabaseModel(
               Dictionary<string, WellboreServiceCompanyInfo> serviceCompanyInfos, Guid wellboreInfoId)
        {
            return serviceCompanyInfos.Select(sc => new WellboreServiceCompanyInfoTable
            {
                Id = Guid.NewGuid(),  
                Key = sc.Key, 
                ServiceCompany = sc.Value.ServiceCompany.Value,
                AzimuthReference = sc.Value.AzimuthReference.Value,
                MagneticDeclinationUsed = sc.Value.MagneticDeclinationUsed.Value,
                GridConvergenceUsed = sc.Value.GridConvergenceUsed.Value,
                AzimuthVerticalSection = sc.Value.AzimuthVerticalSection.Value,
                WellboreInfoId = wellboreInfoId
            }).ToList();
        }


        public static WellboreInfo ToDomainModel(this WellboreInfoTable table)
        {
            var converted  =  new WellboreInfo
            {
                Id = table.Id,
                WellId = new DatabaseMember<string>(table.WellId, ""),
                WellboreId = new DatabaseMember<string>(table.WellboreId, ""),
                CustomerName = new DatabaseMember<string>(table.CustomerName, ""),
                ServiceCompanyInfos = table.ServiceCompanyInfos != null
                    ? table.ServiceCompanyInfos.ToDictionary(
                          info => info.Key, 
                          info => new WellboreServiceCompanyInfo
                          {
                              ServiceCompany = new DatabaseMember<string>(info.ServiceCompany, ""),
                              AzimuthReference = new DatabaseMember<string>(info.AzimuthReference, ""),
                              MagneticDeclinationUsed = new DatabaseMember<float?>(info.MagneticDeclinationUsed, "dega"),
                              GridConvergenceUsed = new DatabaseMember<float?>(info.GridConvergenceUsed, "dega"),
                              AzimuthVerticalSection = new DatabaseMember<float?>(info.AzimuthVerticalSection, "dega")
                          })
                    : new Dictionary<string, WellboreServiceCompanyInfo>()
            };
            return converted;
        }
    }
}
