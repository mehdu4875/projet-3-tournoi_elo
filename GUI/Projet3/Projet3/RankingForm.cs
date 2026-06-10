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
            this.Text = "Gestionnaire de Tournoi";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnRefresh = new Button { Text = "Rafraîchir", Size = new Size(100, 30), Location = new Point(20, 20) };
            btnRefresh.Click += new EventHandler(BtnRefresh_Click);

            btnNewMatch = new Button { Text = "Nouveau Match", Size = new Size(120, 30), Location = new Point(130, 20) };
            btnNewMatch.Click += new EventHandler(BtnNewMatch_Click);

            dgvRanking = new DataGridView();
            dgvRanking.Location = new Point(20, 70);
            dgvRanking.Size = new Size(540, 370);
            dgvRanking.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRanking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRanking.ReadOnly = true;
            dgvRanking.AllowUserToAddRows = false;
            dgvRanking.RowHeadersVisible = false;
            dgvRanking.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRanking.DoubleClick += new EventHandler(DgvRanking_DoubleClick);

            this.Controls.AddRange(new Control[] { btnRefresh, btnNewMatch, dgvRanking });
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
            if (dgvRanking.Columns["name"] != null) dgvRanking.Columns["name"].HeaderText = "Pseudo";
            if (dgvRanking.Columns["elo"] != null) dgvRanking.Columns["elo"].HeaderText = "Score ELO";

            btnRefresh.Enabled = btnNewMatch.Enabled = true;
            btnRefresh.Text = "Rafraîchir";
        }
    }
}