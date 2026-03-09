using System.IO;
using System.Collections.Specialized;
using System.Windows;

namespace FilWin.Services { 
    public static class ClipboardManager
    {
        public static void FilesToClipboard(List<string> filePaths, bool isCut)
        {
            var fileList = new StringCollection();
            foreach (var filePath in filePaths)
            {
                fileList.Add(filePath);
            }

            var dataObject = new DataObject();
            dataObject.SetFileDropList(fileList);

            if (!isCut)
                dataObject.SetData("Preferred DropEffect", DragDropEffects.Copy);
            else
                dataObject.SetData("Preferred DropEffect", DragDropEffects.Move);

            Clipboard.SetDataObject(dataObject, true);
        }

        public static void PasteFilesFromClipboard(string destinationFolder)
        {
            if (!Clipboard.ContainsFileDropList())
            {
                MessageBox.Show("Буфер обміну порожній або не містить файлів.", "Повідомлення", MessageBoxButton.OK, 
                    MessageBoxImage.Information);
                return;
            }

            var fileDropList = Clipboard.GetFileDropList();

            bool isMove = false;
            if (Clipboard.ContainsData("Preferred DropEffect"))
            {
                var effect = Clipboard.GetData("Preferred DropEffect");
                if (effect != null && effect.ToString() == DragDropEffects.Move.ToString())
                {
                    isMove = true;
                }
            }

            foreach (string file in fileDropList)
            {
                string destPath = Path.Combine(destinationFolder, Path.GetFileName(file));

                if (File.Exists(destPath) || Directory.Exists(destPath))
                {
                    var result = MessageBox.Show(
                        $"Елемент {Path.GetFileName(file)} вже існує у папці {destinationFolder}. Замінити?",
                        "Файл існує", MessageBoxButton.YesNoCancel, MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.No) continue;
                    else if (result == MessageBoxResult.Cancel) return;
                }

                if (isMove) Clipboard.Clear();

                try
                {
                    if (Directory.Exists(file))
                    {
                        if (isMove)
                        {
                            Directory.Move(file, destPath);
                        }
                        else
                        {
                            DirectoryCopy(file, destPath, true);
                        }
                    }
                    else
                    {
                        if (isMove)
                        {
                            File.Move(file, destPath);
                        }
                        else
                        {
                            File.Copy(file, destPath, true);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при переміщенні/копіюванні {file} до {destinationFolder}: {ex.Message}", 
                        "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private static void DirectoryCopy(string sourceDir, string destDir, bool copySubDirs)
        {
            DirectoryInfo dir = new DirectoryInfo(sourceDir);
            if (!dir.Exists)
            {
                throw new DirectoryNotFoundException($"Джерело не знайдено: {sourceDir}");
            }

            Directory.CreateDirectory(destDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                string tempPath = Path.Combine(destDir, file.Name);
                file.CopyTo(tempPath, true);
            }

            if (copySubDirs)
            {
                foreach (DirectoryInfo subdir in dir.GetDirectories())
                {
                    string tempPath = Path.Combine(destDir, subdir.Name);
                    DirectoryCopy(subdir.FullName, tempPath, copySubDirs);
                }
            }
        }
    }
}
