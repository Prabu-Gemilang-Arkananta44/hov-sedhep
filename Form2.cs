using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihannnn
{
    public partial class Form2 : Form
    {
        HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();
        public Form2()
        {
            InitializeComponent();
        }
         
        public TextBox CustomerName
        {
            get { return textBox1; }
            set { textBox1 = value; }

        }

        public ComboBox Waitress
        {
            get { return comboBox1; }
            set { comboBox1 = value; }
        }

        public NumericUpDown PaxSize
        {
            get { return numericUpDown1; }
            set { numericUpDown1 = value; }
        }

        public Button OKButton
        {
            get { return button1; }
            set { button1 = value; }
        }


        

        private void Form2_Load(object sender, EventArgs e)
        {
            
            comboBox1.DataSource = db.Employees.Where(f => f.Role == "Waitress").ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
