using Microsoft.Data.SqlClient;

using System.Data;

using System.Windows;

namespace StudentManagementSystem
{
    public partial class ViewStudents : Window
    {
        string connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;
Initial Catalog=StudentDB;
Integrated Security=True;";

        public ViewStudents()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(
            object sender,
            RoutedEventArgs e)
        {
            SqlConnection con =
                new SqlConnection(
                    connectionString);

            con.Open();

            string query =
                "SELECT * FROM Students";

            SqlDataAdapter adapter =
                new SqlDataAdapter(
                    query,
                    con);

            DataTable table =
                new DataTable();

            adapter.Fill(
                table);

            studentGrid.ItemsSource =
                table.DefaultView;

            con.Close();
        }

        private void btnSearch_Click(
object sender,
RoutedEventArgs e)
        {
            SqlConnection con =
            new SqlConnection(
            connectionString);

            con.Open();

            string query =
            @"SELECT *
FROM Students
WHERE StudentName
LIKE @search";

            SqlDataAdapter adapter =
            new SqlDataAdapter(
            query,
            con);

            adapter.SelectCommand
            .Parameters
            .AddWithValue(
            "@search",
            "%" + txtSearch.Text + "%"
            );

            DataTable table =
            new DataTable();

            adapter.Fill(
            table);

            studentGrid.ItemsSource =
            table.DefaultView;

            con.Close();
        }

        private void btnUpdate_Click(
object sender,
RoutedEventArgs e)
        {
            try
            {
                DataRowView row =
                    (DataRowView)
                    studentGrid.SelectedItem;

                if (row == null)
                {
                    MessageBox.Show(
                        "Select Student First"
                    );

                    return;
                }

                SqlConnection con =
                    new SqlConnection(
                        connectionString);

                con.Open();

                string query =
        @"UPDATE Students

SET

StudentName=@name,
Email=@email,
Course=@course,
Phone=@phone

WHERE

StudentID=@id";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    row["StudentID"]);

                cmd.Parameters.AddWithValue(
                    "@name",
                    row["StudentName"]);

                cmd.Parameters.AddWithValue(
                    "@email",
                    row["Email"]);

                cmd.Parameters.AddWithValue(
                    "@course",
                    row["Course"]);

                cmd.Parameters.AddWithValue(
                    "@phone",
                    row["Phone"]);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Student Updated"
                );

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message
                );
            }
        }

        private void btnDelete_Click(
object sender,
RoutedEventArgs e)
        {
            try
            {
                DataRowView row =
                    (DataRowView)
                    studentGrid.SelectedItem;

                if (row == null)
                {
                    MessageBox.Show(
                        "Select Student First");

                    return;
                }

                MessageBoxResult result =
                    MessageBox.Show(
                        "Delete this student?",
                        "Confirm",
                        MessageBoxButton.YesNo);

                if (
                    result ==
                    MessageBoxResult.No
                   )
                {
                    return;
                }

                SqlConnection con =
                    new SqlConnection(
                        connectionString);

                con.Open();

                string query =
        @"DELETE FROM Students
WHERE StudentID=@id";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters
                    .AddWithValue(
                        "@id",
                        row["StudentID"]);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Student Deleted");

                con.Close();

                btnLoad_Click(
                    null,
                    null);
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
    }
}