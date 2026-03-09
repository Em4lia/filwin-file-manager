using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using FilWin.Model;
using static FilWin.Model.FolderModel;

namespace FilWin.Services { 
    public static class GetFavorites
    {
        private static readonly Guid PicturesFolderGuid = new Guid("33E28130-4E1E-4676-835A-98395C3BC3BB");
        private static readonly Guid VideosFolderGuid = new Guid("18989B1D-99B5-455B-841C-AB7C74E4DDFC");
        private static readonly Guid DesktopFolderGuid = new Guid("B4BFCC3A-DB2C-424C-B029-7FE99A87C641");
        private static readonly Guid DownloadsFolderGuid = new Guid("374DE290-123F-4565-9164-39C4925E467B");
        private static readonly Guid DocumentsFolderGuid = new Guid("FDD39AD0-238F-46AF-ADB4-6C85480369C7");
        private static readonly Guid MusicFolderGuid = new Guid("4BD8D571-6D19-48D3-BE97-422220080E43");

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint dwFlags, IntPtr hToken, out IntPtr ppszPath);

        public static ObservableCollection<FolderModel> GetFavoriteFolders()
        {
            var favoriteFolders = new ObservableCollection<FolderModel>
            {
                CreateFolderModel("Зображення", PicturesFolderGuid),
                CreateFolderModel("Відео", VideosFolderGuid),
                CreateFolderModel("Робочий стіл", DesktopFolderGuid),
                CreateFolderModel("Завантаження", DownloadsFolderGuid),
                CreateFolderModel("Документи", DocumentsFolderGuid),
                CreateFolderModel("Музика", MusicFolderGuid)
            };

            return favoriteFolders;
        }

        private static FolderModel CreateFolderModel(string name, Guid folderGuid)
        {
            try
            {
                string path = GetFolderPath(folderGuid);
                return new FolderModel { 
                    Name = name, 
                    Path = path, 
                    Type = FolderType.favorite,
                    Icon = FileIconHelper.GetFileIcon(path)
                };
            }
            catch (ExternalException ex)
            {
                return new FolderModel { Name = name, Path = $"Не вдалося отримати шлях: {ex.Message}" };
            }
        }

        private static string GetFolderPath(Guid folderGuid)
        {
            IntPtr ppszPath;
            int result = SHGetKnownFolderPath(folderGuid, 0, IntPtr.Zero, out ppszPath);
            if (result == 0)
            {
                string path = Marshal.PtrToStringUni(ppszPath);
                Marshal.FreeCoTaskMem(ppszPath);
                return path;
            }
            else
            {
                throw new ExternalException("Помилка отримання шляху", result);
            }
        }
    }
}