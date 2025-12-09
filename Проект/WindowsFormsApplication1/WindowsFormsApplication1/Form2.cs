using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string Date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                string Time = comboBox1.Text;
                string Phone = maskedTextBox2.Text;
                string Name = textBox3.Text;
                int Guests = (int)numericUpDown1.Value;

                string connectionString =
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""C:\Users\Надя\Проект\Reservations.accdb"";";

                using (OleDbConnection dbConnection = new OleDbConnection(connectionString))
                {
                    dbConnection.Open();

                    string query = "INSERT INTO Booking " +
                        "(BookingDate, BookingTime, Phone, ClientName, GuestsCount) " +
                        "VALUES (#" + Date + "#, '" + Time + "', '" + Phone + "', '" + Name + "', " + Guests + ")";

                    OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);
                    int result = dbCommand.ExecuteNonQuery();

                    if (result == 1)
                        MessageBox.Show("Данные успешно добавлены!", "Успех");
                    else
                        MessageBox.Show("Данные не добавлены!", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}
