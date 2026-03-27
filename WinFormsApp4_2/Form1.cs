namespace WinFormsApp4_2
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
        private void Form1_Load(object sender, EventArgs e)
        {
            // Масив вибіркових дисциплін
            string[] disciplines = {
                "Основи програмування (C#)",
                "Бази даних (SQL)",
                "Веб-технології (HTML/CSS/JS)",
                "Комп'ютерні мережі",
                "Кібербезпека",
                "Штучний інтелект",
                "Розробка ігор",
                "Тестування програмного забезпечення"
            };

            // Додаємо дисципліни в CheckedListBox
            checkedListBox1.Items.AddRange(disciplines);
        }

        // Подія натискання на кнопку
        private void buttonSelect_Click(object sender, EventArgs e)
        {
            // Очищаємо ListBox перед новим виведенням, щоб дані не дублювалися
            listBox1.Items.Clear();

            // Перевіряємо, чи вибрано хоча б одну дисципліну
            if (checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Будь ласка, виберіть хоча б одну дисципліну з переліку.",
                                "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проходимо циклом по всіх вибраних (відмічених галочкою) елементах
            foreach (object itemChecked in checkedListBox1.CheckedItems)
            {
                // Додаємо вибраний елемент у ListBox
                listBox1.Items.Add(itemChecked.ToString());
            }
        }
    }
}
