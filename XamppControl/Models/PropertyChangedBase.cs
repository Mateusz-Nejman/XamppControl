using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace XamppControl.Models;

public class PropertyChangedBase : INotifyPropertyChanged
{
    #region Events
    public event PropertyChangedEventHandler? PropertyChanged;
    #endregion
    #region Public Methods
    public void OnPropertyChanged<T>(Expression<Func<T>> property)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(((MemberExpression)property.Body).Member.Name));
    }

    public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    #endregion
}