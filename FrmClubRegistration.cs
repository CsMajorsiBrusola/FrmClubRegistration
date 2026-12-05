
using System;
using System.Windows.Forms;

namespace FrmClubRegistration
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        private int ID, Age, count;

        private string FirstName, MiddleName, LastName, Gender, Program;

        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();

            clubRegistrationQuery = new ClubRegistrationQuery();

            count = clubRegistrationQuery.GetLastRegistrationID();

            RefreshListOfClubMembers();

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            
        }

        private void FrmClubRegistration_Load_1(object sender, EventArgs e)
        {

        }

        private void lstClubMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Step 10 - Display registered members
        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();

            lstClubMembers.DataSource = null;
            lstClubMembers.Columns.Clear();
            lstClubMembers.AutoGenerateColumns = true;
            lstClubMembers.DataSource = clubRegistrationQuery.dataTable;
        }

        // Step 12 - Generate registration ID
        private int RegistrationID()
        {
            count++;
            return count;
        }

        // Step 13 - Register student
        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            if (!long.TryParse(txtStudentID.Text, out StudentId) ||
                !int.TryParse(txtAge.Text, out Age))
            {
                MessageBox.Show("Please enter a valid Student ID and Age.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                cmbGender.SelectedIndex == -1 ||
                cmbProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all required fields.");
                return;
            }

            ID = RegistrationID();

            FirstName = txtFirstName.Text;
            MiddleName = txtMiddleName.Text;
            LastName = txtLastName.Text;
            Gender = cmbGender.Text;
            Program = cmbProgram.Text;

            if (clubRegistrationQuery.RegisterStudent(
                ID, StudentId, FirstName, MiddleName,
                LastName, Age, Gender, Program))
            {
                MessageBox.Show("Student successfully registered!");

                RefreshListOfClubMembers();
                ClearFields();
            }
        }

        // Step 14 - Refresh DataGridView
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        // Challenge Exercise - Open Update Member form
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Opening update form...");

                using (FrmUpdateMember updateMember = new FrmUpdateMember())
                {
                    if (updateMember.ShowDialog() == DialogResult.OK)
                    {
                        RefreshListOfClubMembers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Update Form Error");
            }
        }

        // Clear inputs after successful registration
        private void ClearFields()
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtAge.Clear();

            cmbGender.SelectedIndex = -1;
            cmbProgram.SelectedIndex = -1;

            txtStudentID.Focus();
        }
    }
}
