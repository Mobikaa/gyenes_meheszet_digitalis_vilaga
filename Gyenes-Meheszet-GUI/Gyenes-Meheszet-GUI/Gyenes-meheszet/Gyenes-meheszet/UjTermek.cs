using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Gyenes_meheszet
{
    public partial class UjTermek : Form
    {
        public event EventHandler? ProductSaved;

        private int? _productId;
        private bool _isEditMode = false;

        public UjTermek()
        {
            InitializeComponent();
        }

        public UjTermek(int productId) : this()
        {
            _productId = productId;
            _isEditMode = true;
        }

        private async void UjTermek_Load(object sender, EventArgs e)
        {
            if (_isEditMode && _productId.HasValue)
            {
                await LoadProductDataAsync(_productId.Value);
                SetupEditMode();
            }
        }

        private async Task LoadProductDataAsync(int productId)
        {
            try
            {
                const string selectSql = "SELECT * FROM products WHERE id = @id";
                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId }
                };

                var dt = await Database.GetDataTableAsync(selectSql, parameters);

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    nevText.Text = row["name"]?.ToString() ?? string.Empty;
                    arNum.Value = Convert.ToDecimal(row["price"] ?? 0);
                    sulyNum.Value = Convert.ToDecimal(row["weight"] ?? 0);
                    leirasText.Text = row["description"]?.ToString() ?? string.Empty;
                    kepText.Text = row["picture"]?.ToString() ?? string.Empty;
                    minNum.Value = row["min_stock"] != null && row["min_stock"] != DBNull.Value 
                        ? Convert.ToDecimal(row["min_stock"]) 
                        : 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az adatok betöltésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupEditMode()
        {
            
            label1.Text = "Termék szerkesztése";
            nevText.ReadOnly = true;
            sulyNum.ReadOnly = true;
            leirasText.ReadOnly = true;
            kepText.ReadOnly = true;

            arNum.ReadOnly = false;
            minNum.ReadOnly = false;
        }

        private void visszaButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void mentesButton_Click(object sender, EventArgs e)
        {
            if (_isEditMode && _productId.HasValue)
            {
                await SaveEditAsync();
            }
            else
            {
                await SaveNewProductAsync();
            }
        }

        private async Task SaveNewProductAsync()
        {
            var name = nevText.Text?.Trim() ?? string.Empty;
            var description = leirasText.Text?.Trim() ?? string.Empty;
            var picture = kepText.Text?.Trim() ?? string.Empty;
            var price = arNum.Value;
            var weight = sulyNum.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("A név megadása kötelező.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (price <= 0)
            {
                MessageBox.Show("Az ár nagyobb kell legyen nullánál.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (weight <= 0)
            {
                MessageBox.Show("A súly nagyobb kell legyen nullánál.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("A leírás megadása kötelező.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(picture))
            {
                MessageBox.Show("A kép link megadása kötelező.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                const string insertSql = @"INSERT INTO products (name, quantity, price, weight, description, picture)
                                            VALUES (@name, 0, @price, @weight, @description, @picture)";

                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("name", NpgsqlTypes.NpgsqlDbType.Text) { Value = name },
                    new NpgsqlParameter("quantity", NpgsqlTypes.NpgsqlDbType.Integer) { Value = 0 },
                    new NpgsqlParameter("price", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(price) },
                    new NpgsqlParameter("weight", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(weight) },
                    new NpgsqlParameter("description", NpgsqlTypes.NpgsqlDbType.Text) { Value = description },
                    new NpgsqlParameter("picture", NpgsqlTypes.NpgsqlDbType.Text) { Value = picture }
                };

                var affected = await Database.ExecuteNonQueryAsync(insertSql, parameters);

                if (affected > 0)
                {
                    MessageBox.Show("A termék sikeresen hozzáadva.", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ProductSaved?.Invoke(this, EventArgs.Empty);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("A termék hozzáadása sikertelen.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentés során: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task SaveEditAsync()
        {
            var price = arNum.Value;
            var minStock = minNum.Value;

            if (price <= 0)
            {
                MessageBox.Show("Az ár nagyobb kell legyen nullánál.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (minStock < 0)
            {
                MessageBox.Show("A minimum érték nem lehet negatív.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                const string updateSql = @"UPDATE products 
                                           SET price = @price, min_stock = @min_stock 
                                           WHERE id = @id";

                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("price", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = Convert.ToDecimal(price) },
                    new NpgsqlParameter("min_stock", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Convert.ToInt32(minStock) },
                    new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = _productId.Value }
                };

                var affected = await Database.ExecuteNonQueryAsync(updateSql, parameters);

                if (affected > 0)
                {
                    MessageBox.Show("A termék sikeresen frissítve.", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ProductSaved?.Invoke(this, EventArgs.Empty);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("A termék frissítése sikertelen.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentés során: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
