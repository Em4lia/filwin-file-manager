using System.Windows.Media;
using FilWin.Services;

namespace FilWin.Model
{
    public enum ElementType
    {
        folder,
        file,
    }

    public class FileModel
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Extension { get; set; }

        private long _size;
        public long Size
        {
            get => _size;
            set
            {
                _size = value;
                if (_size == 0) SizeString = string.Empty;
                else SizeString = Converter.ConvertSizeSuffix(_size);
            }
        }
        public string SizeString { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsDirectory { get; set; }
        public bool IsReadOnly { get; set; }
        public bool IsHidden { get; set; }
        public ImageSource? Icon { get; set; }

        public ElementType Type { get; set; }

        public FileModel(string name, string path, string extension, long size, DateTime createdOn, 
            DateTime modifiedOn, bool isDirectory, bool isReadOnly, bool isHidden, ImageSource? src)
        {
            Name = name;
            Path = path;
            Extension = extension;
            Size = size;
            CreatedOn = createdOn;
            ModifiedOn = modifiedOn;
            IsDirectory = isDirectory;
            IsReadOnly = isReadOnly;
            IsHidden = isHidden;
            Type = ElementType.file;

            if (src == null) Icon = FileIconHelper.GetFileIcon(Path);
            else Icon = src;
        }
    }
}
