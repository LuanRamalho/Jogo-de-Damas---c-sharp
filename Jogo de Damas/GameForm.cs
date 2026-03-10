using System;
using System.Drawing;
using System.Windows.Forms;

namespace JogoDamas
{
    public class GameForm : Form
    {
        private const int Tamanho = 8;
        private Button[,] casas = new Button[Tamanho, Tamanho];
        // 0: Vazio | 1: Branco | 2: Preto | 3: Dama Branca | 4: Dama Preta
        private int[,] tabuleiro = new int[Tamanho, Tamanho];
        private Point? selecionada = null;
        private int turno = 1; 
        private bool contraCPU;
        private bool emSequenciaDeCaptura = false;

        public GameForm(bool cpu)
        {
            this.contraCPU = cpu;
            this.Text = "Damas - Regras Oficiais";
            this.Size = new Size(500, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            InicializarTabuleiro();
        }

        private void InicializarTabuleiro()
        {
            for (int r = 0; r < Tamanho; r++)
            {
                for (int c = 0; c < Tamanho; c++)
                {
                    Button b = new Button
                    {
                        Size = new Size(60, 60),
                        Location = new Point(c * 60, r * 60),
                        BackColor = (r + c) % 2 == 0 ? Color.Beige : Color.SaddleBrown,
                        FlatStyle = FlatStyle.Flat
                    };
                    b.Tag = new Point(r, c);
                    b.Click += Casa_Click;

                    if ((r + c) % 2 != 0)
                    {
                        if (r < 3) tabuleiro[r, c] = 2; 
                        else if (r > 4) tabuleiro[r, c] = 1; 
                    }
                    casas[r, c] = b;
                    this.Controls.Add(b);
                }
            }
            AtualizarInterface();
        }

        private void AtualizarInterface()
        {
            for (int r = 0; r < Tamanho; r++)
            {
                for (int c = 0; c < Tamanho; c++)
                {
                    int peca = tabuleiro[r, c];
                    if (peca == 1) casas[r, c].Text = "⚪";
                    else if (peca == 2) casas[r, c].Text = "⚫";
                    else if (peca == 3) casas[r, c].Text = "👑\n⚪"; // Coroa na peça branca
                    else if (peca == 4) casas[r, c].Text = "👑\n⚫"; // Coroa na peça preta
                    else casas[r, c].Text = "";

                    casas[r, c].Font = new Font("Arial", peca > 2 ? 14 : 20, FontStyle.Bold);
                }
            }
        }

        private void Casa_Click(object? sender, EventArgs e) // Adicionado '?' para evitar o warning CS8622
        {
            if (sender is not Button b) return; // Checagem de segurança
            
            // Casting seguro para evitar o warning CS8605
            if (b.Tag is Point p) 
            {
                if (selecionada == null)
                {
                    if (EhPecaDoTurno(p) && !emSequenciaDeCaptura)
                    {
                        selecionada = p;
                        b.BackColor = Color.Cyan;
                    }
                }
                else
                {
                    int resultado = TentarMover(selecionada.Value, p);
                    if (resultado > 0)
                    {
                        PromoverParaDama(p);
                        ResetarCores();
                        AtualizarInterface();
                        VerificarVencedor();

                        if (resultado == 2 && TemCapturaDisponivel(p))
                        {
                            selecionada = p;
                            casas[p.X, p.Y].BackColor = Color.Cyan;
                            emSequenciaDeCaptura = true;
                        }
                        else
                        {
                            selecionada = null;
                            emSequenciaDeCaptura = false;
                            TrocarTurno();
                            if (contraCPU && turno == 2) IniciarIA();
                        }
                    }
                    else if (!emSequenciaDeCaptura)
                    {
                        ResetarCores();
                        selecionada = null;
                    }
                }
            }
        }

        private bool EhPecaDoTurno(Point p) => 
            (turno == 1 && (tabuleiro[p.X, p.Y] == 1 || tabuleiro[p.X, p.Y] == 3)) ||
            (turno == 2 && (tabuleiro[p.X, p.Y] == 2 || tabuleiro[p.X, p.Y] == 4));

        private int TentarMover(Point de, Point para)
        {
            if (tabuleiro[para.X, para.Y] != 0) return 0;
            int distFila = para.X - de.X, distCol = para.Y - de.Y;
            int absFila = Math.Abs(distFila), absCol = Math.Abs(distCol);
            if (absFila != absCol) return 0;

            int peca = tabuleiro[de.X, de.Y];
            if (peca > 2) return MoverDama(de, para, peca, absFila, distFila, distCol);

            if (!emSequenciaDeCaptura && distFila == (turno == 1 ? -1 : 1) && absCol == 1)
            {
                tabuleiro[para.X, para.Y] = peca; tabuleiro[de.X, de.Y] = 0; return 1;
            }
            if (absFila == 2 && absCol == 2)
            {
                int mx = (de.X + para.X) / 2, my = (de.Y + para.Y) / 2;
                if (tabuleiro[mx, my] != 0 && !EhAliada(tabuleiro[mx, my]))
                {
                    tabuleiro[para.X, para.Y] = peca; tabuleiro[de.X, de.Y] = 0; tabuleiro[mx, my] = 0; return 2;
                }
            }
            return 0;
        }

        private int MoverDama(Point de, Point para, int peca, int absFila, int df, int dc)
        {
            int sx = df > 0 ? 1 : -1, sy = dc > 0 ? 1 : -1, capturas = 0;
            Point pCap = new Point(-1, -1);
            for (int i = 1; i < absFila; i++)
            {
                int cx = de.X + (i * sx), cy = de.Y + (i * sy);
                if (tabuleiro[cx, cy] != 0)
                {
                    if (EhAliada(tabuleiro[cx, cy])) return 0;
                    capturas++; pCap = new Point(cx, cy);
                }
            }
            if (capturas == 0 && !emSequenciaDeCaptura) { tabuleiro[para.X, para.Y] = peca; tabuleiro[de.X, de.Y] = 0; return 1; }
            if (capturas == 1) { tabuleiro[para.X, para.Y] = peca; tabuleiro[de.X, de.Y] = 0; tabuleiro[pCap.X, pCap.Y] = 0; return 2; }
            return 0;
        }

        private void VerificarVencedor()
        {
            int brancas = 0, pretas = 0;
            for (int r = 0; r < Tamanho; r++)
                for (int c = 0; c < Tamanho; c++)
                {
                    if (tabuleiro[r, c] == 1 || tabuleiro[r, c] == 3) brancas++;
                    if (tabuleiro[r, c] == 2 || tabuleiro[r, c] == 4) pretas++;
                }

            if (brancas == 0) ExibirVitoria("As peças pretas venceram!");
            else if (pretas == 0) ExibirVitoria("As peças brancas venceram!");
        }

        private void ExibirVitoria(string mensagem)
        {
            MessageBox.Show(mensagem, "Fim de Jogo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private bool EhAliada(int p) => (turno == 1 && (p == 1 || p == 3)) || (turno == 2 && (p == 2 || p == 4));
        private void PromoverParaDama(Point p) { if ((turno == 1 && p.X == 0) || (turno == 2 && p.X == Tamanho - 1)) tabuleiro[p.X, p.Y] = (turno == 1 ? 3 : 4); }
        private void TrocarTurno() => turno = (turno == 1) ? 2 : 1;
        private void ResetarCores() { for (int r = 0; r < Tamanho; r++) for (int c = 0; c < Tamanho; c++) casas[r, c].BackColor = (r + c) % 2 == 0 ? Color.Beige : Color.SaddleBrown; }

        private bool TemCapturaDisponivel(Point p)
        {
            int[] dx = { 2, 2, -2, -2 }, dy = { 2, -2, 2, -2 };
            for (int i = 0; i < 4; i++)
            {
                int nx = p.X + dx[i], ny = p.Y + dy[i];
                if (nx >= 0 && nx < Tamanho && ny >= 0 && ny < Tamanho)
                {
                    int mx = (p.X + nx) / 2, my = (p.Y + ny) / 2;
                    if (tabuleiro[nx, ny] == 0 && tabuleiro[mx, my] != 0 && !EhAliada(tabuleiro[mx, my])) return true;
                }
            }
            return false;
        }

        private void IniciarIA()
        {
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 600 };
            t.Tick += (s, e) => { t.Stop(); MovimentoCPU(); };
            t.Start();
        }

        private void MovimentoCPU()
        {
            for (int r = 0; r < Tamanho; r++)
                for (int c = 0; c < Tamanho; c++)
                    if (tabuleiro[r, c] == 2 || tabuleiro[r, c] == 4)
                    {
                        Point de = new Point(r, c);
                        for (int dr = -2; dr <= 2; dr++)
                            for (int dc = -2; dc <= 2; dc++)
                            {
                                Point para = new Point(r + dr, c + dc);
                                if (para.X >= 0 && para.X < Tamanho && para.Y >= 0 && para.Y < Tamanho)
                                {
                                    int res = TentarMover(de, para);
                                    if (res > 0) { 
                                        PromoverParaDama(para); 
                                        AtualizarInterface();
                                        VerificarVencedor();
                                        if (res == 2 && TemCapturaDisponivel(para)) { emSequenciaDeCaptura = true; MovimentoCPU(); }
                                        else { emSequenciaDeCaptura = false; TrocarTurno(); }
                                        return;
                                    }
                                }
                            }
                    }
        }
    }
}