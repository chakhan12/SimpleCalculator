namespace SimpleCalculator
{
    public partial class Form1 : Form
    {

        int firstNumber = 0;
        int secondNumber = 0;
        string operation = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "1";
            txtResult.Text += "1";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "2";
            txtResult.Text += "2";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "3";
            txtResult.Text += "3";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "4";
            txtResult.Text += "4";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "5";
            txtResult.Text += "5";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "6";
            txtResult.Text += "6";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "7";
            txtResult.Text += "7";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "8";
            txtResult.Text += "8";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "9";
            txtResult.Text += "9";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            firstNumber = int.Parse(txtResult.Text);
            operation = "+";

            txtDisplay.Text += " + ";
            txtResult.Text = "";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            secondNumber = int.Parse(txtResult.Text);

            int result = 0;

            if (operation == "+")
                result = firstNumber + secondNumber;

            txtDisplay.Text += " = " + result.ToString(); 
            txtResult.Text = result.ToString();            
        }
    }
}