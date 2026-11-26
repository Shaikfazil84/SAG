using System.Windows;

namespace Sperry.TempMgr.App.Views
{
    public interface IScaleAndOffsetView
    {
        object DataContext { get; set; }
        Visibility Visibility { get; set; }
    }
}