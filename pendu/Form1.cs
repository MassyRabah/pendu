using System;
using System.Windows.Forms;

namespace pendu
{
    public partial class Form1 : Form
    {
        // Variable globale : le mot à deviner, rangé en majuscules.
        // Globale car elle sert dans txtMot_KeyPress, Joueur2 et btnTester_Click.
        private string motSecret;

        private int nbrErreurs = 0;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Prépare la phase 1 : le joueur 1 saisit le mot à deviner.
        /// </summary>
        private void Joueur1()
        {
            picPendu.Image = null;
            btnTester.Enabled = false;
            cboLettre.Enabled = false;
            txtMot.Enabled = true;
            txtMot.Text = "";
            lblLettresTestees.Text = "";
            ChoixDesLettres();
            txtMot.Focus();
            nbrErreurs = 0;
            lblResultat.Text = "";
        }

        /// <summary>
        /// Prépare la phase 2 : le joueur 2 cherche le mot.
        /// </summary>
        private void Joueur2()
        {
            // un tiret par lettre du mot secret
            txtMot.Text = "";
            for (int k = 0; k < motSecret.Length; k++)
            {
                txtMot.Text = txtMot.Text + "-";
            }

            btnTester.Enabled = true;
            cboLettre.Enabled = true;
            txtMot.Enabled = false;
            cboLettre.SelectedIndex = 0;
            cboLettre.Focus();
        }

        /// <summary>
        /// Remplit la liste avec les 26 lettres de A à Z.
        /// </summary>
        private void ChoixDesLettres()
        {
            cboLettre.Items.Clear();

            for (int k = 0; k <= 25; k++)
            {
                cboLettre.Items.Add((char)('A' + k));
            }
        }

        /// <summary>
        /// Chargement de la fenêtre : on démarre en phase 1.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            Joueur1();
        }

        /// <summary>
        /// Touche appuyée dans la zone du mot : Entrée valide le mot.
        /// </summary>
        private void txtMot_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string leMot = txtMot.Text;
                bool valide = true;

                // un mot vide est refusé
                if (leMot.Length == 0)
                {
                    valide = false;
                }

                // chaque caractère doit être une lettre sans accent
                for (int k = 0; k < leMot.Length; k++)
                {
                    char c = leMot[k];
                    if ((c < 'A' || c > 'Z') && (c < 'a' || c > 'z'))
                    {
                        valide = false;
                    }
                }

                if (valide)
                {
                    motSecret = leMot.ToUpper();
                    Joueur2();
                }
                else
                {
                    MessageBox.Show("Le mot ne doit contenir que des lettres sans accent.");
                    txtMot.Focus();
                }
            }
        }

        /// <summary>
        /// Clic sur TEST : on cherche la lettre choisie dans le mot.
        /// </summary>
        private void btnTester_Click(object sender, EventArgs e)
        {
            char lettre = (char)cboLettre.SelectedItem;
            bool trouve = false;

            // remplace chaque tiret par la lettre, à toutes ses positions
            for (int k = 0; k < motSecret.Length; k++)
            {
                if (motSecret[k] == lettre)
                {
                    txtMot.Text = txtMot.Text.Remove(k, 1);
                    txtMot.Text = txtMot.Text.Insert(k, lettre.ToString());
                    trouve = true;
                }
            }

            if (trouve == false)
            {
                nbrErreurs++;
                picPendu.Image = (Image)Properties.Resources.ResourceManager.GetObject("pendu" + nbrErreurs.ToString());
            }

            // garde une trace de la lettre et l'enlève de la liste
            lblLettresTestees.Text = lblLettresTestees.Text + lettre;
            cboLettre.Items.Remove(lettre);

            // resélectionne la première lettre restante
            if (cboLettre.Items.Count > 0)
            {
                cboLettre.SelectedIndex = 0;
            }

            if (nbrErreurs == 10)
            {
                txtMot.Text = motSecret;
                lblResultat.Text = "PERDU";
                btnTester.Enabled = false;
                cboLettre.Enabled = false;
            }
            else if (txtMot.Text.IndexOf("-") == -1)
            {
                lblResultat.Text = "GAGNÉ";
                btnTester.Enabled = false;
                cboLettre.Enabled = false;
            }
        }

        /// <summary>
        /// Clic sur Rejouer : retour à la phase 1.
        /// </summary>
        private void btnRejouer_Click(object sender, EventArgs e)
        {
            Joueur1();
        }
    }
}
