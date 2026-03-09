using FilWin.Services;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace FilWin.Model
{
    public class FolderModel : ViewModelBase
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public ObservableCollection<FolderModel> SubFolders { get; set; }
        public ImageSource? Icon { get; set; }
        public DateTime ModifiedOn { get; set; }
        public FolderType Type = FolderType.folder;

        public bool IsExpanded = false;

        public enum FolderType { drive, custom, folder, favorite }

        public FolderModel()
        {
            Icon = FileIconHelper.GetImageSource("pack://application:,,,/Resources/folder.png");
            SubFolders = new ObservableCollection<FolderModel>();
        }
    }
}
