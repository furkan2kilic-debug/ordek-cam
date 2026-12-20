// Ördek Cam: pencereleri yari saydam yapar ve surüklerken jöle gibi esnetir.
// Hicbir programin icine kod eklemez: saydamlik Windows'un SetLayeredWindowAttributes islevi ile
// disaridan verilir; jöle efekti surukleme sirasinda pencerenin bir goruntusunu kendi ustumuzde ceker.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using Microsoft.Win32;
using WF = System.Windows.Forms;

static class N
{
    public delegate void OlayIslevi(IntPtr kanca, uint olay, IntPtr h, int nesne, int cocuk, uint is_, uint zaman);
    public delegate bool SayIslevi(IntPtr h, IntPtr l);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; public int W { get { return R - L; } } public int H { get { return B - T; } } }
    [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] public struct MONITORINFO { public int cbSize; public RECT rcMonitor, rcWork; public uint dwFlags; }
    [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr mod, OlayIslevi cb, uint pid, uint tid, uint bayrak);
    [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr h);
    [DllImport("user32.dll")] public static extern bool EnumWindows(SayIslevi cb, IntPtr l);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr h, uint renk, byte alfa, uint bayrak);
    [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr h, out uint renk, out byte alfa, out uint bayrak);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint f);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
    [DllImport("user32.dll")] public static extern bool RedrawWindow(IntPtr h, IntPtr r, IntPtr rgn, uint f);
    [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr h, uint f);
    [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr m, ref MONITORINFO mi);
    [DllImport("user32.dll")] public static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint f);
    [DllImport("user32.dll")] public static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out RECT r, int boyut);
    [DllImport("user32.dll")] public static extern int SetWindowRgn(IntPtr h, IntPtr rgn, bool ciz);
    [DllImport("user32.dll")] public static extern int GetWindowRgn(IntPtr h, IntPtr rgn);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateRectRgn(int a, int b, int c, int d);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
    // pencerenin kendi sekilli bolgesi var mi? (0 = yok)
    public static int BolgeTipi(IntPtr h) { var r = CreateRectRgn(0, 0, 0, 0); try { return GetWindowRgn(h, r); } finally { DeleteObject(r); } }

    public const int GWL_STYLE = -16, GWL_EXSTYLE = -20;
    public const int WS_EX_LAYERED = 0x80000, WS_EX_TOOLWINDOW = 0x80, WS_EX_TRANSPARENT = 0x20, WS_EX_NOACTIVATE = 0x08000000;
    public const int WS_CAPTION = 0x00C00000, WS_THICKFRAME = 0x00040000, WS_CHILD = 0x40000000;

    public static string Sinif(IntPtr h) { var s = new StringBuilder(128); GetClassName(h, s, 128); return s.ToString(); }
    public static RECT Cerceve(IntPtr h)
    {
        RECT r; if (DwmGetWindowAttribute(h, 9, out r, Marshal.SizeOf(typeof(RECT))) == 0 && r.W > 0) return r; // DWMWA_EXTENDED_FRAME_BOUNDS
        GetWindowRect(h, out r); return r;
    }
}

public class Ayar
{
    public string dil = "";
    public bool seffaf = true;       // pencereler yari saydam
    public int opaklik = 88;         // yuzde
    public bool aktifTam = true;     // ondeki pencere tam opak
    public bool jole = true;         // surüklerken jöle
    public int yumusaklik = 1;       // 0 yumusak, 1 orta, 2 sert
    public bool video = true;        // video oynatici ve video sitesi pencereleri saydam olmasin
}

class Uygulama
{
    internal static string Klasor = AppDomain.CurrentDomain.BaseDirectory;
    internal static string AyarYolu = Path.Combine(Klasor, "ayar.json");
    internal static string HaricYolu = Path.Combine(Klasor, "haric.txt");
    internal static string DegisenYolu = Path.Combine(Klasor, "degisen.txt");
    internal Ayar ayar = new Ayar();
    internal Seffaflik seffaflik; internal Jole jole;
    WF.NotifyIcon tepsi; IntPtr[] kancalar = new IntPtr[0]; N.OlayIslevi olayIslevi; DispatcherTimer tarama;
    internal bool testModu;

    [STAThread]
    static int Main(string[] arg)
    {
        if (arg.Length > 0 && arg[0] == "--deneme-pencere") { DenemePenceresi.Calistir(arg.Length > 1 ? arg[1] : "Deneme"); return 0; }
        if (arg.Length > 0 && arg[0] == "--deneme-wpf")
        {
            var a = new Application();
            a.Run(new Window { Title = "WPF Deneme", Width = 500, Height = 340, Left = 300, Top = 220, WindowStartupLocation = WindowStartupLocation.Manual, Background = new LinearGradientBrush(Color.FromRgb(0x7B, 0x2F, 0xF7), Color.FromRgb(0xF1, 0x07, 0x8B), 45), Content = new TextBlock { Text = "WPF Deneme", FontSize = 36, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } });
            return 0;
        }
        if (arg.Length > 1 && arg[0] == "--bekle") { try { Process.GetProcessById(int.Parse(arg[1])).WaitForExit(10000); } catch (Exception) { } }
        bool yeni; var kilit = new Mutex(true, "OrdekCam_tek", out yeni);
        bool test = arg.Length > 1 && arg[0] == "--test";
        if (!yeni && !test) return 0;
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var u = new Uygulama { testModu = test };
        app.Startup += delegate { u.Basla(); if (test) app.Dispatcher.BeginInvoke(new Action(delegate { var x = Deneme.Calistir(u, arg[1]); })); };
        app.Exit += delegate { u.Kapat(); };
        AppDomain.CurrentDomain.UnhandledException += delegate { try { u.Kapat(); } catch (Exception) { } };
        app.DispatcherUnhandledException += (s, e) => { try { File.AppendAllText(Path.Combine(Klasor, "hata.log"), DateTime.Now + " " + e.Exception + "\r\n"); } catch (Exception) { } e.Handled = true; };
        app.Run();
        GC.KeepAlive(kilit); return 0;
    }

    internal void Basla()
    {
        AyarOku(); HaricHazirla();
        Seffaflik.OncekiniGeriAl();
        seffaflik = new Seffaflik(this); jole = new Jole(this);
        olayIslevi = Olay;
        // 3 = one gelme, 0xA/0xB = tasima basladi/bitti, 0x8002 = pencere gorundu
        kancalar = new[] {
            N.SetWinEventHook(0x0003, 0x0003, IntPtr.Zero, olayIslevi, 0, 0, 2),
            N.SetWinEventHook(0x000A, 0x000B, IntPtr.Zero, olayIslevi, 0, 0, 2),
            N.SetWinEventHook(0x8002, 0x8002, IntPtr.Zero, olayIslevi, 0, 0, 2) };
        tarama = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1500) };
        tarama.Tick += delegate { seffaflik.Tara(); }; tarama.Start();
        seffaflik.Tara();
        if (!testModu) TepsiKur();
    }

    internal void Kapat()
    {
        foreach (var k in kancalar) if (k != IntPtr.Zero) N.UnhookWinEvent(k);
        kancalar = new IntPtr[0];
        if (jole != null) jole.Iptal();
        if (seffaflik != null) seffaflik.HepsiniGeriAl();
        if (tepsi != null) { tepsi.Visible = false; tepsi.Dispose(); tepsi = null; }
    }

    void Olay(IntPtr kanca, uint olay, IntPtr h, int nesne, int cocuk, uint is_, uint zaman)
    {
        if (nesne != 0 || h == IntPtr.Zero) return;
        try
        {
            if (olay == 0x000A) { if (ayar.jole) jole.Basla(h); }
            else if (olay == 0x000B) jole.Birak(h);
            else if (olay == 0x0003) seffaflik.OnDegisti();
            else if (olay == 0x8002) seffaflik.Uygula(h);
        }
        catch (Exception e) { try { File.AppendAllText(Path.Combine(Klasor, "hata.log"), DateTime.Now + " " + e + "\r\n"); } catch (Exception) { } }
    }

    // ---------- ayarlar ----------
    void AyarOku()
    {
        try { if (File.Exists(AyarYolu)) ayar = new JavaScriptSerializer().Deserialize<Ayar>(File.ReadAllText(AyarYolu, Encoding.UTF8)) ?? new Ayar(); } catch (Exception) { ayar = new Ayar(); }
        ayar.opaklik = Math.Max(30, Math.Min(100, ayar.opaklik)); ayar.yumusaklik = Math.Max(0, Math.Min(2, ayar.yumusaklik));
    }
    internal void AyarYaz() { if (testModu) return; try { File.WriteAllText(AyarYolu, new JavaScriptSerializer().Serialize(ayar), new UTF8Encoding(false)); } catch (Exception) { } }

    internal HashSet<string> haric = new HashSet<string>(StringComparer.OrdinalIgnoreCase); DateTime haricZamani;
    void HaricHazirla()
    {
        if (!File.Exists(HaricYolu))
            File.WriteAllText(HaricYolu, L.T("# Ördek Cam bu programlara hiç dokunmaz. Her satıra bir program adı yaz.") + "\r\ncs2.exe\r\nOrdekDock.exe\r\nOrdekWallpaper.exe\r\nOrdekBaloncuk.exe\r\nsteam.exe\r\nsteamwebhelper.exe\r\nvalorant.exe\r\nobs64.exe\r\n", new UTF8Encoding(true));
        HaricOku();
    }
    internal void HaricOku()
    {
        try
        {
            var z = File.GetLastWriteTimeUtc(HaricYolu); if (z == haricZamani) return; haricZamani = z;
            var yeni = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in File.ReadAllLines(HaricYolu, Encoding.UTF8)) { var t = s.Trim(); if (t.Length == 0 || t.StartsWith("#")) continue; if (!t.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) t += ".exe"; yeni.Add(t); }
            haric = yeni;
        }
        catch (Exception) { }
    }

    // Acilista yonetici olarak (UAC sormadan) baslar: Gorev Zamanlayici'da "OrdekCam" gorevi.
    // Yonetici olmasi gerekir; yoksa Windows yonetici pencerelerine (Gorev Yoneticisi) dokunmamiza izin vermez.
    static int Schtasks(string arg)
    {
        try { var p = Process.Start(new ProcessStartInfo("schtasks.exe", arg) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true }); p.WaitForExit(10000); return p.ExitCode; }
        catch (Exception) { return -1; }
    }
    internal static bool OtomatikBaslat
    {
        get { return Schtasks("/Query /TN OrdekCam") == 0; }
        set
        {
            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")) k.DeleteValue("OrdekCam", false); // eski yontem
            if (!value) { Schtasks("/Delete /TN OrdekCam /F"); return; }
            var exe = Process.GetCurrentProcess().MainModule.FileName;
            Schtasks("/Create /TN OrdekCam /SC ONLOGON /RL HIGHEST /F /TR \"\\\"" + exe + "\\\"\" /RU \"" + Environment.UserDomainName + "\\" + Environment.UserName + "\"");
        }
    }
    internal static bool Yonetici { get { return new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator); } }

    // ---------- tepsi simgesi ----------
    void TepsiKur()
    {
        System.Drawing.Icon simge; try { simge = System.Drawing.Icon.ExtractAssociatedIcon(Process.GetCurrentProcess().MainModule.FileName); } catch (Exception) { simge = System.Drawing.SystemIcons.Application; }
        tepsi = new WF.NotifyIcon { Icon = simge, Text = "Ördek Cam", Visible = true, ContextMenuStrip = new WF.ContextMenuStrip() };
        tepsi.ContextMenuStrip.Opening += delegate { MenuDoldur(); };
        tepsi.MouseClick += (s, e) => { if (e.Button == WF.MouseButtons.Left) { ayar.seffaf = !ayar.seffaf; AyarYaz(); seffaflik.Tara(); } };
    }

    void MenuDoldur()
    {
        var m = tepsi.ContextMenuStrip; m.Items.Clear();
        m.Items.Add(new WF.ToolStripMenuItem("Ördek Cam" + (Yonetici ? " (" + L.T("yönetici") + ")" : "")) { Enabled = false });
        m.Items.Add(new WF.ToolStripSeparator());
        Sec(m.Items, L.T("Şeffaf pencereler"), ayar.seffaf, delegate { ayar.seffaf = !ayar.seffaf; });
        var o = new WF.ToolStripMenuItem(L.T("Opaklık")); m.Items.Add(o);
        foreach (var y in new[] { 95, 90, 88, 85, 80, 75, 70, 60 }) { int yy = y; Sec(o.DropDownItems, "%" + y, ayar.opaklik == y, delegate { ayar.opaklik = yy; }); }
        Sec(m.Items, L.T("Öndeki pencere tam görünsün"), ayar.aktifTam, delegate { ayar.aktifTam = !ayar.aktifTam; });
        Sec(m.Items, L.T("Video pencereleri tam görünsün"), ayar.video, delegate { ayar.video = !ayar.video; });
        m.Items.Add(new WF.ToolStripSeparator());
        Sec(m.Items, L.T("Jöle efekti (sürüklerken)"), ayar.jole, delegate { ayar.jole = !ayar.jole; });
        var j = new WF.ToolStripMenuItem(L.T("Jöle yumuşaklığı")); m.Items.Add(j);
        var adlar = new[] { L.T("Yumuşak"), L.T("Orta"), L.T("Sert") };
        for (int i = 0; i < 3; i++) { int ii = i; Sec(j.DropDownItems, adlar[i], ayar.yumusaklik == i, delegate { ayar.yumusaklik = ii; }); }
        m.Items.Add(new WF.ToolStripSeparator());
        var h = new WF.ToolStripMenuItem(L.T("Hariç tutulan programlar…")); h.Click += delegate { try { Process.Start("notepad.exe", "\"" + HaricYolu + "\""); } catch (Exception) { } }; m.Items.Add(h);
        var b = new WF.ToolStripMenuItem(L.T("Bilgisayar açılınca başlat")) { Checked = OtomatikBaslat }; b.Click += delegate { try { OtomatikBaslat = !OtomatikBaslat; } catch (Exception) { } }; m.Items.Add(b);
        var d = new WF.ToolStripMenuItem(L.T("Dil / Language")); m.Items.Add(d);
        foreach (var x in new[] { new[] { "tr", "Türkçe" }, new[] { "en", "English" } }) { var kod = x[0]; Sec(d.DropDownItems, x[1], L.Dil == kod, delegate { ayar.dil = kod; AyarYaz(); YenidenBaslat(); }); }
        m.Items.Add(new WF.ToolStripSeparator());
        var c = new WF.ToolStripMenuItem(L.T("Çıkış")); c.Click += delegate { Application.Current.Shutdown(); }; m.Items.Add(c);
    }

    void Sec(WF.ToolStripItemCollection yer, string ad, bool secili, Action is_)
    {
        var x = new WF.ToolStripMenuItem(ad) { Checked = secili }; x.Click += delegate { is_(); AyarYaz(); seffaflik.Tara(); }; yer.Add(x);
    }

    void YenidenBaslat()
    {
        Kapat(); try { Process.Start(Process.GetCurrentProcess().MainModule.FileName, "--bekle " + Process.GetCurrentProcess().Id); } catch (Exception) { }
        Application.Current.Shutdown();
    }
}

// ---------- yari saydam pencereler ----------
class Seffaflik
{
    readonly Uygulama u;
    // bizim katman verdigimiz pencereler: ilk uzantili stili (geri almak icin)
    readonly Dictionary<IntPtr, int> bizim = new Dictionary<IntPtr, int>();
    readonly Dictionary<IntPtr, byte> sonAlfa = new Dictionary<IntPtr, byte>();
    readonly Dictionary<uint, string> surecAdi = new Dictionary<uint, string>();
    static readonly HashSet<string> sinifHaric = new HashSet<string> { "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "Windows.UI.Core.CoreWindow", "TopLevelWindowForOverflowXamlIsland", "NotifyIconOverflowWindow", "#32768", "tooltips_class32", "SysShadow", "Xaml_WindowedPopupClass", "ForegroundStaging", "MultitaskingViewFrame", "TaskListThumbnailWnd", "EdgeUiInputTopWndClass", "EdgeUiInputWndClass", "IME", "MSCTFIME UI" };
    readonly uint benimPid = (uint)Process.GetCurrentProcess().Id;
    internal bool kendiSurecim; // test icin kendi pencerelerimize de izin ver
    internal Func<IntPtr, bool> sadece; // test: yalniz bu pencerelere dokun
    internal IntPtr joleHedefi;

    public Seffaflik(Uygulama u) { this.u = u; }

    internal string SurecAdi(IntPtr h)
    {
        uint pid; N.GetWindowThreadProcessId(h, out pid); string ad;
        if (surecAdi.TryGetValue(pid, out ad)) return ad;
        try { ad = Process.GetProcessById((int)pid).ProcessName + ".exe"; } catch (Exception) { ad = ""; }
        if (surecAdi.Count > 500) surecAdi.Clear(); surecAdi[pid] = ad; return ad;
    }

    internal static bool TamEkran(IntPtr h)
    {
        N.RECT r; if (!N.GetWindowRect(h, out r)) return false;
        var mi = new N.MONITORINFO { cbSize = Marshal.SizeOf(typeof(N.MONITORINFO)) };
        if (!N.GetMonitorInfo(N.MonitorFromWindow(h, 2), ref mi)) return false;
        bool kaplar = r.L <= mi.rcMonitor.L && r.T <= mi.rcMonitor.T && r.R >= mi.rcMonitor.R && r.B >= mi.rcMonitor.B;
        return kaplar && (N.GetWindowLong(h, N.GWL_STYLE) & N.WS_CAPTION) != N.WS_CAPTION;
    }

    // pencereye dokunabilir miyiz?
    internal bool Uygun(IntPtr h, bool jole = false)
    {
        if (h == IntPtr.Zero || !N.IsWindowVisible(h) || N.IsIconic(h)) return false;
        if (sadece != null && !sadece(h)) return false;
        if (N.GetAncestor(h, 2) != h) return false; // yalniz ust pencereler
        int st = N.GetWindowLong(h, N.GWL_STYLE), ex = N.GetWindowLong(h, N.GWL_EXSTYLE);
        if ((st & N.WS_CHILD) != 0 || (ex & N.WS_EX_TOOLWINDOW) != 0) return false;
        if ((st & N.WS_CAPTION) != N.WS_CAPTION && (st & N.WS_THICKFRAME) == 0) return false;
        if (!bizim.ContainsKey(h) && (ex & N.WS_EX_LAYERED) != 0) return false; // program kendi saydamligini yonetiyor
        var s = N.Sinif(h); if (sinifHaric.Contains(s) || s.StartsWith("XamlExplorerHostIslandWindow")) return false;
        uint pid; N.GetWindowThreadProcessId(h, out pid); if (pid == benimPid && !kendiSurecim) return false;
        var ad = SurecAdi(h); // Ördek uygulamalari saydamliktan haric, ama jöle olabilir
        if (u.haric.Contains(ad) && !(jole && ad.StartsWith("Ordek", StringComparison.OrdinalIgnoreCase))) return false;
        N.RECT r; N.GetWindowRect(h, out r); if (r.W < 120 || r.H < 80) return false;
        if (TamEkran(h)) return false;
        return true;
    }

    // video: oynatici programlari ve basliginda video sitesi gecen tarayici pencereleri (YouTube uygulamasi dahil)
    static readonly string[] videoProgram = { "vlc.exe", "mpc-hc.exe", "mpc-hc64.exe", "mpc-be.exe", "mpc-be64.exe", "PotPlayer.exe", "PotPlayer64.exe", "PotPlayerMini.exe", "PotPlayerMini64.exe", "mpv.exe", "wmplayer.exe", "Microsoft.Media.Player.exe", "Video.UI.exe", "KMPlayer.exe", "KMPlayer64X.exe", "GOM.exe", "Netflix.exe", "PrimeVideo.exe", "Disney.exe", "stremio.exe", "Kodi.exe", "Plex.exe" };
    static readonly string[] videoBaslik = { "YouTube", "Netflix", "Twitch", "Prime Video", "Disney+", "Kick", "Vimeo", "Dailymotion", "BluTV", "Exxen", "puhutv", "TOD", "Gain", "TV+", "beIN", "MUBI", "HBO Max", "Max |", "Crunchyroll", "TRT İzle", "tabii" };
    internal bool Video(IntPtr h)
    {
        var ad = SurecAdi(h);
        foreach (var p in videoProgram) if (string.Equals(ad, p, StringComparison.OrdinalIgnoreCase)) return true;
        var sb = new StringBuilder(512); N.GetWindowText(h, sb, 512); var b = sb.ToString(); if (b.Length == 0) return false;
        foreach (var v in videoBaslik)
        {
            int i = b.IndexOf(v, StringComparison.OrdinalIgnoreCase); if (i < 0) continue;
            int son = i + v.Length; // kelime olarak gecsin ("Gain" -> "Against" olmasin)
            bool once = i == 0 || !char.IsLetterOrDigit(b[i - 1]), sonra = son >= b.Length || !char.IsLetterOrDigit(b[son]) || !char.IsLetterOrDigit(v[v.Length - 1]);
            if (once && sonra) return true;
        }
        return false;
    }

    internal byte HedefAlfa(IntPtr h)
    {
        if (u.ayar.aktifTam && N.GetAncestor(N.GetForegroundWindow(), 2) == h) return 255;
        return (byte)Math.Round(u.ayar.opaklik * 255 / 100.0);
    }

    // pencereye katman verir; basarili olursa true
    internal bool Katmanla(IntPtr h)
    {
        if (bizim.ContainsKey(h)) return true;
        int ex = N.GetWindowLong(h, N.GWL_EXSTYLE);
        if ((ex & N.WS_EX_LAYERED) != 0) return false;
        N.SetWindowLong(h, N.GWL_EXSTYLE, ex | N.WS_EX_LAYERED);
        if ((N.GetWindowLong(h, N.GWL_EXSTYLE) & N.WS_EX_LAYERED) == 0) return false; // yonetici penceresi vb.
        N.SetLayeredWindowAttributes(h, 0, 255, 2);
        bizim[h] = ex; Kaydet(); return true;
    }

    internal void AlfaVer(IntPtr h, byte a)
    {
        byte eski; if (sonAlfa.TryGetValue(h, out eski) && eski == a) return;
        if (N.SetLayeredWindowAttributes(h, 0, a, 2)) sonAlfa[h] = a;
    }

    internal void Uygula(IntPtr h)
    {
        if (h == joleHedefi) return;
        bool uygun = u.ayar.seffaf && Uygun(h) && !(u.ayar.video && Video(h)); // video penceresi tamamen eski haline doner
        if (!uygun) { if (bizim.ContainsKey(h)) GeriAl(h); return; }
        byte a = HedefAlfa(h);
        if (a == 255 && !bizim.ContainsKey(h)) return; // tam opaksa hic dokunma
        if (!Katmanla(h)) return;
        AlfaVer(h, a);
    }

    internal void GeriAl(IntPtr h)
    {
        int ex; if (!bizim.TryGetValue(h, out ex)) return;
        bizim.Remove(h); sonAlfa.Remove(h);
        if (N.IsWindow(h))
        {
            N.SetLayeredWindowAttributes(h, 0, 255, 2);
            N.SetWindowLong(h, N.GWL_EXSTYLE, N.GetWindowLong(h, N.GWL_EXSTYLE) & ~N.WS_EX_LAYERED);
            N.RedrawWindow(h, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0004 | 0x0080 | 0x0400); // invalidate|erase|allchildren|frame
        }
        Kaydet();
    }

    internal void HepsiniGeriAl() { foreach (var h in bizim.Keys.ToList()) GeriAl(h); try { File.Delete(Uygulama.DegisenYolu); } catch (Exception) { } }
    internal bool Bizim(IntPtr h) { return bizim.ContainsKey(h); }

    internal void OnDegisti() { foreach (var h in bizim.Keys.ToList()) if (h != joleHedefi) Uygula(h); Uygula(N.GetAncestor(N.GetForegroundWindow(), 2)); }

    internal void Tara()
    {
        u.HaricOku();
        foreach (var h in bizim.Keys.ToList()) if (!N.IsWindow(h)) { bizim.Remove(h); sonAlfa.Remove(h); }
        var liste = new List<IntPtr>();
        N.EnumWindows((h, l) => { liste.Add(h); return true; }, IntPtr.Zero);
        foreach (var h in liste) Uygula(h);
        Kaydet();
    }

    // Ördek Cam cokerse pencereler saydam kalmasin: listeyi diske yazar, bir sonraki acilista geri alir.
    string sonKayit = "";
    void Kaydet()
    {
        var s = string.Join("\r\n", bizim.Select(x => x.Key.ToInt64() + "\t" + x.Value));
        if (s == sonKayit) return; sonKayit = s;
        try { if (s.Length == 0) File.Delete(Uygulama.DegisenYolu); else File.WriteAllText(Uygulama.DegisenYolu, s); } catch (Exception) { }
    }
    internal static void OncekiniGeriAl()
    {
        try
        {
            if (!File.Exists(Uygulama.DegisenYolu)) return;
            foreach (var satir in File.ReadAllLines(Uygulama.DegisenYolu))
            {
                var p = satir.Split('\t'); if (p.Length != 2) continue;
                var h = new IntPtr(long.Parse(p[0])); int ex = int.Parse(p[1]);
                if (!N.IsWindow(h) || (ex & N.WS_EX_LAYERED) != 0) continue;
                int simdi = N.GetWindowLong(h, N.GWL_EXSTYLE); if ((simdi & N.WS_EX_LAYERED) == 0) continue;
                N.SetLayeredWindowAttributes(h, 0, 255, 2); N.SetWindowLong(h, N.GWL_EXSTYLE, simdi & ~N.WS_EX_LAYERED);
                N.RedrawWindow(h, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0004 | 0x0080 | 0x0400);
            }
            File.Delete(Uygulama.DegisenYolu);
        }
        catch (Exception) { }
    }
}

// ---------- jöle efekti ----------
class Jole
{
    readonly Uygulama u;
    const int NX = 9, NY = 9;
    Window kat; Viewport3D sahne; MeshGeometry3D ag; DiffuseMaterial malzeme; ImageBrush firca;
    // bolgeyle: katman verilemeyen pencere (WPF vb.) bos bolgeyle gizlendi
    IntPtr h; bool surukleniyor, aktif, bizKatmanladik, bolgeyle; int ilkW, ilkH; double kx, ky; // kx,ky: tutulan nokta (piksel, pencere icinde)
    double[] px = new double[NX * NY], py = new double[NX * NY], vx = new double[NX * NY], vy = new double[NX * NY], k = new double[NX * NY], sonum = new double[NX * NY];
    double[] dx = new double[NX * NY], dy = new double[NX * NY]; // dinlenme konumu (pencere icinde)
    double pvx, pvy; int sonL, sonT; // pencerenin hizi (px/sn) ve son konumu
    double olcek = 1, ekranX, ekranY; DateTime son, birakma; int kare; internal double ortKareMs; double toplamMs;
    internal int SonKareSayisi { get { return kare; } }
    internal bool Aktif { get { return aktif; } }
    internal Viewport3D Sahne { get { return sahne; } }

    public Jole(Uygulama u) { this.u = u; KatHazirla(); }

    void KatHazirla()
    {
        ekranX = N.GetSystemMetrics(76); ekranY = N.GetSystemMetrics(77);
        double ew = N.GetSystemMetrics(78), eh = N.GetSystemMetrics(79);
        using (var g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero)) olcek = g.DpiX / 96.0;
        ag = new MeshGeometry3D(); var uv = new PointCollection(); var ucgen = new Int32Collection();
        for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++) { ag.Positions.Add(new Point3D()); uv.Add(new Point(i / (double)(NX - 1), j / (double)(NY - 1))); }
        for (int j = 0; j < NY - 1; j++) for (int i = 0; i < NX - 1; i++)
        {
            int a = j * NX + i, b = a + 1, c = a + NX, d = c + 1;
            ucgen.Add(a); ucgen.Add(c); ucgen.Add(b); ucgen.Add(b); ucgen.Add(c); ucgen.Add(d);
        }
        ag.TextureCoordinates = uv; ag.TriangleIndices = ucgen;
        firca = new ImageBrush { ViewportUnits = BrushMappingMode.Absolute, Viewport = new Rect(0, 0, 1, 1) };
        malzeme = new DiffuseMaterial(firca);
        var model = new GeometryModel3D(ag, malzeme) { BackMaterial = malzeme };
        var grup = new Model3DGroup(); grup.Children.Add(new AmbientLight(Colors.White)); grup.Children.Add(model);
        double wd = ew / olcek, hd = eh / olcek;
        sahne = new Viewport3D { Camera = new OrthographicCamera(new Point3D(wd / 2, -hd / 2, 100), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), wd), IsHitTestVisible = false, ClipToBounds = false };
        sahne.Children.Add(new ModelVisual3D { Content = grup });
        kat = new Window
        {
            WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent, Topmost = true, ShowInTaskbar = false, ShowActivated = false,
            ResizeMode = ResizeMode.NoResize, Left = ekranX / olcek, Top = ekranY / olcek, Width = wd, Height = hd, Content = sahne, Title = "OrdekCamKatman", Opacity = 1
        };
        kat.SourceInitialized += delegate { var w = new WindowInteropHelper(kat).Handle; N.SetWindowLong(w, N.GWL_EXSTYLE, N.GetWindowLong(w, N.GWL_EXSTYLE) | N.WS_EX_TRANSPARENT | N.WS_EX_TOOLWINDOW | N.WS_EX_NOACTIVATE | N.WS_EX_LAYERED); };
        // ilk gosterim yavas oldugu icin bir kez gorunmez olarak ac-kapat
        sahne.Visibility = Visibility.Hidden; kat.Show(); OlcekGuncelle(); kat.Hide(); sahne.Visibility = Visibility.Visible;
    }

    // Olcegi katmanin kendisinden al: Windows'un genel DPI'si (GDI) ile WPF'in bu pencere icin kullandigi olcek
    // farkli olabiliyor; o zaman jöle goruntusu olcek kadar kucuk ve kaymis ciziliyordu (%125'te 786 px pencere 629 px).
    void OlcekGuncelle()
    {
        var src = PresentationSource.FromVisual(kat); if (src == null || src.CompositionTarget == null) return;
        double m = src.CompositionTarget.TransformToDevice.M11; if (m <= 0) return;
        double ex = N.GetSystemMetrics(76), ey = N.GetSystemMetrics(77), ew = N.GetSystemMetrics(78), eh = N.GetSystemMetrics(79);
        double wd = ew / m, hd = eh / m;
        if (Math.Abs(m - olcek) < 0.001 && ex == ekranX && ey == ekranY && Math.Abs(kat.Width - wd) < 0.5 && Math.Abs(kat.Height - hd) < 0.5) return;
        olcek = m; ekranX = ex; ekranY = ey;
        kat.Left = ex / m; kat.Top = ey / m; kat.Width = wd; kat.Height = hd;
        sahne.Camera = new OrthographicCamera(new Point3D(wd / 2, -hd / 2, 100), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), wd);
    }

    void Sertlik(out double kAz, out double kCok, out double zeta)
    {
        switch (u.ayar.yumusaklik)
        {
            case 0: kAz = 40; kCok = 1100; zeta = 0.2; break;
            case 2: kAz = 160; kCok = 2400; zeta = 0.38; break;
            default: kAz = 80; kCok = 1600; zeta = 0.28; break;
        }
    }

    internal void Basla(IntPtr pencere) { Basla(pencere, null); }

    internal void Basla(IntPtr pencere, Point? tutma)
    {
        pencere = N.GetAncestor(pencere, 2);
        if (aktif) Bitir();
        var s = u.seffaflik;
        if (!s.Uygun(pencere, true)) return;
        var f = N.Cerceve(pencere); N.RECT w; N.GetWindowRect(pencere, out w);
        if (f.W < 120 || f.H < 80) return;
        OlcekGuncelle(); // ekran ya da olcek sonradan degismis olabilir
        var resim = Yakala(pencere, w, f); if (resim == null) return;
        h = pencere; ilkW = f.W; ilkH = f.H;
        N.POINT imlec; N.GetCursorPos(out imlec);
        if (tutma.HasValue) { kx = tutma.Value.X; ky = tutma.Value.Y; }
        else { kx = imlec.X - f.L; ky = imlec.Y - f.T; if (kx < 0 || ky < 0 || kx > f.W || ky > f.H) { kx = f.W / 2.0; ky = 16; } }
        double kAz, kCok, zeta; Sertlik(out kAz, out kCok, out zeta);
        double kosegen = Math.Sqrt(f.W * (double)f.W + f.H * (double)f.H);
        for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++)
        {
            int n = j * NX + i; dx[n] = i * f.W / (double)(NX - 1); dy[n] = j * f.H / (double)(NY - 1);
            px[n] = f.L + dx[n]; py[n] = f.T + dy[n]; vx[n] = vy[n] = 0;
            double uz = Math.Sqrt((dx[n] - kx) * (dx[n] - kx) + (dy[n] - ky) * (dy[n] - ky));
            k[n] = kAz + (kCok - kAz) * Math.Exp(-3.2 * uz / kosegen); sonum[n] = 2 * zeta * Math.Sqrt(k[n]);
        }
        firca.ImageSource = resim; firca.Opacity = (s.Bizim(h) ? s.HedefAlfa(h) : 255) / 255.0;
        if (firca.Opacity > 0.99) firca.Opacity = 1;
        Ciz();
        // gercek pencereyi gizle (hareket etmeye devam eder, biz onun yerine ciziyoruz)
        bizKatmanladik = !s.Bizim(h); bolgeyle = false;
        if (!s.Katmanla(h))
        {
            // katman kabul etmeyen pencere: kendi bolgesi yoksa gecici olarak bos bolge ver
            if (N.BolgeTipi(h) != 0) { h = IntPtr.Zero; return; }
            N.SetWindowRgn(h, N.CreateRectRgn(0, 0, 0, 0), true);
            if (N.BolgeTipi(h) != 1) { N.SetWindowRgn(h, IntPtr.Zero, true); h = IntPtr.Zero; return; } // NULLREGION degil: izin yok
            bolgeyle = true; bizKatmanladik = false;
        }
        s.joleHedefi = h; kat.Show(); if (!bolgeyle) s.AlfaVer(h, 1);
        aktif = true; surukleniyor = true; son = DateTime.Now; kare = 0; toplamMs = 0; sonL = f.L; sonT = f.T; pvx = pvy = 0;
        CompositionTarget.Rendering -= Kare; CompositionTarget.Rendering += Kare;
    }

    internal void Birak(IntPtr pencere)
    {
        if (!aktif || N.GetAncestor(pencere, 2) != h) return;
        surukleniyor = false; birakma = DateTime.Now;
        double kAz, kCok, zeta; Sertlik(out kAz, out kCok, out zeta);
        double kb = (kAz + kCok) * 0.35;
        for (int n = 0; n < k.Length; n++) { k[n] = kb; sonum[n] = 2 * zeta * Math.Sqrt(kb); }
    }

    void Kare(object s, EventArgs e)
    {
        if (!aktif) return;
        var simdi = DateTime.Now; double dt = Math.Min(1 / 30.0, (simdi - son).TotalSeconds); son = simdi;
        var t0 = Stopwatch.GetTimestamp();
        if (!N.IsWindow(h)) { Bitir(); return; }
        var f = N.Cerceve(h);
        if (Math.Abs(f.W - ilkW) > 2 || Math.Abs(f.H - ilkH) > 2) { Bitir(); return; } // boyutlandirma ya da yaslama: jöle yok
        // Sonum pencerenin hizina gore: sabit hizla tasirken uzak (yumusak) noktalar geride kalip pencere
        // kuculmesin/uzamasin; jöle yalniz hizlanma, yon degistirme ve birakmada sallansin.
        if (dt > 0) { pvx += ((f.L - sonL) / dt - pvx) * 0.5; pvy += ((f.T - sonT) / dt - pvy) * 0.5; }
        sonL = f.L; sonT = f.T;
        int adim = Math.Max(1, (int)Math.Ceiling(dt * 240)); double h_ = dt / adim; double enCok = 0;
        for (int a = 0; a < adim; a++)
            for (int n = 0; n < px.Length; n++)
            {
                double hx = f.L + dx[n], hy = f.T + dy[n];
                vx[n] += (k[n] * (hx - px[n]) - sonum[n] * (vx[n] - pvx)) * h_; vy[n] += (k[n] * (hy - py[n]) - sonum[n] * (vy[n] - pvy)) * h_;
                px[n] += vx[n] * h_; py[n] += vy[n] * h_;
            }
        for (int n = 0; n < px.Length; n++) { double fx = Math.Abs(px[n] - f.L - dx[n]) + Math.Abs(py[n] - f.T - dy[n]); if (fx > enCok) enCok = fx; enCok = Math.Max(enCok, (Math.Abs(vx[n]) + Math.Abs(vy[n])) / 40); }
        Ciz();
        kare++; toplamMs += (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency; ortKareMs = toplamMs / kare;
        if (!surukleniyor && (enCok < 0.5 || (simdi - birakma).TotalSeconds > 3)) Bitir();
    }

    void Ciz()
    {
        var p = new Point3DCollection(px.Length);
        for (int n = 0; n < px.Length; n++) p.Add(new Point3D((px[n] - ekranX) / olcek, -(py[n] - ekranY) / olcek, 0));
        ag.Positions = p;
    }

    internal void Bitir()
    {
        if (!aktif) return; aktif = false; CompositionTarget.Rendering -= Kare;
        var s = u.seffaflik; var pencere = h; h = IntPtr.Zero; s.joleHedefi = IntPtr.Zero;
        if (N.IsWindow(pencere))
        {
            byte a = s.HedefAlfa(pencere);
            if (bolgeyle) { N.SetWindowRgn(pencere, IntPtr.Zero, true); bolgeyle = false; }
            else if (bizKatmanladik && (a == 255 || !u.ayar.seffaf || !s.Uygun(pencere))) s.GeriAl(pencere); else { s.AlfaVer(pencere, a); s.Uygula(pencere); }
        }
        // gercek pencere ciziminden sonra katmani kaldir (titreme olmasin)
        kat.Dispatcher.BeginInvoke(new Action(delegate { if (!aktif) { kat.Hide(); firca.ImageSource = null; } }), DispatcherPriority.ContextIdle);
    }

    internal void Iptal() { if (aktif) { Bitir(); if (kat != null) kat.Hide(); } }

    // pencerenin goruntusunu alir (gorunur cerceve kadar), koselerini yuvarlar
    BitmapSource Yakala(IntPtr pencere, N.RECT w, N.RECT f)
    {
        if (w.W <= 0 || w.H <= 0) return null;
        int fx = Math.Max(0, f.L - w.L), fy = Math.Max(0, f.T - w.T), fw = Math.Min(f.W, w.W - fx), fh = Math.Min(f.H, w.H - fy);
        if (fw <= 0 || fh <= 0) return null;
        byte[] p = new byte[fw * fh * 4];
        using (var bmp = new System.Drawing.Bitmap(w.W, w.H, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
        {
            using (var g = System.Drawing.Graphics.FromImage(bmp)) { var dc = g.GetHdc(); bool ok; try { ok = N.PrintWindow(pencere, dc, 2); } finally { g.ReleaseHdc(dc); } if (!ok) return null; }
            var veri = bmp.LockBits(new System.Drawing.Rectangle(fx, fy, fw, fh), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try { for (int y = 0; y < fh; y++) Marshal.Copy(veri.Scan0 + y * veri.Stride, p, y * fw * 4, fw * 4); }
            finally { bmp.UnlockBits(veri); }
        }
        int dolu = 0;
        for (int i = 0; i < p.Length; i += 4) { p[i + 3] = 255; if (p[i] + p[i + 1] + p[i + 2] > 12) dolu++; }
        if (dolu < fw * fh / 50) return null; // goruntu bos geldi
        double r = 8 * olcek;
        for (int y = 0; y < fh; y++)
        {
            double cy = y < r ? r - y - 0.5 : (y >= fh - r ? y - (fh - r) + 0.5 : -1); if (cy < 0) continue;
            for (int x = 0; x < fw; x++)
            {
                double cx = x < r ? r - x - 0.5 : (x >= fw - r ? x - (fw - r) + 0.5 : -1); if (cx < 0) continue;
                double d = Math.Sqrt(cx * cx + cy * cy) - r; if (d <= -0.5) continue;
                p[(y * fw + x) * 4 + 3] = (byte)(d >= 0.5 ? 0 : (0.5 - d) * 255);
            }
        }
        var b = BitmapSource.Create(fw, fh, 96, 96, PixelFormats.Bgra32, null, p, fw * 4); b.Freeze(); return b;
    }
}

// ---------- test icin basit pencere (ayri surecte acilir) ----------
static class DenemePenceresi
{
    internal static void Calistir(string baslik)
    {
        // WPF pencereleri katman stilini geri sildigi icin deneme penceresi WinForms
        var f = new WF.Form { Text = baslik, Width = 640, Height = 440, StartPosition = WF.FormStartPosition.Manual, Left = 250, Top = 200 };
        f.Paint += (s, e) =>
        {
            using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(f.ClientRectangle, System.Drawing.Color.FromArgb(0xFF, 0x9F, 0x1C), System.Drawing.Color.FromArgb(0x2E, 0xC4, 0xB6), 45f)) e.Graphics.FillRectangle(b, f.ClientRectangle);
            using (var yazi = new System.Drawing.Font("Segoe UI", 28, System.Drawing.FontStyle.Bold))
                WF.TextRenderer.DrawText(e.Graphics, baslik, yazi, f.ClientRectangle, System.Drawing.Color.White, WF.TextFormatFlags.HorizontalCenter | WF.TextFormatFlags.VerticalCenter);
        };
        f.Resize += delegate { f.Invalidate(); };
        WF.Application.Run(f);
    }
}
