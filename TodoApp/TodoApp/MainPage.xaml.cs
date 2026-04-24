using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace TodoApp
{
    public partial class MainPage : ContentPage
    {
        public class TaskItem
        {
            public string Title {  get; set; }= string.Empty;
            public bool IsCompleted { get; set; }
        }
        private ObservableCollection<TaskItem> _tasks = new();
        private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");

        public MainPage()
        {
            InitializeComponent();
            TaskCollectionView.ItemsSource = _tasks;
            LoadTasks();
        }

       private async void OnAddClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskEntry.Text))
            {
                _tasks.Add(new TaskItem { Title = TaskEntry.Text });
                TaskEntry.Text = string.Empty;
            }
        }
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is TaskItem task)
            {
                _tasks.Remove(task);
            }
        }
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            await SaveTasks();
        }
        private async Task SaveTasks()
        {
            var json = JsonSerializer.Serialize(_tasks);
            await File.WriteAllLinesAsync(_filePath, json);
        }
        private async void LoadTasks()
        {
            if (File.Exists(_filePath))
            {
                var json = await File.ReadAllLinesAsync(_filePath);
                _tasks = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json) ?? new();
                TaskCollectionView.ItemsSource= _tasks;
            }
        }
    }
}
