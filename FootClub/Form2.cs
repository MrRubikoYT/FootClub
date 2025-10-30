using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FootClub
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void напиткиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 form1 = new Form3();
            form1.Show();
        }
    }
}
