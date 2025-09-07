namespace TEST_ADD_MXM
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
            this.add_mxm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // add_mxm
            // 
            this.add_mxm.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_mxm.Location = new System.Drawing.Point(209, 154);
            this.add_mxm.Name = "add_mxm";
            this.add_mxm.Size = new System.Drawing.Size(351, 129);
            this.add_mxm.TabIndex = 0;
            this.add_mxm.Text = "ADD MXM";
            this.add_mxm.UseVisualStyleBackColor = true;
            this.add_mxm.Click += new System.EventHandler(this.add_mxm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.add_mxm);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button add_mxm;
    }
}

