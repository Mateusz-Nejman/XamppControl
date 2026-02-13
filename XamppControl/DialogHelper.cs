using System.IO;

namespace XamppControl;

public class DialogHelper
{
    public static bool TryOpenDirectoryDialog(out string path)
    {
        path = string.Empty;
        
        using var dialog = new FolderBrowserDialog();
        dialog.Description = "Select project folder";
        dialog.UseDescriptionForTitle = true;
        dialog.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                              + Path.DirectorySeparatorChar;
        dialog.ShowNewFolderButton = true;

        if (dialog.ShowDialog() != DialogResult.OK) return false;
        if(!Directory.Exists(dialog.SelectedPath)) return false;
        
        path = dialog.SelectedPath;
        return true;

    }
}