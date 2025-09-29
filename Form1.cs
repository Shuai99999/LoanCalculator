namespace LoanCalculator
{
    public partial class LoanCalculator : Form
    {
        decimal loan_amount = 0.00m;
        int number_of_months = 0;
        decimal interest_rate = 0.005m;

        public LoanCalculator()
        {
            InitializeComponent();
        }

        private void btn_calculator_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txt_loanAmount.Text, out loan_amount))
            {
                if (int.TryParse(txt_numberOfMonths.Text, out number_of_months))
                {
                    if (decimal.TryParse(txt_interestRate.Text, out interest_rate))
                    {
                        // success

                        // Calculate the loan

                        int counter = 0;
                        while (counter < number_of_months)
                        {
                            loan_amount = loan_amount + loan_amount * interest_rate;
                            loadList.Items.Add("At month " + counter + " the loan is " + loan_amount.ToString("c"));
                            counter++;
                        }

                        // done with the while loop
                        txt_finalValue.Text = loan_amount.ToString("c");
                    }
                }
            }

            // MessageBox.Show("You entered " + loan_amount + " months = " + number_of_months + " rate = " + interest_rate);

        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_finalValue.Text = "";
            txt_numberOfMonths.Text = "";
            txt_interestRate.Text = "";
            txt_loanAmount.Text = "";
            loadList.Items.Clear();

        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
