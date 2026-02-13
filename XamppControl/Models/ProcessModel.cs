using System.Diagnostics;
using System.Windows.Input;

namespace XamppControl.Models;

public class ProcessModel : PropertyChangedBase
{
    private readonly string _name;
    private readonly string _url;
    private readonly ProcessStartInfo _processInfo;
    private Process? _process;
    
    public string Output
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    } = string.Empty;

    public bool Started
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(NotStarted));
        }
    }

    public bool NotStarted => !Started;
    
    public ICommand StartCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand WebpageCommand { get; }

    public ProcessModel(string name, ProcessStartInfo processInfo, string url)
    {
        _name = name;
        _url = url;
        _processInfo = processInfo;
        
        StartCommand = new ActionCommand(Start);
        StopCommand = new ActionCommand(Stop);
        WebpageCommand = new ActionCommand(Webpage);
    }
    
    private void Start()
    {
        if (_process != null)
        {
            Output += $"Process {_name} is running. Stop the process and try again\n";
        }
        else
        {
            try
            {
                _process = new Process();
                _process.StartInfo = _processInfo;
                
                _process.Exited += (_, _) =>
                {
                    _process = null;
                    Output = $"Process is stopped\n";
                    Started = false;
                };
                _process.ErrorDataReceived += (_, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        Output += $"Error: {args.Data}\n";
                    }
                };
                
                _process.OutputDataReceived += (_, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        Output += $"Output: {args.Data}\n";
                    }
                };

                _process.Start();
                
                _process.BeginOutputReadLine();
                _process.BeginErrorReadLine();

                Output += $"{_name} is started.\n";
                Started = true;
            }
            catch (Exception e)
            {
                Output += $"{e}\n";
            }
        }
    }

    private void Stop()
    {
        if (_process == null)
        {
            Output += $"{_name} is not running. \n";
        }
        else
        {
            _process?.Kill(true);
            _process = null;
            Output += $"{_name} is switched off.\n";
            Started = false;
        }
    }

    private void Webpage()
    {
        Process.Start(new ProcessStartInfo(_url) { UseShellExecute = true });
    }
}