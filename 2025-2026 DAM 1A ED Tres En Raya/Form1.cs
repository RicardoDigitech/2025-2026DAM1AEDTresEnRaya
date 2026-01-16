using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAM_1A_ED_Tres_En_Raya
{
    public partial class Form1 : Form
    {
        private Button[,] botones;
        private int fichasX;
        private int fichasO;
        private bool turnoX;

        public Form1()
        {
            InitializeComponent();

            botones = new Button[3, 3];
            fichasX = 4;
            fichasO = 4;
            turnoX = true;

            for (int i = 0; i < botones.GetLength(0); i++)
            {
                for (int j = 0; j < botones.GetLength(1); j++)
                {
                    botones[i, j] = new Button();

                    botones[i, j].Width = 100;
                    botones[i, j].Height = 100;

                    botones[i, j].Top = (i + 1) * 100;
                    botones[i, j].Left = j * 100;

                    botones[i, j].Tag = "" + i + "" + j;
                    botones[i, j].BackgroundImageLayout = ImageLayout.Zoom;

                    botones[i, j].Click += new EventHandler(botonPulsado);

                    this.Controls.Add(botones[i, j]);
                }
            }
        }

        private void botonPulsado(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            string tag = (string)boton.Tag;

            if (tag.Equals("X") || tag.Equals("O"))
            {
                MessageBox.Show("Casilla ocupada.");
                return;
            }

            string ficha = turnoX ? "X" : "O";
            string fichaSiguiente = turnoX ? "O" : "X";
            Image img = turnoX ? Properties.Resources.X : Properties.Resources.O;
            Image imgSiguiente = turnoX ? Properties.Resources.O : Properties.Resources.X;

            if (turnoX)
            {
                if (fichasX > 0)
                {
                    fichasX--;
                }
                else
                {
                    MessageBox.Show("No le quedan fichas al jugador.");
                }
            }
            else
            {
                if (fichasO > 0)
                {

                    fichasO--;
                }
                else
                {
                    MessageBox.Show("No le quedan fichas al jugador.");
                }
            }

            boton.Tag = ficha;
            boton.BackgroundImage = img;
            lblTurno.Text = "Turno de " + fichaSiguiente;
            imgTurno.Image = imgSiguiente;
            comprobarSiHayGanador();
            turnoX = !turnoX;
        }

        private void comprobarSiHayGanador()
        {
            // FILAS
            for (int i = 0; i < botones.GetLength(0); i++)
            {

                if (botones[i, 0].Tag.Equals(botones[i, 1].Tag) &&
                    botones[i, 1].Tag.Equals(botones[i, 2].Tag))
                {
                    MessageBox.Show("Ha ganado " + botones[i, 0].Tag);
                    Application.Exit();
                }
            }

            // COLUMNAS
            for (int j = 0; j < botones.GetLength(1); j++)
            {

                if (botones[0, j].Tag.Equals(botones[1, j].Tag) &&
                    botones[1, j].Tag.Equals(botones[2, j].Tag))
                {
                    MessageBox.Show("Ha ganado " + botones[0, j].Tag);
                    Application.Exit();
                }
            }

            // DIAGONALES
            if (botones[0, 0].Tag.Equals(botones[1, 1].Tag) &&
                    botones[1, 1].Tag.Equals(botones[2, 2].Tag))
            {
                MessageBox.Show("Ha ganado " + botones[0, 0].Tag);
                Application.Exit();
            }

            if (botones[2, 0].Tag.Equals(botones[1, 1].Tag) &&
                    botones[1, 1].Tag.Equals(botones[0, 2].Tag))
            {
                MessageBox.Show("Ha ganado " + botones[2, 0].Tag);
                Application.Exit();
            }
        }

        private void lblTurno_Click(object sender, EventArgs e)
        {

        }
    }
}
