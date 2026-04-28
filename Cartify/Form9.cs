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
    public partial class finalForm : Form
    {
        public finalForm()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            dgvFinal.Rows.Clear();
            dgvFinal.AllowUserToAddRows = false;

            decimal totalInvoice = 0;

          //إضافة المنتجات من العربة المشتركة
            foreach (var item in MarketManager.GlobalCart)
            {
                decimal itemTotal = item.Price * item.Quantity;
                totalInvoice += itemTotal;

                dgvFinal.Rows.Add(item.Name, item.Quantity, itemTotal + " ج.م");
            }

            dgvFinal.Rows.Add("", "", "----------");

            int totalRowIndex = dgvFinal.Rows.Add("Total", "", totalInvoice + " ج.م");

            dgvFinal.Rows[totalRowIndex].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvFinal.Rows[totalRowIndex].DefaultCellStyle.Font = new Font(dgvFinal.Font, FontStyle.Bold);

            dgvFinal.Rows[totalRowIndex].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void butEnd_Click(object sender, EventArgs e)
        {
            try
            {
                StringBuilder invoiceData = new StringBuilder();
                invoiceData.AppendLine("--- فاتورة كارتيفاي ---");
                invoiceData.AppendLine("التاريخ: " + DateTime.Now.ToString());
                invoiceData.AppendLine("----------------------");

                decimal total = 0;
                foreach (var item in MarketManager.GlobalCart)
                {
                    decimal subTotal = item.Price * item.Quantity;
                    total += subTotal;
                    invoiceData.AppendLine($"{item.Name,-15} | الكمية: {item.Quantity,-5} | الإجمالي: {subTotal} ج.م");
                }

                invoiceData.AppendLine("----------------------");
                invoiceData.AppendLine($"المجموع الكلي: {total} ج.م");

                //إنشاء فولدر لحفظ الفواتير
                string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Cartify_Invoices");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = $"Invoice_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = Path.Combine(folderPath,fileName);

                File.WriteAllText(filePath, invoiceData.ToString(), Encoding.UTF8);

                MessageBox.Show("تم حفظ الفاتورة وتفريغ العربة بنجاح!", "عملية ناجحة", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تفريغ العربة 
                MarketManager.GlobalCart.Clear();
               
                if (dgvFinal != null)
                {
                    dgvFinal.Rows.Clear();
                }

                Form1 mainForm = (Form1)Application.OpenForms["Form1"];
                if (mainForm != null)
                {
                    mainForm.Show();
                    this.Close();
                }
                else
                {
                    Form1 newLogin = new Form1();
                    newLogin.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ : " + ex.Message);
            }
        }

        private void butBack_Final_Click(object sender, EventArgs e)
        {
            Form1 mainForm = (Form1)Application.OpenForms["Form1"];

            if (mainForm != null)
            {
                mainForm.Show(); 
                this.Close();   
            }
            else
            {
                // في حال تم إغلاق الفورم الأولى تماماً من الذاكرة، ننشئ نسخة جديدة
                Form1 newMain = new Form1();
                newMain.Show();
                this.Close();
            }
        }
    }
}
