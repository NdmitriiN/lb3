namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            double x, y;

            // Проверка ввода x
            if (!double.TryParse(textBoxX.Text, out x))
            {
                MessageBox.Show("Неверный формат числа для x!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxX.Focus();
                return;
            }

            // Проверка ввода y
            if (!double.TryParse(textBoxY.Text, out y))
            {
                MessageBox.Show("Неверный формат числа для y!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxY.Focus();
                return;
            }

            // Вычисление: (5 * x - 3 * y) * 2
            double result = (5 * x - 3 * y) * 2;

            // Вывод результата
            labelAnswer.Text = result.ToString("F2");
        }
    }
}
