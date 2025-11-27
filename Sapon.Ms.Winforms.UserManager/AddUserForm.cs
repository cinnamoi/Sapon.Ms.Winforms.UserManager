namespace Sapon.Ms.Winforms.UserManager
{
    public partial class AddUserForm : Form
    {
        public AddUserForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullname = txtFullName.Text;
            string username = txtUserName.Text;
            string password = txtpassword.Text;

            if (string.IsNullOrWhiteSpace(fullname)
               || string.IsNullOrWhiteSpace(username)
                     || string.IsNullOrWhiteSpace(password))

            {
                MessageBox.Show("Saving Failed Successfully"," Incorrect Input", MessageBoxButtons.OK, MessageBoxIcon.Error);   


            }

            else
            {
                User userToSave = new User(fullname, username, password);
                UserRepository.Add(userToSave);
            }
        }
    }
}
