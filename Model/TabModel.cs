namespace FilWin.Model
{
    public class TabModel : ViewModelBase
    {
        private string _header;
        private string _content;

        public string Header
        {
            get => _header;
            set
            {
                _header = value;
                OnPropertyChanged(nameof(Header));
            }
        }
        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                OnPropertyChanged(nameof(Content));
            }
        }
    }
}
