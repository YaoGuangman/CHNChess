using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CHNChess
{
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
        }

        int count = 3;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (count > 0)
            {
                count -= 1;
            }
            else
            {
                this.Close();
            }
        }
    }
}
