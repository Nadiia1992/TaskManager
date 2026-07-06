using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;


namespace TaskManager
{
    class MyProcess
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Id}";
        }
    }
    
    public partial class Form1 : Form
    {
        private List<MyProcess> processList = new List<MyProcess>();

        public SynchronizationContext uiContext;
        public Form1()
        {
            InitializeComponent();
            uiContext = SynchronizationContext.Current;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await ShowAllProcess();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBox1.SelectedItem is MyProcess selected)
                {
                    var proc = Process.GetProcessById(selected.Id);
                    proc.Kill();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private async Task ShowAllProcess()
        {
            processList = await Task.Run(() =>
             Process.GetProcesses()
             .Select(p => new MyProcess
             {
                 Id = p.Id,
                 Name = p.ProcessName
             }).ToList());

                 try
                {
                uiContext.Send(d => listBox1.Items.Clear(), null);
                uiContext.Send(d => listBox1.Items.AddRange(processList.ToArray()), null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        
        private async void button1_Click(object sender, EventArgs e)
        {

           await ShowAllProcess();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Заповніть поле!");
                return;
            }
            try
            {
                Process proc = new Process();
                proc.StartInfo.FileName = textBox1.Text;
                proc.StartInfo.Arguments = Application.ExecutablePath;
                proc.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
