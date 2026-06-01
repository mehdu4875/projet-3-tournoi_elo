using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Projet3
{
    public class MatchEntryForm : Form
    {
        private ComboBox cbPlayerA;
        private ComboBox cbPlayerB;
        private RadioButton rbWinA;
        private RadioButton rbDraw;
        private RadioButton rbWinB;
        private NumericUpDown numKFactor;
        private Button btnSubmit;

        public MatchEntryForm()
        {
            this.Text = "Saisie d'un Match";
            this.Size = new Size(420, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // 🎨 THÈME
            Theme.ApplyToForm(this);

            Label lblTitle = new Label { Text = "⚔️ NOUVEL AFFRONTEMENT", Location = new Point(20, 20), Size = new Size(300, 30), Font = Theme.FontTitle, ForeColor = Theme.AccentGold };

            // Panel pour englober la sélection des joueurs (effet Card)
            Panel pnlPlayers = new Panel { Location = new Point(20, 70), Size = new Size(360, 160), BackColor = Theme.CardBackground, BorderStyle = BorderStyle.FixedSingle };
            
            Label lblJoueurA = new Label { Text = "Joueur A (Blancs) :", Location = new Point(15, 15), Width = 150, ForeColor = Theme.TextMuted };
            cbPlayerA = new ComboBox { Location = new Point(15, 40), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Theme.Background, ForeColor = Theme.TextMain, FlatStyle = FlatStyle.Flat };

            Label lblJoueurB = new Label { Text = "Joueur B (Noirs) :", Location = new Point(15, 85), Width = 150, ForeColor = Theme.TextMuted };
            cbPlayerB = new ComboBox { Location = new Point(15, 110), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Theme.Background, ForeColor = Theme.TextMain, FlatStyle = FlatStyle.Flat };
            pnlPlayers.Controls.AddRange(new Control[] { lblJoueurA, cbPlayerA, lblJoueurB, cbPlayerB });

            // Panel pour les résultats
            Panel pnlResult = new Panel { Location = new Point(20, 245), Size = new Size(360, 130), BackColor = Theme.CardBackground, BorderStyle = BorderStyle.FixedSingle };
            Label lblResultat = new Label { Text = "Résultat du match :", Location = new Point(15, 15), Width = 150, ForeColor = Theme.TextMuted };
            rbWinA = new RadioButton { Text = "Victoire Joueur A", Location = new Point(30, 45), Width = 150, Checked = true };
            rbDraw = new RadioButton { Text = "Match Nul", Location = new Point(30, 70), Width = 150 };
            rbWinB = new RadioButton { Text = "Victoire Joueur B", Location = new Point(30, 95), Width = 150 };
            pnlResult.Controls.AddRange(new Control[] { lblResultat, rbWinA, rbDraw, rbWinB });

            Label lblKFactor = new Label { Text = "K-Factor :", Location = new Point(20, 395), Width = 70, ForeColor = Theme.TextMuted };
            numKFactor = new NumericUpDown { Location = new Point(90, 393), Width = 60, Minimum = 10, Maximum = 50, Value = 32, BackColor = Theme.CardBackground, ForeColor = Theme.TextMain, BorderStyle = BorderStyle.FixedSingle };

            btnSubmit = new Button { Text = "ENREGISTRER LE MATCH", Location = new Point(20, 430), Size = new Size(360, 40) };
            Theme.StyleButton(btnSubmit, true);
            btnSubmit.Click += new EventHandler(BtnSubmit_Click);

            this.Controls.AddRange(new Control[] { lblTitle, pnlPlayers, pnlResult, lblKFactor, numKFactor, btnSubmit });
            this.Load += new EventHandler(MatchEntryForm_Load);
        }

        private async void MatchEntryForm_Load(object sender, EventArgs e)
        {
            List<Player> players = await ApiClient.GetPlayersAsync();
            cbPlayerA.DataSource = new List<Player>(players); cbPlayerA.DisplayMember = "name"; cbPlayerA.ValueMember = "id";
            cbPlayerB.DataSource = new List<Player>(players); cbPlayerB.DisplayMember = "name"; cbPlayerB.ValueMember = "id";
            if (cbPlayerB.Items.Count > 1) cbPlayerB.SelectedIndex = 1;
        }

        private async void BtnSubmit_Click(object sender, EventArgs e)
        {
            int playerA = (int)cbPlayerA.SelectedValue;
            int playerB = (int)cbPlayerB.SelectedValue;
            if (playerA == playerB) { MessageBox.Show("Erreur : Mêmes joueurs."); return; }

            double result = 0.5;
            if (rbWinA.Checked) result = 1.0;
            else if (rbWinB.Checked) result = 0.0;

            btnSubmit.Enabled = false; btnSubmit.Text = "Enregistrement...";
            bool success = await ApiClient.CreateMatchAsync(playerA, playerB, result, (int)numKFactor.Value);
            if (success) this.Close();
            else { btnSubmit.Enabled = true; btnSubmit.Text = "ENREGISTRER LE MATCH"; }
        }
    }
}