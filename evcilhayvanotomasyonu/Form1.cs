using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace evcilhayvanotomasyonu
{
    public partial class Form1 : Form
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["EvcilHayvanConn"]?.ConnectionString
            ?? @"Server=LENOVO\SQLEXPRESS01;Database=EvcilHayvanTakipOtomasyonu;Trusted_Connection=True;";

        private int _selectedPetId = 0;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;

            if (btnAdd != null) btnAdd.Click += btnAdd_Click;
            if (btnUpdate != null) btnUpdate.Click += btnUpdate_Click;
            if (btnDelete != null) btnDelete.Click += btnDelete_Click;
            if (dgvPets != null) dgvPets.CellClick += dgvPets_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadOwners();
                LoadCombos();
                LoadPets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Açılışta veri yüklenemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOwners()
        {
            if (cmbOwner == null) return;

            using (var conn = new SqlConnection(_connStr))
            using (var da = new SqlDataAdapter(
                "SELECT owner_id, full_name FROM dbo.Table_Owners ORDER BY full_name", conn))
            {
                var dt = new DataTable();
                da.Fill(dt);

                cmbOwner.DisplayMember = "full_name";
                cmbOwner.ValueMember = "owner_id";
                cmbOwner.DataSource = dt;
            }
        }

        private void LoadCombos()
        {
            if (cmbSpecies != null)
            {
                cmbSpecies.Items.Clear();
                cmbSpecies.Items.AddRange(new object[] { "Kedi", "Köpek", "Kuş", "Tavşan" });
                if (cmbSpecies.SelectedIndex < 0) cmbSpecies.SelectedIndex = 0;
            }

            if (cmbStatus != null)
            {
                cmbStatus.Items.Clear();
                cmbStatus.Items.AddRange(new object[] { "Aktif", "Randevulu", "Tedavide", "Pasif" });
                if (cmbStatus.SelectedIndex < 0) cmbStatus.SelectedIndex = 0;
            }
        }

        private void LoadPets()
        {
            if (dgvPets == null) return;

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("dbo.sp_Pets_Listele", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                var dt = new DataTable();
                da.Fill(dt);
                dgvPets.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPetName?.Text))
            {
                MessageBox.Show("Hayvan adını gir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("dbo.sp_Pet_Ekle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@owner_id", SqlDbType.Int).Value = Convert.ToInt32(cmbOwner.SelectedValue);
                    cmd.Parameters.Add("@pet_name", SqlDbType.NVarChar, 100).Value = txtPetName.Text.Trim();
                    cmd.Parameters.Add("@species", SqlDbType.NVarChar, 50).Value = cmbSpecies.Text;
                    cmd.Parameters.Add("@weight_kg", SqlDbType.Decimal).Value = numWeight.Value;
                    cmd.Parameters["@weight_kg"].Precision = 5;
                    cmd.Parameters["@weight_kg"].Scale = 2;
                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 30).Value = cmbStatus.Text;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClearForm();
                LoadPets();
                MessageBox.Show("Kayıt eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedPetId <= 0)
            {
                MessageBox.Show("Önce tablodan bir kayıt seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("dbo.sp_Pet_Guncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@pet_id", SqlDbType.Int).Value = _selectedPetId;
                    cmd.Parameters.Add("@owner_id", SqlDbType.Int).Value = Convert.ToInt32(cmbOwner.SelectedValue);
                    cmd.Parameters.Add("@pet_name", SqlDbType.NVarChar, 100).Value = txtPetName.Text.Trim();
                    cmd.Parameters.Add("@species", SqlDbType.NVarChar, 50).Value = cmbSpecies.Text;
                    cmd.Parameters.Add("@weight_kg", SqlDbType.Decimal).Value = numWeight.Value;
                    cmd.Parameters["@weight_kg"].Precision = 5;
                    cmd.Parameters["@weight_kg"].Scale = 2;
                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 30).Value = cmbStatus.Text;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadPets();
                MessageBox.Show("Kayıt güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPetId <= 0)
            {
                MessageBox.Show("Önce tablodan bir kayıt seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand("dbo.sp_Pet_Sil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@pet_id", SqlDbType.Int).Value = _selectedPetId;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                _selectedPetId = 0;
                ClearForm();
                LoadPets();
                MessageBox.Show("Kayıt silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPets == null) return;

            var row = dgvPets.Rows[e.RowIndex];
            if (row.Cells["pet_id"]?.Value == null) return;

            _selectedPetId = Convert.ToInt32(row.Cells["pet_id"].Value);

            if (cmbOwner != null && row.Cells["owner_id"]?.Value != null)
                cmbOwner.SelectedValue = Convert.ToInt32(row.Cells["owner_id"].Value);

            if (txtPetName != null)
                txtPetName.Text = row.Cells["pet_name"]?.Value?.ToString() ?? string.Empty;

            if (cmbSpecies != null)
                cmbSpecies.Text = row.Cells["species"]?.Value?.ToString() ?? string.Empty;

            if (numWeight != null && row.Cells["weight_kg"]?.Value != DBNull.Value && row.Cells["weight_kg"]?.Value != null)
            {
                decimal val = Convert.ToDecimal(row.Cells["weight_kg"].Value);
                if (val < numWeight.Minimum) val = numWeight.Minimum;
                if (val > numWeight.Maximum) val = numWeight.Maximum;
                numWeight.Value = val;
            }

            if (cmbStatus != null)
                cmbStatus.Text = row.Cells["status"]?.Value?.ToString() ?? string.Empty;
        }

        private void ClearForm()
        {
            _selectedPetId = 0;
            if (txtPetName != null) txtPetName.Clear();
            if (numWeight != null) numWeight.Value = 0;
            if (cmbSpecies != null && cmbSpecies.Items.Count > 0) cmbSpecies.SelectedIndex = 0;
            if (cmbStatus != null && cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
        }
    }
}
