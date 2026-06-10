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

        public PlayerDetailForm(int playerId)
        {
            _playerId = playerId;
            this.Text = "Détails du Joueur";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblName = new Label { Location = new Point(20, 20), Font = new Font("Segoe UI", 14, FontStyle.Bold), Width = 300 };
            lblCurrentElo = new Label { Location = new Point(20, 50), Font = new Font("Segoe UI", 10), Width = 300 };

            Label lblHistTitle = new Label { Text = "Historique des matchs :", Location = new Point(20, 90), Width = 200 };

            dgvHistory = new DataGridView();
            dgvHistory.Location = new Point(20, 115);
            dgvHistory.Size = new Size(440, 220);
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.AddRange(new Control[] { lblName, lblCurrentElo, lblHistTitle, dgvHistory });
            this.Load += new EventHandler(PlayerDetailForm_Load);
        }

        private async void PlayerDetailForm_Load(object sender, EventArgs e) => await LoadPlayerDetails();

        private async Task LoadPlayerDetails()
        {
            PlayerDetail detail = await ApiClient.GetPlayerDetailAsync(_playerId);
            if (detail == null) return;

            lblName.Text = detail.name;
            lblCurrentElo.Text = $"Score ELO : {detail.elo}";

            var displayList = new List<object>();

            foreach (var m in detail.history)
            {
                bool isPlayerA = (m.player_a_id == _playerId);
                int eloBefore = isPlayerA ? m.elo_a_before : m.elo_b_before;
                int eloAfter = isPlayerA ? m.elo_a_after : m.elo_b_after;

                string adversaire = isPlayerA ? $"Joueur #{m.player_b_id}" : $"Joueur #{m.player_a_id}";
                string resultatStr = (m.result == 0.5) ? "Nul" : ((m.result == 1.0 && isPlayerA) || (m.result == 0.0 && !isPlayerA)) ? "Victoire" : "Défaite";

                displayList.Add(new { Date = m.date.Substring(0, 10), Resultat = resultatStr, Adversaire = adversaire, Evolution = (eloAfter - eloBefore >= 0 ? "+" : "") + (eloAfter - eloBefore) });
            }

            displayList.Reverse();
            dgvHistory.DataSource = displayList;
        }
    }
}