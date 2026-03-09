using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using FilWin.Model;
using FilWin.Services;
using FilWin.ViewModel;

namespace FilWin.View
{
    public partial class MainWindow : Window
    {
        private double ViewScale = 1.2;

        public MainWindow()
        {
            InitializeComponent();

            this.Topmost = true;

            Activated += (s, e) => { this.Topmost = false; };

            var viewModel = new MainWindowViewModel();
            DataContext = viewModel;

            viewModel.OpenAddFolderWindow += path => WindowManager.OpenWindowDialog(this, new AddFolderWindow(path));
            viewModel.OpenRenameWindow += path => WindowManager.OpenWindowDialog(this, new RenameWindow(path));
            viewModel.OpenAboutWindow += () => WindowManager.OpenWindowDialog(this, new AboutWindow());
        }

        private void OnFolderExpanded(object sender, RoutedEventArgs e)
        {
            if (sender is TreeViewItem treeViewItem)
            {
                if (treeViewItem.DataContext is FolderModel folder)
                {
                    if (DataContext is MainWindowViewModel viewModel)
                    {
                        if (folder.Type == FolderModel.FolderType.custom) return;

                        if (!folder.IsExpanded) { 
                            viewModel.LoadFolderHierarchy(folder); 
                            folder.IsExpanded = true;
                        }

                        if (viewModel.HasFolderChanged(folder))
                        {

                            if (folder.Path == viewModel.SelectedFolder.Path)
                            {
                                viewModel.RefreshFolder(null);
                            }
                        }
                    }
                }
            }
        }

        private void OnFolderSelected(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (FolderTreeView.SelectedItem is FolderModel selectedFolder)
            {
                if (DataContext is MainWindowViewModel viewModel)
                {
                    if (selectedFolder.Type == FolderModel.FolderType.custom) return;
                    if (Directory.Exists(selectedFolder.Path)) viewModel.SelectedFolder = selectedFolder;
                }
            }
        }

        private void MyListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                ObservableCollection<FileModel> col = new();

                foreach (FileModel item in MyListView.SelectedItems)
                {
                    col.Add(item);
                }

                viewModel.SelectedItems = col;
            }
        }

        private void MyListView_LostFocus(object sender, RoutedEventArgs e)
        {
            //MyListView.SelectedItems.Clear();
        }

        private void TreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OnFolderExpanded(sender, e);
        }
        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = MyListView.SelectedItem;

            if (selectedItem != null)
            {
                var item = (FileModel)selectedItem;

                var viewModel = DataContext as MainWindowViewModel;

                if (!FileHelper.CanAccessFolder(item.Path) && item.Extension == "Папка") { 
                    MessageBox.Show("Немає доступу до папки!");
                    if (viewModel != null) {
                        viewModel.RefreshFolder(null);
                    }
                    return;
                }

                if (viewModel != null && item.Extension == "Папка") {
                    FolderModel folder = new FolderModel
                    {
                        Name = item.Name,
                        Path = item.Path,
                        Icon = FileIconHelper.GetImageSource("pack://application:,,,/Resources/folder.png"),
                        ModifiedOn = item.ModifiedOn,
                        SubFolders = new()
                    };

                    viewModel.LoadFolderElements(folder);
                } else if (viewModel != null)
                {
                    try { 
                        if (File.Exists(item.Path))
                            Process.Start(new ProcessStartInfo(item.Path) { UseShellExecute = true });
                    } catch (Exception) { 

                    }
                }

            }
        }


        private void Window_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                double zoomFactor = e.Delta > 0 ? 0.1 : -0.1;
                ViewScale = Math.Clamp(ViewScale + zoomFactor, 0.8, 1.5);
                ApplyTreeViewScale(ViewScale);
            }
        }

        private void ApplyTreeViewScale(double targetScale)
        {
            var scaleTransform = new ScaleTransform(targetScale, targetScale);

            foreach (var item in FolderTreeView.Items)
            {
                var treeViewItem = FolderTreeView.ItemContainerGenerator.ContainerFromItem(item) as TreeViewItem;
                if (treeViewItem != null)
                {
                    treeViewItem.LayoutTransform = scaleTransform;
                }
            }
        }
    }
}
