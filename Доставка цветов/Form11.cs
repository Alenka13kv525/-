using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Доставка_цветов
{
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();   // Показываем Form3

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.Show();   // Показываем Form11

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            form12.Show();   // Показываем Form11

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form13 form13 = new Form13();
            form13.Show();   // Показываем Form11

        }

        private void Form11_Load(object sender, EventArgs e)
        {

        }
    }
}
