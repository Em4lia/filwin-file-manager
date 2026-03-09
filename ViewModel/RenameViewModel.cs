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
    public class RenameViewModel : ViewModelBase
    {
        public ICommand RenameCommand { get; }
        public ICommand CloseWindowCommand { get; }

        private string _newName;
        public string NewName
        {
            get => _newName;
            set
            {
                _newName = value;
                OnPropertyChanged(nameof(NewName));
            }
        }

        private string FilePath;

        private string OldName;

        public event Action? CloseWindow;

        public RenameViewModel() { }

        public RenameViewModel(string path)
        {
            FilePath = path;

            RenameCommand = new RelayCommand(Rename_);
            CloseWindowCommand = new RelayCommand(CloseWindow_);

            OldName = System.IO.Path.GetFileName(path);

            NewName = OldName;
        }

        private void CloseWindow_(object? obj) { CloseWindow?.Invoke(); }

        public void Rename_(object obj)
        {

            if (string.IsNullOrWhiteSpace(NewName) || string.IsNullOrEmpty(NewName))
            {
                MessageBox.Show($"Некоректне ім'я!");
                return;
            }

            if (OldName != NewName) {
                FileWorker.Rename(FilePath, NewName);
            }
            CloseWindow?.Invoke();
        }
    }
}
