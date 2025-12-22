using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HelpDeskPro.Utils.MVVM
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) 
            //propertyname will be automatically filled by the callermembername
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName)); 
        }
    }
}
