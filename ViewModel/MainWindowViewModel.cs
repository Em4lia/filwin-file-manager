using FilWin.Model;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using static FilWin.Model.FolderModel;
using FilWin.Services;

namespace FilWin.ViewModel
{
    public class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<FolderModel> LeftPanelFolders { get; set; }

        private ObservableCollection<FileModel> _currentFolderContents;
        public ObservableCollection<FileModel> CurrentFolderContents
        {
            get => _currentFolderContents;
            set
            {
                _currentFolderContents = value;
                ItemCount = _currentFolderContents.Count.ToString();
                OnPropertyChanged(nameof(CurrentFolderContents));
            }
        }

        private string _currentPath;
        public string CurrentPath
        {
            get => _currentPath;
            set
            {
                _currentPath = value;
                OnPropertyChanged(nameof(CurrentPath));
            }
        }

        private FolderModel defaultFolder;
        public ObservableCollection<TabModel> TabButtons { get; set; }
        private ListOfRecent<FolderModel> listOfRecent { get; set; }

        public ICommand AddTabCommand { get; }
        public ICommand RemoveTabCommand { get; }
        public ICommand RemoveCurrentTabCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand RefreshDrivesCommand { get; }
        public ICommand UpCommand { get; }

        public ICommand NextPathCommand { get; }
        public ICommand PrevPathCommand { get; }
        public ICommand GoToPath { get; }

        public ICommand ExitCommand { get; }

        public ICommand OpenCommand { get; }

        public ICommand AddFolderCommand { get; }
        public event Action<string>? OpenAddFolderWindow;

        public ICommand RenameCommand { get; }
        public event Action<string>? OpenRenameWindow;

        public ICommand AboutCommand { get; }
        public event Action? OpenAboutWindow;

        public ICommand CopyCommand { get; }
        public ICommand CutCommand { get; }
        public ICommand PasteCommand { get; }
        public ICommand DeleteCommand { get; }

        public string _itemCount;
        public string ItemCount
        {
            get => _itemCount;
            set
            {
                _itemCount = $"Елементів: {value}";
                OnPropertyChanged(nameof(ItemCount));
            }
        }

        private string _selectedItemCount;
        public string SelectedItemCount
        {
            get => _selectedItemCount;
            set
            {
                if (value != "0") _selectedItemCount = $"Вибрано: {value}";
                else _selectedItemCount = "";
                OnPropertyChanged(nameof(SelectedItemCount));
            }
        }

        private List<string> filePaths = new List<string>();

        private ObservableCollection<FileModel> _selectedItems;
        public ObservableCollection<FileModel> SelectedItems
        {
            get => _selectedItems;
            set
            {
                _selectedItems = value;
                if (_selectedItems != null)
                {
                    SelectedItemCount = _selectedItems.Count.ToString();

                    filePaths.Clear();

                    foreach (var item in _selectedItems)
                    {
                        if (item != null && !string.IsNullOrEmpty(item.Path) && !filePaths.Contains(item.Path))
                        {
                            filePaths.Add(item.Path);
                        }
                    }

                    switch (_selectedItems.Count)
                    {
                        case 0:
                            IsCutCopyDeleteEnabled = false;
                            IsRenameInfoEnabled = false;
                            break;
                        case 1:
                            IsCutCopyDeleteEnabled = true;
                            IsRenameInfoEnabled = true;
                            break;
                        default:
                            IsCutCopyDeleteEnabled = true;
                            IsRenameInfoEnabled = false;
                            break;
                    }

                    OnPropertyChanged(nameof(SelectedItems));
                } else
                {
                    filePaths.Clear();
                }
            }
        }


        private ScaleTransform _scaleTransform_;
        public ScaleTransform ScaleTransform_
        {
            get => _scaleTransform_;
            set
            {
                _scaleTransform_ = value;
                OnPropertyChanged(nameof(ScaleTransform_));
            }
        }

        private bool _isCutCopyDeleteEnabled;
        public bool IsCutCopyDeleteEnabled
        {
            get => _isCutCopyDeleteEnabled;
            set
            {
                if (_isCutCopyDeleteEnabled != value)
                {
                    _isCutCopyDeleteEnabled = value;
                    OnPropertyChanged(nameof(IsCutCopyDeleteEnabled));
                }
            }
        }

        private bool _isRenameInfoEnabled;
        public bool IsRenameInfoEnabled
        {
            get => _isRenameInfoEnabled;
            set
            {
                if (_isRenameInfoEnabled != value)
                {
                    _isRenameInfoEnabled = value;
                    OnPropertyChanged(nameof(IsRenameInfoEnabled));
                }
            }
        }

        public MainWindowViewModel()
        {
            LeftPanelFolders = new ObservableCollection<FolderModel>();
            LoadRootFolders();
            defaultFolder = LeftPanelFolders[1].SubFolders[0];

            listOfRecent = new(defaultFolder);

            LoadFolderElements(defaultFolder);

            SelectedItemCount = "0";
            SelectedItems = new();

            TabButtons = new ObservableCollection<TabModel>();
            AddTabCommand = new RelayCommand(AddTab);
            RemoveTabCommand = new RelayCommand(RemoveTab);
            RemoveCurrentTabCommand = new RelayCommand(RemoveCurrentTab);

            RefreshCommand = new RelayCommand(RefreshFolder);
            RefreshDrivesCommand = new RelayCommand(LoadRootFolders);
            UpCommand = new RelayCommand(GoUpOnPath);

            NextPathCommand = new RelayCommand(NextPath);
            PrevPathCommand = new RelayCommand(PrevPath);
            GoToPath = new RelayCommand(GotoPath);

            ExitCommand = new RelayCommand(param => Application.Current.Shutdown(), null);

            AboutCommand = new RelayCommand(About);

            AddFolderCommand = new RelayCommand(AddFolder);
            RenameCommand = new RelayCommand(Rename);
            CutCommand = new RelayCommand(Cut);
            CopyCommand = new RelayCommand(Copy);
            PasteCommand = new RelayCommand(Paste);
            DeleteCommand = new RelayCommand(Delete);

            IsCutCopyDeleteEnabled = false;
            IsRenameInfoEnabled = false;

            TabButtons = new();

            AddTabCommand.Execute(null);
            SelectedTabIndex = 0;
        }

        private void About(object obj)
        {
            OpenAboutWindow?.Invoke();
        }

        private void AddFolder(object obj) { 
            OpenAddFolderWindow?.Invoke(SelectedFolder.Path);
            RefreshFolder(null);
        }
        private void Rename(object obj)
        {
            if (SelectedItems != null && SelectedItems.Count == 1)
            {
                FileModel fileModel = SelectedItems[0];

                OpenRenameWindow?.Invoke(SelectedItems[0].Path);
                RefreshFolder(null);
            }
        }

        private void Cut(object obj)
        {
            string outstring = "";
            foreach (var item in filePaths)
            {
                outstring += item + "\n";
            }

            ClipboardManager.FilesToClipboard(filePaths, true);
        }

        private void Copy(object obj)
        {
            string outstring = "";
            foreach (var item in filePaths)
            {
                outstring += item + "\n";
            }

            ClipboardManager.FilesToClipboard(filePaths, false);
        }

        private void Paste(object obj)
        {
            ClipboardManager.PasteFilesFromClipboard(SelectedFolder.Path);
            RefreshFolder(null);
        }

        private void Delete(object obj)
        {
            string outstring = "";
            foreach (var item in filePaths)
            {
                outstring += FileHelper.GetNameFromPath(item) + "\n";
            }

            var answer = MessageBox.Show($"Буде видалено файли:\n{outstring}", "Видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (answer == MessageBoxResult.Yes)
            {
                FileWorker.DeleteFiles(filePaths);
                RefreshFolder(null);
            }
        }

        private void GotoPath(object obj)
        {
            string path = TabButtons[SelectedTabIndex].Content;

            if (!Path.Exists(path))
            {
                MessageBox.Show($"Шлях не знайдено!");
                TabButtons[SelectedTabIndex].Content = SelectedFolder.Path;
                return;
            }

            try
            {
                if (SelectedFolder.Path == path) return;

                SelectedFolder = new FolderModel
                {
                    Name = FileHelper.GetNameFromPath(path),
                    Path = path
                };
            }
            catch (Exception e)
            {
                TabButtons[SelectedTabIndex].Content = SelectedFolder.Path;
                MessageBox.Show($"{e}");
                return;
            }
        }
        private void LoadRootFolders(object? obj = null)
        {
            LeftPanelFolders.Clear();

            var favorite = new FolderModel
            {
                Name = "Обрані",
                Icon = FileIconHelper.GetImageSource("pack://application:,,,/Resources/star.png"),
                Type = FolderType.custom,
                SubFolders = new()
            };

            ObservableCollection<FolderModel> favorites = GetFavorites.GetFavoriteFolders();

            foreach (var f in favorites) favorite.SubFolders.Add(f);

            LeftPanelFolders.Add(favorite);

            var specialFolders = new FolderModel
            {
                Name = "Мій комп'ютер",
                Icon = FileIconHelper.GetImageSource("pack://application:,,,/Resources/computer.png"),
                Type = FolderType.custom
            };

            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType == DriveType.Fixed || drive.DriveType == DriveType.Removable)
                {
                    var newDrive = new FolderModel
                    {
                        Name = drive.Name,
                        Path = drive.Name,
                        Icon = drive.DriveType == DriveType.Fixed
                            ? FileIconHelper.GetImageSource("pack://application:,,,/Resources/drive.png")
                            : FileIconHelper.GetImageSource("pack://application:,,,/Resources/usb-drive.png"),
                        Type = FolderType.drive,
                        SubFolders = new()
                    };

                    LoadSubFolderHierarchy(newDrive);

                    specialFolders.SubFolders.Add(newDrive);
                }
            }

            LeftPanelFolders.Add(specialFolders);
        }

        public void LoadSubFolderHierarchy(FolderModel folder)
        {
            try
            {
                folder.SubFolders.Clear();

                foreach (var dir in Directory.GetDirectories(folder.Path))
                {
                    var dirInfo = new DirectoryInfo(dir);
                    if (dirInfo.Attributes.HasFlag(FileAttributes.System)) continue;

                    var subFolder = new FolderModel
                    {
                        Name = System.IO.Path.GetFileName(dir),
                        Path = dir,
                        Type = FolderModel.FolderType.folder,
                        SubFolders = new()
                    };
                    folder.SubFolders.Add(subFolder);
                }

                OnPropertyChanged(nameof(LeftPanelFolders));
            }
            catch (Exception) { }
        }

        public bool LoadFolderHierarchy(FolderModel folder)
        {
            try
            {
                folder.SubFolders.Clear();

                foreach (var dir in Directory.GetDirectories(folder.Path))
                {
                    var dirInfo = new DirectoryInfo(dir);

                    if (dirInfo.Attributes.HasFlag(FileAttributes.System)) continue;

                    var subFolder = new FolderModel
                    {
                        Name = System.IO.Path.GetFileName(dir),
                        Path = dir,
                        Type = FolderModel.FolderType.folder,
                        SubFolders = new()
                    };

                    if (dirInfo.Attributes.HasFlag(FileAttributes.Hidden))
                        subFolder.Icon = FileIconHelper.GetImageSource("pack://application:,,,/Resources/folder_hidden.png");

                    LoadSubFolderHierarchy(subFolder);

                    folder.SubFolders.Add(subFolder);
                }

                OnPropertyChanged(nameof(LeftPanelFolders));
                return true;
            }
            catch (Exception) {
                MessageBox.Show($"Немає прав доступу до папки!");
                RefreshFolder(Path.GetDirectoryName(folder.Path));
                return false;
            }
        }

        public void RefreshFolder(object? obj)
        {
            FolderModel folder = SelectedFolder;

            if (obj is FolderModel f) { 
                folder = f;
            }

            try { 
                LoadFolderHierarchy(folder);
                CurrentFolderContents.Clear();
                LoadFolderElements(folder);
            } catch (Exception) { MessageBox.Show("Помилка при оновленні папки!"); }
        }

        public void LoadFolderElements(FolderModel folder)
        {
            if (folder == null) return;

            string folderPath = folder.Path;
            var folderContents = new ObservableCollection<FileModel>();

            try
            {
                var directories = Directory.GetDirectories(folderPath);
                var files = Directory.GetFiles(folderPath);

                foreach (var directory in directories)
                {
                    var dirInfo = new DirectoryInfo(directory);

                    bool isHidden = false;
                    ImageSource imageSource = FileIconHelper.GetImageSource("pack://application:,,,/Resources/folder.png");

                    if (dirInfo.Attributes.HasFlag(FileAttributes.System))
                        continue;

                    if (dirInfo.Attributes.HasFlag(FileAttributes.Hidden))
                    {
                        isHidden = true;
                        imageSource = FileIconHelper.GetImageSource("pack://application:,,,/Resources/folder_hidden.png");
                    }

                    FileModel folderModel = new(
                        dirInfo.Name,
                        directory,
                        "Папка",
                        0,
                        dirInfo.CreationTime,
                        dirInfo.LastWriteTime,
                        true,
                        false,
                        isHidden,
                        imageSource
                    );

                    folderModel.Type = ElementType.folder;

                    folderContents.Add(folderModel);
                }

                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);

                    if (fileInfo.Attributes.HasFlag(FileAttributes.System))
                        continue;

                    folderContents.Add(new FileModel(
                        fileInfo.Name,
                        file,
                        fileInfo.Extension.Length > 1 ? fileInfo.Extension.Substring(1).ToUpper() : "Файл",
                        fileInfo.Length,
                        fileInfo.CreationTime,
                        fileInfo.LastWriteTime,
                        false,
                        fileInfo.IsReadOnly,
                        fileInfo.Attributes.HasFlag(FileAttributes.Hidden),
                        null
                    ));
                }

                SelectedFolder = folder;
                CurrentPath = folderPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}");
                return;
            }

            CurrentFolderContents = folderContents;
        }

        public bool HasFolderChanged(FolderModel folder)
        {
            try
            {
                var currentDirectories = Directory.GetDirectories(folder.Path);

                if (currentDirectories.Length != folder.SubFolders.Count)
                {
                    return true;
                }

                var currentDirsSet = new HashSet<string>(currentDirectories);
                var previousDirsSet = new HashSet<string>(folder.SubFolders.Select(f => f.Path));

                return !currentDirsSet.SetEquals(previousDirsSet);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking folder changes: {ex.Message}");
                return false;
            }
        }

        private FolderModel _selectedFolder;
        public FolderModel SelectedFolder
        {
            get => _selectedFolder;
            set
            {
                if (_selectedFolder != value)
                {
                    _selectedFolder = value;
                    SetCurrentTabName(SelectedFolder.Name.Length > 7 ? SelectedFolder.Name.Substring(0, 7) + 
                        "..." : SelectedFolder.Name, SelectedFolder.Path);

                    listOfRecent.Add(_selectedFolder);

                    LoadFolderElements(_selectedFolder);
                    OnPropertyChanged(nameof(SelectedFolder));
                }
            }
        }

        public void NextPath(object obj) => SelectedFolder = listOfRecent.Next();
        public void PrevPath(object obj) => SelectedFolder = listOfRecent.Previous();

        private int _selectedTabIndex;
        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                _selectedTabIndex = value;

                var fld = FileHelper.FindFolder(LeftPanelFolders, GetCurrentTabPath());
                if (fld != null) LoadFolderElements(fld);

                OnPropertyChanged(nameof(SelectedTabIndex));
            }
        }

        public void GoUpOnPath(object obj)
        {
            if (SelectedFolder.Type == FolderType.drive) return;

            FolderModel? folder = FileHelper.FindParentFolderBySubFolder(LeftPanelFolders, SelectedFolder.Path);

            if (folder != null && folder.IsExpanded) { SelectedFolder = folder; }
            else
            {
                string newFolderPath = GetParentDirectory(SelectedFolder.Path);

                if (newFolderPath == string.Empty) return;
                else
                {
                    var dirInfo = new DirectoryInfo(newFolderPath);

                    FolderModel newFolder = new FolderModel
                    {
                        Name = dirInfo.Name,
                        Path = newFolderPath,
                        Type = FolderModel.FolderType.folder,
                        SubFolders = new(),
                        ModifiedOn = dirInfo.LastWriteTime,
                        IsExpanded = true
                    };

                    LoadSubFolderHierarchy(newFolder);

                    SelectedFolder = newFolder;
                }
            }
        }

        public static string GetParentDirectory(string subFolderPath)
        {
            if (string.IsNullOrEmpty(subFolderPath)) return string.Empty;

            string? parentDirectory = Path.GetDirectoryName(subFolderPath);

            if (parentDirectory == null) return string.Empty;

            return parentDirectory;
        }
        public string GetCurrentTabPath()
        {
            if (TabButtons != null && SelectedTabIndex >= 0 && SelectedTabIndex < TabButtons.Count)
            {
                return TabButtons[SelectedTabIndex].Content;
            }

            return string.Empty;
        }
        private void SetCurrentTabName(string name, string path)
        {
            if (TabButtons != null)
            {
                TabButtons[SelectedTabIndex].Header = name;
                TabButtons[SelectedTabIndex].Content = path;

                OnPropertyChanged(nameof(TabButtons));
            }
        }
        private void AddTab(object parameter)
        {
            if (TabButtons.Count >= 7) {
                return;
            }

            var newTab = new TabModel
            {
                Header = defaultFolder.Name,
                Content = defaultFolder.Path
            };
            TabButtons.Add(newTab);
        }
        private void RemoveTab(object parameter)
        {
            if (parameter is TabModel tab)
            {
                TabButtons.Remove(tab);
                if (TabButtons.Count <= 0)
                {
                    ExitCommand.Execute(null);
                }
            }
        }
        private void RemoveCurrentTab(object obj) 
        {

            if (TabButtons != null && SelectedTabIndex < TabButtons.Count)
            {
                TabButtons.RemoveAt(SelectedTabIndex);
                if (TabButtons.Count <= 0)
                {
                    ExitCommand.Execute(null);
                }
            }
        }
    }
}

