using System.Diagnostics;
using XamppControl.Models;

namespace XamppControl.ViewModels;

public class MainViewModel : PropertyChangedBase
{
    public ProcessModel ApacheModel
    {
        get;
        private init
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public ProcessModel MysqlModel
    {
        get;
        private init
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public ProjectChanger ProjectChanger
    {
        get;
        private init
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public string SelectedProject
    {
        get;
        init
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel()
    {
        ApacheModel = new ProcessModel("Apache", new ProcessStartInfo
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            FileName = "apache/bin/httpd.exe",
            UseShellExecute = false,
            CreateNoWindow = true
        }, "http://localhost/");

        MysqlModel = new ProcessModel("Mysql", new ProcessStartInfo
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            FileName = "mysql\\bin\\mysqld.exe",
            Arguments = "--defaults-file=mysql\\bin\\my.ini --standalone",
            UseShellExecute = false,
            CreateNoWindow = true
        }, "http://localhost/phpmyadmin/");
        
        ProjectChanger = new ProjectChanger(ApacheModel);
        SelectedProject = ProjectChanger.Projects[0];
    }
}