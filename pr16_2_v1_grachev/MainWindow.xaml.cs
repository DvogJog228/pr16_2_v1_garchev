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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Microsoft.Win32;
using System.Windows;


namespace pr16_2_v1_grachev
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Student> studentsList = new List<Student>();
        public MainWindow()
        {
            InitializeComponent();

            studentsList.Add(new Student { LastName = "Иванов", FirstName = "Иван", Group = "ИС-101", AverageScore = 4.5 });
            studentsList.Add(new Student { LastName = "Петров", FirstName = "Анна", Group = "ИС-102", AverageScore = 3.8 });
            studentsList.Add(new Student { LastName = "Сидоров", FirstName = "Петр", Group = "ИС-101", AverageScore = 4.9 });

            dgStudents.ItemsSource = studentsList;
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                DefaultExt = ".csv",
                FileName = "Students_Export"
            };

            if(saveDialog.ShowDialog() == true)
            {
                try
                {
                    using(var writer = new StreamWriter(saveDialog.FileName, false, Encoding.UTF8))
                    {
                        writer.WriteLine("LastName,FirstName,Group,AverageScore");

                        foreach(var student in studentsList)
                        {
                            writer.WriteLine($"\"{student.LastName}\",\"{student.FirstName}\",\"{student.Group}\",{student.AverageScore.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                        }
                    }
                    MessageBox.Show("Данные успешно сохранены в CSV!","Успех",MessageBoxButton.OK,MessageBoxImage.Information);
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта:{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                DefaultExt = ".csv"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    studentsList.Clear(); 
                    var lines = File.ReadAllLines(openDialog.FileName, Encoding.UTF8);

                    if (lines.Length > 0)
                    {
                        for (int i = 1; i < lines.Length; i++)
                        {
                            var line = lines[i].Trim();
                            if (string.IsNullOrEmpty(line)) continue;

                            var parts = line.Split(new[] { ',' }, StringSplitOptions.None);

                            if (parts.Length >= 4)
                            {
                                var student = new Student
                                {
                                    LastName = parts[0].Trim('"', ' '),
                                    FirstName = parts[1].Trim('"', ' '),
                                    Group = parts[2].Trim('"', ' '),
                                    AverageScore = double.TryParse(parts[3].Replace(',', '.'), System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out double score) ? score : 0.0
                                };
                                studentsList.Add(student);
                            }
                        }
                    }

                    dgStudents.ItemsSource = null;
                    dgStudents.ItemsSource = studentsList;

                    MessageBox.Show($"Импортировано записей: {studentsList.Count}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
        
    

