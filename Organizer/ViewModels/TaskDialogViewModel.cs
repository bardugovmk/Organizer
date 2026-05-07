using Organizer.Core;
using System;

namespace Organizer.ViewModels
{
    public class TaskDialogViewModel : ObservebleObject
    {
        private string _content;

        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                onPropertyChanged();
            }
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public Action<bool?> CloseAction { get; set; }

        public TaskDialogViewModel()
        {
            SaveCommand = new RelayCommand(o => CloseAction?.Invoke(true));
            CancelCommand = new RelayCommand(o => CloseAction?.Invoke(false));
        }
    }
}