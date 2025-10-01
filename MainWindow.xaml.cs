using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1;

namespace WpfApp1
{
	public struct Student
	{
		public Student(string name_, int paid_amount_) { 
			name = name_;
			paid_amount = paid_amount_;
		}

		public string name { get; set; }
		public int paid_amount { get; set; }
	}


	public partial class MainWindow : Window
	{
		ObservableCollection<Student> students { get; set; }

		public MainWindow()
		{
			InitializeComponent();
			students = new ObservableCollection<Student>();
			lvUsers.ItemsSource = students;
		}

		void CE_click(object sender, RoutedEventArgs e)
		{
			student_name.Text = "";
			paid.Text = "";
		}

		void DeleteList(object sender, RoutedEventArgs e)
		{
			students.Clear();

			int total = SumTotal();

			TextMessageBlock.Text = $"Összesen: {total}";
		}

		void OnClick1(object sender, RoutedEventArgs e)
		{
			string name = student_name.Text;
			int paid_amount = 0;
			try {
				paid_amount = Convert.ToInt32(paid.Text);
			} catch (Exception ex) {
				TextMessageBlock.Text = ex.Message;
				return;
			}

			if (paid_amount < 0)
			{
				TextMessageBlock.Text = "A fizetett összeg nem lehet nullánál kevesebb.";
				return;
			}

			Student new_student = new(name, paid_amount);
			students.Add(new_student);

			paid.Text = "";
			student_name.Text = "";

			int total = SumTotal();

			TextMessageBlock.Text = $"Összesen: {total}";
		}
		void DeleteSelectedClick(object sender, RoutedEventArgs e)
		{
			Debug.WriteLine(lvUsers.SelectedIndex);
			while (lvUsers.SelectedIndex >= 0)
			{
				students.RemoveAt(lvUsers.SelectedIndex);
			}

			int total = SumTotal();

			TextMessageBlock.Text = $"Összesen: {total}";
		}

		private int SumTotal()
		{
			int total = 0;

			foreach (Student student in students)
			{
				total += student.paid_amount;
			}

			return total;
		}
	}
}
