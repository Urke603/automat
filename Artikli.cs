using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Automat;

public class ProizvodInfo
{
    public string Sifra { get; }
    public string Naziv { get; }
    public string Pakovanje { get;}
    public string NazivFajla { get; }
    public int Cena { get; }
    public int Kolicina { get; set; }
    public DateTime RokTrajanja { get; set; }
    public DateTime? DatumPopusta { get; set; } 
    public int ProcenatPopusta { get; set; }
    public string Kategorija { get; set; }

    public ProizvodInfo(
        string sifra,
        string naziv,
        string pakovanje,
        string nazivFajla,
        int cena,
        int kolicina = 5,
        DateTime? rokTrajanja = null,
        DateTime? datumPopusta = null,
        int procenatPopusta = 0,
        string kategorija = "Ostalo")
    {
        Sifra = sifra;
        Naziv = naziv;
        Pakovanje = pakovanje;
        NazivFajla = nazivFajla;
        Cena = cena;
        Kolicina = kolicina;
        RokTrajanja = rokTrajanja ?? DateTime.Today.AddMonths(6);
        DatumPopusta = datumPopusta;
        ProcenatPopusta = procenatPopusta;
        Kategorija = kategorija;
    }

    public bool ImaAktivanPopust =>
        ProcenatPopusta > 0 &&
        ProcenatPopusta <= 100 &&
        DatumPopusta.HasValue &&
        DateTime.Today <= DatumPopusta.Value.Date;

    public bool IstekaoRok => DateTime.Today > RokTrajanja.Date;

    public int TrenutnaCena
    {
        get
        {
            if (ImaAktivanPopust)
                return (int)Math.Round(Cena * (1 - ProcenatPopusta / 100.0));
            return Cena;
        }
    }

    public override string ToString() =>
        ImaAktivanPopust ? $"{Sifra} - {TrenutnaCena} RSD*" : $"{Sifra} - {Cena} RSD";

    public string DajInfo()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Artikal: {Naziv} ({Sifra})");
        sb.AppendLine($"Kategorija: {Kategorija}");
        sb.AppendLine($"Pakovanje: {Pakovanje}");
        sb.AppendLine($"Na stanju: {Kolicina} kom.");

        if (ImaAktivanPopust && DatumPopusta.HasValue)
        {
            sb.AppendLine($"Redovna cena: {Cena} RSD");
            sb.AppendLine($"Cena sa popustom (-{ProcenatPopusta}%): {TrenutnaCena} RSD");
            sb.AppendLine($"Popust važi do: {DatumPopusta.Value:dd.MM.yyyy.}");
        }
        else
        {
            sb.AppendLine($"Cena: {Cena} RSD");
            sb.AppendLine("Popust: Nema aktivnog popusta");
        }

        string upozorenje = IstekaoRok ? " (ISTEKAO ROK!)" : "";
        sb.AppendLine($"Rok trajanja: {RokTrajanja:dd.MM.yyyy.}{upozorenje}");

        return sb.ToString();
    }
}

public class KatalogArtikala
{
    public List<ProizvodInfo> Artikli { get; }
    private readonly Dictionary<string, ProizvodInfo> poSifri;
    private readonly Random rnd = new Random();
    public string TrenutniKod { get; private set; } = "";
    private const int MaksDuzinaKoda = 2;

    public KatalogArtikala()
    {
        Artikli = new List<ProizvodInfo>()
        {
            new ProizvodInfo("A1", "Coca-Cola", "0.5l", "cocacola.jpg", 90, 6, DateTime.Today.AddMonths(5), DateTime.Today.AddDays(10), 15, "Piće"),
            new ProizvodInfo("A2", "Bananica", "30g", "Bananica.png", 30, 10, DateTime.Today.AddMonths(4), kategorija: "Slatkiši"),
            new ProizvodInfo("A3", "Coca-Cola Light", "0,33l", "cocacolaL.jpg", 80, 4, DateTime.Today.AddMonths(6), kategorija: "Piće"),
            new ProizvodInfo("A4", "Sprite", "0.33l", "sprite.png", 85, 5, DateTime.Today.AddMonths(5), kategorija: "Piće"),
            new ProizvodInfo("A5", "7Up", "0.33l", "7up.png", 80, 5, DateTime.Today.AddMonths(5), DateTime.Today.AddDays(7), 10, "Piće"),

            new ProizvodInfo("B1", "Guarana", "0.25l", "guarana.png", 100, 7, DateTime.Today.AddMonths(8), kategorija: "Energetska pića"),
            new ProizvodInfo("B2", "Rosa", "0.5l", "rosa.png", 60, 8, DateTime.Today.AddMonths(12), kategorija: "Voda"),
            new ProizvodInfo("B3", "Smoki", "50g", "Smoki.png", 70, 6, DateTime.Today.AddMonths(3), DateTime.Today.AddDays(5), 20, "Grickalice"),
            new ProizvodInfo("B4", "Eliksir Knjaz", "0.5l", "eliksirknjaz.png", 90, 4, DateTime.Today.AddMonths(6), kategorija: "Piće"),
            new ProizvodInfo("B5", "Chipsy", "100g", "chipsy.png", 110, 5, DateTime.Today.AddMonths(3), kategorija: "Grickalice"),

            new ProizvodInfo("C1", "Chipsy Pica", "100g", "chipsypica.png", 110, 5, DateTime.Today.AddMonths(3), kategorija: "Grickalice"),
            new ProizvodInfo("C2", "Bananica", "30g", "Bananica.png", 30, 8, DateTime.Today.AddMonths(4), kategorija: "Slatkiši"),
            new ProizvodInfo("C3", "Plazma", "60g", "plazma.png", 90, 6, DateTime.Today.AddMonths(7), DateTime.Today.AddDays(14), 10, "Slatkiši"),
            new ProizvodInfo("C4", "Isotonic Viva", "0.75l", "isotonicviva.png", 130, 4, DateTime.Today.AddMonths(6), kategorija: "Piće"),
            new ProizvodInfo("C5", "Jaffa Cakes", "75g", "jaffacakes.png", 80, 5, DateTime.Today.AddMonths(4), kategorija: "Slatkiši"),

            new ProizvodInfo("D1", "Jaffa Orange", "75g", "jaffaorange.png", 90, 5, DateTime.Today.AddMonths(4), kategorija: "Slatkiši"),
            new ProizvodInfo("D2", "Kinder Joy", "75g", "KINDER_JOY.png", 120, 4, DateTime.Today.AddMonths(5), kategorija: "Slatkiši"),
            new ProizvodInfo("D3", "Bananica Čoko", "30g", "BananicaCoko.png", 35, 9, DateTime.Today.AddMonths(4), kategorija: "Slatkiši"),
            new ProizvodInfo("D4", "Choco Smoki", "50g", "choco_smoki.png", 75, 5, DateTime.Today.AddMonths(3), kategorija: "Slatkiši"),
            new ProizvodInfo("D5", "Monster", "0.5l", "monster.png", 180, 3, DateTime.Today.AddMonths(9), DateTime.Today.AddDays(3), 15, "Energetska pića"),

            new ProizvodInfo("E1", "Bake Rolls", "100g", "bakerolls.png", 85, 6, DateTime.Today.AddMonths(4), kategorija: "Grickalice"),
            new ProizvodInfo("E2", "Bake Rolls Pica", "100g", "bakepica.png", 85, 6, DateTime.Today.AddMonths(4), kategorija: "Grickalice"),
            new ProizvodInfo("E3", "Ultra Energy", "0.25l", "ultra.png", 100, 5, DateTime.Today.AddMonths(8), kategorija: "Energetska pića"),
            new ProizvodInfo("E4", "Ultra Citrus", "0.25l", "ultracitrus.png", 100, 5, DateTime.Today.AddMonths(8), kategorija: "Energetska pića"),
            new ProizvodInfo("E5", "Knjaz Miloš", "0.5l", "knjazmilos.png", 70, 7, DateTime.Today.AddMonths(10), kategorija: "Voda")
        };

        poSifri = new Dictionary<string, ProizvodInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (ProizvodInfo artikal in Artikli)
        {
            poSifri[artikal.Sifra] = artikal;
        }
        RandomizujPopuste(6, prikaziPoruku: false);
    }

    public bool DodajKarakter(string karakter)
    {
        if (TrenutniKod.Length >= MaksDuzinaKoda)
            return false;

        TrenutniKod += karakter;
        return true;
    }

    public void ResetujKod() => TrenutniKod = "";

    public ProizvodInfo? PronadjiPoSifri(string sifra)
    {
        poSifri.TryGetValue(sifra, out ProizvodInfo? artikal);
        return artikal;
    }

    public bool KupiPoKodu(Algoritmi logika)
    {
        string unetiKod = TrenutniKod;
        ProizvodInfo? artikal = PronadjiPoSifri(unetiKod);
        ResetujKod();

        if (artikal == null)
        {
            MessageBox.Show($"Artikal sa šifrom \"{unetiKod}\" ne postoji.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return KupiArtikal(artikal, logika);
    }

    public bool KupiArtikal(ProizvodInfo artikal, Algoritmi logika)
    {
        if (artikal.IstekaoRok)
        {
            MessageBox.Show($"Artiklu {artikal.Naziv} ({artikal.Sifra}) je istekao rok trajanja!", "Istekao rok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (artikal.Kolicina <= 0)
        {
            MessageBox.Show($"Artikal {artikal.Naziv} ({artikal.Sifra}) trenutno nije na stanju.", "Nema na stanju", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (logika.PokusajKupovinu(artikal.TrenutnaCena))
        {
            artikal.Kolicina--;
            return true;
        }

        return false;
    }
    public bool DodajKolicinu(string sifraArtikla, int dodatak, Algoritmi logika, string adminSifra)
    {
        if (!logika.ProveriSifru(adminSifra))
        {
            MessageBox.Show("Pogrešna admin šifra.", "Artikli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        ProizvodInfo? artikal = PronadjiPoSifri(sifraArtikla);
        if (artikal == null || dodatak <= 0)
        {
            MessageBox.Show("Unesite ispravan artikal i pozitivan broj komada.", "Artikli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        artikal.Kolicina += dodatak;
        MessageBox.Show($"Dodato +{dodatak} kom. za {artikal.Naziv} ({artikal.Sifra}). Novo stanje: {artikal.Kolicina} kom.", "Dopuna", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return true;
    }

    public bool PostaviKolicinu(string sifraArtikla, int novaKolicina, Algoritmi logika, string adminSifra)
    {
        if (!logika.ProveriSifru(adminSifra))
        {
            MessageBox.Show("Pogrešna admin šifra.", "Artikli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        ProizvodInfo? artikal = PronadjiPoSifri(sifraArtikla);
        if (artikal == null || novaKolicina < 0)
        {
            MessageBox.Show("Neispravan artikal ili količina.", "Artikli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        artikal.Kolicina = novaKolicina;
        MessageBox.Show($"Stanje za {artikal.Naziv} ({artikal.Sifra}) postavljeno na {novaKolicina} kom.", "Artikli", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return true;
    }

    public bool PostaviPopust(string sifraArtikla, int procenat, DateTime datumDo, Algoritmi logika, string adminSifra)
    {
        if (!logika.ProveriSifru(adminSifra))
        {
            MessageBox.Show("Pogrešna admin šifra.", "Popust", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        ProizvodInfo? artikal = PronadjiPoSifri(sifraArtikla);
        if (artikal == null)
            return false;

        if (procenat <= 0)
        {
            artikal.ProcenatPopusta = 0;
            artikal.DatumPopusta = null;
            MessageBox.Show($"Popust za {artikal.Naziv} je uklonjen.", "Popust", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        if (procenat > 90)
        {
            MessageBox.Show("Popust ne može biti veći od 90%.", "Popust", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (datumDo.Date < DateTime.Today)
        {
            MessageBox.Show("Datum važenja popusta ne može biti u prošlosti.", "Popust", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        artikal.ProcenatPopusta = procenat;
        artikal.DatumPopusta = datumDo.Date;
        MessageBox.Show($"Postavljen popust -{procenat}% za {artikal.Naziv} do {datumDo:dd.MM.yyyy.} (nova cena: {artikal.TrenutnaCena} RSD).", "Popust", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return true;
    }

    public void RandomizujPopuste(int brojArtikala = 6, bool prikaziPoruku = true)
    {
        List<ProizvodInfo> kandidati = new List<ProizvodInfo>();
        foreach (ProizvodInfo a in Artikli)
        {
            a.ProcenatPopusta = 0;
            a.DatumPopusta = null;

            if (!a.IstekaoRok && a.Kolicina > 0)
                kandidati.Add(a);
        }

        for (int i = kandidati.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (kandidati[i], kandidati[j]) = (kandidati[j], kandidati[i]);
        }

        int[] moguciProcenti = { 10, 15, 20, 25, 30 };
        int koliko = Math.Min(brojArtikala, kandidati.Count);
        List<string> izabraniTekst = new List<string>();

        for (int i = 0; i < koliko; i++)
        {
            ProizvodInfo a = kandidati[i];
            int procenat = moguciProcenti[rnd.Next(moguciProcenti.Length)];

            int danaDoRoka = (a.RokTrajanja.Date - DateTime.Today).Days;
            int maxDana = Math.Min(30, danaDoRoka);
            DateTime datumDo = maxDana <= 0
                ? DateTime.Today
                : DateTime.Today.AddDays(rnd.Next(1, maxDana + 1));

            a.ProcenatPopusta = procenat;
            a.DatumPopusta = datumDo;

            izabraniTekst.Add($"{a.Sifra} {a.Naziv}: -{procenat}% ({a.TrenutnaCena} RSD) do {datumDo:dd.MM.yyyy.}");
        }

        if (prikaziPoruku)
        {
            string poruka = izabraniTekst.Count > 0
                ? "Novi nasumični popusti:\n\n" + string.Join("\n", izabraniTekst)
                : "Nema dostupnih artikala za popust.";
            MessageBox.Show(poruka, "Randomizacija popusta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}