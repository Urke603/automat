using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Automat;

public partial class Form1 : Form
{
    private class ProizvodInfo
    {
        public string NazivFajla { get; set; }
        public int Cena { get; set; }
        public ProizvodInfo(string nazivFajla, int cena)
        {
            NazivFajla = nazivFajla;
            Cena = cena;
        }
        public override string ToString()
        {
            return $"{Cena} RSD";
        }
    }
    public Form1()
    {

        this.ClientSize = new Size(1640, 1280);
        //NOVAC
        int pocetniNovac = 300;
    
        Label NovacLabel = new Label();
        NovacLabel.Text = $"Unet novac: {pocetniNovac} RSD";
        NovacLabel.Location = new Point(1400, 100);
        NovacLabel.Size = new Size(300, 150);
        this.Controls.Add(NovacLabel);
        //KUSUR
        Button kusur = new Button();
        kusur.Text = "Vrati kusur: ";
        kusur.Location = new Point(1400, 1100);
        kusur.Size = new Size(120, 60);
        kusur.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        kusur.Click += (sender, e) => MessageBox.Show("Kusur je vraćen!");
        this.Controls.Add(kusur);
        //AUTOMAT
        PictureBox pozadinaAutomata = new PictureBox();
        pozadinaAutomata.Size = new Size(1200, 1200); 
        pozadinaAutomata.Location = new Point(50, 0); 
        pozadinaAutomata.SizeMode = PictureBoxSizeMode.Zoom;
        //NAMIRNICE
        List<ProizvodInfo> katalog = new List<ProizvodInfo>()
        {
            new ProizvodInfo("cocacola.jpg", 90),
            new ProizvodInfo("Bananica.png", 30),
            new ProizvodInfo("cocacolaL.jpg", 80),
            new ProizvodInfo("sprite.png", 85),
            new ProizvodInfo("7up.png", 80),
            
            new ProizvodInfo("guarana.png", 100),
            new ProizvodInfo("rosa.png", 60),
            new ProizvodInfo("Smoki.png", 70),
            new ProizvodInfo("eliksirknjaz.png", 90),
            new ProizvodInfo("chipsy.png", 110),
            
            new ProizvodInfo("chipsypica.png", 110),
            new ProizvodInfo("orbit.jpeg", 70),
            new ProizvodInfo("plazma.png", 90),
            new ProizvodInfo("isotonicviva.png", 130),
            new ProizvodInfo("jaffacakes.png", 80),
            
            new ProizvodInfo("jaffaorange.png", 90),
            new ProizvodInfo("KINDER_JOY.png", 120),
            new ProizvodInfo("BananicaCoko.png", 35),
            new ProizvodInfo("choco_smoki.png", 75),
            new ProizvodInfo("monster.png", 180),
            
            new ProizvodInfo("bakerolls.png", 85),
            new ProizvodInfo("bakepica.png", 85),
            new ProizvodInfo("ultra.png", 100),
            new ProizvodInfo("ultracitrus.png", 100),
            new ProizvodInfo("knjazmilos.png", 70)
        };
        //NOVAC ZA KORISCENJE
        List<ProizvodInfo> KatalogNovca = new List<ProizvodInfo>()
        {
            new ProizvodInfo("2_dinara.png", 2),
            new ProizvodInfo("5_dinara.png", 5),
            new ProizvodInfo("karadzic.png", 10),
            new ProizvodInfo("njegos.png", 20),
            new ProizvodInfo("mokranjac.png", 50),
            new ProizvodInfo("tesla.png", 100),
            new ProizvodInfo("nadezda.png", 200),
        };
        List<int> KusurNaInicijalizaciji = new List<int>() {0, 2, 2, 5, 5, 3, 1, 1};

        pozadinaAutomata.Image = Image.FromFile("slike/automat.png");

        this.Controls.Add(pozadinaAutomata);

        int pocetniX = 340; 
        int pocetniY = 150; 
        //ISPIS NAMIRNICE
        for (int red = 0; red < 5; red++)
        {
            for (int kolona = 0; kolona < 5; kolona++)
            {
                int indeks = red * 5 + kolona;
                ProizvodInfo info = katalog[indeks];

                PictureBox artikal = new PictureBox();
                artikal.Image = Image.FromFile($"slike/{info.NazivFajla}");
                artikal.Size = new Size(70, 70);
                artikal.SizeMode = PictureBoxSizeMode.Zoom;
                
                int xPozicija = pozadinaAutomata.Location.X + pocetniX + (kolona * 110);
                int yPozicija = pozadinaAutomata.Location.Y + pocetniY + (red * 150);
                artikal.Location = new Point(xPozicija, yPozicija);

                artikal.Tag = info.Cena;
                artikal.Cursor = Cursors.Hand;

                artikal.Click += (sender, e) =>
                {
                    PictureBox kliknuti = (PictureBox)sender;
                    int cenaArtikla = (int)kliknuti.Tag;
                };
                
                Label cena = new Label();
                cena.Text = info.ToString();
                cena.Size = new Size(70, 20);
                cena.TextAlign = ContentAlignment.MiddleCenter;
                cena.Location = new Point(artikal.Location.X, artikal.Location.Y + 75);
                cena.BackColor = Color.White;

                this.Controls.Add(artikal);
                this.Controls.Add(cena);

                artikal.BringToFront();
                cena.BringToFront();
            }
        }
    }
}