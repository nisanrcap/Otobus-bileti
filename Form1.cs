using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otobusBilet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Button[]  a = new Button[16];
        string sayac = "";
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        int s = 0;
        private Button[] button;
        private void sender(object sender, EventArgs e)
        {

           button = new Button[16] { button1, button2, button3, button4, button5, button6, button7 , button8, button9, button10, button11, button12,button13, button14, button15, button16};

            Button btn = (Button)sender;
            for (int i = 0; i < button.Length; i++)
            {
                button[i].BackColor = Color.White;
            }
            btn.BackColor = Color.Red;
            int b = btn.TabIndex;

        }

        private void button17_Click(object sender, EventArgs e)
        {
            
            for (int i = 0; i < button. Length; i++)
            {
                if (button[i].BackColor == Color.Red)
                {
                    if (comboBox1.SelectedItem.ToString()=="Kadın")
                    {
                        button[i].BackgroundImage = Image.FromFile(Application.StartupPath + "\\Kadın.png");
                    }
                    else if (comboBox1.SelectedItem.ToString() == "Erkek")
                    {
                        button[i].BackgroundImage = Image.FromFile(Application.StartupPath + "\\Erkek.png");
                        button[i].BackgroundImage = Image.FromFile(Application.StartupPath + "\\");
                        button[i].BackColor =Color.Black;
                    }
                    listBox1.Items.Add(textBox1.Text+" "+textBox2.Text+" "+textBox3.Text+" "+comboBox1.Text+" "+button[i].Text);
                }
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            
        }
    }
}
