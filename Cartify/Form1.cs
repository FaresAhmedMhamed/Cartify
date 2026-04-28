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
  

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }



        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void NevigateTo(Form targetForm)
        {
            targetForm.Show();
            this.Hide();
        }

        private void butFruit_Click(object sender, EventArgs e)
        {
            NevigateTo(new fruitForm());
        }

        private void but_vegetable_Click(object sender, EventArgs e)
        {
          NevigateTo(new vegetablesForm());
        }

        private void but_food_Click(object sender, EventArgs e)
        {
          NevigateTo(new foodForm());
        }

        private void but_drink_Click(object sender, EventArgs e)
        {
          NevigateTo(new drinkForm());
        }

        private void but_clothes_Click(object sender, EventArgs e)
        {
           NevigateTo(new clothesForm());
        }

        private void but_electronics_Click(object sender, EventArgs e)
        {
            NevigateTo(new electronicsForm());
        }

        private void butFinal_Click(object sender, EventArgs e)
        {
            if (MarketManager.GlobalCart.Count > 0)
            {
              NevigateTo(new finalForm());
            }
            else
            {
             MessageBox.Show("عربة التسوق فارغة! قم بإضافة منتجات أولاً.","تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MarketManager.GlobalCart.Count > 0)
                {
                    DialogResult result = MessageBox.Show("لديك منتجات هل  تريد الانتقال للفاتورة قبل الخروج؟",
                        "تأكيد الخروج", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        e.Cancel = true;
                        NevigateTo(new finalForm());
                    }
                    else if (result == DialogResult.No)
                    {
                        Application.Exit();
                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void butAddProduct_Click(object sender, EventArgs e)
        {
            NevigateTo(new AddProduct());
        }
    }
    
}
