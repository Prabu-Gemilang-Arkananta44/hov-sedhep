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
    public partial class Form4 : Form
    {
        HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();
        public Form4()
        {
            InitializeComponent();
        }


        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovSedhepDatabaseDataSet.Categories' table. You can move, or remove it, as needed.
            this.categoriesTableAdapter.Fill(this.hovSedhepDatabaseDataSet.Categories);
            menuItemsBindingSource.DataSource = db.MenuItems.ToList();

            var cat = db.Categories.ToList();
            cat.Add(new Category
            {
                Name = "All",
                CategoryID = 0
            });
            categoriesBindingSource1.DataSource = cat;
            comboBox1.SelectedIndex = cat.Count - 1;
            menuItemsBindingSource.DataSource = db.MenuItems.ToList();
                
            
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is MenuItem menu)
            {
                if (e.ColumnIndex == CategoryID.Index)
                {
                    e.Value = menu.Category.Name;
                } 
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == comboBox1.Items.Count - 1)
            {
                menuItemsBindingSource.DataSource = db.MenuItems.Where(v => v.Name.Contains(textBox1.Text)).ToList();
            }
            else
            {
                var idCat = (int)comboBox1.SelectedValue;
                menuItemsBindingSource.DataSource = db.MenuItems.Where(v => v.Name.Contains(textBox1.Text) && v.CategoryID == idCat).ToList();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new Form5().Show();
            Hide();
        }
    }
}
