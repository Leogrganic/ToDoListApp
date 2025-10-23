using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Formats.Tar;

namespace ToDoListApp
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<TaskItem> Tasks { get; set; } = new();

        public MainPage()
        {
            InitializeComponent();
            taskList.ItemsSource = Tasks;
        }

        private void OnAddTaskClicked(object sender, EventArgs e)
        {
            string title = taskEntry.Text;
            string description = taskDescription.Text;
            string importance = importancePicker.SelectedItem?.ToString();
            DateTime dueDate = dueDatePicker.Date;

            if (string.IsNullOrWhiteSpace(title))
            {
                DisplayAlert("Greška", "Unesi naslov zadatka!", "U redu");
                return;
            }

            // Postavi boju okvira prema važnosti
            Color borderColor = Colors.Gray;

            if (importance == "Visoka")
                borderColor = Colors.Red;
            else if (importance == "Srednja")
                borderColor = Colors.Gold;
            else if (importance == "Niska")
                borderColor = Colors.Green;

            var newTask = new TaskItem
            {
                Title = title,
                Description = description,
                Importance = importance,
                DueDate = dueDate,
                BorderColor = borderColor
            };

            Tasks.Add(newTask);

            // Reset unosa
            taskEntry.Text = string.Empty;
            taskDescription.Text = string.Empty;
            importancePicker.SelectedIndex = -1;
            dueDatePicker.Date = DateTime.Today;
        }

        private void OnDeleteTaskClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var task = button?.CommandParameter as TaskItem;
            if (task != null)
                Tasks.Remove(task);
        }
    }

    public class TaskItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Importance { get; set; }
        public DateTime DueDate { get; set; }
        public Color BorderColor { get; set; }
    }
}
