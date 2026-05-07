using Organizer.Core;
using Organizer.Data;
using Organizer.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Organizer.ViewModels
{
    internal class ToDoListViewModel : ObservebleObject
    {
        public ObservableCollection<TaskModel> Tasks { get; set; }
        private DialogService _dialogService = new DialogService();
        public ICollectionView TasksView { get; set; }

        private string _newTaskTitle;
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set { _newTaskTitle = value; onPropertyChanged(); }
        }

        private string _newTaskDescription;
        public string NewTaskDescription
        {
            get => _newTaskDescription;
            set { _newTaskDescription = value; onPropertyChanged(); }
        }

        public RelayCommand AddTaskCommand { get; set; }
        public RelayCommand EditTaskCommand { get; set; }
        public RelayCommand RemoveTaskCommand { get; set; }

        private string _searchText;

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;

                onPropertyChanged();

                TasksView?.Refresh();
            }
        }
        private void SubscribeToTaskChanges(TaskModel task)
        {
            task.PropertyChanged += (s, e) =>
            {
                TaskStorage.Save(Tasks);
            };
        }
        public ToDoListViewModel()
        {
            Tasks = TaskStorage.Load();

            if (Tasks == null)
                Tasks = new ObservableCollection<TaskModel>();

            foreach (var task in Tasks)
            {
                SubscribeToTaskChanges(task);
            }

            TasksView = CollectionViewSource.GetDefaultView(Tasks);
            TasksView.Filter = FilterTasks;

            AddTaskCommand = new RelayCommand(o =>
            {
                var vm = new TaskDialogViewModel();

                var result = _dialogService.ShowDialog(vm);

                if (result == true)
                {
                    var task = new TaskModel
                    {
                        Content = vm.Content
                    };

                    SubscribeToTaskChanges(task);

                    Tasks.Add(task);

                    TaskStorage.Save(Tasks);
                }
            });

            EditTaskCommand = new RelayCommand(o =>
            {
                if (o is TaskModel task)
                {
                    var vm = new TaskDialogViewModel
                    {
                        Content = task.Content
                    };

                    var result = _dialogService.ShowDialog(vm);

                    if (result == true)
                    {
                        task.Content = vm.Content;

                        TaskStorage.Save(Tasks);
                    }
                }
            });

            RemoveTaskCommand = new RelayCommand(o =>
            {
                if (o is TaskModel task)
                {
                    var result = System.Windows.MessageBox.Show(
                        "Delete this task?",
                        "Confirm",
                        System.Windows.MessageBoxButton.YesNo,
                        System.Windows.MessageBoxImage.Warning);

                    if (result == System.Windows.MessageBoxResult.Yes)
                    {
                        Tasks.Remove(task);

                        TaskStorage.Save(Tasks);
                    }
                }
            });
        }
        private bool FilterTasks(object obj)
        {
            if (obj is TaskModel task)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;

                return task.Content.ToLower().Contains(SearchText.ToLower());
            }
            return false;
        }

    }
}