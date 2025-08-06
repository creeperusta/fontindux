namespace fontindux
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
            this.Hellofontcountry = new System.Windows.Forms.FontDialog();
            this.Hellotxt = new System.Windows.Forms.Label();
            this.Hİ = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Hellotxt
            // 
            this.Hellotxt.AutoSize = true;
            this.Hellotxt.Font = new System.Drawing.Font("Old English Text MT", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hellotxt.Location = new System.Drawing.Point(299, 131);
            this.Hellotxt.Name = "Hellotxt";
            this.Hellotxt.Size = new System.Drawing.Size(216, 57);
            this.Hellotxt.TabIndex = 0;
            this.Hellotxt.Text = "HELLO";
            // 
            // Hİ
            // 
            this.Hİ.Font = new System.Drawing.Font("Lucida Fax", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hİ.Location = new System.Drawing.Point(309, 207);
            this.Hİ.Name = "Hİ";
            this.Hİ.Size = new System.Drawing.Size(180, 49);
            this.Hİ.TabIndex = 1;
            this.Hİ.Text = "Hİ";
            this.Hİ.UseVisualStyleBackColor = true;
            this.Hİ.Click += new System.EventHandler(this.Hİ_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Hİ);
            this.Controls.Add(this.Hellotxt);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FontDialog Hellofontcountry;
        private System.Windows.Forms.Label Hellotxt;
        private System.Windows.Forms.Button Hİ;
    }
}

