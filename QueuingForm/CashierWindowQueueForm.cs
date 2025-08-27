using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace QueuingForm
{
    public partial class CashierWindowQueueForm : Form
    {
        private Timer timer;
        private NowServingForm nowServingForm;

        public CashierWindowQueueForm()
        {
            InitializeComponent();
            nowServingForm = new NowServingForm();
            nowServingForm.Show();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (CashierClass.CashierQueue.Count > 0)  
            {
                string nextNumber = CashierClass.CashierQueue.Peek();

                if (CashierClass.CashierQueue.Contains(nextNumber))
                {
                    string nowServing = CashierClass.CashierQueue.Dequeue();
                    nowServingForm.UpdateNowServing(nowServing);
                    DisplayCashierQueue(CashierClass.CashierQueue);
                }
            }
            else
            {
                MessageBox.Show("Queue is empty!");
            }
        }

        public void DisplayCashierQueue(IEnumerable CashierList)
        {
            ListCashierQueue.Items.Clear();
            foreach (Object obj in CashierList)
            {
                ListCashierQueue.Items.Add(obj.ToString());
            }
        }

        private void CashierWindowQueueForm_Load(object sender, EventArgs e)
        {
            timer = new Timer();
            timer.Interval = 1000; // 1 second (1000 ms)
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }
    }
}
