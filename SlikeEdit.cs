using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Automat;

public class SlikeEdit
{
    private readonly string folderSlika;
    public SlikeEdit(string folderSlika = "slike")
    {
        this.folderSlika = folderSlika;
    }
    public Image Ucitaj(string nazivFajla, int sirina, int visina)
    {
        string putanja = Path.Combine(folderSlika, nazivFajla);

        try
        {
            byte[] podaci = File.ReadAllBytes(putanja);
            using (MemoryStream ms = new MemoryStream(podaci))
            using (Image original = Image.FromStream(ms))
            {
                return PromeniVelicinuKvalitetno(original, sirina, visina);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greška pri učitavanju slike {putanja}: {ex.Message}");
            return new Bitmap(sirina, visina);
        }
    }
    public Image UcitajOriginal(string nazivFajla)
    {
        string putanja = Path.Combine(folderSlika, nazivFajla);

        try
        {
            byte[] podaci = File.ReadAllBytes(putanja);
            using (MemoryStream ms = new MemoryStream(podaci))
            using (Image original = Image.FromStream(ms))
            {
                return new Bitmap(original);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Greška pri učitavanju slike {putanja}: {ex.Message}");
            return new Bitmap(70, 70);
        }
    }

    private Image PromeniVelicinuKvalitetno(Image original, int maxSirina, int maxVisina)
    {
        // Zadržavamo proporcije (kao Zoom) da se slike ne razvuku
        float skala = Math.Min((float)maxSirina / original.Width, (float)maxVisina / original.Height);
        int novaSirina = Math.Max(1, (int)Math.Round(original.Width * skala));
        int novaVisina = Math.Max(1, (int)Math.Round(original.Height * skala));

        int x = (maxSirina - novaSirina) / 2;
        int y = (maxVisina - novaVisina) / 2;

        Bitmap kvalitetnaSlika = new Bitmap(maxSirina, maxVisina);

        using (Graphics g = Graphics.FromImage(kvalitetnaSlika))
        {
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            g.DrawImage(original, x, y, novaSirina, novaVisina);
        }

        return kvalitetnaSlika;
    }
}