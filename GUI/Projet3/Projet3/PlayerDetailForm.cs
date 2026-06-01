using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Projet3
{
    public class PlayerDetailForm : Form
    {
        private int _playerId;
        private Label lblName;
        private Label lblCurrentElo;
        private DataGridView dgvHistory;
        private Panel pnlGraph;
        private List<int> _eloPoints = new List<int>();

        public PlayerDetailForm(int playerId)
        {
            _playerId = playerId;
            this.Text = "Profil du Joueur";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // 🎨 THÈME
            Theme.ApplyToForm(this);

            lblName = new Label { Location = new Point(20, 20), Font = Theme.FontTitle, ForeColor = Theme.AccentGold, Width = 400 };
            lblCurrentElo = new Label { Location = new Point(20, 55), Font = Theme.FontSubtitle, Width = 300, ForeColor = Theme.AccentBlue };

            Label lblHistTitle = new Label { Text = "📜 HISTORIQUE DES MATCHS", Location = new Point(20, 100), Font = Theme.FontBold, ForeColor = Theme.TextMuted, Width = 200 };

            dgvHistory = new DataGridView();
            dgvHistory.Location = new Point(20, 125);
            dgvHistory.Size = new Size(640, 180);
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Theme.StyleDataGridView(dgvHistory); // Thème du tableau

            Label lblGraphTitle = new Label { Text = "📈 ÉVOLUTION ELO", Location = new Point(20, 325), Font = Theme.FontBold, ForeColor = Theme.TextMuted, Width = 200 };
            
            pnlGraph = new Panel();
            pnlGraph.Location = new Point(20, 350);
            pnlGraph.Size = new Size(640, 180);
            pnlGraph.BackColor = Theme.CardBackground; // Fond carte sombre
            pnlGraph.BorderStyle = BorderStyle.None;
            pnlGraph.Paint += new PaintEventHandler(PnlGraph_Paint);

            this.Controls.AddRange(new Control[] { lblName, lblCurrentElo, lblHistTitle, dgvHistory, lblGraphTitle, pnlGraph });
            this.Load += new EventHandler(PlayerDetailForm_Load);
        }

        private async void PlayerDetailForm_Load(object sender, EventArgs e) => await LoadPlayerDetails();

        private async Task LoadPlayerDetails()
        {
            PlayerDetail detail = await ApiClient.GetPlayerDetailAsync(_playerId);
            if (detail == null) return;

            lblName.Text = detail.name.ToUpper();
            lblCurrentElo.Text = $"SCORE ACTUEL : {detail.elo}";

            var displayList = new List<object>();
            _eloPoints.Clear();
            _eloPoints.Add(1200); 

            foreach (var m in detail.history)
            {
                bool isPlayerA = (m.player_a_id == _playerId);
                int eloBefore = isPlayerA ? m.elo_a_before : m.elo_b_before;
                int eloAfter = isPlayerA ? m.elo_a_after : m.elo_b_after;
                _eloPoints.Add(eloAfter);

                string adversaire = isPlayerA ? $"Joueur #{m.player_b_id}" : $"Joueur #{m.player_a_id}";
                string resultatStr = (m.result == 0.5) ? "Match nul" : ((m.result == 1.0 && isPlayerA) || (m.result == 0.0 && !isPlayerA)) ? "Victoire" : "Défaite";

                displayList.Add(new { Date = m.date.Substring(0, 10), Resultat = resultatStr, Adversaire = adversaire, Evol = (eloAfter - eloBefore >= 0 ? "+" : "") + (eloAfter - eloBefore) });
            }

            displayList.Reverse();
            dgvHistory.DataSource = displayList;
            pnlGraph.Invalidate();
        }

        private void PnlGraph_Paint(object sender, PaintEventArgs e)
        {
            if (_eloPoints.Count < 2) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int numPoints = _eloPoints.Count;
            int width = pnlGraph.Width;
            int height = pnlGraph.Height;

            int maxElo = 1400, minElo = 1000;
            foreach (int val in _eloPoints) { if (val > maxElo) maxElo = val + 50; if (val < minElo) minElo = val - 50; }
            int eloRange = maxElo - minElo;

            Point[] pixels = new Point[numPoints];
            for (int i = 0; i < numPoints; i++)
            {
                int x = 40 + (i * (width - 60) / (numPoints - 1));
                int y = height - 20 - ((_eloPoints[i] - minElo) * (height - 40) / eloRange);
                pixels[i] = new Point(x, y);
            }

            // Grille très discrète
            using (Pen gridPen = new Pen(Theme.BorderColor, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawLine(gridPen, 40, height - 20, width - 20, height - 20);
                g.DrawLine(gridPen, 40, height / 2, width - 20, height / 2);
                g.DrawLine(gridPen, 40, 20, width - 20, 20);
            }

            g.DrawString(minElo.ToString(), Theme.FontNormal, new SolidBrush(Theme.TextMuted), 5, height - 25);
            g.DrawString(maxElo.ToString(), Theme.FontNormal, new SolidBrush(Theme.TextMuted), 5, 15);

            // Ligne du graphique (Cyberpunk Cyan)
            using (Pen linePen = new Pen(Theme.AccentBlue, 3))
            {
                g.DrawLines(linePen, pixels);
            }

            // Points du graphique
            foreach (var pt in pixels)
            {
                g.FillEllipse(new SolidBrush(Theme.Background), pt.X - 5, pt.Y - 5, 10, 10);
                g.FillEllipse(new SolidBrush(Theme.AccentGold), pt.X - 3, pt.Y - 3, 6, 6);
            }
        }
    }
}