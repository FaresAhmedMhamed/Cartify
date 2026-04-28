using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;

namespace Cartify
{
    public partial class AddProduct : Form
    {
        string filePath = "AddProduct.txt";
        public AddProduct()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = "AddProduct.txt"; 
                int nextID = 101;

                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
                    nextID = 101 + lines.Count;
                }

                string name = textName.Text.Trim();
                string price = textPrice.Text.Trim();
                string type = CmbType.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(price))
                {
                    MessageBox.Show("من فضلك املأ البيانات الأساسية");
                    return;
                }

                string newRow = $"{name},{price},{type},{nextID}";
                File.AppendAllLines(filePath, new string[] { newRow });

                MessageBox.Show("تم حفظ المنتج بنجاح!");

                textName.Clear();
                textPrice.Clear();
              

              // وضع المؤشر على خانة الاسم تلقائياً للكتابة مرة أخرى
                textName.Focus();

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void butBack_Click(object sender, EventArgs e)
        {
            AddProduct add = new AddProduct();
            Form1 main = new Form1();
            main.Show();
            this.Hide(); 
        }
    }
}
