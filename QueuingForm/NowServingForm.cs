using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueuingForm
{
    public partial class NowServingForm : Form
    {
        public NowServingForm()
        {
            InitializeComponent();
        }

        public void UpdateNowServing(string number)
        {
            LblNowServing.Text = number;
        }
    }
}
