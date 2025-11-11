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
namespace form.cs
{
    public partial class Form2 : Form
    {
        private string currentfilepath = string.Empty;
        private void performAutoSave()
        {
            if (string.IsNullOrEmpty(currentfilepath) && string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    File.WriteAllText(currentfilepath, textBox1.Text);
                    
                }
                catch(Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"autosave error:{ex.Message}");
                }
                
                }
                }
        public Form2()
        {

            InitializeComponent();

        }
        private void HandelNewFile()
        {

        }
        private void HndeleOpenFile()
        {

        }
        private void HndeleSaveFile()
        {

        }
        private void HndeleSaveAsFile()
        {

        }
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HandelNewFile();
            currentfilepath = string.Empty;
            AUTOSAVETIMER.Enabled = false;
            
        }
      

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HndeleOpenFile();
            if (OpenFileDialog.showdialog() == DialogResult.OK)
            {
                try
                {
                    currentfilepath = OpenFileDialog.fileName;
                    AUTOSAVETIMER.Enabled = true;
                }
                }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HndeleSaveFile();
            if (SaveFileDialog.showdialog() == DialogResult.OK)
            {
                try
                {
                    currentfilepath = SaveFileDialog.fileName;
                    AUTOSAVETIMER.Enabled = true;
                }
                }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HndeleSaveAsFile();
        }
        private void HandleSaveAsFile()
        {
            // ایجاد یک شیء SaveFileDialog (همیشه پنجره را باز می‌کند)
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                // اگر کاربر روی Save کلیک کرد
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // نوشتن محتوای TextBox در فایل انتخاب شده
                        File.WriteAllText(saveFileDialog.FileName, textBox1.Text);

                        // (اختیاری) در اینجا باید نام فایل جدید را ذخیره کنیم تا دفعه بعد Save، از آن استفاده کند.
                        // مثلاً، یک متغیر سراسری به نام currentFilePath را آپدیت کنید.
                        // currentFilePath = saveFileDialog.FileName; 

                        MessageBox.Show("فایل با موفقیت با نام جدید ذخیره شد.", "ذخیره موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در ذخیره فایل: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AUTOSAVETIMER_Tick(object sender, EventArgs e)
        {
            performAutoSave();
        }
    }
    }

    

