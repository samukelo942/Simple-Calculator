namespace Simple_Calculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            tbxNum1 = new TextBox();
            txtNum2 = new TextBox();
            tbxSigns = new TextBox();
            btnCalculate = new Button();
            lblOutput = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(688, 44);
            label1.TabIndex = 0;
            label1.Text = "Simple Calculator";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tbxNum1
            // 
            tbxNum1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbxNum1.Location = new Point(183, 68);
            tbxNum1.Name = "tbxNum1";
            tbxNum1.PlaceholderText = "Enter number 1";
            tbxNum1.Size = new Size(336, 27);
            tbxNum1.TabIndex = 1;
            // 
            // txtNum2
            // 
            txtNum2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNum2.Location = new Point(183, 136);
            txtNum2.Name = "txtNum2";
            txtNum2.PlaceholderText = "Enter number 2";
            txtNum2.Size = new Size(336, 27);
            txtNum2.TabIndex = 2;
            // 
            // tbxSigns
            // 
            tbxSigns.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbxSigns.Location = new Point(183, 192);
            tbxSigns.Name = "tbxSigns";
            tbxSigns.PlaceholderText = "(+,-,*/)";
            tbxSigns.Size = new Size(336, 27);
            tbxSigns.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.AutoSize = true;
            btnCalculate.Location = new Point(183, 257);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(336, 42);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblOutput
            // 
            lblOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(325, 342);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(50, 20);
            lblOutput.TabIndex = 6;
            lblOutput.Text = "label2";
            lblOutput.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 454);
            Controls.Add(lblOutput);
            Controls.Add(btnCalculate);
            Controls.Add(tbxSigns);
            Controls.Add(txtNum2);
            Controls.Add(tbxNum1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Simple Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbxNum1;
        private TextBox txtNum2;
        private TextBox tbxSigns;
        private Button btnCalculate;
        private Label lblOutput;
    }
}
