using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using FilWin.Model;

namespace FilWin.Services
{
    public class FileWorker
    {
        public static ObservableCollection<FolderModel> GetSubFolders(string path)
        {
            var subFolders = new ObservableCollection<FolderModel>();
            try
            {
                foreach (var dir in Directory.GetDirectories(path))
                {
                    var dirInfo = new DirectoryInfo(dir);

                    if (dirInfo.Attributes.HasFlag(FileAttributes.System))
                        continue;

                    subFolders.Add(new FolderModel
                    {
                        Name = Path.GetFileName(dir),
                        Path = dir,
                        Icon = FileIconHelper.GetImageSource("pack://application:,,,/Resources/folder.png"),
                        SubFolders = new()
                    });
                }
            }
            catch { }
            return subFolders;
        }

        public static void CreateFolder(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    MessageBox.Show($"Папка вже існує! ({path})");
                    return;
                }

                string? parentPath = Path.GetDirectoryName(path);

                if (!string.IsNullOrEmpty(parentPath) && !Directory.Exists(parentPath))
                {
                    MessageBox.Show($"Помилка при створенні папки!");
                    return;
                }

                Directory.CreateDirectory(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при створенні папки: {ex}");
                return;
            }
        }

        public static bool Rename(string oldFullName, string newName)
        {
            try
            {
                string newFullName = Path.Combine(Path.GetDirectoryName(oldFullName), newName);

                if (Directory.Exists(oldFullName))
                {
                    Directory.Move(oldFullName, newFullName);
                }
                else if (File.Exists(oldFullName))
                {
                    File.Move(oldFullName, newFullName);
                }
                else
                {
                    MessageBox.Show("Файл або папка не знайдені", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при перейменуванні: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        public static void DeleteFiles(List<string> paths)
        {
            foreach (var path in paths)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                    else if (Directory.Exists(path))
                    {
                        Directory.Delete(path, true);
                    }
                    else
                    {
                        MessageBox.Show($"Шлях не знайдено: {path}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при видаленні: {path}\n{ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
