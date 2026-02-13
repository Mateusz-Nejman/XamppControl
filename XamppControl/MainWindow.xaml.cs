using System.Windows;
using XamppControl.ViewModels;

namespace XamppControl;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Closing += (_, _) =>
        {
            var viewModel = (MainViewModel)DataContext;

            if (viewModel == null) return;
            if (viewModel.ApacheModel.Started)
            {
                viewModel.ApacheModel.StopCommand.Execute(null);
            }
                
            if (viewModel.MysqlModel.Started)
            {
                viewModel.MysqlModel.StopCommand.Execute(null);
            }
        };
    }
}