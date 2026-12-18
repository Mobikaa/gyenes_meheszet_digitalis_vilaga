using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyenes_meheszet
{
    public partial class Rendelesek : Form
    {
        private System.Windows.Forms.Timer? refreshTimer;

        public Rendelesek()
        {
            InitializeComponent();

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 15000;
            refreshTimer.Tick += async (s, e) => await RefreshTimer_Tick(s, e);

            this.FormClosed += Rendelesek_FormClosed;
        }

        private async void Rendelesek_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadOrdersAsync();

                refreshTimer?.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az adatok betöltésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrdersAsync()
        {
            var dt = await Database.GetDataTableAsync("SELECT * FROM orders;");
            rendelesekDataGrid.DataSource = dt;
            UIHelpers.LocalizeColumnHeaders(rendelesekDataGrid);
        }

        private async Task RefreshTimer_Tick(object? sender, EventArgs e)
        {
            try
            {
                int? selectedOrderId = null;
                if (rendelesekDataGrid.CurrentRow != null)
                {
                    var row = rendelesekDataGrid.CurrentRow;
                    object? idValue = null;
                    if (rendelesekDataGrid.Columns.Contains("id"))
                        idValue = row.Cells["id"].Value;
                    else if (rendelesekDataGrid.Columns.Contains("order_id"))
                        idValue = row.Cells["order_id"].Value;
                    else
                        idValue = row.Cells[0].Value;

                    if (idValue != null && idValue != DBNull.Value && int.TryParse(idValue.ToString(), out int id))
                        selectedOrderId = id;
                }

                var dt = await Database.GetDataTableAsync("SELECT * FROM orders;");
                rendelesekDataGrid.DataSource = dt;
                UIHelpers.LocalizeColumnHeaders(rendelesekDataGrid);

                if (selectedOrderId.HasValue && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        var idObj = dt.Rows[i].Table.Columns.Contains("id") ?
                            dt.Rows[i]["id"] :
                            (dt.Rows[i].Table.Columns.Contains("order_id") ?
                            dt.Rows[i]["order_id"] :
                            dt.Rows[i][0]);
                        if (
                            idObj != null &&
                            idObj != DBNull.Value &&
                            int.TryParse(idObj.ToString(), out int idVal) &&
                            idVal == selectedOrderId.Value
                            )
                        {
                            if (i >= 0 && i < rendelesekDataGrid.Rows.Count)
                            {
                                rendelesekDataGrid.ClearSelection();
                                rendelesekDataGrid.Rows[i].Selected = true;
                                rendelesekDataGrid.CurrentCell = rendelesekDataGrid.Rows[i].Cells[0];
                            }
                            break;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private void Rendelesek_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
                refreshTimer = null;
            }
        }

        private async void rendelesekDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = rendelesekDataGrid.Rows[e.RowIndex];

                object? idValue = null;
                if (rendelesekDataGrid.Columns.Contains("id"))
                    idValue = row.Cells["id"].Value;
                else if (rendelesekDataGrid.Columns.Contains("order_id"))
                    idValue = row.Cells["order_id"].Value;
                else
                    idValue = row.Cells[0].Value;

                if (idValue == null || idValue == DBNull.Value) return;

                if (!int.TryParse(idValue.ToString(), out int orderId)) return;

                var infoForm = new RendelesInfo();
                await infoForm.LoadOrderAsync(orderId);
                infoForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a rendelés megnyitásakor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
