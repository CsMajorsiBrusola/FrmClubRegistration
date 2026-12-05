
using System;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace FrmClubRegistration
{
    internal class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataReader sqlDataReader;
        private SqlDataAdapter sqlDataAdapter;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName,
            _LastName, _Gender, _Program;

        public int _Age;

        public ClubRegistrationQuery()
        {
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\CompLab209-PC1\Downloads\FrmClubRegistration\ClubDB.mdf;Integrated Security=True;";

            sqlConnect = new SqlConnection(connectionString);

            dataTable = new DataTable();
            bindingSource = new BindingSource();
        }

        // Display all registered members
        public bool DisplayList()
        {
            string ViewClubMembers =
                "SELECT StudentId, FirstName, MiddleName, " +
                "LastName, Age, Gender, Program FROM ClubMembers";

            sqlDataAdapter = new SqlDataAdapter(
                ViewClubMembers, sqlConnect);

            dataTable.Clear();
            sqlDataAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;

            return true;
        }

        // Retrieve the last registration ID
        public int GetLastRegistrationID()
        {
            sqlCommand = new SqlCommand(
                "SELECT ISNULL(MAX(ID), 0) FROM ClubMembers",
                sqlConnect);

            sqlConnect.Open();

            try
            {
                return Convert.ToInt32(sqlCommand.ExecuteScalar());
            }
            finally
            {
                sqlConnect.Close();
            }
        }

        // Register a new student
        public bool RegisterStudent(int ID, long StudentID,
            string FirstName, string MiddleName, string LastName,
            int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand(
                "INSERT INTO ClubMembers " +
                "(ID, StudentId, FirstName, MiddleName, " +
                "LastName, Age, Gender, Program) " +
                "VALUES (@ID, @StudentID, @FirstName, " +
                "@MiddleName, @LastName, @Age, @Gender, @Program)",
                sqlConnect);

            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar, 50).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar, 50).Value = Program;

            sqlConnect.Open();

            try
            {
                return sqlCommand.ExecuteNonQuery() > 0;
            }
            finally
            {
                sqlConnect.Close();
            }
        }

        // Retrieve Student IDs for the ComboBox
        public DataTable GetStudentIDs()
        {
            DataTable studentIDs = new DataTable();

            sqlDataAdapter = new SqlDataAdapter(
                "SELECT DISTINCT StudentId FROM ClubMembers " +
                "ORDER BY StudentId", sqlConnect);

            sqlDataAdapter.Fill(studentIDs);

            return studentIDs;
        }

        // Retrieve selected student's information
        public bool GetStudentInformation(long StudentID)
        {
            sqlCommand = new SqlCommand(
                "SELECT FirstName, MiddleName, LastName, " +
                "Age, Gender, Program FROM ClubMembers " +
                "WHERE StudentId = @StudentID", sqlConnect);

            sqlCommand.Parameters.Add(
                "@StudentID", SqlDbType.BigInt).Value = StudentID;

            sqlConnect.Open();

            try
            {
                using (sqlDataReader = sqlCommand.ExecuteReader())
                {
                    if (sqlDataReader.Read())
                    {
                        _FirstName = sqlDataReader["FirstName"].ToString();
                        _MiddleName = sqlDataReader["MiddleName"].ToString();
                        _LastName = sqlDataReader["LastName"].ToString();
                        _Age = Convert.ToInt32(sqlDataReader["Age"]);
                        _Gender = sqlDataReader["Gender"].ToString();
                        _Program = sqlDataReader["Program"].ToString();

                        return true;
                    }

                    return false;
                }
            }
            finally
            {
                sqlConnect.Close();
            }
        }

        // Update existing student information
        public bool UpdateStudent(long StudentID,
            string FirstName, string MiddleName,
            string LastName, int Age,
            string Gender, string Program)
        {
            sqlCommand = new SqlCommand(
                "UPDATE ClubMembers SET " +
                "FirstName = @FirstName, " +
                "MiddleName = @MiddleName, " +
                "LastName = @LastName, " +
                "Age = @Age, " +
                "Gender = @Gender, " +
                "Program = @Program " +
                "WHERE StudentId = @StudentID",
                sqlConnect);

            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar, 50).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar, 50).Value = Program;

            sqlConnect.Open();

            try
            {
                return sqlCommand.ExecuteNonQuery() > 0;
            }
            finally
            {
                sqlConnect.Close();
            }
        }
    }
}
