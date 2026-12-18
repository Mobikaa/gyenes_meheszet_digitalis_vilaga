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
    public partial class RendelesInfo : Form
    {
        private int? currentOrderId;

        public RendelesInfo()
        {
            InitializeComponent();
        }

        public async Task LoadOrderAsync(int orderId)
        {
            try
            {
                currentOrderId = orderId;

                
                const string itemsSql = @"SELECT o.id AS order_id,
       o.email,
       o.total,
       oi.product_id,
       oi.quantity AS darab,
       p.name AS termek_nev,
       p.weight AS suly,
       osa.full_name AS ship_full_name,
       osa.phone_number AS ship_phone,
       osa.country AS ship_country,
       osa.postal_code AS ship_postal_code,
       osa.city AS ship_city,
       osa.street AS ship_street,
       osa.house_number AS ship_house_number,
       osa.floor_door AS ship_floor_door,
       osb.same_as_shipping,
       osb.full_name AS bill_full_name,
       osb.country AS bill_country,
       osb.postal_code AS bill_postal_code,
       osb.city AS bill_city,
       osb.street AS bill_street,
       osb.house_number AS bill_house_number
       FROM orders o
       JOIN order_items oi ON oi.order_id = o.id
       LEFT JOIN products p ON p.id = oi.product_id
       JOIN order_shipping_address osa ON osa.order_id = o.id
       JOIN order_billing_address osb ON osb.order_id = osa.order_id
       WHERE o.id = @id
       ORDER BY o.order_date DESC, o.id, oi.product_id";

                var itemsParams = new NpgsqlParameter[] { new NpgsqlParameter("id", orderId) };
                var itemsDt = await Database.GetDataTableAsync(itemsSql, itemsParams);

                
                if (itemsDt.Rows.Count > 0)
                {
                    var r = itemsDt.Rows[0];

                    
                    nevLabel.Text = r.Table.Columns.Contains("ship_full_name") ? r["ship_full_name"]?.ToString() ?? string.Empty : string.Empty;
                    emailLabel.Text = r.Table.Columns.Contains("email") ? r["email"]?.ToString() ?? string.Empty : string.Empty;
                    telefonszamLabel.Text = r.Table.Columns.Contains("ship_phone") ? r["ship_phone"]?.ToString() ?? string.Empty : string.Empty;
                    orszagLabel.Text = r.Table.Columns.Contains("ship_country") ? r["ship_country"]?.ToString() ?? string.Empty : string.Empty;
                    telepulesLabel.Text = r.Table.Columns.Contains("ship_city") ? r["ship_city"]?.ToString() ?? string.Empty : string.Empty;

                    
                    if (r.Table.Columns.Contains("total") && r["total"] != DBNull.Value)
                    {
                        try
                        {
                            var total = Convert.ToDecimal(r["total"]);
                            szamlaTeljesArLabel.Text = $"Összeg: {total:N2} Ft";
                        }
                        catch
                        {
                            szamlaTeljesArLabel.Text = $"Összeg: {r["total"]}";
                        }
                    }

                    bool sameAsShipping = false;
                    if (r.Table.Columns.Contains("same_as_shipping") && r["same_as_shipping"] != DBNull.Value)
                    {
                        var val = r["same_as_shipping"];
                        if (val is bool b) sameAsShipping = b;
                        else
                        {
                            var s = val.ToString();
                            if (!string.IsNullOrEmpty(s))
                            {
                                if (s == "t" || s == "1") sameAsShipping = true;
                                else if (s == "f" || s == "0") sameAsShipping = false;
                                else bool.TryParse(s, out sameAsShipping);
                            }
                        }
                    }

                    if (sameAsShipping)
                    {
                        szamlaNevLabel.Text = r.Table.Columns.Contains("ship_full_name") ? r["ship_full_name"]?.ToString() ?? string.Empty : (r.Table.Columns.Contains("bill_full_name") ? r["bill_full_name"]?.ToString() ?? string.Empty : string.Empty);
                        szamlaOrszagLabel.Text = r.Table.Columns.Contains("ship_country") ? r["ship_country"]?.ToString() ?? string.Empty : (r.Table.Columns.Contains("bill_country") ? r["bill_country"]?.ToString() ?? string.Empty : string.Empty);
                        szamlaTelepulesLabel.Text = r.Table.Columns.Contains("ship_city") ? r["ship_city"]?.ToString() ?? string.Empty : (r.Table.Columns.Contains("bill_city") ? r["bill_city"]?.ToString() ?? string.Empty : string.Empty);
                        szamlaCimLabel.Text = BuildAddressFromPrefixed(r, "ship_");
                        cimLabel.Text = BuildAddressFromPrefixed(r, "ship_");

                    }
                    else
                    {
                        szamlaNevLabel.Text = r.Table.Columns.Contains("bill_full_name") ? r["bill_full_name"]?.ToString() ?? string.Empty : string.Empty;
                        szamlaOrszagLabel.Text = r.Table.Columns.Contains("bill_country") ? r["bill_country"]?.ToString() ?? string.Empty : string.Empty;
                        szamlaTelepulesLabel.Text = r.Table.Columns.Contains("bill_city") ? r["bill_city"]?.ToString() ?? string.Empty : string.Empty;
                        szamlaCimLabel.Text = BuildAddressFromPrefixed(r, "bill_");
                        cimLabel.Text = BuildAddressFromPrefixed(r, "ship_");
                    }
                }

                var productsDt = new DataTable();
                productsDt.Columns.Add("Termék", typeof(string));
                productsDt.Columns.Add("Darab", typeof(int));

                var grouped = itemsDt.AsEnumerable()
                    .GroupBy(r => r.Table.Columns.Contains("termek_nev") ? r.Field<string>("termek_nev") ?? string.Empty : string.Empty)
                    .Select(g => new
                    {
                        Name = g.Key,
                        Quantity = g.Sum(x => x.Table.Columns.Contains("darab") && x["darab"] != DBNull.Value ? Convert.ToInt32(x["darab"]) : 0),
                        WeightSum = g.Sum(x =>
                        {
                            if (x.Table.Columns.Contains("suly") && x["suly"] != DBNull.Value && x.Table.Columns.Contains("darab") && x["darab"] != DBNull.Value)
                            {
                                try
                                {
                                    var s = Convert.ToDecimal(x["suly"]);
                                    var q = Convert.ToInt32(x["darab"]);
                                    return s * q;
                                }
                                catch
                                {
                                    return 0m;
                                }
                            }
                            return 0m;
                        })
                    });

                var totalWeight = grouped.Sum(x => x.WeightSum);

                foreach (var p in grouped)
                {
                    productsDt.Rows.Add(p.Name, p.Quantity);
                }

                termekekDataGrid.DataSource = productsDt;
                
                UIHelpers.LocalizeColumnHeaders(termekekDataGrid);

                szamlaTeljesSulyLabel.Text = $"Össz súly: {totalWeight:N2} kg";

                
                keszButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a rendelés betöltésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildAddressFromPrefixed(DataRow r, string prefix)
        {
            string? street = null;
            string? house = null;
            string? floorDoor = null;

            if (r.Table.Columns.Contains(prefix + "street"))
                street = r[prefix + "street"]?.ToString();
            if (r.Table.Columns.Contains(prefix + "house_number"))
                house = r[prefix + "house_number"]?.ToString();
            if (r.Table.Columns.Contains(prefix + "floor_door"))
                floorDoor = r[prefix + "floor_door"]?.ToString();

            if (!string.IsNullOrWhiteSpace(street) || !string.IsNullOrWhiteSpace(house))
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(street)) parts.Add(street!.Trim());
                if (!string.IsNullOrWhiteSpace(house)) parts.Add(house!.Trim());

                var address = string.Join(" ", parts).Trim();

                if (!string.IsNullOrWhiteSpace(floorDoor))
                {
                    address += ", " + floorDoor.Trim();
                }

                return address;
            }

            return string.Empty;
        }

        private async void visszaButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Raktar raktar = new Raktar();
            raktar.Show();
        }

        private async void keszButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!currentOrderId.HasValue) return;

                const string updateSql = "UPDATE orders SET status = @status::order_status WHERE id = @id";
                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("status", "Feldolgozva"),
                    new NpgsqlParameter("id", currentOrderId.Value)
                };

                var affected = await Database.ExecuteNonQueryAsync(updateSql, parameters);

                if (affected > 0)
                {
                    MessageBox.Show("A rendelés státusza frissítve: Feldolgozva", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    await LoadOrderAsync(currentOrderId.Value);
                    keszButton.Enabled = false;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("A rendelés státuszának frissítése sikertelen.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a státusz frissítésekor: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
