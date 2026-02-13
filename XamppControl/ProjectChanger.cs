using System.IO;
using System.Windows.Input;
using XamppControl.Models;

namespace XamppControl;

public class ProjectChanger : PropertyChangedBase
{
    private const string ProjectsFile = "projects.txt";
    private const string ProjectFile = "project.txt";
    
    private const string HttpdFile = "apache/conf/httpd.conf";
    private const string HttpdTemplateFile = "httpdTemplate.conf";

    private readonly List<string> _projects = [];
    private readonly ProcessModel _apacheModel;
    
    public IReadOnlyList<string> Projects => _projects;

    public string SelectedProject
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    } = string.Empty;
    
    public ICommand ChangeProjectCommand { get; }
    public ICommand AddProjectCommand { get; }

    public ProjectChanger(ProcessModel apacheModel)
    {
        _apacheModel = apacheModel;
        LoadProjects();

        if (Projects.Count == 0) //Add default htdocs folder
        {
            AddProject(Path.Combine(Directory.GetCurrentDirectory(), "htdocs"));
        }
        
        LoadSelectedProject();
        
        ChangeProjectCommand = new ActionCommand(ChangeSelectedProject);
        AddProjectCommand = new ActionCommand(AddNewProject);
    }

    private void AddProject(string project)
    {
        if (_projects.Contains(project))
        {
            return;
        }
        
        _projects.Add(project);
        OnPropertyChanged(nameof(Projects));
        File.WriteAllLines(ProjectsFile, _projects);
    }

    private void LoadProjects()
    {
        if (!File.Exists(ProjectsFile))
        {
            return;
        }
        
        _projects.Clear();
        
        var projects = File.ReadAllLines(ProjectsFile);

        foreach (var project in projects)
        {
            if (Directory.Exists(project))
            {
                _projects.Add(project);
            }
        }
        
        OnPropertyChanged(nameof(Projects));
    }

    private void AddNewProject()
    {
        if (!DialogHelper.TryOpenDirectoryDialog(out var path)) return;
        
        AddProject(path);
        SelectedProject = path;
        ChangeProjectCommand.Execute(null);
    }

    private void ChangeSelectedProject()
    {
        if (_apacheModel.Started)
        {
            _apacheModel.StopCommand.Execute(null);
        }
        
        File.WriteAllText(ProjectFile, SelectedProject);

        var httpdSuccess = ChangeProjectInFile(HttpdFile, HttpdTemplateFile, true);

        if (!httpdSuccess)
        {
            return;
        }
        
        _apacheModel.Output += $"Change current project to {SelectedProject}\n";
        
        _apacheModel.StartCommand.Execute(null);
    }

    private void LoadSelectedProject()
    {
        if (!File.Exists(ProjectFile))
        {
            SelectedProject = Projects[0];
            return;
        }
        
        var project = File.ReadAllText(ProjectFile);

        if (Directory.Exists(project))
        {
            if (!Projects.Contains(project))
            {
                AddProject(project);
            }

            SelectedProject = project;
        }
        else
        {
            SelectedProject = Projects[0];
        }
    }

    private bool ChangeProjectInFile(string file, string templateFile, bool reverseSlashes = false, bool infoInApacheOutput = true)
    {
        if (!File.Exists(templateFile))
        {
            if (infoInApacheOutput)
            {
                _apacheModel.Output += $"Missing {templateFile}\n";
            }
            
            return false;
        }
        
        var template = File.ReadAllText(templateFile);
        var newProperties = template.Replace("[HTDOCS_DIRECTORY]", reverseSlashes ? SelectedProject.Replace("\\", "/") : SelectedProject);
        File.WriteAllText(file, newProperties);
        return true;
    }
}