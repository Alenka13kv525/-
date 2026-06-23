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
    enum RowState
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }



    public partial class Form5 : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=voiti;Integrated Security=True";

        DataBase dataBase = new DataBase();

        int selectedRow;



        public Form5()
        {
            InitializeComponent();
            this.Load += Form5_Load;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();   // Показываем Form2
            this.Hide();    // Скрываем Form3, но не закрываем её, чтобы можно было вернуться
        }

        private void Form5_Load(object sender, EventArgs e)
        {

            // Загружаем список флористов
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ⚠️ ТУТ МЕНЯЙ КОЛОНКИ ПОД ТВОЮ ТАБЛИЦУ!
                    string sql = @"
                        SELECT 
                            [FloristID] AS '№',
                            [FullName] AS 'ФИО'
                        FROM [dbo].[Florists]
                        ORDER BY [FullName]";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                    this.Text = $"Список флористов ({dt.Rows.Count} чел.)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
