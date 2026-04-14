namespace Calculadora
{
    public partial class Form1 : Form
    {
        double valor1 = 0;
        string operacion = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "3";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "1";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "0";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "5";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "6";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "7";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "8";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "9";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            valor1 = Convert.ToDouble(txtDisplay.Text);
            operacion = "+";
            txtDisplay.Clear();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            double valor2 = Convert.ToDouble(txtDisplay.Text);
            double resultado = 0;

            switch (operacion)
            {
                case "+":
                    resultado = valor1 + valor2;
                    break;
                case "-":
                    resultado = valor1 - valor2;
                    break;
                case "*":
                    resultado = valor1 * valor2;
                    break;
                case "/":
                    resultado = valor1 / valor2;
                    break;
            }

            txtDisplay.Text = resultado.ToString();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDisplay.Text))
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            if (txtDisplay.Text == "")
            {
                txtDisplay.Text = "0";
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            valor1 = Convert.ToDouble(txtDisplay.Text);
            operacion = "/";
            txtDisplay.Clear();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            valor1 = Convert.ToDouble(txtDisplay.Text);
            operacion = "*";
            txtDisplay.Clear();
        }
    }
}
