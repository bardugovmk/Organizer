using Organizer.Core;
using System.Windows.Input;

namespace Organizer.ViewModels
{
    internal class MainViewModel : ObservebleObject
    {
        public ICommand ToDoListViewCommand { get; private set; }

        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set { _currentView = value; onPropertyChanged(); }
        }
        public MainViewModel()
        {
            ToDoListViewCommand = new RelayCommand(ShowToDoListView);

            CurrentView = new ToDoListViewModel();
        }
        private void ShowToDoListView(object parameter)
        {
            CurrentView = new ToDoListViewModel();
        }
    }
}
