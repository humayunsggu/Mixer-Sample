using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exCB
{
    public partial class PopupForm : Form
    {
        public PopupForm()
        {
            InitializeComponent();
        }
        public string scenename = "";
        private void submit_Click(object sender, EventArgs e)
        {
            if (this.txtBoxsceneName.Text == "")
                MessageBox.Show("Blank Scene Name Not Allowed");
            else { 
                scenename = this.txtBoxsceneName.Text;
                this.Close();
                this.Dispose();
            }
        }

        private void PopupForm_Load(object sender, EventArgs e)
        {
            txtBoxsceneName.Select();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (this.txtBoxsceneName.Text == "")
                scenename = "No Name";
            else { scenename = this.txtBoxsceneName.Text; }
            this.Close();
            this.Dispose();
        }
    }
}
