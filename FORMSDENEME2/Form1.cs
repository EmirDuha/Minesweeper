using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FORMSDENEME2
{

    public partial class MainMenu : Form
    {

        //CONSTRUCTOR
        public MainMenu()
        {
            InitializeComponent();
        }

        //MENU VARIABLES
        string name;
        int mineNum;
        int gridSize;

        //ISVISIBLE STATEMENTS
        int isVisible_1;
        int isVisible_2;
        int isVisible_3;

        //TEXTBOX1 ENTER FUNCTION
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(textBox1.Text))
                {
                    name = textBox1.Text;
                    pictureBox1.Visible = true;
                    pictureBox4.Visible = false;
                    isVisible_1 = 1;
                }
                else
                {
                    pictureBox4.Visible = true;
                    pictureBox1.Visible = false;
                    isVisible_1 = 0;
                }
            }
        }

        //COMBOBOX1 ENTER FUNCTION
        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(comboBox1.Text, out int size) && 10 <= size && size <= 30)
                {
                    gridSize = size;
                    pictureBox3.Visible = true;
                    pictureBox6.Visible = false;
                    isVisible_3 = 1;
                }
                else
                {
                    pictureBox6.Visible = true;
                    pictureBox3.Visible = false;
                    isVisible_3 = 0;
                }
            }
        }

        //TEXTBOX2 ENTER FUNCTION
        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //Field size must be entered first, mine number depends on it
                if (isVisible_3 != 1)
                {
                    labelError.Text = "Please enter the field size first!";
                }

                if (isVisible_3 != 1 || !int.TryParse(textBox2.Text, out int mines) || mines < 10)
                {
                    pictureBox5.Visible = true;
                    pictureBox2.Visible = false;
                    isVisible_2 = 0;
                    return;
                }

                int maxMines = gridSize * gridSize - 1;
                if (mines > maxMines)
                {
                    mines = maxMines;
                    textBox2.Text = mines.ToString();
                }

                mineNum = mines;
                pictureBox2.Visible = true;
                pictureBox5.Visible = false;
                isVisible_2 = 1;
            }
        }

        //BUTTONSTART CLICK FUNCTION
        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (isVisible_1 == 1 && isVisible_2 == 1 && isVisible_3 == 1 && mineNum < gridSize * gridSize)
            {
                labelError.Text = "";
                this.Hide();
                Form2 form2 = new Form2(name, mineNum, gridSize, this);
                form2.Show();
            }
            else
            {
                labelError.Text = "Please fill all the boxes correctly!";
            }
        }
    }
}