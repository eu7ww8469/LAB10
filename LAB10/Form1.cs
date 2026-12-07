using System.Drawing.Text;


namespace LAB10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxEvent.Items.Add("Концерт");
            comboBoxEvent.Items.Add("Спортивное мероприятие");
            comboBoxEvent.Items.Add("Викторина");
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя участника!");
                return;
            }

            if (!int.TryParse(textBoxAge.Text, out int age))
            {
                MessageBox.Show("Введите возраст целым числом!");
                return;
            }

            if (age < 0 || age > 120)
            {
                MessageBox.Show("Возраст должен быть от 0 до 120!");
                return;
            }

            if (comboBoxEvent.SelectedItem == null)
            {
                MessageBox.Show("Выберите мероприятие!");
                return;
            }

            string format;

            if (radioButtonOffline.Checked)
                format = "Очно";
            else if (radioButtonOnline.Checked)
                format = "Онлайн";
            else
            {
                MessageBox.Show("Выберите формат участия");
                return;
            }

            string notifications = checkBoxNotifications.Checked ? "Да" : "Нет";

            labelResult.Text =
                "Анкета отправлена!\n" +
                "Имя: " + name + "\n" +
                "Возраст: " + age + "\n" +
                "Мероприятие: " + comboBoxEvent.SelectedItem + "\n" +
                "Формат: " + format + "\n" +
                "Уведомления: " + notifications;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxAge.Clear();
            comboBoxEvent.SelectedIndex = -1;
            radioButtonOffline.Checked = false;
            radioButtonOnline.Checked = false;
            checkBoxNotifications.Checked = false;
            labelResult.Text = "Здесь появится результат";
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void comboBoxEvent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
