namespace MonsterStatBlockGen
{
    partial class SpeedDialog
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
            upDownSpeed = new NumericUpDown();
            label2 = new Label();
            label1 = new Label();
            label5 = new Label();
            upDownBurrow = new NumericUpDown();
            label6 = new Label();
            label3 = new Label();
            upDownClimb = new NumericUpDown();
            label4 = new Label();
            label7 = new Label();
            upDownFly = new NumericUpDown();
            label8 = new Label();
            comboBoxFly = new ComboBox();
            label9 = new Label();
            upDownSwim = new NumericUpDown();
            label10 = new Label();
            buttonGenerate = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)upDownSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownBurrow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownClimb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownFly).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownSwim).BeginInit();
            SuspendLayout();
            // 
            // upDownSpeed
            // 
            upDownSpeed.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            upDownSpeed.Location = new Point(66, 12);
            upDownSpeed.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            upDownSpeed.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            upDownSpeed.Name = "upDownSpeed";
            upDownSpeed.Size = new Size(49, 23);
            upDownSpeed.TabIndex = 1;
            upDownSpeed.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(121, 14);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 2;
            label2.Text = "ft.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Speed:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(121, 43);
            label5.Name = "label5";
            label5.Size = new Size(18, 15);
            label5.TabIndex = 6;
            label5.Text = "ft.";
            // 
            // upDownBurrow
            // 
            upDownBurrow.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            upDownBurrow.Location = new Point(66, 41);
            upDownBurrow.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            upDownBurrow.Name = "upDownBurrow";
            upDownBurrow.Size = new Size(49, 23);
            upDownBurrow.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 43);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 4;
            label6.Text = "Burrow:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(121, 72);
            label3.Name = "label3";
            label3.Size = new Size(18, 15);
            label3.TabIndex = 9;
            label3.Text = "ft.";
            // 
            // upDownClimb
            // 
            upDownClimb.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            upDownClimb.Location = new Point(66, 70);
            upDownClimb.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            upDownClimb.Name = "upDownClimb";
            upDownClimb.Size = new Size(49, 23);
            upDownClimb.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 72);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 7;
            label4.Text = "Climb:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(121, 101);
            label7.Name = "label7";
            label7.Size = new Size(18, 15);
            label7.TabIndex = 12;
            label7.Text = "ft.";
            // 
            // upDownFly
            // 
            upDownFly.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            upDownFly.Location = new Point(66, 99);
            upDownFly.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            upDownFly.Name = "upDownFly";
            upDownFly.Size = new Size(49, 23);
            upDownFly.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 101);
            label8.Name = "label8";
            label8.Size = new Size(25, 15);
            label8.TabIndex = 10;
            label8.Text = "Fly:";
            // 
            // comboBoxFly
            // 
            comboBoxFly.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFly.FormattingEnabled = true;
            comboBoxFly.Items.AddRange(new object[] { "perfect", "good", "average", "poor", "clumsy" });
            comboBoxFly.Location = new Point(145, 98);
            comboBoxFly.Name = "comboBoxFly";
            comboBoxFly.Size = new Size(114, 23);
            comboBoxFly.TabIndex = 13;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(121, 130);
            label9.Name = "label9";
            label9.Size = new Size(18, 15);
            label9.TabIndex = 16;
            label9.Text = "ft.";
            // 
            // upDownSwim
            // 
            upDownSwim.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            upDownSwim.Location = new Point(66, 128);
            upDownSwim.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            upDownSwim.Name = "upDownSwim";
            upDownSwim.Size = new Size(49, 23);
            upDownSwim.TabIndex = 15;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 130);
            label10.Name = "label10";
            label10.Size = new Size(39, 15);
            label10.TabIndex = 14;
            label10.Text = "Swim:";
            // 
            // buttonGenerate
            // 
            buttonGenerate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonGenerate.Location = new Point(103, 204);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(75, 23);
            buttonGenerate.TabIndex = 17;
            buttonGenerate.Text = "Save";
            buttonGenerate.UseVisualStyleBackColor = true;
            buttonGenerate.Click += buttonGenerate_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(184, 204);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 18;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // SpeedDialog
            // 
            AcceptButton = buttonGenerate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(271, 239);
            Controls.Add(buttonCancel);
            Controls.Add(buttonGenerate);
            Controls.Add(label9);
            Controls.Add(upDownSwim);
            Controls.Add(label10);
            Controls.Add(comboBoxFly);
            Controls.Add(label7);
            Controls.Add(upDownFly);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(upDownClimb);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(upDownBurrow);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(upDownSpeed);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SpeedDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit Speed";
            Load += SpeedDialog_Load;
            ((System.ComponentModel.ISupportInitialize)upDownSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownBurrow).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownClimb).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownFly).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownSwim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown upDownSpeed;
        private Label label2;
        private Label label1;
        private Label label5;
        private NumericUpDown upDownBurrow;
        private Label label6;
        private Label label3;
        private NumericUpDown upDownClimb;
        private Label label4;
        private Label label7;
        private NumericUpDown upDownFly;
        private Label label8;
        private ComboBox comboBoxFly;
        private Label label9;
        private NumericUpDown upDownSwim;
        private Label label10;
        private Button buttonGenerate;
        private Button buttonCancel;
    }
}