using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Praktiku_ADO
{
    public partial class Form1 : Form
    {
        SqlConnection conn;
        public Form1()
        {
            InitializeComponent();
        }
        void koneksi()
        {
            conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DBAkademikADO;User ID=sa;Password=123456789");
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                MessageBox.Show("Koneksi ke database berhasil");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHitungMhs_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                string query = "select count(*) from mahasiswa";

                SqlCommand cmd = new SqlCommand(query, conn);
                 
                int jumlah = (int)cmd.ExecuteScalar();

                textBox1.Text = jumlah.ToString();

                conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHitungMK_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                string query = "select count(*) from Matakuliah";

                SqlCommand cmd = new SqlCommand(query, conn);

                int jumlah = (int)cmd.ExecuteScalar();

                textBox1.Text = jumlah.ToString();

                conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                string query = "UPDATE Mahasiswa SET Alamat = 'Yogyakarta' WHERE NIM = '23110100001'";

                SqlCommand cmd = new SqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery();

                MessageBox.Show("Jumlah baris terpengaruh : " + hasil, "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void hitungDosen_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                string query = "select count(*) from dosen";

                SqlCommand cmd = new SqlCommand(query, conn);

                int jumlah = (int)cmd.ExecuteScalar();

                textBox1.Text = jumlah.ToString();

                conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateMk_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                string query = "UPDATE Matakuliah SET SKS= 4 WHERE KodeMk = 'IF210101'";

                SqlCommand cmd = new SqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery();

                MessageBox.Show("Jumlah baris terpengaruh : " + hasil, "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void buttonTambahProdi_Click(object sender, EventArgs e)
        {
            try
            {
                koneksi();
                conn.Open();

                string query = "INSERT INTO ProgramStudi VALUES ('MI01','Manajemen Informatika')";

                SqlCommand cmd = new SqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery();

                MessageBox.Show("Data berhasil ditambahkan. Jumlah baris: " + hasil,
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        }
    }
