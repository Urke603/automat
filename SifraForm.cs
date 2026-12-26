using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Automat;

public class SifraForm : Form
{
    private readonly TextBox unosSifre;
    public string UnetaSifra => unosSifre.Text;

    public SifraForm()
    {
        this.Text = "Admin provera";
        this.ClientSize = new Size(320, 150);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        Label poruka = new Label();
        poruka.Text = "Ukucaj šifru:";
        poruka.Location = new Point(20, 20);
        poruka.Size = new Size(280, 25);
        poruka.Font = new Font("Arial", 11, FontStyle.Bold);

        unosSifre = new TextBox();
        unosSifre.Location = new Point(20, 50);
        unosSifre.Size = new Size(280, 25);
        unosSifre.PasswordChar = '*';

        Button dugmeDa = new Button();
        dugmeDa.Text = "Da";
        dugmeDa.Location = new Point(60, 95);
        dugmeDa.Size = new Size(90, 35);
        dugmeDa.DialogResult = DialogResult.Yes;

        Button dugmeNe = new Button();
        dugmeNe.Text = "Ne";
        dugmeNe.Location = new Point(170, 95);
        dugmeNe.Size = new Size(90, 35);
        dugmeNe.DialogResult = DialogResult.No;

        this.AcceptButton = dugmeDa;
        this.CancelButton = dugmeNe;

        this.Controls.Add(poruka);
        this.Controls.Add(unosSifre);
        this.Controls.Add(dugmeDa);
        this.Controls.Add(dugmeNe);
    }
}