using Organizer.ViewModels;
using Organizer.Views;

namespace Organizer.Core
{
    public class DialogService
    {
        public bool? ShowDialog(TaskDialogViewModel vm)
        {
            var window = new TaskDialogWindow();
            window.DataContext = vm;

            vm.CloseAction = result =>
            {
                window.DialogResult = result;
                window.Close();
            };

            return window.ShowDialog();
        }
    }
}
