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
    public partial class Termekek : Form
    {
        public Termekek()
        {
            InitializeComponent();
        }

        private async void Termekek_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a termékek betöltésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            var dt = await Database.GetDataTableAsync("SELECT * FROM products;");
            termekDataGrid.DataSource = dt;

            UIHelpers.LocalizeColumnHeaders(termekDataGrid);

            try
            {
                if (termekDataGrid.Rows.Count > 0 && dt.Columns.Contains("quantity") && dt.Columns.Contains("min_stock"))
                {
                    foreach (DataGridViewRow row in termekDataGrid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        try
                        {
                            var qtyObj = row.Cells["quantity"].Value;
                            var minObj = row.Cells["min_stock"].Value;
                            if (qtyObj != null && qtyObj != DBNull.Value && minObj != null && minObj != DBNull.Value)
                            {
                                if (int.TryParse(qtyObj.ToString(), out int qty) && int.TryParse(minObj.ToString(), out int min))
                                {
                                    if (qty <= min)
                                    {
                                        row.DefaultCellStyle.BackColor = Color.Red;
                                    }
                                    else
                                    {
                                        row.DefaultCellStyle.BackColor = Color.White;
                                    }
                                }
                            }
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var ujTermek = new UjTermek();
            ujTermek.ProductSaved += async (s, ev) => await LoadProductsAsync();
            ujTermek.Show();
        }

        private void visszaButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void termekDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private async void termekDataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = termekDataGrid.Rows[e.RowIndex];

                object? idValue = null;
                if (termekDataGrid.Columns.Contains("id"))
                    idValue = row.Cells["id"].Value;
                else
                    idValue = row.Cells[0].Value;

                if (idValue == null || idValue == DBNull.Value) return;

                if (!int.TryParse(idValue.ToString(), out int productId)) return;

                var ujTermek = new UjTermek(productId);
                ujTermek.ProductSaved += async (s, ev) => await LoadProductsAsync();
                ujTermek.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a termék megnyitásakor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void termekDataGrid_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = termekDataGrid.Rows[e.RowIndex];

                object? idValue = null;
                if (termekDataGrid.Columns.Contains("id"))
                    idValue = row.Cells["id"].Value;
                else
                    idValue = row.Cells[0].Value;

                if (idValue == null || idValue == DBNull.Value) return;

                if (!int.TryParse(idValue.ToString(), out int productId)) return;

                var confirm = MessageBox.Show("Valóban törölni szeretnéd a kiválasztott terméket?", "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                const string deleteSql = "DELETE FROM products WHERE id = @id";
                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId }
                };

                var affected = await Database.ExecuteNonQueryAsync(deleteSql, parameters);
                if (affected > 0)
                {
                    MessageBox.Show("A termék sikeresen törölve.", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show("A termék törlése sikertelen.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (PostgresException pex)
            {
                if (pex.SqlState == "23503")
                {
                    MessageBox.Show("A termékre már van érvényes rendelés leadva, ezért nem törölhető.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Adatbázis hiba történt: " + pex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a termék törlésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
