using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

internal sealed class Startup : Form
{
    readonly string root = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
    readonly ListView log = new ListView();
    readonly Label status = new Label();
    readonly Button proceed = new Button();
    readonly bool inspect;
    bool localReady;
    static readonly Color Orange = Color.FromArgb(255, 77, 13);
    static readonly Color Green = Color.FromArgb(102, 224, 139);
    static readonly Color Red = Color.FromArgb(255, 105, 112);
    string DesktopPath { get { return Path.Combine(root, @"artifacts\owner-profile\desktop"); } }

    [STAThread] static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        var window = new Startup(args.Contains("--inspect"));
        Application.Run(window);
        return Environment.ExitCode;
    }
    Startup(bool inspection)
    {
        inspect = inspection;
        Text = "AstatRadon · Загрузка";
        BackColor = Color.FromArgb(16,16,20);
        ForeColor = Color.WhiteSmoke;
        Font = new Font("Consolas", 10);
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(680, 470);
        MinimumSize = new Size(580, 420);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        var title = new Label { Text="ASTATRADON", ForeColor=Orange, Font=new Font("Segoe UI",20,FontStyle.Bold), AutoSize=true, Location=new Point(18,12) };
        status.SetBounds(20,56,620,25);
        status.Text = "> Проверка запуска";
        log.SetBounds(16,85,648,319);
        log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        log.View = View.Details;
        log.HeaderStyle=ColumnHeaderStyle.None;
        log.BorderStyle=BorderStyle.None;
        log.BackColor=Color.FromArgb(21,21,27);
        log.ForeColor=ForeColor;
        log.FullRowSelect=true;
        log.Columns.Add("Компонент",410);
        log.Columns.Add("Состояние",205);
        log.Resize += delegate { log.Columns[0].Width=Math.Max(230,log.ClientSize.Width-218); };
        proceed.Text="Открыть приложение";
        proceed.SetBounds(425,419,238,33);
        proceed.Anchor=AnchorStyles.Bottom | AnchorStyles.Right;
        proceed.BackColor=Color.FromArgb(47,40,40);
        proceed.FlatStyle=FlatStyle.Flat;
        proceed.Enabled=false;
        proceed.Click += delegate { OpenDesktop(); };
        Controls.AddRange(new Control[]{title,status,log,proceed});
        Shown += async delegate {
            try {
                bool online = await Task.Run((Func<bool>)Check);
                if (IsDisposed) return;
                status.Text=online && localReady ? "> Готово" : "> Проверка завершена с ошибками";
                proceed.Enabled=localReady;
                if (inspect) { Environment.ExitCode=online && localReady ? 0 : 1; Close(); }
                else if (online && localReady) { await Task.Delay(550); if (!IsDisposed) OpenDesktop(); }
            } catch(Exception e) {
                if(IsDisposed) return;
                status.Text="> Ошибка запуска";
                Row("Проверка",e.GetBaseException().Message,Red);
                if(inspect) {Environment.ExitCode=1; Close();}
            }
        };
    }
    void OpenDesktop()
    {
        try {
            Process.Start(new ProcessStartInfo(Path.Combine(DesktopPath,"AstatRadon.Desktop.exe")) {WorkingDirectory=DesktopPath});
            Close();
        } catch(Exception e) {Row("Клиент",e.Message,Red);}
    }
    void Row(string label,string value,Color color)
    {
        if(InvokeRequired) {Invoke(new Action<string,string,Color>(Row),label,value,color);return;}
        var item=new ListViewItem(label) { UseItemStyleForSubItems=false };
        item.SubItems.Add(value).ForeColor=color;
        log.Items.Add(item);
        item.EnsureVisible();
        if(inspect) File.AppendAllText(Path.Combine(root,@"artifacts\startup\inspection.log"),label+" — "+value+Environment.NewLine);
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
            using(var p=Process.Start(start)) {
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
        var lines=File.ReadAllLines(Path.Combine(root,@"artifacts\startup\files.tsv")).Select(line=>line.Split('\t')).ToArray();
        if(!lines.Any(row=>row.Length==4 && row[0]=="desktop") || !lines.Any(row=>row.Length==4 && row[0]=="server")) throw new InvalidDataException("Манифест поставки неполон");
        foreach(var part in new[]{"desktop","server"}) {
            Row(part=="desktop"?"КЛИЕНТ":"СЕРВЕР","Зависимости",Orange);
            foreach(var group in lines.Where(line=>line[0]==part).GroupBy(line=>line[1]).OrderBy(g=>g.Key)) {
                bool ok=true;
                foreach(var line in group) {
                    var path=Path.Combine(root,@"artifacts\owner-profile",part,line[2]);
                    if(!File.Exists(path)) {Row(line[2],"Не установлено",Red);ok=false;continue;}
                    using(var sha=SHA256.Create()) using(var file=File.OpenRead(path)) {
                        if(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","")!=line[3]) {Row(line[2],"Файл изменён",Red);ok=false;}
                    }
                }
                Report(group.Key,ok,"Установлено","Ошибка проверки");
                if(part=="desktop") desktop &= ok; else server &= ok;
            }
        }
        string output;
        bool dotnet=Run("dotnet.exe","--list-runtimes",5000,out output);
        server &= Report("ASP.NET Core Runtime 10",dotnet && output.Contains("Microsoft.AspNetCore.App 10."),"Установлено","Не установлено");
        server &= Report(".NET Runtime 10 (сервер)",dotnet && output.Contains("Microsoft.NETCore.App 10."),"Установлено","Не установлено");
        bool tools=Run("dotnet.exe",Quote(Path.Combine(root,@"artifacts\startup\probe\Probe.dll"))+" "+Quote(DesktopPath),5000,out output);
        Report("Локальные инструменты · SHA-256, Base64",tools,"Готово","Проверка не пройдена");
        localReady=desktop;
        string svc=Path.Combine(root,@".tools\services");
        server &= Report("PostgreSQL 18",Run(Path.Combine(svc,@"pgsql\bin\postgres.exe"),"--version",5000,out output) && output.Contains("18."),"Установлено","Не установлено");
        var ps=Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe");
        var script=Path.Combine(root,@"scripts\Start-AstatRadon.ps1");
        bool started=server && Run(ps,"-NoLogo -NoProfile -WindowStyle Hidden -ExecutionPolicy RemoteSigned -File "+Quote(script)+" -ServerOnly -Graphical",65000,out output);
        Report("Backend · HTTPS /health",started,"Готово","Недоступно");
        bool pg=Run(Path.Combine(svc,@"pgsql\bin\pg_isready.exe"),"-h 127.0.0.1 -p 55432 -t 2",4000,out output);
        Report("PostgreSQL · подключение",pg,"Готово","Недоступно");
        return started && pg && tools;
    }
}

