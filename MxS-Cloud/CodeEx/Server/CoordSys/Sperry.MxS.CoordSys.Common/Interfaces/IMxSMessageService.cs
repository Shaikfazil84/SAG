using Sperry.MxS.CoordSys.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Sperry.MxS.CoordSys.Common.Interfaces
{
    public interface IMessageService
    {
        MessageBoxResult Confirm(string message);
        MessageBoxResult Confirm(string message, string title);
        MessageBoxResult ConfirmWithCancel(string message, string title);
        MessageBoxResult Show(string message);
        MessageBoxResult Show(string message, string title);
        MessageBoxResult Show(string message, MxSMessageType type);
        MessageBoxResult Show(string message, string title, MxSMessageType type);
    }
}
