namespace Simple_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double number = 0;
            double number2 = 0;

            bool ok1 = double.TryParse(tbxNum1.Text, out number);
            bool ok2 = double.TryParse(txtNum2.Text, out number2);

            if (!ok1 && !ok2)
            {
                MessageBox.Show("Incorrect number !");
                return;
            }

            string ope = tbxSigns.Text;
            if (!string.IsNullOrEmpty(ope))
            {
                switch (ope)
                {
                    case "+":
                        lblOutput.Visible = true;
                        lblOutput.Text = (number + number2).ToString();
                        break;
                    case "-":
                        lblOutput.Visible = true;
                        lblOutput.Text = (number - number2).ToString();
                        break;
                    case "*":
                        lblOutput.Visible = true;
                        lblOutput.Text = (number * number2).ToString(); 
                        break;
                    case "/":
                        if (number2 != 0)
                        {
                            lblOutput.Visible = true;
                            lblOutput.Text = (number / number2).ToString();
                        }
                        else
                        {
                            MessageBox.Show("Division by 0 is not allowed !");
                        }
                        break;
                        default:
                        lblOutput.Text = "Invalid operator !";
                        break;
                }
            }
        }
    }
}
