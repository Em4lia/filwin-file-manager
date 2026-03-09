using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FilWin.Model;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using static FilWin.Model.FolderModel;
using FilWin.Services;
using System.Windows.Shapes;

namespace FilWin.ViewModel
{
    public class AddFolderViewModel : ViewModelBase
    {
        public ICommand AddFolderCommand { get; }
        public ICommand CloseWindowCommand { get; }

        private string _folderName;
        public string FolderName
        {
            get => _folderName;
            set
            {
                _folderName = value;
                OnPropertyChanged(nameof(FolderName));
            }
        }

        private string Path;

        public event Action? CloseWindow;

        public AddFolderViewModel() { }

        public AddFolderViewModel(string path) {
            Path = path;

            AddFolderCommand = new RelayCommand(AddFolder);
            CloseWindowCommand = new RelayCommand(CloseWindow_);

            FolderName = "Нова папка";
        }

        private void CloseWindow_(object? obj) { CloseWindow?.Invoke(); }

        public void AddFolder(object obj)
        {
            if (string.IsNullOrWhiteSpace(FolderName) || string.IsNullOrEmpty(FolderName))
            {
                MessageBox.Show($"Некоректне ім'я!");
                return;
            }

            string sep = "";

            if (!string.IsNullOrEmpty(Path) && Path[Path.Length - 1] != '\\') sep = "\\";

            FileWorker.CreateFolder($"{Path}{sep}{FolderName}");

            CloseWindow?.Invoke();
        }
    }
}
