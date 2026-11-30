using System;
using System.Windows.Forms;
using System.Drawing;
namespace G3FinalProject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbPart = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtVendor = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSocketType = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtMake = new System.Windows.Forms.TextBox();
            this.txtMemory = new System.Windows.Forms.TextBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.txtSpeed = new System.Windows.Forms.TextBox();
            this.txtFormFactor = new System.Windows.Forms.TextBox();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.txtTypeCable = new System.Windows.Forms.TextBox();
            this.txtTypeOther = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.txtClockSpeed = new System.Windows.Forms.TextBox();
            this.txtCoreCount = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtConnectorType = new System.Windows.Forms.TextBox();
            this.txtSocketTypeMB = new System.Windows.Forms.TextBox();
            this.txtComments = new System.Windows.Forms.RichTextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.vndrAddBtn = new System.Windows.Forms.Button();
            this.vndrCmbBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // cmbPart
            // 
            this.cmbPart.FormattingEnabled = true;
            this.cmbPart.Items.AddRange(new object[] {
            "CPU",
            "GPU",
            "RAM",
            "Motherboard",
            "Cables",
            "Other"});
            this.cmbPart.Location = new System.Drawing.Point(69, 130);
            this.cmbPart.Name = "cmbPart";
            this.cmbPart.Size = new System.Drawing.Size(138, 24);
            this.cmbPart.TabIndex = 0;
            this.cmbPart.SelectedIndexChanged += new System.EventHandler(this.cmbPart_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Trebuchet MS", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label1.ForeColor = System.Drawing.SystemColors.Desktop;
            this.label1.Location = new System.Drawing.Point(50, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(472, 38);
            this.label1.TabIndex = 1;
            this.label1.Text = "COMP 350: Final Project - Parts";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label2.Location = new System.Drawing.Point(45, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(274, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "1. Choose which part to input";
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(952, 583);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(258, 81);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnDisplay
            // 
            this.btnDisplay.Location = new System.Drawing.Point(1239, 583);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(245, 81);
            this.btnDisplay.TabIndex = 4;
            this.btnDisplay.Text = "Display Data";
            this.btnDisplay.UseVisualStyleBackColor = true;
            this.btnDisplay.Click += new System.EventHandler(this.btnDisplay_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label3.Location = new System.Drawing.Point(45, 190);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(327, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "2. Enter general info about the part";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(71, 224);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(263, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Vendor (Choose from list or add a new one)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(69, 283);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 16);
            this.label6.TabIndex = 8;
            this.label6.Text = "Price";
            // 
            // txtVendor
            // 
            this.txtVendor.Location = new System.Drawing.Point(93, 612);
            this.txtVendor.Name = "txtVendor";
            this.txtVendor.Size = new System.Drawing.Size(114, 22);
            this.txtVendor.TabIndex = 100;
            this.txtVendor.Visible = false;
            this.txtVendor.TextChanged += new System.EventHandler(this.txtVendor_TextChanged);
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(69, 303);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(114, 22);
            this.txtPrice.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label7.Location = new System.Drawing.Point(393, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(325, 25);
            this.label7.TabIndex = 12;
            this.label7.Text = "3. Enter specific info about the part";
            // 
            // txtSocketType
            // 
            this.txtSocketType.Location = new System.Drawing.Point(399, 188);
            this.txtSocketType.Name = "txtSocketType";
            this.txtSocketType.Size = new System.Drawing.Size(114, 22);
            this.txtSocketType.TabIndex = 22;
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(71, 422);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(114, 22);
            this.txtModel.TabIndex = 21;
            // 
            // txtMake
            // 
            this.txtMake.Location = new System.Drawing.Point(71, 363);
            this.txtMake.Name = "txtMake";
            this.txtMake.Size = new System.Drawing.Size(114, 22);
            this.txtMake.TabIndex = 20;
            // 
            // txtMemory
            // 
            this.txtMemory.Location = new System.Drawing.Point(615, 188);
            this.txtMemory.Name = "txtMemory";
            this.txtMemory.Size = new System.Drawing.Size(114, 22);
            this.txtMemory.TabIndex = 25;
            // 
            // txtCapacity
            // 
            this.txtCapacity.Location = new System.Drawing.Point(834, 244);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(114, 22);
            this.txtCapacity.TabIndex = 27;
            // 
            // txtSpeed
            // 
            this.txtSpeed.Location = new System.Drawing.Point(834, 188);
            this.txtSpeed.Name = "txtSpeed";
            this.txtSpeed.Size = new System.Drawing.Size(114, 22);
            this.txtSpeed.TabIndex = 26;
            // 
            // txtFormFactor
            // 
            this.txtFormFactor.Location = new System.Drawing.Point(395, 485);
            this.txtFormFactor.Name = "txtFormFactor";
            this.txtFormFactor.Size = new System.Drawing.Size(114, 22);
            this.txtFormFactor.TabIndex = 31;
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(615, 485);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(114, 22);
            this.txtLength.TabIndex = 33;
            // 
            // txtTypeCable
            // 
            this.txtTypeCable.Location = new System.Drawing.Point(615, 429);
            this.txtTypeCable.Name = "txtTypeCable";
            this.txtTypeCable.Size = new System.Drawing.Size(114, 22);
            this.txtTypeCable.TabIndex = 32;
            // 
            // txtTypeOther
            // 
            this.txtTypeOther.Location = new System.Drawing.Point(838, 429);
            this.txtTypeOther.Name = "txtTypeOther";
            this.txtTypeOther.Size = new System.Drawing.Size(114, 22);
            this.txtTypeOther.TabIndex = 35;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(71, 343);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 16);
            this.label14.TabIndex = 38;
            this.label14.Text = "Make";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(71, 403);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(45, 16);
            this.label15.TabIndex = 39;
            this.label15.Text = "Model";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(615, 169);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(99, 16);
            this.label16.TabIndex = 40;
            this.label16.Text = "Memory (in GB)";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(399, 169);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(84, 16);
            this.label19.TabIndex = 43;
            this.label19.Text = "Socket Type";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(834, 169);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(86, 16);
            this.label20.TabIndex = 44;
            this.label20.Text = "Speed (MHz)";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(834, 225);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(103, 16);
            this.label21.TabIndex = 45;
            this.label21.Text = "Capacity (in GB)";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(397, 410);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(84, 16);
            this.label23.TabIndex = 46;
            this.label23.Text = "Socket Type";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(395, 466);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(79, 16);
            this.label24.TabIndex = 48;
            this.label24.Text = "Form Factor";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(615, 410);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(92, 16);
            this.label25.TabIndex = 49;
            this.label25.Text = "Type of Cable";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(615, 466);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(112, 16);
            this.label26.TabIndex = 50;
            this.label26.Text = "Length (in Meters)";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(834, 410);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(80, 16);
            this.label27.TabIndex = 51;
            this.label27.Text = "Type of Part";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(1098, 139);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(71, 16);
            this.label31.TabIndex = 55;
            this.label31.Text = "Comments";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label8.Location = new System.Drawing.Point(398, 139);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 23);
            this.label8.TabIndex = 57;
            this.label8.Text = "CPU";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label9.Location = new System.Drawing.Point(618, 137);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 23);
            this.label9.TabIndex = 58;
            this.label9.Text = "GPU";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label10.Location = new System.Drawing.Point(838, 139);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(49, 23);
            this.label10.TabIndex = 59;
            this.label10.Text = "RAM";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label11.Location = new System.Drawing.Point(398, 379);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(117, 23);
            this.label11.TabIndex = 60;
            this.label11.Text = "Motherboard";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label12.Location = new System.Drawing.Point(615, 377);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 23);
            this.label12.TabIndex = 61;
            this.label12.Text = "Cables";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label13.Location = new System.Drawing.Point(834, 377);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(56, 23);
            this.label13.TabIndex = 62;
            this.label13.Text = "Other";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(399, 225);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 66;
            this.label4.Text = "Core Count";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(399, 284);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(122, 16);
            this.label29.TabIndex = 65;
            this.label29.Text = "Clock Speed (GHz)";
            // 
            // txtClockSpeed
            // 
            this.txtClockSpeed.Location = new System.Drawing.Point(399, 303);
            this.txtClockSpeed.Name = "txtClockSpeed";
            this.txtClockSpeed.Size = new System.Drawing.Size(114, 22);
            this.txtClockSpeed.TabIndex = 64;
            // 
            // txtCoreCount
            // 
            this.txtCoreCount.Location = new System.Drawing.Point(399, 244);
            this.txtCoreCount.Name = "txtCoreCount";
            this.txtCoreCount.Size = new System.Drawing.Size(114, 22);
            this.txtCoreCount.TabIndex = 63;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(615, 524);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(103, 16);
            this.label17.TabIndex = 68;
            this.label17.Text = "Connector Type";
            // 
            // txtConnectorType
            // 
            this.txtConnectorType.Location = new System.Drawing.Point(615, 543);
            this.txtConnectorType.Name = "txtConnectorType";
            this.txtConnectorType.Size = new System.Drawing.Size(114, 22);
            this.txtConnectorType.TabIndex = 67;
            // 
            // txtSocketTypeMB
            // 
            this.txtSocketTypeMB.Location = new System.Drawing.Point(399, 429);
            this.txtSocketTypeMB.Name = "txtSocketTypeMB";
            this.txtSocketTypeMB.Size = new System.Drawing.Size(114, 22);
            this.txtSocketTypeMB.TabIndex = 69;
            // 
            // txtComments
            // 
            this.txtComments.Location = new System.Drawing.Point(1098, 165);
            this.txtComments.Name = "txtComments";
            this.txtComments.Size = new System.Drawing.Size(356, 178);
            this.txtComments.TabIndex = 70;
            this.txtComments.Text = "";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label18.Location = new System.Drawing.Point(1098, 100);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(272, 25);
            this.label18.TabIndex = 71;
            this.label18.Text = "4. Enter additional comments";
            // 
            // vndrAddBtn
            // 
            this.vndrAddBtn.Location = new System.Drawing.Point(211, 243);
            this.vndrAddBtn.Name = "vndrAddBtn";
            this.vndrAddBtn.Size = new System.Drawing.Size(75, 23);
            this.vndrAddBtn.TabIndex = 72;
            this.vndrAddBtn.Text = "+ ADD";
            this.vndrAddBtn.UseVisualStyleBackColor = true;
            this.vndrAddBtn.Click += new System.EventHandler(this.vndrAddBtn_Click);
            // 
            // vndrCmbBox
            // 
            this.vndrCmbBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.vndrCmbBox.FormattingEnabled = true;
            this.vndrCmbBox.Location = new System.Drawing.Point(74, 244);
            this.vndrCmbBox.Name = "vndrCmbBox";
            this.vndrCmbBox.Size = new System.Drawing.Size(121, 24);
            this.vndrCmbBox.TabIndex = 10;
            this.vndrCmbBox.SelectedIndexChanged += new System.EventHandler(this.vndrCmbBox_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1525, 729);
            this.Controls.Add(this.vndrCmbBox);
            this.Controls.Add(this.vndrAddBtn);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txtComments);
            this.Controls.Add(this.txtSocketTypeMB);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtConnectorType);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.txtClockSpeed);
            this.Controls.Add(this.txtCoreCount);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtTypeOther);
            this.Controls.Add(this.txtLength);
            this.Controls.Add(this.txtTypeCable);
            this.Controls.Add(this.txtFormFactor);
            this.Controls.Add(this.txtCapacity);
            this.Controls.Add(this.txtSpeed);
            this.Controls.Add(this.txtMemory);
            this.Controls.Add(this.txtSocketType);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.txtMake);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtVendor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnDisplay);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbPart);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ComboBox cmbPart;
        private Label label1;
        private Label label2;
        private Button btnSubmit;
        private Button btnDisplay;
        private Label label3;
        private Label label5;
        private Label label6;
        private TextBox txtVendor;
        private TextBox txtPrice;
        private Label label7;
        private TextBox txtSocketType;
        private TextBox txtModel;
        private TextBox txtMake;
        private TextBox txtMemory;
        private TextBox txtModelGPU;
        private TextBox txtMakeGPU;
        private TextBox txtCapacity;
        private TextBox txtSpeed;
        private TextBox txtFormFactor;
        private TextBox txtModelMB;
        private TextBox txtMakeMB;
        private TextBox txtLength;
        private TextBox txtTypeCable;
        private TextBox txtTypeOther;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
        private Label label27;
        private Label label31;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label4;
        private Label label29;
        private TextBox txtClockSpeed;
        private TextBox txtCoreCount;
        private TextBox txtConnectorType;
        private TextBox txtSocketTypeMB;
        private RichTextBox txtComments;
        private Button vndrAddBtn;
        private ComboBox vndrCmbBox;
    }
}