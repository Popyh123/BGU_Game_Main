using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BGU_Game
{
    public partial class Form1 : Form
    {
        bool isXTurn = true; 
        int turnCount = 0;
        int scoreX = 0;
        int scoreO = 0;

        Color colorX = Color.Red;
        Color colorO = Color.Blue;

        public Form1()
        {
            InitializeComponent();
            UpdateScoreLabels();
        }
        private void OnButtonClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Text != "") return;

            btn.Text = isXTurn ? "X" : "O";
            btn.ForeColor = isXTurn ? colorX : colorO;
            turnCount++;

            CheckWinner();

            if (turnCount != 0)
            {
                isXTurn = !isXTurn;
            }
        }
        private void CheckWinner()
        {
            bool thereIsAWinner = false;

            // Проверка горизонталей
            if ((button1.Text == button2.Text) && (button2.Text == button3.Text) && (button1.Text != "")) thereIsAWinner = true;
            else if ((button4.Text == button5.Text) && (button5.Text == button6.Text) && (button4.Text != "")) thereIsAWinner = true;
            else if ((button7.Text == button8.Text) && (button8.Text == button9.Text) && (button7.Text != "")) thereIsAWinner = true;

            // Проверка вертикалей
            else if ((button1.Text == button4.Text) && (button4.Text == button7.Text) && (button1.Text != "")) thereIsAWinner = true;
            else if ((button2.Text == button5.Text) && (button5.Text == button8.Text) && (button2.Text != "")) thereIsAWinner = true;
            else if ((button3.Text == button6.Text) && (button6.Text == button9.Text) && (button3.Text != "")) thereIsAWinner = true;

            // Проверка диагоналей
            else if ((button1.Text == button5.Text) && (button5.Text == button9.Text) && (button1.Text != "")) thereIsAWinner = true;
            else if ((button3.Text == button5.Text) && (button5.Text == button7.Text) && (button3.Text != "")) thereIsAWinner = true;

            if (thereIsAWinner)
            {
                string winner = isXTurn ? "Крестики" : "Нолики";
                MessageBox.Show($"{winner} победили!", "Победа!");

                if (isXTurn) scoreX++; else scoreO++;
                UpdateScoreLabels();

                ResetGame();
            }

            else if (turnCount == 9)
            {
                MessageBox.Show("Ничья!", "Конец игры");
                UpdateScoreLabels();
                ResetGame();
            }
        }
        private void ResetGame()
        {
            isXTurn = true;
            turnCount = 0;

            foreach (Control c in panel1.Controls)
            {
                if (c is Button btn)
                {
                    btn.Text = "";
                    btn.ForeColor = Color.Black;
                }
            }
        }

        private void UpdateScoreLabels()
        {
            if (labelScoreX != null) labelScoreX.Text = $"X: {scoreX}";
            if (labelScoreO != null) labelScoreO.Text = $"O: {scoreO}";
        }

        private void btnChooseColorX_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                colorX = colorDialog1.Color;
            }
        }
        private void btnChooseColorO_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                colorO = colorDialog1.Color;
            }
        }
    }
}
