using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;


namespace formCRUD
{
    public partial class Form2 : Form
    {
        private MySqlConnection koneksi;
        private MySqlDataAdapter adapter;
        private MySqlCommand perintah;
        private DataSet ds = new DataSet();
        private string alamat, query;

        public Form2()
        {
            alamat = "server=localhost; database=db_mahasiswa; user id=root; password=;";
            koneksi = new MySqlConnection(alamat);
            InitializeComponent();

            // Menambahkan event handler untuk CellClick
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void LoadData()
        {
            koneksi.Open();
            query = "SELECT * FROM tbl_pengguna";
            perintah = new MySqlCommand(query, koneksi);
            adapter = new MySqlDataAdapter(perintah);
            ds.Clear();
            adapter.Fill(ds);
            koneksi.Close();

            dataGridView1.DataSource = ds.Tables[0];
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();

            txtID.Clear();
            txtNama.Clear();
            txtPassword.Clear();
            txtUsername.Clear();

            btnSave.Enabled = true;
            btnSearch.Enabled = true;

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnClear.Enabled = true;

            txtUsername.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "" || txtNama.Text == "" || CBlevel.Text == "")
            {
                MessageBox.Show("Data tidak lengkap!");
                return;
            }

            query = "INSERT INTO tbl_pengguna VALUES (@id, @user, @pass, @nama, @level)";
            koneksi.Open();
            perintah = new MySqlCommand(query, koneksi);
            perintah.Parameters.AddWithValue("@id", txtID.Text);
            perintah.Parameters.AddWithValue("@user", txtUsername.Text);
            perintah.Parameters.AddWithValue("@pass", txtPassword.Text);
            perintah.Parameters.AddWithValue("@nama", txtNama.Text);
            perintah.Parameters.AddWithValue("@level", CBlevel.Text);

            perintah.ExecuteNonQuery();
            koneksi.Close();

            MessageBox.Show("Insert Data sukses!");
            Form2_Load(null, null);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Isi username!");
                return;
            }

            query = "SELECT * FROM tbl_pengguna WHERE username=@user";
            koneksi.Open();
            perintah = new MySqlCommand(query, koneksi);
            perintah.Parameters.AddWithValue("@user", txtUsername.Text);
            adapter = new MySqlDataAdapter(perintah);
            ds.Clear();
            adapter.Fill(ds);
            koneksi.Close();

            if (ds.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("Data tidak ditemukan!");
                return;
            }

            DataRow d = ds.Tables[0].Rows[0];

            txtID.Text = d["id"].ToString();
            txtPassword.Text = d["password"].ToString();
            txtNama.Text = d["nama_pengguna"].ToString();
            CBlevel.Text = d["level"].ToString();

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            btnClear.Enabled = true;
            btnSave.Enabled = false;
            btnSearch.Enabled = false;
            txtUsername.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Pilih data dulu!");
                return;
            }

            query = "UPDATE tbl_pengguna SET password=@pass, nama_pengguna=@nama, level=@level WHERE id=@id";
            koneksi.Open();
            perintah = new MySqlCommand(query, koneksi);
            perintah.Parameters.AddWithValue("@id", txtID.Text);
            perintah.Parameters.AddWithValue("@pass", txtPassword.Text);
            perintah.Parameters.AddWithValue("@nama", txtNama.Text);
            perintah.Parameters.AddWithValue("@level", CBlevel.Text);
            perintah.ExecuteNonQuery();
            koneksi.Close();

            MessageBox.Show("Update sukses!");
            Form2_Load(null, null);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Pilih data dulu!");
                return;
            }

            if (MessageBox.Show("Yakin hapus?", "Warning", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            query = "DELETE FROM tbl_pengguna WHERE id=@id";
            koneksi.Open();
            perintah = new MySqlCommand(query, koneksi);
            perintah.Parameters.AddWithValue("@id", txtID.Text);
            perintah.ExecuteNonQuery();
            koneksi.Close();

            MessageBox.Show("Delete sukses!");
            Form2_Load(null, null);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Form2_Load(null, null);
        }

        // Event handler untuk DataGridView CellClick
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtUsername.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtPassword.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtNama.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                CBlevel.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnClear.Enabled = true;
                btnSave.Enabled = false;
                btnSearch.Enabled = false;
                txtUsername.Enabled = true;
            }
        }
        // Event handler untuk tombol Logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Hide(); // Sembunyikan Form2 (halaman CRUD)
                Form1 formLogin = new Form1(); // Buka kembali form login
                formLogin.Show(); // Tampilkan Form1
            }
        }
    }

}
