namespace Task20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double price = 0;

            // 1. Визначаємо ціну за 1 чашку залежно від вибраного RadioButton
            if (radioButton1.Checked)
            {
                price = 30; // Еспресо
            }
            else if (radioButton2.Checked)
            {
                price = 40; // Американо
            }
            else if (radioButton3.Checked)
            {
                price = 50; // Капучино
            }

            // 2. Беремо кількість порцій з NumericUpDown
            int count = (int)numericUpDown1.Value;
            double totalCost = price * count;

            // 3. Перевіряємо, чи є знижка (якщо більше 20 порцій)
            if (count > 20)
            {
                totalCost = totalCost * 0.85; // Віднімаємо 15% (множимо на 0.85)
            }

            // 4. Виводимо результат у Label (зміни label2 на своє ім'я, якщо воно інше)
            label2.Text = $"До сплати: {totalCost} грн";
        }
    }
}
