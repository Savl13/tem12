using System.Collections.Generic;
using System.Windows;

namespace pr1_1
{
    public partial class MainWindow : Window
    {
        private List<Student> students;

        public MainWindow()
        {
            InitializeComponent();

            students = new List<Student>()
            {
                new Student
                {
                    FullName = "Иванов Иван",
                    Grade = 9,
                    Comment = "Хорошая работа",
                    IsPresent = true
                },

                new Student
                {
                    FullName = "Петров Петр",
                    Grade = 7,
                    Comment = "Нужно больше практики",
                    IsPresent = true
                },

                new Student
                {
                    FullName = "Сидоров Алексей",
                    Grade = 0,
                    Comment = "Отсутствовал",
                    IsPresent = false
                }
            };

            JournalGrid.ItemsSource = students;
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            students.Add(new Student()
            {
                FullName = NameBox.Text,
                Grade = int.Parse(GradeBox.Text),
                Comment = CommentBox.Text,
                IsPresent = PresentBox.IsChecked == true
            });

            JournalGrid.Items.Refresh();

            NameBox.Clear();
            GradeBox.Clear();
            CommentBox.Clear();
        }
    }

    public class Student
    {
        public string FullName { get; set; }

        public int Grade { get; set; }

        public string Comment { get; set; }

        public bool IsPresent { get; set; }
    }
}