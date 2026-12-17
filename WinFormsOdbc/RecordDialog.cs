
namespace WinFormsOdbc
{
    public partial class RecordDialog : Form
    {
        public string StudentName => textName.Text.Trim();
        public string Email => textEmail.Text.Trim();
        public string City => textCity.Text.Trim();

        public RecordDialog(
            string name = "",
            string email = "",
            string city = "")
        {
            InitializeComponent();

            textName.Text = name;
            textEmail.Text = email;
            textCity.Text = city;
        }
    }
}
