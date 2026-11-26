using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.CoordSys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository
{
    public class MxSCoordSysRepository : IMxSCoordSysRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;

        public MxSCoordSysRepository(MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo, ILoggerFactory loggerFactory)
        {
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _logger = loggerFactory.CreateLogger<MxSCoordSysRepository>();
        }

        public bool AddMagneticModel(MagneticModel magneticModel, ref string message)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        MagneticModel existingModel = context.MagneticModel.FirstOrDefault(model => model.Name == magneticModel.Name);
                        if (existingModel != null)
                        {
                            message = $"Magnetic model with name {magneticModel.Name} already exists.";
                            return false;
                        }
                        else
                        {
                            context.MagneticModel.Add(magneticModel);
                            int rows = context.SaveChanges();
                            return rows > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Adding MagneticModel");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public List<MagneticModel> GetMagneticModels()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<MagneticModel> models = context.MagneticModel.ToList();
                        return models;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting MagneticModels");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
    }
}
