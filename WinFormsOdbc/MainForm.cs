using WinFormsOdbc;
using System.Data;
using System.Data.Odbc;
using System.Drawing;

namespace WinFormsOdbc
{
    public partial class MainForm : Form
    {
        private OdbcConnection? connection;

        private readonly string databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "students.db");

        public MainForm()
        {
            InitializeComponent();

            UpdateButtons(false);
        }


        private void ConnectDatabase()
        {
            try
            {
                if (connection?.State == ConnectionState.Open)
                    return;

                if (!File.Exists(databasePath))
                {
                    MessageBox.Show(
                        "Az adatbázis nem található:\n" + databasePath);
                    return;
                }

                string connectionString =
                    $"Driver={{SQLite3 ODBC Driver}};" +
                    $"Database={databasePath};" +
                    "Timeout=5000;";

                connection = new OdbcConnection(connectionString);

                connection.Open();

                CreateTable();

                LoadData();

                mainFormToolStripStatusLabel1.Text =
                    "Kapcsolódva: " + databasePath;

                UpdateButtons(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Adatbázis kapcsolódási hiba:\n" +
                    ex.ToString(),
                    "Hiba",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                UpdateButtons(false);
            }
        }

        private void CreateTable()
        {
            string sql = @"
            CREATE TABLE IF NOT EXISTS Students
            (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT,
                City TEXT
            )";
            using OdbcCommand command = new(sql, connection);
            command.ExecuteNonQuery();

            string viewSql = @"
                CREATE VIEW IF NOT EXISTS StudentsView AS
                SELECT ID, Name, Email, City
                FROM Students";
            using OdbcCommand viewCommand = new(viewSql, connection);
            viewCommand.ExecuteNonQuery();
        }

        private void LoadData()
        {
            if (connection?.State != ConnectionState.Open)
                return;

            try
            {
                string sql = "SELECT ID, Name, Email, City FROM StudentsView ORDER BY ID";

                using OdbcDataAdapter adapter = new(sql, connection);

                DataTable table = new();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lekérdezési hiba:\n" + ex.Message);
            }
        }

        private void AddRecord()
        {
            if (connection?.State != ConnectionState.Open)
                return;

            using RecordDialog dialog = new();

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string sql = @"
                INSERT INTO Students (Name, Email, City)
                VALUES (?, ?, ?)";

                using OdbcCommand command =
                    new(sql, connection);

                command.Parameters.Add(
                    "Name", OdbcType.NVarChar).Value =
                    dialog.StudentName;

                command.Parameters.Add(
                    "Email", OdbcType.NVarChar).Value =
                    dialog.Email;

                command.Parameters.Add(
                    "City", OdbcType.NVarChar).Value =
                    dialog.City;

                command.ExecuteNonQuery();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Beszúrási hiba:\n" + ex.Message);
            }
        }

        private void EditRecord()
        {
            if (connection?.State != ConnectionState.Open)
                return;

            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["ID"].Value);

            string name =
                Convert.ToString(
                    dataGridView1.CurrentRow.Cells["Name"].Value) ?? "";

            string email =
                Convert.ToString(
                    dataGridView1.CurrentRow.Cells["Email"].Value) ?? "";

            string city =
                Convert.ToString(
                    dataGridView1.CurrentRow.Cells["City"].Value) ?? "";

            using RecordDialog dialog =
                new(name, email, city);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string sql = @"
                UPDATE Students
                SET Name = ?, Email = ?, City = ?
                WHERE ID = ?";

                using OdbcCommand command =
                    new(sql, connection);

                command.Parameters.Add(
                    "Name", OdbcType.NVarChar).Value =
                    dialog.StudentName;

                command.Parameters.Add(
                    "Email", OdbcType.NVarChar).Value =
                    dialog.Email;

                command.Parameters.Add(
                    "City", OdbcType.NVarChar).Value =
                    dialog.City;

                command.Parameters.Add(
                    "ID", OdbcType.Int).Value = id;

                command.ExecuteNonQuery();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Módosítási hiba:\n" + ex.Message);
            }
        }

        private void DeleteRecord()
        {
            if (connection?.State != ConnectionState.Open)
                return;

            if (dataGridView1.CurrentRow == null)
                return;

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["ID"].Value);

            DialogResult result = MessageBox.Show(
                "Biztosan törlöd a kijelölt rekordot?",
                "Törlés megerősítése",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                string sql =
                    "DELETE FROM Students WHERE ID = ?";

                using OdbcCommand command =
                    new(sql, connection);

                command.Parameters.Add(
                    "ID", OdbcType.Int).Value = id;

                command.ExecuteNonQuery();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Törlési hiba:\n" + ex.Message);
            }
        }

        private void DisconnectDatabase()
        {
            if (connection != null)
            {
                connection.Close();
                connection.Dispose();
                connection = null;
            }

            dataGridView1.DataSource = null;

            mainFormToolStripStatusLabel1.Text = "Nincs adatbázis-kapcsolat";

            UpdateButtons(false);
        }

        private void UpdateButtons(bool enabled)
        {
            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                {
                    foreach (Control button in panel.Controls)
                        button.Enabled = enabled;
                }
            }
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            DisconnectDatabase();
            base.OnFormClosing(e);
        }

        private void connectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConnectDatabase();
        }

        private void disconnectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisconnectDatabase();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AddRecord();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditRecord();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDelet_Click(object sender, EventArgs e)
        {
            DeleteRecord();
        }
    }
}



