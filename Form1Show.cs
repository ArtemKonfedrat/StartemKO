using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using StudentsApp.Models;

namespace StudentsApp
{
    public partial class Form1Show : Form
    {
        private ModelEF dbContext;

        public Form1Show()
        {
            InitializeComponent();
            dbContext = new ModelEF();
        }

        private void Form1Show_Load(object sender, EventArgs e)
        {
            LoadStudentsData();
        }

        private void LoadStudentsData()
        {
            try
            {
                var students = dbContext.Students.ToList();
                
                // Создаем DataTable для отображения данных
                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("Имя", typeof(string));
                dt.Columns.Add("Группа", typeof(string));
                dt.Columns.Add("Фото", typeof(byte[]));

                foreach (var student in students)
                {
                    dt.Rows.Add(student.ID, student.Name, student.Group_, student.Photo);
                }

                dataGridView1.DataSource = dt;
                
                // Настраиваем отображение DataGridView
                dataGridView1.Columns["ID"].Width = 50;
                dataGridView1.Columns["Имя"].Width = 150;
                dataGridView1.Columns["Группа"].Width = 100;
                
                // Скрываем колонку с фото (хранится как массив байтов)
                dataGridView1.Columns["Фото"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Открываем форму для добавления данных
            Form2AddData formAdd = new Form2AddData();
            formAdd.ShowDialog();
            
            // Обновляем данные после закрытия формы добавления
            LoadStudentsData();
        }
    }
}