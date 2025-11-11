using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace form.cs
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        // متد انجام عملیات "ایجاد فایل جدید"
        private void HandleNewFile()
        {
            // کدهای واقعی ایجاد فایل جدید و پاک کردن txtContent اینجا قرار می‌گیرد.
            MessageBox.Show("عملکرد: ایجاد فایل جدید (Ctrl + N)", "اطلاع");
           textBox1.Clear();
        }

        // متد انجام عملیات "باز کردن فایل"
        private void HandleOpenFile()
        {
            // کدهای واقعی برای باز کردن فایل (مثلاً با استفاده از OpenFileDialog) اینجا قرار می‌گیرد.
            MessageBox.Show("عملکرد: باز کردن فایل (Ctrl + O)", "اطلاع");
        }

        // متد انجام عملیات "ذخیره فایل"
        private void HandleSaveFile()
        {
            // کدهای واقعی برای ذخیره فایل (مثلاً با استفاده از SaveFileDialog) اینجا قرار می‌گیرد.
            MessageBox.Show("عملکرد: ذخیره فایل (Ctrl + S)", "اطلاع");
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            
        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
// کد مربوط به رویداد 'KeyDown' برای تشخیص کلیدهای ترکیبی
            // بررسی می‌کنیم که آیا کلید 'Control' فشرده شده است.
            if (e.Control)
            {
                // تشخیص کلید ترکیبی Ctrl + N (ایجاد فایل جدید)
                if (e.KeyCode == Keys.N)
                {
                    HandleNewFile();
                    // این باعث می‌شود که رویداد به کنترل‌های دیگر ارسال نشود.
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                }
                // تشخیص کلید ترکیبی Ctrl + O (باز کردن فایل)
                else if (e.KeyCode == Keys.O)
                {
                    HandleOpenFile();
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                }
                // تشخیص کلید ترکیبی Ctrl + S (ذخیره فایل)
                else if (e.KeyCode == Keys.S)
                {
                    HandleSaveFile();
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                }
            }
        }
    }
    
}
