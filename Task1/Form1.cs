namespace Task1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Тепер беремо місяць з третього елемента, а рік - з другого
            string day = numericUpDown1.Value.ToString();
            string month = numericUpDown3.Value.ToString();
            string year = numericUpDown2.Value.ToString();

            // Визначаємо вибрану стать за допомогою RadioButton
            string gender = "Не обрано";

            if (radioButton1.Checked)
            {
                gender = "Чоловіча";
            }
            else if (radioButton2.Checked)
            {
                gender = "Жіноча";
            }

            // Формуємо фінальний текст (\r\n робить перенесення на новий рядок)
            string result = $"Дата народження: {day}.{month}.{year}\r\nСтать: {gender}";

            // Виводимо результат у наше текстове поле
            textBox1.Text = result;
        }
    }
}
