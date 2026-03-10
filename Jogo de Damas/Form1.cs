using System;
using System.Drawing;
using System.Windows.Forms;

namespace JogoDamas;

public class MenuForm : Form
{
    public MenuForm()
    {
        Text = "Damas Tradicional - Menu";
        Size = new Size(300, 200);
        StartPosition = FormStartPosition.CenterScreen;

        Button btnPvP = new Button { Text = "Jogador vs Jogador", Dock = DockStyle.Top, Height = 60 };
        Button btnPvE = new Button { Text = "Jogador vs Máquina", Dock = DockStyle.Top, Height = 60 };

        btnPvP.Click += (s, e) => IniciarJogo(false);
        btnPvE.Click += (s, e) => IniciarJogo(true);

        Controls.Add(btnPvE);
        Controls.Add(btnPvP);
    }

    private void IniciarJogo(bool contraCPU)
    {
        GameForm jogo = new GameForm(contraCPU);
        this.Hide();
        jogo.ShowDialog();
        this.Close();
    }
}