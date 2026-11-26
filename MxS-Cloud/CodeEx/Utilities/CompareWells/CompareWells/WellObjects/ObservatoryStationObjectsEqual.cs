using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class ObservatoryStationObjectsEqual
    {
        public static bool IsEqual(ObservatoryStation newObservatorystation, ObservatoryStation oldObservatorystation)
        {
            if (newObservatorystation.Id.Equals(oldObservatorystation.Id)
                && (newObservatorystation.Name ?? "").Equals(oldObservatorystation.Name ?? "")
                && (newObservatorystation.Description ?? "").Equals(oldObservatorystation.Description ?? "")
                && Math.Abs((newObservatorystation.Latitude) - (oldObservatorystation.Latitude)) <= 0.00001
                && Math.Abs((newObservatorystation.Longitude) - (oldObservatorystation.Longitude)) <= 0.00001
                && (newObservatorystation.Date ?? "").Equals(oldObservatorystation.Date ?? "")
                && newObservatorystation.Type == oldObservatorystation.Type
                && newObservatorystation.OffsetTime == oldObservatorystation.OffsetTime
                && (newObservatorystation.Name ?? "").Equals(oldObservatorystation.Name ?? "")
                && DateTime.Equals(newObservatorystation.LastUpdateTime, oldObservatorystation.LastUpdateTime)
                //&& (newObservatorystation.CreatedBy ?? "").Equals(oldObservatorystation.CreatedBy ?? "")
                //&& (newObservatorystation.LastEditedBy ?? "").Equals(oldObservatorystation.LastEditedBy ?? "")
                //&& DateTime.Equals(newObservatorystation.CreatedTime, oldObservatorystation.CreatedTime)
                //&& DateTime.Equals(newObservatorystation.LastEditedTime, oldObservatorystation.LastEditedTime)
                )
            {
                return true;
            }
            return false;
        }
    }
}
