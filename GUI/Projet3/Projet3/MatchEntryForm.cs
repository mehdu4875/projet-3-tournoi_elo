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
            this.Size = new Size(350, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblJoueurA = new Label { Text = "Joueur A :", Location = new Point(20, 20), Width = 100 };
            cbPlayerA = new ComboBox { Location = new Point(130, 18), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblJoueurB = new Label { Text = "Joueur B :", Location = new Point(20, 60), Width = 100 };
            cbPlayerB = new ComboBox { Location = new Point(130, 58), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblResultat = new Label { Text = "Résultat :", Location = new Point(20, 100), Width = 100 };
            rbWinA = new RadioButton { Text = "Victoire Joueur A", Location = new Point(130, 100), Width = 150, Checked = true };
            rbDraw = new RadioButton { Text = "Match Nul", Location = new Point(130, 125), Width = 150 };
            rbWinB = new RadioButton { Text = "Victoire Joueur B", Location = new Point(130, 150), Width = 150 };

            Label lblKFactor = new Label { Text = "K-Factor :", Location = new Point(20, 190), Width = 100 };
            numKFactor = new NumericUpDown { Location = new Point(130, 188), Width = 60, Minimum = 10, Maximum = 50, Value = 32 };

            btnSubmit = new Button { Text = "Enregistrer", Location = new Point(20, 240), Size = new Size(290, 40) };
            btnSubmit.Click += new EventHandler(BtnSubmit_Click);

            this.Controls.AddRange(new Control[] { lblJoueurA, cbPlayerA, lblJoueurB, cbPlayerB, lblResultat, rbWinA, rbDraw, rbWinB, lblKFactor, numKFactor, btnSubmit });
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
            else { btnSubmit.Enabled = true; btnSubmit.Text = "Enregistrer"; }
        }
    }
}