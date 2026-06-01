using System;
using System.Collections.Generic;
using System.Drawing; // Pour utiliser les Point et Size
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Projet3
{
    // On précise que cette classe hérite de Form (c'est une fenêtre)
    public class RankingForm : Form
    {
        // Déclaration de nos éléments graphiques
        private DataGridView dgvRanking;
        private Button btnRefresh;

        public RankingForm()
        {
            // 1. Configuration de la fenêtre principale
            this.Text = "🏆 Classement Elo En Direct";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen; // Ouvre au centre de l'écran

            // 2. Création et configuration du Bouton
            btnRefresh = new Button();
            btnRefresh.Text = "Rafraîchir le classement";
            btnRefresh.Size = new Size(200, 40);
            btnRefresh.Location = new Point(20, 20); // Position (X, Y)
            btnRefresh.Click += new EventHandler(BtnRefresh_Click); // On lie l'événement du clic

            // 3. Création et configuration du Tableau (DataGridView)
            dgvRanking = new DataGridView();
            dgvRanking.Location = new Point(20, 80);
            dgvRanking.Size = new Size(540, 300);
            dgvRanking.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; // Le tableau s'agrandit si on étire la fenêtre
            dgvRanking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Les colonnes prennent toute la largeur
            dgvRanking.ReadOnly = true; // Empêche l'utilisateur d'écrire dans le tableau
            dgvRanking.AllowUserToAddRows = false;
            dgvRanking.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Sélectionne toute la ligne au clic

            // 4. On ajoute nos éléments à la fenêtre
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvRanking);

            // 5. On lie le chargement automatique au démarrage
            this.Load += new EventHandler(RankingForm_Load);
        }

        // --- ÉVÉNEMENTS ---

        private async void RankingForm_Load(object sender, EventArgs e)
        {
            await LoadRanking();
        }

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            await LoadRanking();
        }

        // --- LOGIQUE DE CHARGEMENT VIA L'API ---

        private async Task LoadRanking()
        {
            btnRefresh.Enabled = false;
            btnRefresh.Text = "Chargement...";

            // Appel à l'API Flask (assure-toi que ApiClient et Models sont bien créés comme vu précédemment)
            List<Player> ranking = await ApiClient.GetRankingAsync();
            dgvRanking.DataSource = ranking;

            // Personnalisation des colonnes générées automatiquement
            if (dgvRanking.Columns["id"] != null)
                dgvRanking.Columns["id"].Visible = false; // On cache la colonne ID
            
            if (dgvRanking.Columns["name"] != null)
                dgvRanking.Columns["name"].HeaderText = "Pseudo du Joueur";

            if (dgvRanking.Columns["elo"] != null)
                dgvRanking.Columns["elo"].HeaderText = "Score Elo";

            btnRefresh.Enabled = true;
            btnRefresh.Text = "Rafraîchir le classement";
        }
    }
}