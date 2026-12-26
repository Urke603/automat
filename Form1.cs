using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Automat;

public partial class Form1 : Form
{
    private readonly Algoritmi logika = new Algoritmi();
    private readonly SlikeEdit slikeEdit = new SlikeEdit();
    private readonly KatalogArtikala Artikli = new KatalogArtikala();
    private readonly Dictionary<ProizvodInfo, Label> labeleCena = new Dictionary<ProizvodInfo, Label>();
    private readonly List<Label> labeleNovcanica = new List<Label>();
    private readonly Label NovacLabel;

    private string? TraziAdminSifru()
    {
        using SifraForm prozor = new SifraForm();
        if (prozor.ShowDialog(this) == DialogResult.Yes)
        {
            if (logika.ProveriSifru(prozor.UnetaSifra))
                return prozor.UnetaSifra;

            MessageBox.Show("Pogrešna šifra!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        return null;
    }

    public Form1()
    {
        // BACKGROUND I OSNOVNE POSTAVKE FORME
        this.BackColor = Color.White;
        this.Text = "Automat";
        this.StartPosition = FormStartPosition.CenterScreen;
        //this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.ClientSize = new Size(1640, 1280);
        this.DoubleBuffered = true;

        // NOVAC LABELA
        NovacLabel = new Label();
        NovacLabel.Location = new Point(50, 50);
        NovacLabel.Size = new Size(250, 50);
        NovacLabel.Font = new Font("Arial", 20, FontStyle.Bold);
        NovacLabel.BackColor = Color.White;
        NovacLabel.ForeColor = Color.Crimson;
        OsveziEkran();
        this.Controls.Add(NovacLabel);

        // KATALOG NOVCA
        List<(string NazivFajla, int Vrednost)> KatalogNovca = new List<(string, int)>()
        {
            ("2_dinara.png", 2),
            ("5_dinar.png", 5),
            ("karadzic.jpg", 10),
            ("njegos.jpg", 20),
            ("mokranjac.jpg", 50),
            ("tesla.jpg", 100),
            ("nadezda.jpg", 200),
        };

        // KUSUR DUGME
        Button kusur = new Button();
        kusur.Text = "Kusur";
        kusur.Location = new Point(1400, 700);
        kusur.Size = new Size(120, 60);
        kusur.BackColor = Color.Beige;
        kusur.ForeColor = Color.Crimson;
        kusur.Font = new Font("Arial", 20, FontStyle.Bold);
        kusur.Click += (sender, e) =>
        {
            logika.VratiKusur();
            OsveziEkran();
        };
        this.Controls.Add(kusur);
        //DUGME ZA UNOS NOVCA
        Button Unos = new Button();
        Unos.Text = "Unos";
        Unos.Location = new Point(1400, 900);
        Unos.Size = new Size(120, 60);
        Unos.BackColor = Color.Beige;
        Unos.ForeColor = Color.Crimson;
        Unos.Font = new Font("Arial", 20, FontStyle.Bold);
        Unos.Click += (sender, e) =>
        {
            logika.UnesiNovac();
            OsveziEkran();
        };
        this.Controls.Add(Unos);

        // DUGMICI (0-9) I (A-F) ZA ARTIKLE I TEXTBOX ZA KOD ARTIKLA
        TextBox textBoxKodArtiklaBox = new TextBox();
        textBoxKodArtiklaBox.Location = new Point(1000, 400);
        textBoxKodArtiklaBox.Width = 200;
        textBoxKodArtiklaBox.Font = new Font("Arial", 22, FontStyle.Bold);
        textBoxKodArtiklaBox.TextAlign = HorizontalAlignment.Center;
        textBoxKodArtiklaBox.ForeColor = Color.Black;
        textBoxKodArtiklaBox.BorderStyle = BorderStyle.FixedSingle;
        textBoxKodArtiklaBox.ReadOnly = true;
        textBoxKodArtiklaBox.Text = Artikli.TrenutniKod;
        this.Controls.Add(textBoxKodArtiklaBox);
        textBoxKodArtiklaBox.BringToFront();

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                int indeks = i * 4 + j;

                Button DugmeArtikl = new Button();
                DugmeArtikl.Size = new Size(50, 50);
                DugmeArtikl.Location = new Point(1000 + j * DugmeArtikl.Size.Width, 500 + i * DugmeArtikl.Size.Height);
                if (indeks < 10)
                {
                    DugmeArtikl.Text = $"{indeks}";
                }
                else
                {
                    DugmeArtikl.Text = $"{((char)('A' + (indeks - 10)))}";
                }
                DugmeArtikl.BackColor = Color.LightGray;
                DugmeArtikl.Click += (sender, e) =>
                {
                    if (sender is Button kliknuto)
                    {
                        Artikli.DodajKarakter(kliknuto.Text);
                        textBoxKodArtiklaBox.Text = Artikli.TrenutniKod;
                    }
                };

                this.Controls.Add(DugmeArtikl);
                DugmeArtikl.BringToFront();
            }
        }

        // DUGME ZA KUPI I DUGME ZA RESET KODA
        Button DugmeKupi = new Button();
        DugmeKupi.Text = "Kupi";
        DugmeKupi.Size = new Size(50, 50);
        DugmeKupi.Location = new Point(1050, 700);
        DugmeKupi.BackColor = Color.LightGreen;
        DugmeKupi.Click += (sender, e) =>
        {
            Artikli.KupiPoKodu(logika);
            textBoxKodArtiklaBox.Text = Artikli.TrenutniKod;
            OsveziEkran();
        };
        this.Controls.Add(DugmeKupi);
        DugmeKupi.BringToFront();

        Button DugmeReset = new Button();
        DugmeReset.Text = "Reset";
        DugmeReset.Size = new Size(50, 50);
        DugmeReset.Location = new Point(1100, 700);
        DugmeReset.BackColor = Color.Crimson;
        DugmeReset.Click += (sender, e) =>
        {
            Artikli.ResetujKod();
            textBoxKodArtiklaBox.Text = Artikli.TrenutniKod;
        };
        this.Controls.Add(DugmeReset);
        DugmeReset.BringToFront();

        // ADMIN OPERACIJE
        Button adminDugme = new Button();
        adminDugme.Text = "Admin";
        adminDugme.Location = new Point(1400, 800);
        adminDugme.Size = new Size(120, 60);
        adminDugme.BackColor = Color.Beige;
        adminDugme.ForeColor = Color.Crimson;
        adminDugme.Font = new Font("Arial", 20, FontStyle.Bold);
        adminDugme.Click += (sender, e) =>
        {
            string? sifra = TraziAdminSifru();
            if (sifra != null)
            {
                using AdminForm adminProzor = new AdminForm(logika, Artikli, sifra);
                adminProzor.ShowDialog(this);
                OsveziEkran();
            }
        };
        this.Controls.Add(adminDugme);

        // AUTOMAT POZADINA
        PictureBox pozadinaAutomata = new PictureBox();
        pozadinaAutomata.Size = new Size(1200, 1100);
        pozadinaAutomata.Location = new Point(50, 0);
        pozadinaAutomata.SizeMode = PictureBoxSizeMode.Zoom;
        pozadinaAutomata.Image = slikeEdit.UcitajOriginal("automat.png");
        this.Controls.Add(pozadinaAutomata);
        pozadinaAutomata.SendToBack();

        int pocetniX = 350;
        int pocetniY = 150;

        // UCITAVANJE ARTIKALA
        for (int red = 0; red < 5; red++)
        {
            for (int kolona = 0; kolona < 5; kolona++)
            {
                int indeks = red * 5 + kolona;
                ProizvodInfo info = Artikli.Artikli[indeks];

                PictureBox artikal = new PictureBox();
                artikal.Size = new Size(70, 70);
                artikal.SizeMode = PictureBoxSizeMode.Zoom;
                artikal.Image = slikeEdit.Ucitaj(info.NazivFajla, artikal.Width, artikal.Height);

                int xPozicija = pozadinaAutomata.Location.X + pocetniX + (kolona * 105);
                int yPozicija = pozadinaAutomata.Location.Y + pocetniY + (red * 140);
                artikal.Location = new Point(xPozicija, yPozicija);

                artikal.Tag = info;
                artikal.Cursor = Cursors.Hand;

                artikal.Click += (sender, e) =>
                {
                    if (sender is PictureBox kliknuti && kliknuti.Tag is ProizvodInfo izabrani)
                    {
                        MessageBox.Show(
                            izabrani.DajInfo(),
                            $"Info: {izabrani.Naziv}",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                };

                Label cena = new Label();
                cena.Text = info.ToString();
                cena.Size = new Size(84, 20);
                cena.TextAlign = ContentAlignment.MiddleCenter;
                cena.Location = new Point(artikal.Location.X - 7, artikal.Location.Y + 75);
                cena.BackColor = Color.White;
                labeleCena[info] = cena;

                this.Controls.Add(artikal);
                this.Controls.Add(cena);

                artikal.BringToFront();
                cena.BringToFront();
            }
        }

        // UCITAVANJE NOVCANICA
        for (int i = 0; i < KatalogNovca.Count; i++)
        {
            var info = KatalogNovca[i];
            int indeksNovca = i;

            PictureBox novcanica = new PictureBox();
            novcanica.Size = new Size(140, 70);
            novcanica.SizeMode = PictureBoxSizeMode.Zoom;
            novcanica.Image = slikeEdit.Ucitaj(info.NazivFajla, novcanica.Width, novcanica.Height);

            int xPozicija = 100;
            int yPozicija = 300 + (i * novcanica.Height);
            novcanica.Location = new Point(xPozicija, yPozicija);
            novcanica.Tag = info.Vrednost;
            novcanica.Cursor = Cursors.Hand;
            this.Controls.Add(novcanica);
            novcanica.BringToFront();

            Label stanjeLabel = new Label();
            stanjeLabel.Text = $": {logika.StanjeNovcanice(indeksNovca)}";
            stanjeLabel.Size = new Size(80, novcanica.Height);
            stanjeLabel.Location = new Point(xPozicija + novcanica.Width + 8, yPozicija + 250);
            stanjeLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            stanjeLabel.TextAlign = ContentAlignment.MiddleLeft;
            stanjeLabel.BackColor = Color.White;
            stanjeLabel.ForeColor = logika.StanjeNovcanice(indeksNovca) == 0 ? Color.Crimson : Color.Black;
            stanjeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            this.Controls.Add(stanjeLabel);
            stanjeLabel.BringToFront();
            labeleNovcanica.Add(stanjeLabel);
        }
        OsveziEkran();
    }

    private void OsveziEkran()
    {
        NovacLabel.Text = $"Uneti novac: {logika.TrenutniKredit} RSD";

        foreach (var par in labeleCena)
        {
            ProizvodInfo info = par.Key;
            Label lbl = par.Value;

            if (info.Kolicina <= 0)
            {
                lbl.Text = $"{info.Sifra} - NEMA";
                lbl.ForeColor = Color.Crimson;
            }
            else if (info.ImaAktivanPopust)
            {
                lbl.Text = info.ToString();
                lbl.ForeColor = Color.DarkGreen;
            }
            else
            {
                lbl.Text = info.ToString();
                lbl.ForeColor = Color.Black;
            }
        }
        for (int i = 0; i < labeleNovcanica.Count; i++)
        {
            int komada = logika.StanjeNovcanice(i);
            labeleNovcanica[i].Text = $": {komada}";
            labeleNovcanica[i].ForeColor = komada == 0 ? Color.Crimson : Color.Black;
        }
    }
}