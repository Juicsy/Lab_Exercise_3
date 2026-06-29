namespace SUB_Cal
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
            rtbOutput = new RichTextBox();
            label1 = new Label();
            lblMeterReadingsWater = new Label();
            lblCredit = new Label();
            txtMeterReadingsElectric = new TextBox();
            txtMeterReadingsWater = new TextBox();
            txtAccountName = new TextBox();
            lblAccountName = new Label();
            btnClear = new Button();
            lstRates = new ListBox();
            btnProcessBilling = new Button();
            Border = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnPreset1 = new Button();
            btnPreset2 = new Button();
            btnPreset3 = new Button();
            label6 = new Label();
            SuspendLayout();
            // 
            // rtbOutput
            // 
            rtbOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbOutput.BackColor = Color.FromArgb(44, 62, 80);
            rtbOutput.BorderStyle = BorderStyle.None;
            rtbOutput.Font = new Font("Consolas", 15F, FontStyle.Bold);
            rtbOutput.ForeColor = Color.FromArgb(241, 242, 246);
            rtbOutput.Location = new Point(725, 129);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.ReadOnly = true;
            rtbOutput.Size = new Size(500, 597);
            rtbOutput.TabIndex = 15;
            rtbOutput.Text = "";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 24F, FontStyle.Bold);
            label1.Location = new Point(450, 68);
            label1.Name = "label1";
            label1.Size = new Size(593, 37);
            label1.TabIndex = 8;
            label1.Text = "Smart Utility Billing Calculator\r\n";
            // 
            // lblMeterReadingsWater
            // 
            lblMeterReadingsWater.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblMeterReadingsWater.AutoSize = true;
            lblMeterReadingsWater.BackColor = Color.Transparent;
            lblMeterReadingsWater.Font = new Font("Consolas", 17F, FontStyle.Bold);
            lblMeterReadingsWater.Location = new Point(263, 223);
            lblMeterReadingsWater.Name = "lblMeterReadingsWater";
            lblMeterReadingsWater.Size = new Size(272, 27);
            lblMeterReadingsWater.TabIndex = 10;
            lblMeterReadingsWater.Text = "Water Meter Readings\r\n";
            // 
            // lblCredit
            // 
            lblCredit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCredit.AutoSize = true;
            lblCredit.BackColor = Color.Transparent;
            lblCredit.Font = new Font("Consolas", 15F, FontStyle.Bold);
            lblCredit.Location = new Point(12, 648);
            lblCredit.Name = "lblCredit";
            lblCredit.Size = new Size(208, 92);
            lblCredit.TabIndex = 10;
            lblCredit.Text = "Lab Task #3\r\nCreated by: \r\n    Jude Carlo Sy\r\n    CPE 121(12669)";
            // 
            // txtMeterReadingsElectric
            // 
            txtMeterReadingsElectric.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtMeterReadingsElectric.BackColor = Color.FromArgb(127, 140, 141);
            txtMeterReadingsElectric.BorderStyle = BorderStyle.FixedSingle;
            txtMeterReadingsElectric.Font = new Font("Consolas", 17F, FontStyle.Bold);
            txtMeterReadingsElectric.ForeColor = Color.White;
            txtMeterReadingsElectric.Location = new Point(262, 322);
            txtMeterReadingsElectric.Name = "txtMeterReadingsElectric";
            txtMeterReadingsElectric.PlaceholderText = "e.g. 4.2 , 5.5, 6.1";
            txtMeterReadingsElectric.Size = new Size(446, 34);
            txtMeterReadingsElectric.TabIndex = 11;
            // 
            // txtMeterReadingsWater
            // 
            txtMeterReadingsWater.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtMeterReadingsWater.BackColor = Color.FromArgb(127, 140, 141);
            txtMeterReadingsWater.BorderStyle = BorderStyle.FixedSingle;
            txtMeterReadingsWater.Font = new Font("Consolas", 17F, FontStyle.Bold);
            txtMeterReadingsWater.ForeColor = Color.White;
            txtMeterReadingsWater.Location = new Point(262, 253);
            txtMeterReadingsWater.Name = "txtMeterReadingsWater";
            txtMeterReadingsWater.PlaceholderText = "e.g. 4.2 , 5.5, 6.1";
            txtMeterReadingsWater.Size = new Size(446, 34);
            txtMeterReadingsWater.TabIndex = 11;
            // 
            // txtAccountName
            // 
            txtAccountName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtAccountName.BackColor = Color.FromArgb(127, 140, 141);
            txtAccountName.BorderStyle = BorderStyle.FixedSingle;
            txtAccountName.Font = new Font("Consolas", 17F, FontStyle.Bold);
            txtAccountName.ForeColor = Color.White;
            txtAccountName.Location = new Point(262, 184);
            txtAccountName.Name = "txtAccountName";
            txtAccountName.Size = new Size(446, 34);
            txtAccountName.TabIndex = 9;
            // 
            // lblAccountName
            // 
            lblAccountName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblAccountName.AutoSize = true;
            lblAccountName.BackColor = Color.Transparent;
            lblAccountName.Font = new Font("Consolas", 17F, FontStyle.Bold);
            lblAccountName.Location = new Point(263, 154);
            lblAccountName.Name = "lblAccountName";
            lblAccountName.Size = new Size(181, 27);
            lblAccountName.TabIndex = 8;
            lblAccountName.Text = "Account Name:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(39, 174, 96);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Consolas", 15F, FontStyle.Bold);
            btnClear.Location = new Point(490, 389);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(218, 58);
            btnClear.TabIndex = 13;
            btnClear.Text = "\U0001f9f9 Clear Fields";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lstRates
            // 
            lstRates.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstRates.BackColor = Color.FromArgb(44, 62, 80);
            lstRates.BorderStyle = BorderStyle.None;
            lstRates.Font = new Font("Consolas", 17F, FontStyle.Bold);
            lstRates.ForeColor = Color.FromArgb(241, 242, 246);
            lstRates.FormattingEnabled = true;
            lstRates.ItemHeight = 27;
            lstRates.Location = new Point(262, 483);
            lstRates.Name = "lstRates";
            lstRates.Size = new Size(446, 243);
            lstRates.TabIndex = 16;
            // 
            // btnProcessBilling
            // 
            btnProcessBilling.BackColor = Color.FromArgb(39, 174, 96);
            btnProcessBilling.Cursor = Cursors.Hand;
            btnProcessBilling.FlatAppearance.BorderSize = 0;
            btnProcessBilling.FlatStyle = FlatStyle.Flat;
            btnProcessBilling.Font = new Font("Consolas", 15F, FontStyle.Bold);
            btnProcessBilling.Location = new Point(262, 389);
            btnProcessBilling.Name = "btnProcessBilling";
            btnProcessBilling.Size = new Size(218, 58);
            btnProcessBilling.TabIndex = 12;
            btnProcessBilling.Text = "🚀 Process Billing";
            btnProcessBilling.UseVisualStyleBackColor = false;
            btnProcessBilling.Click += btnProcessBilling_Click;
            // 
            // Border
            // 
            Border.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Border.BackColor = Color.FromArgb(34, 42, 60);
            Border.Location = new Point(253, 51);
            Border.Name = "Border";
            Border.Size = new Size(980, 5);
            Border.TabIndex = 17;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.BackColor = Color.FromArgb(34, 42, 60);
            label2.Location = new Point(253, 113);
            label2.Name = "label2";
            label2.Size = new Size(980, 5);
            label2.TabIndex = 17;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.BackColor = Color.FromArgb(34, 42, 60);
            label3.Location = new Point(253, 736);
            label3.Name = "label3";
            label3.Size = new Size(980, 5);
            label3.TabIndex = 17;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label4.BackColor = Color.FromArgb(34, 42, 60);
            label4.Location = new Point(251, 51);
            label4.Name = "label4";
            label4.Size = new Size(5, 690);
            label4.TabIndex = 17;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            label5.BackColor = Color.FromArgb(34, 42, 60);
            label5.Location = new Point(1233, 51);
            label5.Name = "label5";
            label5.Size = new Size(5, 690);
            label5.TabIndex = 17;
            // 
            // btnPreset1
            // 
            btnPreset1.BackColor = Color.FromArgb(39, 174, 96);
            btnPreset1.Cursor = Cursors.Hand;
            btnPreset1.FlatAppearance.BorderSize = 0;
            btnPreset1.FlatStyle = FlatStyle.Flat;
            btnPreset1.Font = new Font("Consolas", 15F, FontStyle.Bold);
            btnPreset1.Location = new Point(30, 51);
            btnPreset1.Name = "btnPreset1";
            btnPreset1.Size = new Size(159, 61);
            btnPreset1.TabIndex = 13;
            btnPreset1.Text = "Preset 1";
            btnPreset1.UseVisualStyleBackColor = false;
            btnPreset1.Click += btnPreset1_Click;
            // 
            // btnPreset2
            // 
            btnPreset2.BackColor = Color.FromArgb(39, 174, 96);
            btnPreset2.Cursor = Cursors.Hand;
            btnPreset2.FlatAppearance.BorderSize = 0;
            btnPreset2.FlatStyle = FlatStyle.Flat;
            btnPreset2.Font = new Font("Consolas", 15F, FontStyle.Bold);
            btnPreset2.Location = new Point(30, 115);
            btnPreset2.Name = "btnPreset2";
            btnPreset2.Size = new Size(159, 61);
            btnPreset2.TabIndex = 13;
            btnPreset2.Text = "Preset 2";
            btnPreset2.UseVisualStyleBackColor = false;
            btnPreset2.Click += btnPreset2_Click;
            // 
            // btnPreset3
            // 
            btnPreset3.BackColor = Color.FromArgb(39, 174, 96);
            btnPreset3.Cursor = Cursors.Hand;
            btnPreset3.FlatAppearance.BorderSize = 0;
            btnPreset3.FlatStyle = FlatStyle.Flat;
            btnPreset3.Font = new Font("Consolas", 15F, FontStyle.Bold);
            btnPreset3.Location = new Point(30, 179);
            btnPreset3.Name = "btnPreset3";
            btnPreset3.Size = new Size(159, 61);
            btnPreset3.TabIndex = 13;
            btnPreset3.Text = "Preset 3";
            btnPreset3.UseVisualStyleBackColor = false;
            btnPreset3.Click += btnPreset3_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label6.BackColor = Color.FromArgb(34, 42, 60);
            label6.Location = new Point(714, 113);
            label6.Name = "label6";
            label6.Size = new Size(5, 628);
            label6.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(127, 150, 141);
            ClientSize = new Size(1332, 749);
            Controls.Add(btnProcessBilling);
            Controls.Add(lstRates);
            Controls.Add(label1);
            Controls.Add(btnPreset3);
            Controls.Add(btnPreset2);
            Controls.Add(btnPreset1);
            Controls.Add(btnClear);
            Controls.Add(lblAccountName);
            Controls.Add(rtbOutput);
            Controls.Add(txtAccountName);
            Controls.Add(txtMeterReadingsWater);
            Controls.Add(lblMeterReadingsWater);
            Controls.Add(txtMeterReadingsElectric);
            Controls.Add(lblCredit);
            Controls.Add(label3);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(Border);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private RichTextBox rtbOutput;
        private Label label1;
        private Label lblMeterReadingsWater;
        private Label lblCredit;
        private TextBox txtMeterReadingsElectric;
        private TextBox txtMeterReadingsWater;
        private TextBox txtAccountName;
        private Label lblAccountName;
        private Button btnClear;
        private ListBox lstRates;
        private Button btnProcessBilling;
        private Label Border;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnPreset1;
        private Button btnPreset2;
        private Button btnPreset3;
        private Label label6;
    }
}
