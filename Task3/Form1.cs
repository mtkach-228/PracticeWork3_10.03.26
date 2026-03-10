namespace Task3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double totalCost = 0; // Загальна сума
            int totalCups = 0;    // Загальна кількість чашок

            // Перевіряємо Еспресо
            if (checkBox1.Checked)
            {
                int count = (int)numericUpDown1.Value; // Беремо кількість з першого лічильника
                totalCost += count * 30;               // Додаємо до суми (кількість * ціна)
                totalCups += count;                    // Рахуємо загальну кількість чашок
            }

            // Перевіряємо Американо
            if (checkBox2.Checked)
            {
                int count = (int)numericUpDown2.Value; // Беремо кількість з другого лічильника
                totalCost += count * 40;
                totalCups += count;
            }

            // Перевіряємо Капучино
            if (checkBox3.Checked)
            {
                int count = (int)numericUpDown3.Value; // Беремо кількість з третього лічильника
                totalCost += count * 50;
                totalCups += count;
            }

            // Застосовуємо знижку 15%, якщо загальна кількість чашок більше 20
            if (totalCups > 20)
            {
                totalCost = totalCost * 0.85;
            }

            // Виводимо результат (зверни увагу, щоб назва label збігалася з твоєю, швидше за все це label1)
            label1.Text = $"Сума до сплати: {totalCost} грн";
        }
    }
}
