using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Доставка_цветов
{
    public partial class Form8 : Form
    {
        DataBase dataBase = new DataBase();

        public Form8()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();   // Показываем Form7
            this.Hide();    // Скрываем Form8, но не закрываем её, чтобы можно было вернуться
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataBase.openConnection();

            int OrderNumber;
            var OrderStatus = comboBox1.Text;

            if (int.TryParse(textBox1.Text, out OrderNumber))
            {
                var addQuery = $"insert into ready (OrderNumber, OrderStatus) values ('{OrderNumber}', '{OrderStatus}')";

                var command = new SqlCommand(addQuery, dataBase.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Статус успешно изменен!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            dataBase.closeConnection();



        }
    }
}
