using System;
using System.Drawing;
using System.Windows.Forms;

namespace Automat;

public class AdminForm : Form
{
    private readonly Algoritmi logika;
    private readonly KatalogArtikala artikli;
    private readonly string adminSifra;
    private readonly int[] apoeni = { 2, 5, 10, 20, 50, 100, 200 };

    public AdminForm(Algoritmi logika, KatalogArtikala artikli, string adminSifra)
    {
        this.logika = logika;
        this.artikli = artikli;
        this.adminSifra = adminSifra;

        this.Text = "Admin podešavanja";
        this.ClientSize = new Size(460, 545);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // ==================== SEKCIJA 1: NOVČANICE ====================
        GroupBox grupaNovac = new GroupBox();
        grupaNovac.Text = "Kasa i novčanice";
        grupaNovac.Location = new Point(15, 15);
        grupaNovac.Size = new Size(430, 180);

        Label lblApoen = new Label { Text = "Apoen:", Location = new Point(15, 28), Size = new Size(95, 22) };
        ComboBox izborApoena = new ComboBox
        {
            Location = new Point(115, 25),
            Size = new Size(135, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        foreach (int vrednost in apoeni)
            izborApoena.Items.Add($"{vrednost} RSD");
        izborApoena.SelectedIndex = 0;

        Label lblStanjeNovca = new Label { Location = new Point(265, 28), Size = new Size(150, 22) };

        Label lblKolicinaNovca = new Label { Text = "Nova količina:", Location = new Point(15, 63), Size = new Size(95, 22) };
        NumericUpDown unosNovcanica = new NumericUpDown
        {
            Location = new Point(115, 60),
            Size = new Size(135, 25),
            Minimum = 0,
            Maximum = 1000
        };

        void OsveziPrikazNovca()
        {
            int idx = izborApoena.SelectedIndex;
            if (idx >= 0)
            {
                int kom = logika.StanjeNovcanice(idx);
                lblStanjeNovca.Text = $"Trenutno: {kom} kom.";
                unosNovcanica.Value = Math.Clamp(kom, 0, 1000);
            }
        }
        OsveziPrikazNovca();
        izborApoena.SelectedIndexChanged += (s, e) => OsveziPrikazNovca();

        Button btnPostaviNovac = new Button { Text = "Postavi", Location = new Point(265, 58), Size = new Size(145, 28) };
        btnPostaviNovac.Click += (s, e) =>
        {
            int idx = izborApoena.SelectedIndex;
            logika.IzmeniNovcanice(adminSifra, idx, (int)unosNovcanica.Value);
            OsveziPrikazNovca();
        };

        Button btnStanjeKase = new Button { Text = "Prikaži stanje kase", Location = new Point(15, 102), Size = new Size(192, 32) };
        btnStanjeKase.Click += (s, e) => logika.StanjeNovcanica(adminSifra);

        Button btnUzmiSve = new Button { Text = "Uzmi sve novčanice", Location = new Point(218, 102), Size = new Size(192, 32) };
        btnUzmiSve.Click += (s, e) =>
        {
            logika.UzmiNovcanice(adminSifra);
            OsveziPrikazNovca();
        };

        Button btnResetKredit = new Button { Text = "Resetuj kredit kupca", Location = new Point(15, 140), Size = new Size(395, 28) };
        btnResetKredit.Click += (s, e) => logika.ResetujKredit(adminSifra);

        grupaNovac.Controls.AddRange(new Control[]
        {
            lblApoen, izborApoena, lblStanjeNovca,
            lblKolicinaNovca, unosNovcanica, btnPostaviNovac,
            btnStanjeKase, btnUzmiSve, btnResetKredit
        });

        // ==================== SEKCIJA 2: ARTIKLI I POPUSTI ====================
        GroupBox grupaArtikli = new GroupBox();
        grupaArtikli.Text = "Artikli — količina i popusti";
        grupaArtikli.Location = new Point(15, 210);
        grupaArtikli.Size = new Size(430, 270);

        Label lblArtikal = new Label { Text = "Artikal:", Location = new Point(15, 28), Size = new Size(95, 22) };
        ComboBox izborArtikla = new ComboBox
        {
            Location = new Point(115, 25),
            Size = new Size(295, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        foreach (ProizvodInfo a in artikli.Artikli)
            izborArtikla.Items.Add($"{a.Sifra} - {a.Naziv}");
        izborArtikla.SelectedIndex = 0;

        Label lblInfoArtikla = new Label
        {
            Location = new Point(15, 58),
            Size = new Size(395, 24),
            ForeColor = Color.DarkBlue
        };

        Label lblKolArtikla = new Label { Text = "Količina:", Location = new Point(15, 93), Size = new Size(95, 22) };
        NumericUpDown unosKolArtikla = new NumericUpDown
        {
            Location = new Point(115, 90),
            Size = new Size(95, 25),
            Minimum = 0,
            Maximum = 500,
            Value = 5
        };

        Button btnDodajKol = new Button { Text = "Dodaj (+)", Location = new Point(220, 88), Size = new Size(92, 28) };
        Button btnPostaviKol = new Button { Text = "Postavi", Location = new Point(318, 88), Size = new Size(92, 28) };

        Label lblPopust = new Label { Text = "Popust (%):", Location = new Point(15, 138), Size = new Size(95, 22) };
        NumericUpDown unosPopusta = new NumericUpDown
        {
            Location = new Point(115, 135),
            Size = new Size(65, 25),
            Minimum = 0,
            Maximum = 90
        };

        Label lblDo = new Label { Text = "Do:", Location = new Point(190, 138), Size = new Size(30, 22) };
        DateTimePicker datumPopustaPicker = new DateTimePicker
        {
            Location = new Point(222, 135),
            Size = new Size(188, 25),
            Format = DateTimePickerFormat.Short
        };

        Button btnSacuvajPopust = new Button { Text = "Sačuvaj popust", Location = new Point(15, 175), Size = new Size(192, 32) };
        Button btnUkloniPopust = new Button { Text = "Ukloni popust", Location = new Point(218, 175), Size = new Size(192, 32) };
        Button btnRandomPopusti = new Button
        {
            Text = "Randomizuj popuste (6 artikala)",
            Location = new Point(15, 218),
            Size = new Size(395, 35),
            BackColor = Color.Beige
        };

        void OsveziPrikazArtikla()
        {
            int idx = izborArtikla.SelectedIndex;
            if (idx < 0 || idx >= artikli.Artikli.Count) return;

            ProizvodInfo a = artikli.Artikli[idx];
            string popustTekst = a.ImaAktivanPopust && a.DatumPopusta.HasValue
                ? $"Popust -{a.ProcenatPopusta}% do {a.DatumPopusta.Value:dd.MM.yyyy.}"
                : "Bez popusta";

            lblInfoArtikla.Text = $"Stanje: {a.Kolicina} kom. | Cena: {a.TrenutnaCena} RSD | {popustTekst}";
            unosPopusta.Value = Math.Clamp(a.ImaAktivanPopust ? a.ProcenatPopusta : 0, 0, 90);
            datumPopustaPicker.Value = a.ImaAktivanPopust && a.DatumPopusta.HasValue
                ? a.DatumPopusta.Value
                : DateTime.Today.AddDays(7);
        }
        OsveziPrikazArtikla();
        izborArtikla.SelectedIndexChanged += (s, e) => OsveziPrikazArtikla();

        btnDodajKol.Click += (s, e) =>
        {
            ProizvodInfo a = artikli.Artikli[izborArtikla.SelectedIndex];
            artikli.DodajKolicinu(a.Sifra, (int)unosKolArtikla.Value, logika, adminSifra);
            OsveziPrikazArtikla();
        };

        btnPostaviKol.Click += (s, e) =>
        {
            ProizvodInfo a = artikli.Artikli[izborArtikla.SelectedIndex];
            artikli.PostaviKolicinu(a.Sifra, (int)unosKolArtikla.Value, logika, adminSifra);
            OsveziPrikazArtikla();
        };

        btnSacuvajPopust.Click += (s, e) =>
        {
            ProizvodInfo a = artikli.Artikli[izborArtikla.SelectedIndex];
            artikli.PostaviPopust(a.Sifra, (int)unosPopusta.Value, datumPopustaPicker.Value, logika, adminSifra);
            OsveziPrikazArtikla();
        };

        btnUkloniPopust.Click += (s, e) =>
        {
            ProizvodInfo a = artikli.Artikli[izborArtikla.SelectedIndex];
            artikli.PostaviPopust(a.Sifra, 0, DateTime.Today, logika, adminSifra);
            OsveziPrikazArtikla();
        };

        btnRandomPopusti.Click += (s, e) =>
        {
            artikli.RandomizujPopuste(6, prikaziPoruku: true);
            OsveziPrikazArtikla();
        };

        grupaArtikli.Controls.AddRange(new Control[]
        {
            lblArtikal, izborArtikla, lblInfoArtikla,
            lblKolArtikla, unosKolArtikla, btnDodajKol, btnPostaviKol,
            lblPopust, unosPopusta, lblDo, datumPopustaPicker,
            btnSacuvajPopust, btnUkloniPopust, btnRandomPopusti
        });

        Button btnZatvori = new Button { Text = "Zatvori", Location = new Point(15, 495), Size = new Size(430, 35) };
        btnZatvori.Click += (s, e) => this.Close();

        this.Controls.Add(grupaNovac);
        this.Controls.Add(grupaArtikli);
        this.Controls.Add(btnZatvori);
    }
}