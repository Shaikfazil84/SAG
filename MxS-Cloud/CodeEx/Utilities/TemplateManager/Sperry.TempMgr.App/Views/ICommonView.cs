namespace Sperry.TempMgr.App.Views
{ 
    public interface ICommonView
    {
        object DataContext { get; set; }
        void Close();
        void ShowPopup();
    }
}