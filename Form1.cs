using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Evcilhayvantakipotomasyon
{
    public partial class Form1 : Form
    {
        private int? _selectedPetId = null;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            dgvPets.CellClick += dgvPets_CellClick;
            dgvPets.CellContentClick += dataGridView1_CellContentClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListelePets();
        }

        private void ListelePets()
        {
            DataTable dt = DbHelper.GetProcedureData("sp_Pets_Listele");
            dgvPets.DataSource = dt;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            ListelePets();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!TryReadFormInputs(out int ownerId, out string petName, out string species, out decimal weightKg, out string status))
                return;

            DbHelper.ExecuteProcedure(
                "sp_Pet_Ekle",
                new SqlParameter("@owner_id", ownerId),
                new SqlParameter("@pet_name", petName),
                new SqlParameter("@species", species),
                new SqlParameter("@weight_kg", weightKg),
                new SqlParameter("@status", status)
            );

            TemizleForm();
            ListelePets();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_selectedPetId == null)
            {
                MessageBox.Show("Önce tablodan güncellenecek satırı seç.");
                return;
            }

            if (!TryReadFormInputs(out int ownerId, out string petName, out string species, out decimal weightKg, out string status))
                return;

            DbHelper.ExecuteProcedure(
                "sp_Pet_Guncelle",
                new SqlParameter("@pet_id", _selectedPetId.Value),
                new SqlParameter("@owner_id", ownerId),
                new SqlParameter("@pet_name", petName),
                new SqlParameter("@species", species),
                new SqlParameter("@weight_kg", weightKg),
                new SqlParameter("@status", status)
            );

            TemizleForm();
            ListelePets();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_selectedPetId == null)
            {
                MessageBox.Show("Önce tablodan silinecek satırı seç.");
                return;
            }

            DbHelper.ExecuteProcedure(
                "sp_Pet_Sil",
                new SqlParameter("@pet_id", _selectedPetId.Value)
            );

            TemizleForm();
            ListelePets();
        }

        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPets.Rows[e.RowIndex];

            _selectedPetId = (row.Cells["pet_id"].Value == null || row.Cells["pet_id"].Value == DBNull.Value)
                ? (int?)null
                : Convert.ToInt32(row.Cells["pet_id"].Value);

            txtOwnerId.Text = row.Cells["owner_id"].Value?.ToString() ?? string.Empty;
            txtPetName.Text = row.Cells["pet_name"].Value?.ToString() ?? string.Empty;
            txtSpecies.Text = row.Cells["species"].Value?.ToString() ?? string.Empty;
            txtWeightKg.Text = row.Cells["weight_kg"].Value?.ToString() ?? string.Empty;
            txtStatus.Text = row.Cells["status"].Value?.ToString() ?? string.Empty;
        }

        // Designer'daki eski bağlantıyı bozmamak için duruyor
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvPets_CellClick(sender, e);
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private bool TryReadFormInputs(out int ownerId, out string petName, out string species, out decimal weightKg, out string status)
        {
            ownerId = 0;
            weightKg = 0m;

            petName = txtPetName.Text.Trim();
            species = txtSpecies.Text.Trim();
            status = txtStatus.Text.Trim();

            if (!int.TryParse(txtOwnerId.Text.Trim(), out ownerId))
            {
                MessageBox.Show("Sahip ID sayısal olmalı.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(petName) || string.IsNullOrWhiteSpace(species))
            {
                MessageBox.Show("Hayvan adı ve tür boş bırakılamaz.");
                return false;
            }

            string weightText = txtWeightKg.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(weightText, NumberStyles.Any, CultureInfo.InvariantCulture, out weightKg))
            {
                MessageBox.Show("Kilo geçerli bir sayı olmalı.");
                return false;
            }

            return true;
        }

        private void TemizleForm()
        {
            _selectedPetId = null;
            txtOwnerId.Clear();
            txtPetName.Clear();
            txtSpecies.Clear();
            txtWeightKg.Clear();
            txtStatus.Clear();
        }
    }
}