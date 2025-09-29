namespace LoanCalculator
{
    partial class LoanCalculator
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txt_loanAmount = new TextBox();
            txt_numberOfMonths = new TextBox();
            txt_interestRate = new TextBox();
            loadList = new ListBox();
            btn_calculator = new Button();
            btn_clear = new Button();
            btn_exit = new Button();
            lbl_finalValue = new Label();
            txt_finalValue = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 34);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 0;
            label1.Text = "Loan Amount:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 60);
            label2.Name = "label2";
            label2.Size = new Size(112, 15);
            label2.TabIndex = 1;
            label2.Text = "Number of Months:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 86);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 2;
            label3.Text = "Interest Rate:";
            // 
            // txt_loanAmount
            // 
            txt_loanAmount.Location = new Point(171, 31);
            txt_loanAmount.Name = "txt_loanAmount";
            txt_loanAmount.Size = new Size(100, 23);
            txt_loanAmount.TabIndex = 3;
            // 
            // txt_numberOfMonths
            // 
            txt_numberOfMonths.Location = new Point(171, 57);
            txt_numberOfMonths.Name = "txt_numberOfMonths";
            txt_numberOfMonths.Size = new Size(100, 23);
            txt_numberOfMonths.TabIndex = 4;
            // 
            // txt_interestRate
            // 
            txt_interestRate.Location = new Point(171, 83);
            txt_interestRate.Name = "txt_interestRate";
            txt_interestRate.Size = new Size(100, 23);
            txt_interestRate.TabIndex = 5;
            txt_interestRate.Text = "0.005";
            // 
            // loadList
            // 
            loadList.FormattingEnabled = true;
            loadList.ItemHeight = 15;
            loadList.Location = new Point(43, 121);
            loadList.Name = "loadList";
            loadList.Size = new Size(310, 184);
            loadList.TabIndex = 6;
            // 
            // btn_calculator
            // 
            btn_calculator.Location = new Point(43, 373);
            btn_calculator.Name = "btn_calculator";
            btn_calculator.Size = new Size(75, 37);
            btn_calculator.TabIndex = 7;
            btn_calculator.Text = "Calculate";
            btn_calculator.UseVisualStyleBackColor = true;
            btn_calculator.Click += btn_calculator_Click;
            // 
            // btn_clear
            // 
            btn_clear.Location = new Point(146, 373);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(75, 37);
            btn_clear.TabIndex = 8;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_exit
            // 
            btn_exit.Location = new Point(259, 373);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(75, 37);
            btn_exit.TabIndex = 9;
            btn_exit.Text = "Exit";
            btn_exit.UseVisualStyleBackColor = true;
            btn_exit.Click += btn_exit_Click;
            // 
            // lbl_finalValue
            // 
            lbl_finalValue.AutoSize = true;
            lbl_finalValue.Location = new Point(43, 327);
            lbl_finalValue.Name = "lbl_finalValue";
            lbl_finalValue.Size = new Size(66, 15);
            lbl_finalValue.TabIndex = 10;
            lbl_finalValue.Text = "Final Value:";
            // 
            // txt_finalValue
            // 
            txt_finalValue.Location = new Point(171, 324);
            txt_finalValue.Name = "txt_finalValue";
            txt_finalValue.ReadOnly = true;
            txt_finalValue.Size = new Size(163, 23);
            txt_finalValue.TabIndex = 11;
            // 
            // LoanCalculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 437);
            Controls.Add(txt_finalValue);
            Controls.Add(lbl_finalValue);
            Controls.Add(btn_exit);
            Controls.Add(btn_clear);
            Controls.Add(btn_calculator);
            Controls.Add(loadList);
            Controls.Add(txt_interestRate);
            Controls.Add(txt_numberOfMonths);
            Controls.Add(txt_loanAmount);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "LoanCalculator";
            Text = "Loan Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txt_loanAmount;
        private TextBox txt_numberOfMonths;
        private TextBox txt_interestRate;
        private ListBox loadList;
        private Button btn_calculator;
        private Button btn_clear;
        private Button btn_exit;
        private Label lbl_finalValue;
        private TextBox txt_finalValue;
    }
}
