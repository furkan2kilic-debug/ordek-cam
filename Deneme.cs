// OrdekCam.exe --test <onek> : ayri bir deneme penceresi acar, yalniz ona dokunarak
// saydamligi, jöle efektini ve kapanista geri almayi dener. Sonuc <onek>.txt ve PNG'lere yazilir.
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static class Deneme
{
    static StringBuilder not = new StringBuilder(); static string onek;
    static void Not(string s) { not.AppendLine(s); File.WriteAllText(onek + ".txt", not.ToString(), new UTF8Encoding(true)); }

    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int sx, int sy, uint op);
    static byte Alfa(IntPtr h) { uint r, f; byte a; if ((N.GetWindowLong(h, N.GWL_EXSTYLE) & N.WS_EX_LAYERED) == 0) return 255; N.GetLayeredWindowAttributes(h, out r, out a, out f); return a; }

    static void EkranResmi(N.RECT r, string yol)
    {
        using (var b = new System.Drawing.Bitmap(r.W, r.H))
        {
            using (var g = System.Drawing.Graphics.FromImage(b))
            {
                var ekran = GetDC(IntPtr.Zero); var hedef = g.GetHdc();
                BitBlt(hedef, 0, 0, r.W, r.H, ekran, r.L, r.T, 0x00CC0020 | 0x40000000); // SRCCOPY | CAPTUREBLT: saydam pencereler de gorunsun
                g.ReleaseHdc(hedef); ReleaseDC(IntPtr.Zero, ekran);
            }
            b.Save(yol);
        }
    }

    internal static async Task Calistir(Uygulama u, string onek_)
    {
        onek = Path.GetFullPath(onek_); Process p = null;
        try
        {
            Not("Ördek Cam testi " + DateTime.Now);
            p = Process.Start(Process.GetCurrentProcess().MainModule.FileName, "--deneme-pencere \"Ördek Cam Deneme\"");
            IntPtr h = IntPtr.Zero;
            for (int i = 0; i < 60 && h == IntPtr.Zero; i++) { await Task.Delay(100); p.Refresh(); h = p.MainWindowHandle; }
            Not("deneme penceresi acildi=" + (h != IntPtr.Zero));
            if (h == IntPtr.Zero) return;
            var pencere = h; u.seffaflik.sadece = x => x == pencere;
            await Task.Delay(800);

            // 1) one getirilmis pencere tam opak kalmali
            N.keybd_event(0x87, 0, 0, UIntPtr.Zero); N.keybd_event(0x87, 0, 2, UIntPtr.Zero); N.SetForegroundWindow(h); await Task.Delay(300);
            u.ayar.aktifTam = true; u.ayar.opaklik = 80; u.seffaflik.Tara(); await Task.Delay(300);
            Not("onde iken alfa=" + Alfa(h) + " (beklenen 255)");

            // 2) aktifTam kapali: %80 = 204
            u.ayar.aktifTam = false; u.seffaflik.Tara(); await Task.Delay(400);
            Not("yari saydam alfa=" + Alfa(h) + " (beklenen 204)  uygun=" + u.seffaflik.Uygun(h) + " bizim=" + u.seffaflik.Bizim(h) + " exstil=0x" + N.GetWindowLong(h, N.GWL_EXSTYLE).ToString("X") + " stil=0x" + N.GetWindowLong(h, N.GWL_STYLE).ToString("X") + " sinif=" + N.Sinif(h) + " surec=" + u.seffaflik.SurecAdi(h) + " tamekran=" + Seffaflik.TamEkran(h));
            var r = N.Cerceve(h); EkranResmi(r, onek + "-1-seffaf.png");

            // 3) saydamlik kapatilinca pencere eski haline donmeli
            u.ayar.seffaf = false; u.seffaflik.Tara(); await Task.Delay(300);
            Not("saydamlik kapali: katman kalkti=" + ((N.GetWindowLong(h, N.GWL_EXSTYLE) & N.WS_EX_LAYERED) == 0));
            u.ayar.seffaf = true; u.seffaflik.Tara(); await Task.Delay(300);

            // 4) jöle: tasima basladi gibi yap, pencereyi kodla kaydir
            var bas = N.Cerceve(h); N.RECT w0; N.GetWindowRect(h, out w0);
            u.jole.Basla(h, new Point(60, 16));
            Not("jole basladi=" + u.jole.Aktif + " gercek pencere alfa=" + Alfa(h) + " (beklenen 1)");
            int adim = 36; var resimAdimi = 18;
            for (int i = 1; i <= adim; i++)
            {
                N.SetWindowPos(h, IntPtr.Zero, w0.L + i * 14, w0.T + (int)(Math.Sin(i / 6.0) * 40), 0, 0, 0x0001 | 0x0004 | 0x0010);
                await Task.Delay(16);
                if (i == resimAdimi) { var k = N.Cerceve(h); EkranResmi(new N.RECT { L = k.L - 220, T = k.T - 80, R = k.R + 80, B = k.B + 80 }, onek + "-2-jole.png"); }
            }
            u.jole.Birak(h); await Task.Delay(60);
            { var k = N.Cerceve(h); EkranResmi(new N.RECT { L = k.L - 120, T = k.T - 80, R = k.R + 80, B = k.B + 80 }, onek + "-3-birakinca.png"); }
            for (int i = 0; i < 40 && u.jole.Aktif; i++) await Task.Delay(100);
            Not("jole bitti=" + !u.jole.Aktif + " kare=" + u.jole.SonKareSayisi + " ort kare suresi ms=" + Math.Round(u.jole.ortKareMs, 2));
            await Task.Delay(200);
            Not("jole sonrasi alfa=" + Alfa(h) + " (beklenen 204)");

            // 5) boyutlandirma: jöle hemen iptal olmali, pencere gorunur kalmali
            u.jole.Basla(h, new Point(60, 16)); var b2 = N.Cerceve(h); N.RECT w2; N.GetWindowRect(h, out w2);
            N.SetWindowPos(h, IntPtr.Zero, 0, 0, w2.W + 60, w2.H + 40, 0x0002 | 0x0004 | 0x0010); await Task.Delay(150);
            Not("boyut degisince jole iptal=" + !u.jole.Aktif + " alfa=" + Alfa(h));

            // 6) WPF penceresi (katman kabul etmez): jöle bos bolgeyle calismali, sonra bolge geri kalkmali
            var pw = Process.Start(Process.GetCurrentProcess().MainModule.FileName, "--deneme-wpf"); IntPtr hw = IntPtr.Zero;
            for (int i = 0; i < 80 && hw == IntPtr.Zero; i++) { await Task.Delay(100); pw.Refresh(); hw = pw.MainWindowHandle; }
            try
            {
                var wpf = hw; u.seffaflik.sadece = x => x == pencere || x == wpf; await Task.Delay(800);
                N.RECT ww; N.GetWindowRect(hw, out ww);
                u.jole.Basla(hw, new Point(60, 16));
                Not("WPF: jole basladi=" + u.jole.Aktif + " bolge bos=" + (N.BolgeTipi(hw) == 1));
                for (int i = 1; i <= 24; i++)
                {
                    N.SetWindowPos(hw, IntPtr.Zero, ww.L + i * 12, ww.T + (int)(Math.Sin(i / 5.0) * 30), 0, 0, 0x0001 | 0x0004 | 0x0010); await Task.Delay(16);
                    if (i == 14) { var k = N.Cerceve(hw); EkranResmi(new N.RECT { L = k.L - 200, T = k.T - 80, R = k.R + 80, B = k.B + 80 }, onek + "-4-wpf-jole.png"); }
                }
                u.jole.Birak(hw);
                for (int i = 0; i < 40 && u.jole.Aktif; i++) await Task.Delay(100);
                await Task.Delay(200);
                Not("WPF: jole bitti=" + !u.jole.Aktif + " bolge geri kalkti=" + (N.BolgeTipi(hw) == 0));
                N.keybd_event(0x87, 0, 0, UIntPtr.Zero); N.keybd_event(0x87, 0, 2, UIntPtr.Zero); N.SetForegroundWindow(hw); await Task.Delay(400);
                { var k = N.Cerceve(hw); EkranResmi(k, onek + "-5-wpf-sonra.png"); using (var b = new System.Drawing.Bitmap(onek + "-5-wpf-sonra.png")) { var c = b.GetPixel(b.Width / 2, b.Height - 30); Not("WPF: jole sonrasi pencere rengi R" + c.R + " G" + c.G + " B" + c.B + " (mor-pembe olmali, B > 100) onde=" + (N.GetForegroundWindow() == hw)); } }
            }
            finally { try { pw.Kill(); } catch (Exception) { } }

            // 7) kapanista hepsi geri alinmali
            u.Kapat();
            Not("kapanista katman kalkti=" + ((N.GetWindowLong(h, N.GWL_EXSTYLE) & N.WS_EX_LAYERED) == 0) + " degisen.txt silindi=" + !File.Exists(Uygulama.DegisenYolu));
        }
        catch (Exception e) { Not("HATA: " + e); }
        finally
        {
            try { if (p != null && !p.HasExited) p.Kill(); } catch (Exception) { }
            Not("bitti");
            Application.Current.Shutdown();
        }
    }
}
