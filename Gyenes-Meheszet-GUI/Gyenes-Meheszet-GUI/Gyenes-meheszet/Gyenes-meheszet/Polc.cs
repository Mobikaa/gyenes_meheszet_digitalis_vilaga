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
    public partial class Polc : Form
    {
        private readonly int shelfId;

        public Polc(int shelfId)
        {
            this.shelfId = shelfId;
            InitializeComponent();

            polcszamLabel.Text = shelfId.ToString();
            ujTermekButton.Click += (s, e) => OpenPolcTermekSzerkesztes();
            this.Load += Polc_Load;

            polcDataGrid.CellClick += PolcDataGrid_CellClick;
        }

        private async void Polc_Load(object? sender, EventArgs e)
        {
            await LoadShelfItemsAsync();
        }

        private async Task LoadShelfItemsAsync()
        {
            try
            {
                const string sql = @"SELECT s.product_id AS product_id, p.name AS termek_nev, s.quantity AS darab
FROM shelves s
JOIN products p ON p.id = s.product_id
WHERE s.id = @shelfId;";

                var parameters = new NpgsqlParameter[] { new NpgsqlParameter("shelfId", NpgsqlTypes.NpgsqlDbType.Integer) { Value = shelfId } };
                var dt = await Database.GetDataTableAsync(sql, parameters);
                polcDataGrid.DataSource = dt;

                
                UIHelpers.LocalizeColumnHeaders(polcDataGrid);

                
                if (polcDataGrid.Columns.Contains("product_id"))
                    polcDataGrid.Columns["product_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a polc betöltésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PolcDataGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                var row = polcDataGrid.Rows[e.RowIndex];
                object? productIdObj = null;
                if (polcDataGrid.Columns.Contains("product_id"))
                    productIdObj = row.Cells["product_id"].Value;
                else
                    return;

                if (productIdObj == null || productIdObj == DBNull.Value) return;
                if (!int.TryParse(productIdObj.ToString(), out int productId)) return;

                object? qtyObj = row.Cells[polcDataGrid.Columns.IndexOf(polcDataGrid.Columns.Cast<DataGridViewColumn>().First(c => c.Name == "darab"))].Value;
                int currentQty = 0;
                if (qtyObj != null && qtyObj != DBNull.Value) int.TryParse(qtyObj.ToString(), out currentQty);

                var edit = new PolcTermekSzerkesztes(shelfId, productId, currentQty);
                edit.ProductAdded += async (s, ev) => await LoadShelfItemsAsync();
                edit.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba megnyitáskor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenPolcTermekSzerkesztes()
        {
            var edit = new PolcTermekSzerkesztes(shelfId);
            edit.ProductAdded += async (s, e) => await LoadShelfItemsAsync();
            edit.Show();
        }

        private void visszaButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
