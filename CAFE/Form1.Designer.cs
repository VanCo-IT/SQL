namespace CAFE
{
    partial class frmChaoMung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChaoMung));
            this.pnWelcom = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnWelcom
            // 
            this.pnWelcom.BackColor = System.Drawing.Color.White;
            this.pnWelcom.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnWelcom.BackgroundImage")));
            this.pnWelcom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnWelcom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnWelcom.Location = new System.Drawing.Point(0, 0);
            this.pnWelcom.Name = "pnWelcom";
            this.pnWelcom.Size = new System.Drawing.Size(884, 561);
            this.pnWelcom.TabIndex = 0;
            // 
            // frmChaoMung
            // 
            this.AccessibleName = "";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.pnWelcom);
            this.Name = "frmChaoMung";
            this.Text = "Chào mừng bạn đã quay lại";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnWelcom;
    }
}

