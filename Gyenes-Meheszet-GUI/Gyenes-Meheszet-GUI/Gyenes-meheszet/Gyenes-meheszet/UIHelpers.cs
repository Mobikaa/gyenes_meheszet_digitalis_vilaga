using System.Collections.Generic;
using System.Windows.Forms;

namespace Gyenes_meheszet
{
    public static class UIHelpers
    {
        private static readonly Dictionary<string, string> ColumnTranslations = new()
        {
            { "id", "ID" },
            { "user_id", "Felhasználó" },
            { "order_id", "Rendelés ID" },
            { "product_id", "Termék ID" },
            { "name", "Név" },
            { "termek_nev", "Termék" },
            { "quantity", "Mennyiség" },
            { "darab", "Darab" },
            { "price", "Ár" },
            { "total", "Összeg" },
            { "weight", "Súly (kg)" },
            { "suly", "Súly (kg)" },
            { "description", "Leírás" },
            { "picture", "Kép" },
            { "min_stock", "Min. készlet" },
            { "email", "Email" },
            { "status", "Státusz" },
            { "order_date", "Rendelés dátuma" },
            { "ship_full_name", "Száll. név" },
            { "ship_phone", "Telefonszám" },
            { "ship_country", "Ország" },
            { "ship_city", "Település" },
            { "bill_full_name", "Számla név" },
            { "product_name", "Termék" }
        };

        public static void LocalizeColumnHeaders(DataGridView grid)
        {
            if (grid == null) return;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                var key = col.Name;
                if (string.IsNullOrWhiteSpace(key)) key = col.DataPropertyName;
                if (string.IsNullOrWhiteSpace(key)) continue;
                if (ColumnTranslations.TryGetValue(key, out var text))
                {
                    col.HeaderText = text;
                }
            }
        }
    }
}
