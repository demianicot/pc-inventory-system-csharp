using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace G3FinalProject
{
    partial class Form2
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
            this.btnReturn = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.Column0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Model = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CpuBtn = new System.Windows.Forms.Button();
            this.GpuBtn = new System.Windows.Forms.Button();
            this.RamBtn = new System.Windows.Forms.Button();
            this.lblPartData = new System.Windows.Forms.Label();
            this.MtbBtn = new System.Windows.Forms.Button();
            this.CablesBtn = new System.Windows.Forms.Button();
            this.OthersBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(1722, 564);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(206, 93);
            this.btnReturn.TabIndex = 2;
            this.btnReturn.Text = "Return To Parts Input";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column0,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Model,
            this.Column5,
            this.Column6});
            this.dataGridView.Location = new System.Drawing.Point(53, 101);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersWidth = 51;
            this.dataGridView.RowTemplate.Height = 25;
            this.dataGridView.Size = new System.Drawing.Size(1875, 414);
            this.dataGridView.TabIndex = 5;
            // 
            // Column0
            // 
            this.Column0.HeaderText = "Type of Part";
            this.Column0.MinimumWidth = 6;
            this.Column0.Name = "Column0";
            this.Column0.Width = 125;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Vendor";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 200;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Price";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Make";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 200;
            // 
            // Model
            // 
            this.Model.HeaderText = "Model";
            this.Model.MinimumWidth = 6;
            this.Model.Name = "Model";
            this.Model.Width = 200;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Comments";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 300;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Specific Part Information";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 500;
            // 
            // CpuBtn
            // 
            this.CpuBtn.Font = new System.Drawing.Font("Lucida Fax", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CpuBtn.Location = new System.Drawing.Point(335, 554);
            this.CpuBtn.Name = "CpuBtn";
            this.CpuBtn.Size = new System.Drawing.Size(160, 29);
            this.CpuBtn.TabIndex = 6;
            this.CpuBtn.Text = "CPU";
            this.CpuBtn.UseVisualStyleBackColor = true;
            this.CpuBtn.Click += new System.EventHandler(this.CpuBtn_Click);
            // 
            // GpuBtn
            // 
            this.GpuBtn.Font = new System.Drawing.Font("Lucida Fax", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GpuBtn.Location = new System.Drawing.Point(554, 554);
            this.GpuBtn.Name = "GpuBtn";
            this.GpuBtn.Size = new System.Drawing.Size(160, 29);
            this.GpuBtn.TabIndex = 7;
            this.GpuBtn.Text = "GPU";
            this.GpuBtn.UseVisualStyleBackColor = true;
            this.GpuBtn.Click += new System.EventHandler(this.GpuBtn_Click);
            // 
            // RamBtn
            // 
            this.RamBtn.Font = new System.Drawing.Font("Lucida Fax", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RamBtn.Location = new System.Drawing.Point(773, 552);
            this.RamBtn.Name = "RamBtn";
            this.RamBtn.Size = new System.Drawing.Size(160, 29);
            this.RamBtn.TabIndex = 8;
            this.RamBtn.Text = "RAM";
            this.RamBtn.UseVisualStyleBackColor = true;
            this.RamBtn.Click += new System.EventHandler(this.RamBtn_Click);
            // 
            // lblPartData
            // 
            this.lblPartData.AutoSize = true;
            this.lblPartData.Font = new System.Drawing.Font("Lucida Fax", 15F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartData.Location = new System.Drawing.Point(711, 28);
            this.lblPartData.Name = "lblPartData";
            this.lblPartData.Size = new System.Drawing.Size(595, 28);
            this.lblPartData.TabIndex = 9;
            this.lblPartData.Text = "Click Buttons Below to Show Part Information ";
            // 
            // MtbBtn
            // 
            this.MtbBtn.Font = new System.Drawing.Font("Lucida Fax", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MtbBtn.Location = new System.Drawing.Point(992, 552);
            this.MtbBtn.Name = "MtbBtn";
            this.MtbBtn.Size = new System.Drawing.Size(160, 29);
            this.MtbBtn.TabIndex = 10;
            this.MtbBtn.Text = "Motherboard";
            this.MtbBtn.UseVisualStyleBackColor = true;
            this.MtbBtn.Click += new System.EventHandler(this.MtbBtn_Click);
            // 
            // CablesBtn
            // 
            this.CablesBtn.Font = new System.Drawing.Font("Lucida Fax", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CablesBtn.Location = new System.Drawing.Point(1214, 552);
            this.CablesBtn.Name = "CablesBtn";
            this.CablesBtn.Size = new System.Drawing.Size(160, 31);
            this.CablesBtn.TabIndex = 11;
            this.CablesBtn.Text = "Cables";
            this.CablesBtn.UseVisualStyleBackColor = true;
            this.CablesBtn.Click += new System.EventHandler(this.CablesBtn_Click);
            // 
            // OthersBtn
            // 
            this.OthersBtn.Font = new System.Drawing.Font("Lucida Fax", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OthersBtn.Location = new System.Drawing.Point(1430, 552);
            this.OthersBtn.Name = "OthersBtn";
            this.OthersBtn.Size = new System.Drawing.Size(160, 31);
            this.OthersBtn.TabIndex = 12;
            this.OthersBtn.Text = "Other";
            this.OthersBtn.UseVisualStyleBackColor = true;
            this.OthersBtn.Click += new System.EventHandler(this.OthersBtn_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1924, 753);
            this.Controls.Add(this.OthersBtn);
            this.Controls.Add(this.CablesBtn);
            this.Controls.Add(this.MtbBtn);
            this.Controls.Add(this.lblPartData);
            this.Controls.Add(this.RamBtn);
            this.Controls.Add(this.GpuBtn);
            this.Controls.Add(this.CpuBtn);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.btnReturn);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Button btnReturn;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn Column0;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Model;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private Button CpuBtn;
        private Button GpuBtn;
        private Button RamBtn;
        private Label lblPartData;
        private Button MtbBtn;
        private Button CablesBtn;
        private Button OthersBtn;
    }
}