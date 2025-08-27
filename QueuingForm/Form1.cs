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
    public partial class Form1 : Form
    {
        private CashierClass cashier;
        public Form1()
        {
            InitializeComponent();
            cashier = new CashierClass();
        }

        private void BtnCashier_Click(object sender, EventArgs e)
        {
            LblQueue.Text = cashier.CashierGenerateNumber("P - ");
            CashierClass.getNumberInQueue = LblQueue.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);
        }
    }
}
