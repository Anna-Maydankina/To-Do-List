using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace To_Do_List
{
    public partial class Form1 : Form
    {
        private string dataFile = "tasks.json";
        public Form1()
        {
            InitializeComponent();
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Add("Задачи", 350);
            listView1.Columns.Add("Статус", 120);
            listView1.Columns.Add("Создана", 150);
            LoadTasks();
        }
        public class TaskItem
        {
            public string Title { get; set; }
            public string Status { get; set; }
            public DateTime CreatedTime { get; set; }
        }
        private void SaveTasks()
        {
            try
            {
                List<TaskItem> taskToSave = new List<TaskItem>();
                foreach (ListViewItem item in listView1.Items)
                {
                    taskToSave.Add(new TaskItem
                    {
                        Title = item.Text,
                        Status = item.SubItems[1].Text,
                        CreatedTime = DateTime.Parse(item.SubItems[2].Text)
                    });

                }
                string json = JsonConvert.SerializeObject(taskToSave, Formatting.Indented);
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex) {
            MessageBox.Show($"Ошибка сохранения:{ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void LoadTasks()
        {
            if (!File.Exists(dataFile)) return;
            try
            {
                string json = File.ReadAllText(dataFile);
                List<TaskItem> tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json);
                if (tasks != null)
                {
                    foreach (var task in tasks)
                    {
                        ListViewItem item = new ListViewItem(task.Title);
                        item.SubItems.Add(task.Status);
                        item.SubItems.Add(task.CreatedTime.ToString("dd.MM.yyyy HH:mm"));
                        listView1.Items.Add(item);
                    }
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Ошибка загрузки:{ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void button_add_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Нет задачи!", "ОШИБКА",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           ListViewItem item = new ListViewItem(textBox1.Text.Trim());
            listView1.Items.Add(item);
            item.SubItems.Add("Выполняется");
            item.SubItems.Add(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));


            textBox1.Clear();
            textBox1.Focus();
            SaveTasks();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите задачу, чтобы удалить.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            listView1.SelectedItems[0].Remove();
            SaveTasks();
        }


        private void button_complete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите задачу, чтобы выполнить.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem selectedItem = listView1.SelectedItems[0];
            selectedItem.SubItems[1].Text = "Выполнено";
            SaveTasks();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveTasks();
        }
    }
}
