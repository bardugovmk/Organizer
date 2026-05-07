using Organizer.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace Organizer.Data
{
    public static class TaskStorage
    {
        private static readonly string FilePath = "tasks.json";

        public static void Save(ObservableCollection<TaskModel> tasks)
        {
            var json = JsonSerializer.Serialize(tasks,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FilePath, json);
        }

        public static ObservableCollection<TaskModel> Load()
        {
            if (!File.Exists(FilePath))
                return new ObservableCollection<TaskModel>();

            var json = File.ReadAllText(FilePath);

            return JsonSerializer.Deserialize<ObservableCollection<TaskModel>>(json)
                   ?? new ObservableCollection<TaskModel>();
        }
    }
}