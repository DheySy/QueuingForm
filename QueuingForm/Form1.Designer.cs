namespace QueuingForm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BtnCashier = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LblQueue = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BtnCashier
            // 
            this.BtnCashier.Font = new System.Drawing.Font("Lucida Bright", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCashier.Location = new System.Drawing.Point(60, 58);
            this.BtnCashier.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.BtnCashier.Name = "BtnCashier";
            this.BtnCashier.Size = new System.Drawing.Size(315, 244);
            this.BtnCashier.TabIndex = 0;
            this.BtnCashier.Text = "Cashier";
            this.BtnCashier.UseVisualStyleBackColor = true;
            this.BtnCashier.Click += new System.EventHandler(this.BtnCashier_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(55, 315);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "*Click to get a number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Bright", 22.2F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(577, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(345, 42);
            this.label2.TabIndex = 2;
            this.label2.Text = "Position in Queue";
            // 
            // LblQueue
            // 
            this.LblQueue.Font = new System.Drawing.Font("Lucida Bright", 72F, System.Drawing.FontStyle.Bold);
            this.LblQueue.ForeColor = System.Drawing.Color.Coral;
            this.LblQueue.Location = new System.Drawing.Point(383, 100);
            this.LblQueue.Name = "LblQueue";
            this.LblQueue.Size = new System.Drawing.Size(716, 202);
            this.LblQueue.TabIndex = 3;
            this.LblQueue.Text = "P - 10000";
            this.LblQueue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1117, 423);
            this.Controls.Add(this.LblQueue);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnCashier);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnCashier;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblQueue;
    }
}

