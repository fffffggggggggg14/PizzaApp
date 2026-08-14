using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaApp
{
    public partial class MainAppPizza : Form
    {
        public MainAppPizza()
        {
            InitializeComponent();
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            Form frm = new MakePizza();
            frm.ShowDialog();
        }

        private void BbuttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


