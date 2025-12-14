namespace ZodiacSignApp
{
    partial class ZodiacFactsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblZodiacSign;
        private System.Windows.Forms.TextBox txtFact;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblZodiacSign = new System.Windows.Forms.Label();
            this.txtFact = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblZodiacSign
            // 
            this.lblZodiacSign.AutoSize = true;
            this.lblZodiacSign.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblZodiacSign.Location = new System.Drawing.Point(20, 20);
            this.lblZodiacSign.Name = "lblZodiacSign";
            this.lblZodiacSign.Size = new System.Drawing.Size(120, 17);
            this.lblZodiacSign.TabIndex = 0;
            this.lblZodiacSign.Text = "Знак зодиака: ";
            // 
            // txtFact
            // 
            this.txtFact.Location = new System.Drawing.Point(20, 50);
            this.txtFact.Multiline = true;
            this.txtFact.Name = "txtFact";
            this.txtFact.ReadOnly = true;
            this.txtFact.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFact.Size = new System.Drawing.Size(360, 180);
            this.txtFact.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(160, 240);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ZodiacFactsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 280);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtFact);
            this.Controls.Add(this.lblZodiacSign);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ZodiacFactsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}