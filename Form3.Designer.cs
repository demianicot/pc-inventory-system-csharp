namespace G3FinalProject
{
    partial class Form3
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtVndName = new System.Windows.Forms.TextBox();
            this.txtVndAddress = new System.Windows.Forms.TextBox();
            this.txtTeleNum = new System.Windows.Forms.TextBox();
            this.txtEmailAdd = new System.Windows.Forms.TextBox();
            this.vndrSbmBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 25.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(276, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add a Vendor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(233, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(233, 184);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Address";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(233, 254);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(185, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "Telephone Number";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(233, 320);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 22);
            this.label5.TabIndex = 4;
            this.label5.Text = "Email Address";
            // 
            // txtVndName
            // 
            this.txtVndName.Location = new System.Drawing.Point(467, 119);
            this.txtVndName.Name = "txtVndName";
            this.txtVndName.Size = new System.Drawing.Size(100, 22);
            this.txtVndName.TabIndex = 5;
            this.txtVndName.TextChanged += new System.EventHandler(this.txtVndName_TextChanged);
            // 
            // txtVndAddress
            // 
            this.txtVndAddress.Location = new System.Drawing.Point(467, 184);
            this.txtVndAddress.Name = "txtVndAddress";
            this.txtVndAddress.Size = new System.Drawing.Size(100, 22);
            this.txtVndAddress.TabIndex = 6;
            // 
            // txtTeleNum
            // 
            this.txtTeleNum.Location = new System.Drawing.Point(467, 254);
            this.txtTeleNum.Name = "txtTeleNum";
            this.txtTeleNum.Size = new System.Drawing.Size(100, 22);
            this.txtTeleNum.TabIndex = 7;
            // 
            // txtEmailAdd
            // 
            this.txtEmailAdd.Location = new System.Drawing.Point(467, 320);
            this.txtEmailAdd.Name = "txtEmailAdd";
            this.txtEmailAdd.Size = new System.Drawing.Size(100, 22);
            this.txtEmailAdd.TabIndex = 8;
            // 
            // vndrSbmBtn
            // 
            this.vndrSbmBtn.Font = new System.Drawing.Font("Rockwell", 10F, System.Drawing.FontStyle.Bold);
            this.vndrSbmBtn.Location = new System.Drawing.Point(362, 386);
            this.vndrSbmBtn.Name = "vndrSbmBtn";
            this.vndrSbmBtn.Size = new System.Drawing.Size(89, 37);
            this.vndrSbmBtn.TabIndex = 9;
            this.vndrSbmBtn.Text = "Submit";
            this.vndrSbmBtn.UseVisualStyleBackColor = true;
            this.vndrSbmBtn.Click += new System.EventHandler(this.vndrSbmBtn_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.vndrSbmBtn);
            this.Controls.Add(this.txtEmailAdd);
            this.Controls.Add(this.txtTeleNum);
            this.Controls.Add(this.txtVndAddress);
            this.Controls.Add(this.txtVndName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVndName;
        private System.Windows.Forms.TextBox txtVndAddress;
        private System.Windows.Forms.TextBox txtTeleNum;
        private System.Windows.Forms.TextBox txtEmailAdd;
        private System.Windows.Forms.Button vndrSbmBtn;
    }
}