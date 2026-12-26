using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Automat;

public class Algoritmi
{
    public int TrenutniKredit { get; private set; }
    private List<int> stanjeNovcanica { get; set;}
    private readonly int[] vrednosti = { 2, 5, 10, 20, 50, 100, 200 };
    private readonly string SifraAdmina = "Starless";
    public Algoritmi()
    {
        TrenutniKredit = 0;
        stanjeNovcanica = new List<int> { 5, 5, 5, 3, 3, 1, 1 };
    }
    public bool ProveriSifru(string unesenaSifra)
    {
        return unesenaSifra == SifraAdmina;
    }
    public void UnesiNovac()
    {
        using Form prozor = new Form();
        prozor.Text = "Unos novca";
        prozor.ClientSize = new Size(320, 155);
        prozor.FormBorderStyle = FormBorderStyle.FixedDialog;
        prozor.StartPosition = FormStartPosition.CenterScreen;
        prozor.MaximizeBox = false;
        prozor.MinimizeBox = false;

        using Font fontLabela = new Font("Arial", 11, FontStyle.Bold);
        using Font fontUnos = new Font("Arial", 14, FontStyle.Bold);

        Label poruka = new Label();
        poruka.Text = "Unesite iznos (RSD):";
        poruka.Location = new Point(20, 18);
        poruka.Size = new Size(280, 25);
        poruka.Font = fontLabela;

        TextBox unos = new TextBox();
        unos.Location = new Point(20, 48);
        unos.Size = new Size(280, 32);
        unos.Font = fontUnos;
        unos.TextAlign = HorizontalAlignment.Center;

        unos.KeyPress += (sender, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        };

        Button dugmeDodaj = new Button();
        dugmeDodaj.Text = "Ubaci";
        dugmeDodaj.Location = new Point(60, 100);
        dugmeDodaj.Size = new Size(90, 35);

        Button dugmeOtkazi = new Button();
        dugmeOtkazi.Text = "Otkaži";
        dugmeOtkazi.Location = new Point(170, 100);
        dugmeOtkazi.Size = new Size(90, 35);
        dugmeOtkazi.DialogResult = DialogResult.Cancel;

        dugmeDodaj.Click += (sender, e) =>
        {
            if (!int.TryParse(unos.Text.Trim(), out int iznos) || iznos <= 0)
            {
                MessageBox.Show("Unesite ispravan pozitivan broj.", "Unos novca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                unos.SelectAll();
                unos.Focus();
                return;
            }

            int indeks = Array.IndexOf(vrednosti, iznos);
            if (indeks == -1)
            {
                MessageBox.Show("Dozvoljeni apoeni su: 2, 5, 10, 20, 50, 100, 200 RSD.", "Unos novca", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                unos.SelectAll();
                unos.Focus();
                return;
            }

            stanjeNovcanica[indeks]++;
            TrenutniKredit += iznos;

            MessageBox.Show($"Uneto: {iznos} RSD. Trenutni kredit: {TrenutniKredit} RSD.", "Unos novca", MessageBoxButtons.OK, MessageBoxIcon.Information);
            prozor.DialogResult = DialogResult.OK;
        };

        prozor.AcceptButton = dugmeDodaj;
        prozor.CancelButton = dugmeOtkazi;

        unos.TabIndex = 0;
        dugmeDodaj.TabIndex = 1;
        dugmeOtkazi.TabIndex = 2;

        prozor.Controls.Add(poruka);
        prozor.Controls.Add(unos);
        prozor.Controls.Add(dugmeDodaj);
        prozor.Controls.Add(dugmeOtkazi);

        prozor.Shown += (sender, e) => unos.Focus();
        prozor.ShowDialog();
    }
    public void UbaciNovac(int iznos, int indeksNovcanice)
    {
        TrenutniKredit += iznos;
        if (indeksNovcanice >= 0 && indeksNovcanice < stanjeNovcanica.Count)
        {
            stanjeNovcanica[indeksNovcanice]++;
        }
    }
    public bool PokusajKupovinu(int cena)
    {
        if (TrenutniKredit >= cena)
        {
            TrenutniKredit -= cena;
            MessageBox.Show($"Kupovina uspešna! Preostali kredit: {TrenutniKredit} RSD", "Kupovina", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        else
        {
            MessageBox.Show("Nemate dovoljno novca za ovu kupovinu.", "Kupovina", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
    public bool ImaLiNovcanica()
    {
        foreach (int kom in stanjeNovcanica)
        {
            if (kom > 0)
                return true;
        }
        return false;
    }

    public bool VratiKusur()
    {
        if (TrenutniKredit <= 0)
        {
            MessageBox.Show("Nema ubačenog novca za vraćanje kusura.", "Vraćanje kusura", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (!ImaLiNovcanica())
        {
            MessageBox.Show(
                $"U automatu je nestalo novčanica — kusur od {TrenutniKredit} RSD ne može da se vrati!\n" +
                "Kredit ostaje sačuvan (možete kupiti artikal ili kontaktirati admina).",
                "Nema novčanica",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return false;
        }

        int zaVracanje = TrenutniKredit;
        int[]? kombinacija = IzracunajKusur(zaVracanje);

        if (kombinacija == null)
        {
            MessageBox.Show(
                $"Nema dovoljno odgovarajućih novčanica za tačan kusur ({zaVracanje} RSD).\n" +
                "Kusur ne može da se vrati, kredit ostaje sačuvan.",
                "Nema dovoljno novčanica",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return false;
        }

        List<string> isplaceno = new List<string>();
        for (int i = vrednosti.Length - 1; i >= 0; i--)
        {
            if (kombinacija[i] > 0)
            {
                stanjeNovcanica[i] -= kombinacija[i];
                isplaceno.Add($"{kombinacija[i]} x {vrednosti[i]} RSD");
            }
        }

        TrenutniKredit = 0;
        MessageBox.Show(
            $"Uspešno vraćen kusur: {zaVracanje} RSD\nIsplaćeno: {string.Join(", ", isplaceno)}",
            "Vraćanje kusura",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
        return true;
    }

    private int[]? IzracunajKusur(int iznos)
    {
        int n = vrednosti.Length;

        int[] greedy = new int[n];
        int ostalo = iznos;
        for (int i = n - 1; i >= 0; i--)
        {
            int kom = Math.Min(ostalo / vrednosti[i], stanjeNovcanica[i]);
            greedy[i] = kom;
            ostalo -= kom * vrednosti[i];
        }
        if (ostalo == 0)
            return greedy;

        bool[] moguce = new bool[iznos + 1];
        int[] prethodni = new int[iznos + 1];
        int[] indeksApoena = new int[iznos + 1];
        moguce[0] = true;

        for (int i = 0; i < n; i++)
        {
            int v = vrednosti[i];
            int maxKom = Math.Min(stanjeNovcanica[i], iznos / v);
            if (maxKom <= 0) continue;

            int[] korisceno = new int[iznos + 1];
            for (int s = v; s <= iznos; s++)
            {
                if (!moguce[s] && moguce[s - v] && korisceno[s - v] < maxKom)
                {
                    moguce[s] = true;
                    prethodni[s] = s - v;
                    indeksApoena[s] = i;
                    korisceno[s] = korisceno[s - v] + 1;
                }
            }
        }

        if (!moguce[iznos])
            return null;

        int[] rezultat = new int[n];
        int curr = iznos;
        while (curr > 0)
        {
            int idx = indeksApoena[curr];
            rezultat[idx]++;
            curr = prethodni[curr];
        }
        return rezultat;
    }
    public void ResetujKredit(string sifra)
    {
        if (ProveriSifru(sifra))
        {
            TrenutniKredit = 0;
            MessageBox.Show("Kredit je resetovan.", "Resetovanje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("Pogrešna šifra. Resetovanje nije moguće.", "Resetovanje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    public void UzmiNovcanice(string sifra)
    {
        if (ProveriSifru(sifra))
        {
            for (int i = 0; i < stanjeNovcanica.Count; i++)
            {
                stanjeNovcanica[i] = 0;
            }
            MessageBox.Show("Sve novčanice su uzete.", "Uzimanje novčanica", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("Pogrešna šifra. Uzimanje novčanica nije moguće.", "Uzimanje novčanica", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    public void IzmeniNovcanice(string sifra, int indeks, int novaKolicina)
    {
        if (ProveriSifru(sifra))
        {
            MessageBox.Show($"Menjanje stanja novčanica: {vrednosti[indeks]} RSD na {novaKolicina} komada.", "Izmena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            stanjeNovcanica[indeks] = novaKolicina;
        }
    }
    public int StanjeNovcanice(int indeks)
    {
        if (indeks >= 0 && indeks < stanjeNovcanica.Count)
        {
            return stanjeNovcanica[indeks];
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(indeks), "Indeks je van opsega.");
        }
    }
    public void StanjeNovcanica(string sifra)
    {
        if (ProveriSifru(sifra))
        {
            string stanje = "Stanje novčanica:\n";
            for (int i = 0; i < vrednosti.Length; i++)
            {
                stanje += $"{vrednosti[i]} RSD: {stanjeNovcanica[i]} komada\n";
            }
            MessageBox.Show(stanje, "Stanje novčanica", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

}