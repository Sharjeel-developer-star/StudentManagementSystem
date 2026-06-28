using Microsoft.Data.SqlClient;

using System.Windows;

namespace StudentManagementSystem
{
    public partial class Dashboard : Window
    {
        string connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;
Initial Catalog=StudentDB;
Integrated Security=True;";


        public Dashboard()
        {
            InitializeComponent();

            LoadTotalStudents();
        }

        private void LoadTotalStudents()
        {
            SqlConnection con =
                new SqlConnection(
                    connectionString);

            con.Open();

            string query =
                "SELECT COUNT(*) FROM Students";

            SqlCommand cmd =
                new SqlCommand(
                    query,
                    con);

            int total =
                (int)
                cmd.ExecuteScalar();

            txtTotalStudents.Text =
                "Total Students: "
                + total;

            con.Close();
        }

        private void btnAddStudent_Click(
            object sender,
            RoutedEventArgs e)
        {
            AddStudent add =
                new AddStudent();

            add.Show();
        }

        private void btnView_Click(
            object sender,
            RoutedEventArgs e)
        {
            ViewStudents view =
                new ViewStudents();

            view.Show();
        }

        private void btnSearchStudent_Click(
            object sender,
            RoutedEventArgs e)
        {
            ViewStudents search =
                new ViewStudents();

            search.Show();
        }

        private void btnLogout_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainWindow login =
                new MainWindow();

            login.Show();

            this.Close();
        }
    }
}
