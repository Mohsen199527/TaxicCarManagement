using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaxiCarManagement_UI.Common;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<string>? ErrorOccurred;

    protected void OnPropertyChanged([CallerMemberName] string propName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propName);
        return true;
    }

    protected Result<T> HandleResult<T>(Result<T> result)
    {
        if (!result.Success)
            ErrorOccurred?.Invoke(this, result.Message);

        return result;
    }
}