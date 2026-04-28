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
using System.Linq.Expressions;
using System.Drawing.Text;
using System.Runtime;


namespace Cartify
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void butLogin_Click(object sender, EventArgs e)
        { 
            string fileName = "TextFile1.txt";

            // الحصول على البيانات من التكست بوكس وتجهيزها
            string inputUser = textName.Text.Trim();
            string inputPass = textPassword.Text.Trim();

            // التأكد إن الحقول مش فاضية 
            if (string.IsNullOrEmpty(inputUser) || string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("من فضلك أدخل اسم المستخدم وكلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isFound = false;

            try
            {
                if (File.Exists(fileName))
                {
                    // قراءة كل السطور من الملف
                    string[] allLines = File.ReadAllLines(fileName);

                    foreach (string line in allLines)
                    {
                        // تخطي السطور الفاضية لو موجودة في الملف
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        // فصل اليوزر عن الباسورد باستخدام الفاصلة (,)
                        string[] parts = line.Split(',');

                        if (parts.Length >= 2)
                        {
                            string fileUser = parts[0].Trim();
                            string filePass = parts[1].Trim();

                            // المقارنة (الدخول ينجح لو البيانات مطابقة تماماً)
                            if (inputUser == fileUser && inputPass == filePass)
                            {
                                isFound = true;
                                break;
                            }
                        }
                    }

                    if (isFound)
                    {
                        MessageBox.Show("أهلاً بك في كارتيفاي! تم الدخول بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form1 mainDashboard = new Form1();
                        mainDashboard.Show();
                        this.Hide(); 
                    }
                    else
                    {
                        MessageBox.Show("خطأ في اسم المستخدم أو كلمة المرور!", "فشل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("ملف البيانات غير موجود! تأكد من وجود TextFile1.txt", "خطأ نظام", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ غير متوقع: " + ex.Message);
            }

        }
            private void butForgetPassword_Click(object sender, EventArgs e)
            {
            MessageBox.Show("تلميح النظام: كلمة المرور الافتراضية للـ admin هي '13579f'.\nباقي الحسابات موجودة في ملف users.txt", "استعادة الوصول", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
    
    }
}
