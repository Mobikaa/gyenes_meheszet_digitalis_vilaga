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
    public partial class PolcTermekSzerkesztes : Form
    {
        private readonly int shelfId;
        private readonly int? editingProductId;
        private readonly int? initialQty;
        public event EventHandler? ProductAdded;

        public PolcTermekSzerkesztes(int shelfId)
        {
            this.shelfId = shelfId;
            InitializeComponent();

            this.Load += PolcTermekSzerkesztes_Load;
            mentesButton.Click += MentesButton_Click;
        }

        
        public PolcTermekSzerkesztes(int shelfId, int productId, int currentQty) : this(shelfId)
        {
            this.editingProductId = productId;
            this.initialQty = currentQty;
        }

        private async void PolcTermekSzerkesztes_Load(object? sender, EventArgs e)
        {
            try
            {
                if (editingProductId.HasValue)
                    cimLabel.Text = $"Polc #{shelfId} - Szerkesztés";
                else
                    cimLabel.Text = $"Polc #{shelfId} - Hozzáadás";

                var dt = await Database.GetDataTableAsync("SELECT id, name FROM products;");
                termekCombo.DisplayMember = "name";
                termekCombo.ValueMember = "id";
                termekCombo.DataSource = dt;

                if (editingProductId.HasValue)
                {
                    
                    termekCombo.Enabled = false;
                    termekCombo.SelectedValue = editingProductId.Value;

                    mennyisegNum.Value = initialQty.HasValue ? initialQty.Value : 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a termékek betöltésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void MentesButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (termekCombo.SelectedValue == null) { MessageBox.Show("Válassz terméket.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(termekCombo.SelectedValue.ToString(), out int productId)) { MessageBox.Show("Érvénytelen termék.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                var newQty = (int)mennyisegNum.Value;
                if (newQty < 0) { MessageBox.Show("A mennyiség nem lehet negatív.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                await using var conn = await Database.GetOpenConnectionAsync();
                await using var trans = await conn.BeginTransactionAsync();
                try
                {
                    if (editingProductId.HasValue)
                    {
                        
                        int current = initialQty ?? 0;
                        if (newQty == 0)
                        {
                            var confirm = MessageBox.Show("Biztosan mindent kiveszel a polcról?", "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (confirm != DialogResult.Yes)
                            {
                                await trans.RollbackAsync();
                                return;
                            }

                            const string deleteSql = "DELETE FROM shelves WHERE id = @id AND product_id = @product_id";
                            await using var deleteCmd = new NpgsqlCommand(deleteSql, conn, trans);
                            deleteCmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = shelfId });
                            deleteCmd.Parameters.Add(new NpgsqlParameter("product_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId });
                            await deleteCmd.ExecuteNonQueryAsync();

                           
                        }
                        else if (newQty > current)
                        {
                            int diff = newQty - current;

                            const string updateProd = "UPDATE products SET quantity = quantity + @add WHERE id = @id";
                            await using var updCmd = new NpgsqlCommand(updateProd, conn, trans);
                            updCmd.Parameters.Add(new NpgsqlParameter("add", NpgsqlTypes.NpgsqlDbType.Integer) { Value = diff });
                            updCmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId });
                            await updCmd.ExecuteNonQueryAsync();

                            const string updateShelf = "UPDATE shelves SET quantity = @q WHERE id = @id AND product_id = @product_id";
                            await using var usCmd = new NpgsqlCommand(updateShelf, conn, trans);
                            usCmd.Parameters.Add(new NpgsqlParameter("q", NpgsqlTypes.NpgsqlDbType.Integer) { Value = newQty });
                            usCmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = shelfId });
                            usCmd.Parameters.Add(new NpgsqlParameter("product_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId });
                            await usCmd.ExecuteNonQueryAsync();
                        }
                        else if (newQty < current)
                        {
                            int diff = current - newQty;

                            const string updateShelf = "UPDATE shelves SET quantity = @q WHERE id = @id AND product_id = @product_id";
                            await using var usCmd = new NpgsqlCommand(updateShelf, conn, trans);
                            usCmd.Parameters.Add(new NpgsqlParameter("q", NpgsqlTypes.NpgsqlDbType.Integer) { Value = newQty });
                            usCmd.Parameters.Add(new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = shelfId });
                            usCmd.Parameters.Add(new NpgsqlParameter("product_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId });
                            await usCmd.ExecuteNonQueryAsync();
                        }
                    }
                    else
                    {
                        var addQty = (int)mennyisegNum.Value;
                        if (addQty <= 0) { MessageBox.Show("A mennyiség nagyobb kell legyen nullánál.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning); await trans.RollbackAsync(); return; }

                        const string upsertShelfSql = @"INSERT INTO shelves (id, product_id, quantity)
                            VALUES (@id, @product_id, @quantity)
                            ON CONFLICT (id, product_id) DO UPDATE SET quantity = shelves.quantity + EXCLUDED.quantity;";

                        var parameters = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = shelfId },
                            new NpgsqlParameter("product_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId },
                            new NpgsqlParameter("quantity", NpgsqlTypes.NpgsqlDbType.Integer) { Value = addQty }
                        };

                        await using var upsertCmd = new NpgsqlCommand(upsertShelfSql, conn, trans);
                        upsertCmd.Parameters.AddRange(parameters);
                        await upsertCmd.ExecuteNonQueryAsync();

                        const string updateProductSql = "UPDATE products SET quantity = quantity + @add WHERE id = @id";
                        var prodParams = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("add", NpgsqlTypes.NpgsqlDbType.Integer) { Value = addQty },
                            new NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = productId }
                        };

                        await using var updateCmd = new NpgsqlCommand(updateProductSql, conn, trans);
                        updateCmd.Parameters.AddRange(prodParams);
                        await updateCmd.ExecuteNonQueryAsync();
                    }

                    await trans.CommitAsync();
                }
                catch
                {
                    await trans.RollbackAsync();
                    throw;
                }
                finally
                {
                    await conn.CloseAsync();
                }

                MessageBox.Show("Változtatások mentve.", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ProductAdded?.Invoke(this, EventArgs.Empty);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba mentéskor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void visszaButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
