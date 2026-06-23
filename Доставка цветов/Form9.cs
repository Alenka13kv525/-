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
    enum RowStateEx
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }




    public partial class Form9 : Form
    {
        DataBase dataBase = new DataBase();

        int selectedRow;


        public Form9()
        {
            InitializeComponent();
        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("fio", "ФИО");
            dataGridView1.Columns.Add("role", "Роль");
            dataGridView1.Columns.Add("phone", "Телефон");
            dataGridView1.Columns.Add("Isnew", String.Empty);

            dataGridView1.Columns["Isnew"].Visible = false;
        }

        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            string fio = record.GetString(0);    // FullName
            string role = record.GetString(1);   // Role
            string phone = record.GetString(2);  // Phone

            dgw.Rows.Add(fio, role, phone, RowStateEx.ModifiedNew);
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from Couriers";

            SqlCommand command = new SqlCommand(queryString, dataBase.GetConnection());

            dataBase.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }



        private void button2_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();   // Показываем Form7
            this.Hide();    // Скрываем Form9, но не закрываем её, чтобы можно было вернуться
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }
    }
}
