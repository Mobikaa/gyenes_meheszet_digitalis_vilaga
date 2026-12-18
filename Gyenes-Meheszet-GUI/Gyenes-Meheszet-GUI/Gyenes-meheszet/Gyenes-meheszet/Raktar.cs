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
    public partial class Raktar : Form
    {
        public Raktar()
        {
            InitializeComponent();

            polc1Button.Click += (s, e) => OpenPolc(1);
            polc2Button.Click += (s, e) => OpenPolc(2);
            polc3Button.Click += (s, e) => OpenPolc(3);
        }

        private void OpenPolc(int shelfId)
        {
            var polc = new Polc(shelfId);
            polc.Show();
        }

        private void visszaButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
