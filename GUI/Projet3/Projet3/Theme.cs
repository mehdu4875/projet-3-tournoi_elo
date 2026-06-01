using System.Drawing;
using System.Windows.Forms;

namespace Projet3
{
    public static class Theme
    {
        // --- LA PALETTE DE COULEURS ---
        public static readonly Color Background = Color.FromArgb(9, 9, 11); // Noir profond
        public static readonly Color CardBackground = Color.FromArgb(18, 18, 23); // Gris très sombre
        public static readonly Color TextMain = Color.FromArgb(244, 244, 245); // Blanc cassé
        public static readonly Color TextMuted = Color.FromArgb(161, 161, 170); // Gris clair
        public static readonly Color AccentGold = Color.FromArgb(212, 175, 55); // Or luxe
        public static readonly Color AccentBlue = Color.FromArgb(0, 240, 255); // Cyan néon
        public static readonly Color BorderColor = Color.FromArgb(39, 39, 42); // Bordure discrète

        // --- LES POLICES ---
        public static readonly Font FontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 11, FontStyle.Regular);
        public static readonly Font FontNormal = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 10, FontStyle.Bold);

        // --- FONCTIONS DE STYLE AUTOMATIQUE ---
        
        // Applique le thème sombre à toute la fenêtre
        public static void ApplyToForm(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = TextMain;
            form.Font = FontNormal;
        }

        // Relooke les boutons pour qu'ils soient plats et élégants
        public static void StyleButton(Button btn, bool isGold = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.BackColor = CardBackground;
            btn.ForeColor = isGold ? AccentGold : TextMain;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;

            // Petit effet au survol
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 35);
        }

        // Relooke complètement le tableau DataGridView (la partie la plus difficile en Windows Forms)
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = CardBackground;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderColor;
            
            // Style de l'en-tête des colonnes
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Background;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = AccentGold;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 15, 10, 15);

            // Style des lignes de données
            dgv.DefaultCellStyle.BackColor = CardBackground;
            dgv.DefaultCellStyle.ForeColor = TextMain;
            dgv.DefaultCellStyle.SelectionBackColor = AccentGold;
            dgv.DefaultCellStyle.SelectionForeColor = Background;
            dgv.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgv.RowTemplate.Height = 40; // Lignes plus aérées
        }
    }
}