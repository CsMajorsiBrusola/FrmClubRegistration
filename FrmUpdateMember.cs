
using System;
using System.Windows.Forms;

namespace FrmClubRegistration
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        private long StudentId;
        private int Age;

        private string FirstName, MiddleName,
            LastName, Gender, Program;

        public FrmUpdateMember()
        {
            InitializeComponent();

            this.Load -= FrmUpdateMember_Load;
            this.Load += FrmUpdateMember_Load;

            cmbStudentID.SelectionChangeCommitted -= cmbStudentId_SelectionChangeCommitted;
            cmbStudentID.SelectionChangeCommitted += cmbStudentId_SelectionChangeCommitted;

            btnConfirm.Click -= btnConfirm_Click;
            btnConfirm.Click += btnConfirm_Click;
        }

        // Load registered Student IDs
        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();

            cmbStudentID.DataSource = clubRegistrationQuery.GetStudentIDs();
            cmbStudentID.DisplayMember = "StudentId";
            cmbStudentID.ValueMember = "StudentId";
            cmbStudentID.SelectedIndex = -1;
        }

        // Retrieve selected student's information
        private void cmbStudentId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbStudentID.SelectedIndex == -1)
                return;

            long studentId = Convert.ToInt64(cmbStudentID.SelectedValue);

            if (clubRegistrationQuery.GetStudentInformation(studentId))
            {
                txtFirstName.Text = clubRegistrationQuery._FirstName;
                txtMiddleName.Text = clubRegistrationQuery._MiddleName;
                txtLastName.Text = clubRegistrationQuery._LastName;
                txtAge.Text = clubRegistrationQuery._Age.ToString();

                cmbGender.Text = clubRegistrationQuery._Gender;
                cmbProgram.Text = clubRegistrationQuery._Program;
            }
        }

        // Update selected member
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbStudentID.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Student ID.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out Age) || Age <= 0)
            {
                MessageBox.Show("Please enter a valid age.");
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

            StudentId = Convert.ToInt64(cmbStudentID.SelectedValue);

            FirstName = txtFirstName.Text;
            MiddleName = txtMiddleName.Text;
            LastName = txtLastName.Text;
            Gender = cmbGender.Text;
            Program = cmbProgram.Text;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update this member?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if (clubRegistrationQuery.UpdateStudent(
                StudentId, FirstName, MiddleName,
                LastName, Age, Gender, Program))
            {
                MessageBox.Show("Member successfully updated!");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Unable to update member.");
            }
        }
    }
}
