using FilWin.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FilWin.View
{
    public partial class AddFolderWindow : Window
    {
        public AddFolderWindow(string path)
        {
            InitializeComponent();

            var viewModel = new AddFolderViewModel(path);
            DataContext = viewModel;

            viewModel.CloseWindow += () => this.Close();
        }
    }
}
