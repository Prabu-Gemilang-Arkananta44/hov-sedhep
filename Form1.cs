using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihannnn
{
    public partial class Form1 : Form
    {
        HovSedhepDatabaseEntities db = new HovSedhepDatabaseEntities();
        Form2 dialogForm;
        Form3 FormDialog;
        bool isset = false;
        public Form1()
        {
            InitializeComponent();
        }

        void GetTable ()
        {
            foreach (var btn in groupBox1.Controls.OfType<Button>())
            {
                if (!isset )
                {
                    btn.Click += Btn_Click;
                }
                var nowtransaction = db.Transactions.Where(v => DbFunctions.TruncateTime(v.TransactionDate) == DbFunctions.TruncateTime(DateTime.Now) && v.Status == "Ongoing" && btn.Text == v.RestaurantTable.Name).ToList();
                if (nowtransaction.Count > 0)
                {
                    btn.BackColor = Color.Yellow;
                }
                else
                {
                    btn.BackColor = default;
                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetTable();
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var s = sender as Button;
            dialogForm = new Form2();
            FormDialog = new Form3();
            FormDialog.Text = $"Table Seating Detail - {s.Text}";
            dialogForm.Text = $"Assign Table - {s.Text}";
            dialogForm.Tag = s.Text;
            FormDialog.Tag = s.Text;
            dialogForm.OKButton.Click += OKButton_Click;
            FormDialog.OKButton.Click += OKButton_Click1;
            if (s.BackColor == Color.Yellow)
            {
                var now = DateTime.Now.Date;
                var transaction = db.Transactions.FirstOrDefault(h => h.Status == "Ongoing" && h.RestaurantTable.Name == FormDialog.Tag.ToString() && DbFunctions.TruncateTime(h.TransactionDate) == now);
                var order = db.Orders
                    .Include(o => o.Employee)
                    .FirstOrDefault(h => h.TransactionID == transaction.TransactionID);
                FormDialog.CustomerName.Text = transaction.CustomerName;
                FormDialog.Waitress.Text = order.Employee?.Name;
                
                FormDialog.ShowDialog();
            } else
            {
                dialogForm.ShowDialog();
            }
                
        }

        private void OKButton_Click1(object sender, EventArgs e)
        {
            var now = DateTime.Now.Date;
            var transaction = db.Transactions.FirstOrDefault(h => h.Status == "Ongoing" && h.RestaurantTable.Name == FormDialog.Tag.ToString() && DbFunctions.TruncateTime(h.TransactionDate) == now);
            transaction.Status = "Completed";
            db.Transactions.AddOrUpdate(transaction);
            db.SaveChanges();
            GetTable();
            FormDialog.Close();
           
        }

        private void OKButton_Click(object sender, EventArgs e)
        {
            var customername = dialogForm.CustomerName.Text;
            var paxsize = dialogForm.PaxSize.Value;
            var tableid = db.RestaurantTables.FirstOrDefault(t => t.Name == dialogForm.Tag.ToString());
            var employeeid = (int)dialogForm.Waitress.SelectedValue;
            if (string.IsNullOrEmpty(customername))
            {
                MessageBox.Show("nama harus diisi!");
                return;
            }
            if (paxsize > tableid.Capacity)
            {
                MessageBox.Show("Jumlah orang melebihi Kapasitas meja!");
                return;
            }
            var transaction = new Transaction()
            {
                CustomerName = customername,
                TableID = tableid.TableID,
                TransactionDate = DateTime.Now,
                Status = "Ongoing"
            };
            db.Transactions.Add(transaction);
            db.SaveChanges();
            var order = new Order()
            {
                TransactionID = transaction.TransactionID,
                EmployeeID = employeeid,
                OrderTime = DateTime.Now,
            };
            db.Orders.Add(order);
            db.SaveChanges();
            isset = true;
            GetTable();
            dialogForm.Close();
            FormDialog.Close();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new Form5().Show();
            Hide();
        }
    }
}
