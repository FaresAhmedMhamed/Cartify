using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Cartify
{
    public partial class fruitForm : Form
    {
        public fruitForm()
        {
            InitializeComponent();
        }

        private void Fruit_Load(object sender, EventArgs e)
        {
          
            // ده بيخلي النص يظهر كنص إرشادي
            //textSearch.Text = "بحث...";
            //textSearch.ForeColor = Color.Gray;

            //  لضمان عدم وجود أسطر فاضية
            dgvProduct.AllowUserToAddRows = false;
            dgvCart.AllowUserToAddRows = false;
                
            dgvProduct.Rows.Clear();

            RefreshCartGrid();
            RefreshData();
        }

        private void dgvProduct_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && dgvProduct.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                string name = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
                decimal price = Convert.ToDecimal(dgvProduct.Rows[e.RowIndex].Cells[2].Value); 

                var itemInCart = MarketManager.GlobalCart.FirstOrDefault(x => x.Name == name);

                if (itemInCart != null)
                {
                    itemInCart.Quantity++;
                }
                else
                {
                    MarketManager.GlobalCart.Add(new CartItem { Name = name, Quantity = 1, Price = price });
                }

                RefreshCartGrid();
            }
        }

        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                // نتأكد إننا مش بنحذف صف "المجموع الكلي"
                if (dgvCart.Rows[e.RowIndex].Cells[0].Value.ToString() == "المجموع الكلي" ||
                    dgvCart.Rows[e.RowIndex].Cells[0].Value.ToString() == "") return;

                string name = dgvCart.Rows[e.RowIndex].Cells[0].Value.ToString();
                var itemInCart = MarketManager.GlobalCart.FirstOrDefault(x => x.Name == name);

                if (itemInCart != null)
                {
                    if (itemInCart.Quantity > 1)
                        itemInCart.Quantity--;
                    else
                        MarketManager.GlobalCart.Remove(itemInCart);
                }

                RefreshCartGrid();
            }
        }
       
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void butBack_f_Click(object sender, EventArgs e)
        {

            Form1 f = (Form1)Application.OpenForms["Form1"];
            if (f != null)
            {
                f.Show();
            }
            this.Close();
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string filePath = "AddProduct.txt"; 
            string searchText = textSearch.Text.ToLower().Trim();

            dgvProduct.Rows.Clear();

            if (string.IsNullOrEmpty(searchText))
            {
                RefreshData();
                return;
            }

            if (File.Exists(filePath))
            {
                string[] allLines = File.ReadAllLines(filePath);
                foreach (string line in allLines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] data = line.Split(',');

                    if (data.Length >= 4)
                    {
                        string name = data[0].Trim();
                        string price = data[1].Trim();
                        string type = data[2].Trim();
                        string id = data[3].Trim();

                        if (type.Equals("Fruits", StringComparison.OrdinalIgnoreCase))
                        {
                            if (name.ToLower().Contains(searchText) || id.Contains(searchText))
                            {
                                dgvProduct.Rows.Add(id, name, price, "إضافة++");
                            }
                        }
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        void RefreshCartGrid()
        {
            dgvCart.Rows.Clear();
            decimal totalInvoice = 0;

            foreach (var item in MarketManager.GlobalCart)
            {
                decimal itemTotal = item.Price * item.Quantity;
                totalInvoice += itemTotal;


                dgvCart.Rows.Add(item.Name, item.Quantity, itemTotal, "حذف--");
            }

            if (dgvCart.Rows.Count > 0)
            {
                dgvCart.Rows.Add("", "", "----------", "");

                dgvCart.Rows.Add("المجموع الكلي", "", totalInvoice + " ج.م", "");

                dgvCart.Rows[dgvCart.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightYellow;
                dgvCart.Rows[dgvCart.Rows.Count - 1].DefaultCellStyle.Font = new Font(dgvCart.Font, FontStyle.Bold);
            }
        }

        private void butShowFinal_Click(object sender, EventArgs e)
        {
            finalForm final = new finalForm();
            final.Show();
            this.Hide(); // يخفي الفورم الحالية ويظهر النهائية

        }

        private void fruitForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // لو القفل بسبب المستخدم (ضغط X) والعربة مش فاضية
            if (e.CloseReason == CloseReason.UserClosing && MarketManager.GlobalCart.Count > 0)
            {
                e.Cancel = true; // نلغي عملية القفل الحالية

                // نفتح الفورم النهائية ونخفي الحالية
                finalForm fFinal = new finalForm();
                fFinal.Show();
                this.Hide();
            }
        }
        public void RefreshData()
        {
            string filePath = "AddProduct.txt";
            dgvProduct.Rows.Clear();

            if (File.Exists(filePath))
            {
                string[] allLines = File.ReadAllLines(filePath);
                foreach (string line in allLines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] data = line.Split(',');

                    if (data.Length >= 4)
                    {
                        string name = data[0].Trim();
                        string price = data[1].Trim();
                        string type = data[2].Trim();
                        string id = data[3].Trim();

                        if (type.Equals("Fruits", StringComparison.OrdinalIgnoreCase))
                        {
                            dgvProduct.Rows.Add(id, name, price);
                        }
                    }
                }
            }
        }
    }
}
