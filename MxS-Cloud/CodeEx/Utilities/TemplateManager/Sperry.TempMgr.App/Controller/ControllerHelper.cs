using System;
using System.Windows;

using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Interfaces;

namespace Sperry.TempMgr.App.Controller
{

    internal static class ControllerExtensions
    {
        private const string DefaultTitle = "Template Manager";
        internal static void SafeInvoke(this object controller, Action action, IMessageService messageService = null,
            Window window = null, MessageType type = MessageType.Error)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                HandleException(messageService, window, type, ex);
            }
        }

        private static void HandleException(IMessageService messageService, Window window, MessageType type,
            Exception ex)
        {
            if (window != null && !window.IsVisible) window = null;
            if (messageService != null)
                messageService.Show(ex.Message, DefaultTitle,type);
        }
    }
}
