using Microsoft.Data.SqlClient;
using System.Windows;

namespace StudentManagementSystem
{
    public partial class AddStudent : Window
    {
        string connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;
Initial Catalog=StudentDB;
Integrated Security=True;";
        public AddStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(
object sender,
RoutedEventArgs e)
        {
            try
            {
                if (
                    string.IsNullOrWhiteSpace(
                        txtName.Text)

                    ||

                    string.IsNullOrWhiteSpace(
                        txtEmail.Text)

                    ||

                    string.IsNullOrWhiteSpace(
                        txtCourse.Text)

                    ||

                    string.IsNullOrWhiteSpace(
                        txtPhone.Text)
                  )
                {
                    MessageBox.Show(
                        "Fill all fields");

                    return;
                }

                SqlConnection con =
                    new SqlConnection(
                        connectionString);

                con.Open();

                string checkQuery =
        @"SELECT COUNT(*)

FROM Students

WHERE Email=@email";

                SqlCommand check =
                    new SqlCommand(
                        checkQuery,
                        con);

                check.Parameters
                    .AddWithValue(
                        "@email",
                        txtEmail.Text);

                int exists =
                    (int)
                    check.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show(
                        "Email already exists");

                    con.Close();

                    return;
                }


                string query =
        @"INSERT INTO Students
(
StudentName,
Email,
Course,
Phone
)

VALUES
(
@name,
@email,
@course,
@phone
)";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                cmd.Parameters
                    .AddWithValue(
                        "@name",
                        txtName.Text);

                cmd.Parameters
                    .AddWithValue(
                        "@email",
                        txtEmail.Text);

                cmd.Parameters
                    .AddWithValue(
                        "@course",
                        txtCourse.Text);

                cmd.Parameters
                    .AddWithValue(
                        "@phone",
                        txtPhone.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Student Saved");

                txtName.Clear();

                txtEmail.Clear();

                txtCourse.Clear();

                txtPhone.Clear();

                txtName.Focus();

                con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

    }

}
