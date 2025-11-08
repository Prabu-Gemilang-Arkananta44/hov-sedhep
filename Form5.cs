using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihannnn
{
    public partial class Form5 : Form
    {
        HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovSedhepDatabaseDataSet.RestaurantTables' table. You can move, or remove it, as needed.
            this.restaurantTablesTableAdapter.Fill(this.hovSedhepDatabaseDataSet.RestaurantTables);

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Transaction transaction)
            {
                if (e.ColumnIndex == TableId.Index)
                {
                    e.Value = transaction.RestaurantTable.Name;
                }

                if (e.ColumnIndex == Date.Index)
                {
                    e.Value = transaction.TransactionDate.Value.ToString("dd MMMM yyyy");
                }

                if (e.ColumnIndex == TotalPrice.Index)
                {
                    var getorder = db.Orders.FirstOrDefault(h => h.TransactionID == transaction.TransactionID);

                    try
                    {
                        var getorderdetails = db.OrderDetails.Where(s => s.OrderID == getorder.OrderID).Sum(j => j.Price * j.Quantity);
                        e.Value = getorderdetails;
                    }
                    catch
                    {
                        e.Value = "0.00";
                    }

                }

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (ordersBindingSource.Count > 0)
            {
                ordersBindingSource.Clear();
                orderDetailsBindingSource.Clear();
            }
            var date = dateTimePicker1.Value.Date;
            var tableId = (int)comboBox1.SelectedValue;
            var gettransaction = db.Transactions.Where(h => DbFunctions.TruncateTime(h.TransactionDate) == date && h.TableID == tableId).ToList();
            transactionsBindingSource.DataSource = gettransaction;



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is Transaction transaction)
            {
                var getorder = db.Orders.Where(h => h.TransactionID == transaction.TransactionID).ToList();
                ordersBindingSource.DataSource = getorder;

            }
        }

        private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView2.Rows[e.RowIndex].DataBoundItem is Order order)
            {
                if (e.ColumnIndex == EmployeID.Index)
                {
                    e.Value = order.Employee.Name;
                }

                if (e.ColumnIndex == OrderTime.Index)
                {
                    e.Value = order.OrderTime.Value.ToString("HH : mm : ss");
                }

                if (e.ColumnIndex == NumberItemOrdered.Index)
                {
                    var getorderdetails = db.OrderDetails.Where(s => s.OrderID == order.OrderID).Count();
                    e.Value = getorderdetails;
                }
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Rows[e.RowIndex].DataBoundItem is Order orders)
            {
                var getorderdetails = db.OrderDetails.Where(s => s.OrderID == orders.OrderID).ToList();
                orderDetailsBindingSource.DataSource = getorderdetails;

            }
        }

        private void dataGridView3_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView3.Rows[e.RowIndex].DataBoundItem is OrderDetail orderdetail)
            {
                if (e.ColumnIndex == MenuName.Index)
                {
                    e.Value = orderdetail.MenuItem.Name;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            Hide();
        }
    }
}
