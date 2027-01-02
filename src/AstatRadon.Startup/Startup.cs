using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using AstatRadon.Core.Diagnostics;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;

internal sealed partial class Startup : Form
{
    readonly string root = FindApplicationRoot();
    readonly ListView log = new ListView();
    readonly System.Collections.Generic.List<ListViewItem> history = new System.Collections.Generic.List<ListViewItem>();
    readonly Label status = new Label();
    readonly Button proceed = new Button();
    readonly bool inspect;
    readonly bool gatewayOnly;
    readonly string? qaProfile;
    bool localReady;
    bool localChecksReady;
    static readonly Color Orange = Color.FromArgb(255, 77, 13);
    static readonly Color Green = Color.FromArgb(102, 224, 139);
    static readonly Color Red = Color.FromArgb(255, 105, 112);
    string DesktopPath { get { return Path.Combine(root, @"artifacts\owner-profile\desktop"); } }

    static string FindApplicationRoot()
    {
        for (var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); directory is not null; directory = directory.Parent)
            if (Directory.Exists(Path.Combine(directory.FullName, @"artifacts\owner-profile\desktop"))) return directory.FullName;
        return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
    }

    [STAThread] static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        var window = new Startup(args.Contains("--inspect"),args.Contains("--gateway-only"),args);
        Application.Run(window);
        return Environment.ExitCode;
    }
    readonly Stopwatch elapsed = new Stopwatch();
    readonly System.Windows.Forms.Timer animation = new System.Windows.Forms.Timer { Interval = 16 };
    readonly Button details = new Button();
    bool opening, expanded;
    const int IntroMs = 15000;
    const int FadeMs = 950;
    const int ShowWindowNormal = 1;
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hwnd,int command);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int w,int h,uint flags);

    Startup(bool inspection,bool onlyGateway,string[] arguments)
    {
        inspect = inspection;
        gatewayOnly = onlyGateway;
        qaProfile = AppDataDirectory.GetQaProfileName(arguments);
        Text = "AstatRadon · Загрузка";
        BackColor = Color.FromArgb(8,8,12);
        ForeColor = Color.WhiteSmoke;
        Font = new Font("Consolas",10);
        FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.Manual;
        Bounds=Screen.FromPoint(Cursor.Position).Bounds;
        TopMost=true;
        KeyPreview=true;
        DoubleBuffered=true;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        log.View=View.Details;
        log.HeaderStyle=ColumnHeaderStyle.None;
        log.BorderStyle=BorderStyle.None;
        log.BackColor=BackColor;
        log.ForeColor=Color.FromArgb(180,180,191);
        log.Columns.Add("Компонент");
        log.Columns.Add("Состояние");
        status.Text="> Проверка запуска";
        status.ForeColor=Color.FromArgb(150,150,167);
        details.Text="Журнал";
        details.Click+=delegate {expanded=!expanded; LayoutIntro();};
        proceed.Text="Открыть локально";
        proceed.Visible=false;
        proceed.Click+=async delegate {await OpenDesktop();};
        foreach(var button in new[]{details,proceed}) {
            button.FlatStyle=FlatStyle.Flat;
            button.FlatAppearance.BorderSize=0;
            button.BackColor=BackColor;
            button.ForeColor=Color.FromArgb(190,190,201);
        }
        Controls.AddRange(new Control[]{status,log,details,proceed});
        BuildGateway();
        Resize+=delegate {
            LayoutIntro();
            if(WindowState==FormWindowState.Minimized) animation.Stop();
            else if(!animation.Enabled) animation.Start();
        };
        LayoutIntro();
        KeyDown+=delegate(object? sender,KeyEventArgs e) {if(e.KeyCode==Keys.Escape && !opening) Close();};
        animation.Tick+=delegate {Invalidate();};
        FormClosed+=delegate {animation.Dispose();};
        Shown+=async delegate {
            elapsed.Start(); animation.Start();
            try {
                // Diagnostic modes inspect or display the Gateway without starting a user session.
                // Keep the user's legacy credential file intact during those read-only checks.
                if (!inspect && !gatewayOnly) ClearLegacySession();
                if(gatewayOnly) {
                    localReady=File.Exists(Path.Combine(DesktopPath,"AstatRadon.Desktop.exe"));
                    if(localReady) ShowGateway(); else {expanded=true;LayoutIntro();status.Text="> Клиент не найден";}
                    return;
                }
                bool online=await Task.Run((Func<bool>)Check);
                if(IsDisposed) return;
                status.Text=online && localReady ? "> Готово" : "> Проверка завершена с ошибками";
                if(inspect) { Environment.ExitCode=localChecksReady?0:1; Close(); return; }
                if(localReady) {
                    await Task.Delay(Math.Max(0,IntroMs-(int)elapsed.ElapsedMilliseconds));
                    if(IsDisposed) return;
                    ShowGateway(online
                        ? "Подключение к платформе подтверждено. Войдите, чтобы продолжить."
                        : "Платформа недоступна. Локальные инструменты остаются доступными.");
                } else {
                    expanded=true; LayoutIntro(); proceed.Visible=localReady;
                }
            } catch(Exception e) {
                if(IsDisposed) return;
                status.Text="> Ошибка запуска"; Row("Проверка",e.GetBaseException().Message,Red);
                if(inspect) {Environment.ExitCode=1;Close();}
            }
        };
    }

    private static void ClearLegacySession()
    {
        // Legacy launcher sessions predate explicit Device Trust. Never restore them.
        LoginHandoff.ClearForNewLauncherStart();
        string sessionPath = Path.Combine(AppDataDirectory.Resolve(), "session.dat");
        foreach (string path in new[] { sessionPath, sessionPath + ".tmp" })
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    void LayoutIntro()
    {
        if(gatewayVisible) {LayoutGateway();return;}
        int w=Math.Min(650,Math.Max(180,ClientSize.Width-48));
        int x=(ClientSize.Width-w)/2;
        int h=expanded?Math.Max(70,ClientSize.Height/3):Math.Min(76,ClientSize.Height/6);
        int y=ClientSize.Height-h-54;
        log.SetBounds(x,y,w,h);
        log.Columns[0].Width=Math.Max(100,(int)(w*.65));
        log.Columns[1].Width=Math.Max(80,w-log.Columns[0].Width-24);
        status.SetBounds(x,y-31,w-116,25);
        details.SetBounds(x+w-110,y-34,110,26);
        details.Text=expanded?"Свернуть":"Журнал";
        proceed.SetBounds(x+w-210,y+h+3,210,32);
        log.BeginUpdate();
        log.Scrollable=expanded;
        log.Items.Clear();
        log.Items.AddRange((expanded ? history.AsEnumerable() : history.Skip(Math.Max(0,history.Count-3))).ToArray());
        log.EndUpdate();
        if(expanded && log.Items.Count>0) log.Items[log.Items.Count-1].EnsureVisible();
    }
    static double Ease(double t) { t=Math.Max(0,Math.Min(1,t)); return t*t*(3-2*t); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g=e.Graphics;
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        double t=elapsed.Elapsed.TotalSeconds;
        PaintConstellation(g,t);
        float cx=ClientSize.Width/2f, cy=ClientSize.Height*(gatewayVisible?.22f:(expanded?.29f:.42f));
        float size=Math.Max(25,Math.Min(70,ClientSize.Width*.064f));
        using(var font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var format=(StringFormat)StringFormat.GenericTypographic.Clone()) {
            const string name="AstatRadon";
            float tracking=(float)(1+7*(1-Ease(t/2.4)));
            var widths=name.Select(ch=>g.MeasureString(ch.ToString(),font,1000,format).Width).ToArray();
            float x=cx-(widths.Sum()+tracking*(name.Length-1))/2;
            double pulse=.60+.40*Math.Cos(2*Math.PI*Math.Max(0,t-1.8)/2.0);
            for(int i=0;i<name.Length;i++) {
                double reveal=Ease((t-.18-i*.085)/.85);
                var baseColor=i<5?Color.FromArgb(246,246,248):Orange;
                using(var ink=new SolidBrush(Color.FromArgb((int)(255*reveal*pulse),baseColor)))
                    g.DrawString(name[i].ToString(),font,ink,x,cy-size/2+(float)(12*(1-reveal)),format);
                x+=widths[i]+tracking;
            }
        }
        if(gatewayVisible) {
            const string line="ВАША БЕЗОПАСНОСТЬ. ВАШ КОНТРОЛЬ.";
            using(var subtitle=new Font("Consolas",12,FontStyle.Regular,GraphicsUnit.Pixel))
            using(var brush=new SolidBrush(Color.FromArgb(156,156,170))) {
                var measured=g.MeasureString(line,subtitle);
                g.DrawString(line,subtitle,brush,cx-measured.Width/2,cy+size*.56f+20);
            }
        }
    }
    async Task OpenDesktop(bool guestOffline = false)
    {
        if(opening) return;
        opening=true; proceed.Enabled=false;
        try {
            var startInfo = new ProcessStartInfo(Path.Combine(DesktopPath,"AstatRadon.Desktop.exe")) {WorkingDirectory=DesktopPath};
            if (guestOffline) startInfo.ArgumentList.Add("--guest-offline");
            if (qaProfile is not null) { startInfo.ArgumentList.Add("--qa-profile"); startInfo.ArgumentList.Add(qaProfile); }
            using(var app=Process.Start(startInfo) ?? throw new InvalidOperationException("Не удалось запустить клиент.")) {
                var wait=Stopwatch.StartNew();
                IntPtr hwnd;
                while(true) {
                    app.Refresh(); hwnd=app.MainWindowHandle;
                    if(app.HasExited) throw new InvalidOperationException("Клиент завершил работу при запуске.");
                    if(hwnd!=IntPtr.Zero && IsWindowVisible(hwnd) && app.Responding) break;
                    if(wait.ElapsedMilliseconds>20000) throw new TimeoutException("Окно клиента не готово.");
                    await Task.Delay(50);
                    if(IsDisposed) return;
                }
                var screen=Screen.FromControl(this);
                if(Screen.FromHandle(hwnd).DeviceName!=screen.DeviceName)
                    SetWindowPos(hwnd,IntPtr.Zero,screen.Bounds.X+20,screen.Bounds.Y+20,0,0,0x11);
                // Let the Desktop restore its saved, work-area-clamped size instead of
                // overriding it with a maximized window on every launcher start.
                ShowWindow(hwnd,ShowWindowNormal);
                SetForegroundWindow(hwnd);
                SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x13);
                await Task.Delay(Math.Max(0,IntroMs-FadeMs-(int)elapsed.ElapsedMilliseconds));
                if(IsDisposed) return;
                var fade=Stopwatch.StartNew();
                while(fade.ElapsedMilliseconds<FadeMs) {
                    Opacity=1-Ease(fade.Elapsed.TotalMilliseconds/FadeMs);
                    await Task.Delay(16);
                    if(IsDisposed) return;
                }
                Opacity=0;
                SetForegroundWindow(hwnd);
                Close();
            }
        } catch(Exception e) {
            if(IsDisposed) return;
            LoginHandoff.ClearPending();
            if(gatewayVisible) {
                Opacity=1; opening=false;
                SetGatewayMessage("Клиент не удалось открыть: "+e.Message,true);
                return;
            }
            Opacity=1; opening=false; expanded=true; LayoutIntro();
            status.Text="> Ошибка запуска"; Row("Клиент",e.Message,Red);
            proceed.Visible=true; proceed.Enabled=true;
        }
    }
    void Row(string label,string value,Color color)
    {
        if(InvokeRequired) {Invoke(new Action<string,string,Color>(Row),label,value,color);return;}
        var item=new ListViewItem(label) { UseItemStyleForSubItems=false };
        item.SubItems.Add(value).ForeColor=color;
        history.Add(item);
        if(!expanded && log.Items.Count==3) log.Items.RemoveAt(0);
        log.Items.Add(item);
        if(expanded) item.EnsureVisible();
        if(inspect) BoundedDiagnosticFile.Append(Path.Combine(root,@"artifacts\startup\inspection.log"),label+" — "+value+Environment.NewLine);
    }
    bool Report(string name,bool ok,string success,string failure)
    {
        Row(name,ok?success:failure,ok?Green:Red);
        return ok;
    }
    static string Quote(string path) {return "\""+path+"\"";}
    static bool Run(string exe,string args,int timeout,out string output)
    {
        output="";
        var start=new ProcessStartInfo(exe,args) { UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true,RedirectStandardError=true };
        try {
            if (Path.GetFileName(exe).Equals("powershell.exe",StringComparison.OrdinalIgnoreCase)) start.EnvironmentVariables.Remove("PSModulePath");
            using(var p=Process.Start(start) ?? throw new InvalidOperationException("Не удалось запустить вспомогательную команду.")) {
                var stdout=p.StandardOutput.ReadToEndAsync();
                var stderr=p.StandardError.ReadToEndAsync();
                if(!p.WaitForExit(timeout)) {p.Kill();return false;}
                output=stdout.Result;
                stderr.GetAwaiter().GetResult();
                return p.ExitCode==0;
            }
        } catch(System.ComponentModel.Win32Exception) {return false;}
    }
    bool Check()
    {
        if(inspect) File.WriteAllText(Path.Combine(root,@"artifacts\startup\inspection.log"),"");
        bool desktop=true,server=true;
        string servicesRoot=Path.Combine(root,@".tools\services");
        bool localBackendAvailable=File.Exists(Path.Combine(servicesRoot,@"pgsql\bin\pg_ctl.exe"))
            && File.Exists(Path.Combine(servicesRoot,"local-pg.xml"));
        var lines=File.ReadAllLines(Path.Combine(root,@"artifacts\startup\files.tsv")).Select(line=>line.Split('\t')).ToArray();
        if(!lines.Any(row=>row.Length==4 && row[0]=="desktop") || (localBackendAvailable && !lines.Any(row=>row.Length==4 && row[0]=="server"))) throw new InvalidDataException("Манифест поставки неполон");
        foreach(var part in localBackendAvailable ? new[]{"desktop","server"} : new[]{"desktop"}) {
            Row(part=="desktop"?"КЛИЕНТ":"СЕРВЕР","Зависимости",Orange);
            foreach(var group in lines.Where(line=>line[0]==part).GroupBy(line=>line[1]).OrderBy(g=>g.Key)) {
                bool ok=true;
                foreach(var line in group) {
                    var path=AstatRadon.Core.Tools.PortableManifestPath.Resolve(Path.Combine(root,@"artifacts\owner-profile",part),line[2]);
                    if(!File.Exists(path)) {Row(line[2],"Не установлено",Red);ok=false;continue;}
                    using(var sha=SHA256.Create()) using(var file=File.OpenRead(path)) {
                        if(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","")!=line[3]) {Row(line[2],"Файл изменён",Red);ok=false;}
                    }
                }
                Report(group.Key,ok,"Установлено","Ошибка проверки");
                if(part=="desktop") desktop &= ok; else server &= ok;
            }
        }
        string output="";
        bool tools;
        if(localBackendAvailable) {
            bool dotnet=Run("dotnet.exe","--list-runtimes",5000,out output);
            server &= Report("ASP.NET Core Runtime 10",dotnet && output.Contains("Microsoft.AspNetCore.App 10."),"Установлено","Не установлено");
            server &= Report(".NET Runtime 10 (сервер)",dotnet && output.Contains("Microsoft.NETCore.App 10."),"Установлено","Не установлено");
            tools=Run("dotnet.exe",Quote(Path.Combine(root,@"artifacts\startup\probe\Probe.dll"))+" "+Quote(DesktopPath),5000,out output);
            Report("Локальные инструменты · SHA-256, Base64",tools,"Готово","Проверка не пройдена");
        } else {
            tools=true;
            Report("Локальные инструменты",true,"В составе клиента","Не установлено");
        }
        localReady=desktop;
        // Package inspection validates the local install. Network availability is
        // reported separately so an API outage does not make an intact offline
        // Desktop package fail its local integrity check.
        localChecksReady=desktop && tools;
        if(!localBackendAvailable) {
            bool api=CheckPublicApi();
            Report("Платформа · HTTPS /health",api,"Подключена","Недоступна");
            return desktop && tools && api;
        }
        string svc=servicesRoot;
        server &= Report("PostgreSQL 18",Run(Path.Combine(svc,@"pgsql\bin\postgres.exe"),"--version",5000,out output) && output.Contains("18."),"Установлено","Не установлено");
        var ps=Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe");
        var script=Path.Combine(root,@"scripts\Start-AstatRadon.ps1");
        bool started=server && Run(ps,"-NoLogo -NoProfile -WindowStyle Hidden -ExecutionPolicy RemoteSigned -File "+Quote(script)+" -ServerOnly -Graphical",65000,out output);
        Report("Backend · HTTPS /health",started,"Готово","Недоступно");
        bool pg=Run(Path.Combine(svc,@"pgsql\bin\pg_isready.exe"),"-h 127.0.0.1 -p 55432 -t 2",4000,out output);
        Report("PostgreSQL · подключение",pg,"Готово","Недоступно");
        return started && pg && tools;
    }

    bool CheckPublicApi()
    {
        try {
            using var response=gatewayHttp.GetAsync(new Uri(new Uri(PublicApi),"health")).GetAwaiter().GetResult();
            if(!response.IsSuccessStatusCode) return false;
            using var document=JsonDocument.Parse(response.Content.ReadAsStream());
            return document.RootElement.TryGetProperty("status",out var statusValue)
                && statusValue.ValueKind==JsonValueKind.String
                && statusValue.GetString()=="ready";
        } catch { return false; }
    }
}



