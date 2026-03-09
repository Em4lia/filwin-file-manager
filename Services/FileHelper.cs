using System.Collections.ObjectModel;
using System.IO;
using FilWin.Model;

namespace FilWin.Services
{
    public class FileHelper
    {
        public static FolderModel? FindFolder(ObservableCollection<FolderModel> folders, string path)
        {

            if (folders == null) return null;

            foreach (var folder in folders)
            {
                if (folder.Path == path)
                    return folder;

                var subFolder = FindFolder(folder.SubFolders, path);
                if (subFolder != null)
                    return subFolder;
            }
            return null;
        }
        public static FolderModel? FindParentFolderBySubFolder(ObservableCollection<FolderModel> folders, string subFolderPath)
        {
            foreach (var folder in folders)
            {
                if (folder.SubFolders != null)
                {
                    foreach (var subFolder in folder.SubFolders)
                    {
                        if (subFolder.Path == subFolderPath)
                        {
                            return folder;
                        }
                    }

                    var parentFolder = FindParentFolderBySubFolder(folder.SubFolders, subFolderPath);
                    if (parentFolder != null)
                    {
                        return parentFolder;
                    }
                }
            }

            return null;
        }
        public static string GetNameFromPath(string path)
        {
            if (path == null) return string.Empty;

            if (Directory.Exists(path))
            {
                return new DirectoryInfo(path).Name;
            } 
            else if (File.Exists(path)) {
                return Path.GetFileName(path);
            }
            else if (path.Length > 2 && path[1] == ':')
            {
                return path.Substring(0, 2);
            }
            return string.Empty;
        }
        public static bool CanAccessFolder(string folderPath)
        {
            try
            {
                if (Directory.Exists(folderPath))
                {
                    var files = Directory.GetFiles(folderPath);
                    return true;
                }
                else return false; 
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
