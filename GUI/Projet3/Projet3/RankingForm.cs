using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Projet3
{
    public class RankingForm : Form
    {
        private DataGridView dgvRanking;
        private Button btnRefresh;
        private Button btnNewMatch;

        public RankingForm()
        {
            this.Text = "ÉLITE TOURNAMENT - C# MANAGER";
            this.Size = new Size(650, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // 🎨 APPLICATION DU THÈME GLOBAL
            Theme.ApplyToForm(this);

            // Titre de la fenêtre
            Label lblTitle = new Label 
            { 
                Text = "🏆 CLASSEMENT MONDIAL", 
                Location = new Point(20, 20), 
                Size = new Size(300, 30), 
                Font = Theme.FontTitle,
                ForeColor = Theme.AccentGold 
            };

            btnRefresh = new Button { Text = "🔄 RAFRAÎCHIR", Size = new Size(140, 40), Location = new Point(310, 15) };
            Theme.StyleButton(btnRefresh);
            btnRefresh.Click += new EventHandler(BtnRefresh_Click);

            btnNewMatch = new Button { Text = "⚔️ + NOUVEAU MATCH", Size = new Size(160, 40), Location = new Point(455, 15) };
            Theme.StyleButton(btnNewMatch, true); // True = Style Doré
            btnNewMatch.Click += new EventHandler(BtnNewMatch_Click);

            dgvRanking = new DataGridView();
            dgvRanking.Location = new Point(20, 70);
            dgvRanking.Size = new Size(595, 420);
            dgvRanking.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRanking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRanking.ReadOnly = true;
            dgvRanking.AllowUserToAddRows = false;
            dgvRanking.RowHeadersVisible = false;
            dgvRanking.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRanking.DoubleClick += new EventHandler(DgvRanking_DoubleClick);

            // 🎨 APPLICATION DU THÈME AU TABLEAU
            Theme.StyleDataGridView(dgvRanking);

            this.Controls.AddRange(new Control[] { lblTitle, btnRefresh, btnNewMatch, dgvRanking });
            this.Load += new EventHandler(RankingForm_Load);
        }

        private async void RankingForm_Load(object sender, EventArgs e) => await LoadRanking();
        private async void BtnRefresh_Click(object sender, EventArgs e) => await LoadRanking();

        private async void BtnNewMatch_Click(object sender, EventArgs e)
        {
            using (var matchForm = new MatchEntryForm())
            {
                matchForm.ShowDialog(this);
            }
            await LoadRanking();
        }

        private void DgvRanking_DoubleClick(object sender, EventArgs e)
        {
            if (dgvRanking.CurrentRow != null)
            {
                Player selectedPlayer = (Player)dgvRanking.CurrentRow.DataBoundItem;
                using (var detailForm = new PlayerDetailForm(selectedPlayer.id))
                {
                    detailForm.ShowDialog(this);
                }
            }
        }

        private async Task LoadRanking()
        {
            btnRefresh.Enabled = btnNewMatch.Enabled = false;
            btnRefresh.Text = "Chargement...";

            List<Player> ranking = await ApiClient.GetRankingAsync();
            dgvRanking.DataSource = ranking;

            if (dgvRanking.Columns["id"] != null) dgvRanking.Columns["id"].Visible = false;
            if (dgvRanking.Columns["name"] != null) dgvRanking.Columns["name"].HeaderText = "PSEUDO DU JOUEUR";
            if (dgvRanking.Columns["elo"] != null) dgvRanking.Columns["elo"].HeaderText = "SCORE ELO";

            btnRefresh.Enabled = btnNewMatch.Enabled = true;
            btnRefresh.Text = "🔄 RAFRAÎCHIR";
        }
    }
}