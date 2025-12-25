using System;
using System.IO;
using System.Windows.Forms;
using StudentsApp.Models;

namespace StudentsApp
{
    public partial class Form2AddData : Form
    {
        private ModelEF dbContext;
        private byte[] photoBytes;

        public Form2AddData()
        {
            InitializeComponent();
            dbContext = new ModelEF();
            photoBytes = null;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBoxPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                    openFileDialog.FilterIndex = 1;
                    openFileDialog.RestoreDirectory = true;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog.FileName;
                        
                        // Загружаем изображение в PictureBox
                        pictureBoxPhoto.Image = System.Drawing.Image.FromFile(filePath);
                        
                        // Конвертируем изображение в массив байтов
                        photoBytes = File.ReadAllBytes(filePath);
                        
                        labelFileName.Text = Path.GetFileName(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем введенные данные
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    MessageBox.Show("Введите имя студента", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxGroup.Text))
                {
                    MessageBox.Show("Введите группу студента", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Создаем нового студента
                Student newStudent = new Student
                {
                    Name = textBoxName.Text.Trim(),
                    Group_ = textBoxGroup.Text.Trim(),
                    Photo = photoBytes
                };

                // Добавляем в базу данных
                dbContext.Students.Add(newStudent);
                dbContext.SaveChanges();

                MessageBox.Show("Данные успешно сохранены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем форму
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            textBoxName.Clear();
            textBoxGroup.Clear();
            pictureBoxPhoto.Image = null;
            labelFileName.Text = "Файл не выбран";
            photoBytes = null;
            textBoxName.Focus();
        }

        private void Form2AddData_FormClosing(object sender, FormClosingEventArgs e)
        {
            dbContext.Dispose();
        }
    }
}