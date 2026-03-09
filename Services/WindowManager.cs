using System.Windows;

namespace FilWin.Services
{
    internal class WindowManager
    {
        public static void OpenWindow(Window owner, Window win)
        {
            win.Left = owner.Left;
            win.Top = owner.Top;

            win.Show();

            owner.Close();
        }

        public static void OpenWindowDialog(Window owner, Window window)
        {
            window.Left = owner.Left + (owner.Width - window.Width) / 2;
            window.Top = owner.Top + (owner.Height - window.Height) / 2;

            window.Owner = owner;
            window.ShowDialog();
        }

    }
}
