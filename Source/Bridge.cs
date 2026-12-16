using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.InteropServices;

[assembly:AssemblyTitle("Skorpio USB Bridge")]
[assembly:AssemblyProduct("Skorpio USB Bridge")]
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyFileVersion("1.1.0.0")]

static class Reader {
    // logcat -v epoch, tag restricted at source as well.
    static readonly Regex Row = new Regex(@"^\s*([0-9]{9,12})\.[0-9]+\s+.*?\bDL-GenericEVLScanner\s*:\s*Code: ([0-9A-Za-z._/-]{1,256}), len: ([0-9]{1,3})\s*$");
    public static string Parse(string line,long from) {
        Match m=Row.Match(line);
        if(!m.Success || long.Parse(m.Groups[1].Value)<from) return null;
        string s=m.Groups[2].Value;
        return s.Length==int.Parse(m.Groups[3].Value)?s:null;
    }
    public static bool Test() {
        string p=" 1797426930.839 2434 11723 V DL-GenericEVLScanner: Code: ";
        string a=p+"4006381333931, len: 13";
        return Parse(a,1797426930)=="4006381333931" &&
            Parse(a,1797426931)==null &&
            Parse(p+"00aB-1, len: 6",1)=="00aB-1" &&
            Parse(p+"{ENTER}, len: 7",1)==null &&
            Parse(p+"01, len: 1",1)==null &&
            Parse(a.Replace("EVL","Other"),1)==null &&
            Parse("FrameReady",1)==null;
    }
}
class Bridge : Form {
    const string TitleText="Skorpio USB Bridge";
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w,out uint pid);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern uint SendInput(uint n, Input[] input,int size);
    [StructLayout(LayoutKind.Sequential)] struct Key {
        public ushort vk,scan;
        public uint flags,time;
        public UIntPtr extra;
    }
    [StructLayout(LayoutKind.Sequential)] struct Mouse {
        public int x,y;
        public uint data,flags,time;
        public UIntPtr extra;
    }
    [StructLayout(LayoutKind.Explicit)] struct Payload {
        [FieldOffset(0)] public Key key;
        [FieldOffset(0)] public Mouse mouse;
    }
    [StructLayout(LayoutKind.Sequential)] struct Input {
        public uint type;
        public Payload value;
    }
    static Input Stroke(char c,bool up) {
        Input i=new Input(); i.type=1;
        if(c=='\r') i.value.key.vk=13;
        else {i.value.key.scan=c; i.value.key.flags=4;}
        if(up)i.value.key.flags|=2;
        return i;
    }
    static bool TypeText(string s) {
        Input[] a=new Input[2*s.Length];
        for(int k=0;k<s.Length;k++){
            a[2*k]=Stroke(s[k],false); a[2*k+1]=Stroke(s[k],true);
        }
        return SendInput((uint)a.Length,a,Marshal.SizeOf(typeof(Input)))==a.Length;
    }
    string adb;
    volatile bool closing;
    volatile Process running;
    NotifyIcon tray=new NotifyIcon();
    Label status,mode,latest;
    readonly CheckBox enter=new CheckBox();
    Button pauseButton;
    ToolStripItem pauseItem;
    readonly int self=Process.GetCurrentProcess().Id;
    volatile bool paused;
    bool connected;
    int count;
    [StructLayout(LayoutKind.Sequential)]
    struct GuiInfo {
        public int size,flags;
        public IntPtr active,focus,capture,menuOwner,moveSize,caret;
        public int x,y,r,b;
    }
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread,ref GuiInfo info);
    struct FocusSample {
        public IntPtr window,control;
        public uint process;
        public bool Same(FocusSample other) {
            return window!=IntPtr.Zero && process!=0 && window==other.window &&
                process==other.process && control==other.control;
        }
    }
    // Never activate or refocus any window. Recheck the transient sample right before SendInput.
    static FocusSample Sample(){
        FocusSample f=new FocusSample();
        IntPtr w=GetForegroundWindow();
        if(w==IntPtr.Zero)return f;
        uint tid=GetWindowThreadProcessId(w,out f.process);
        GuiInfo gui=new GuiInfo();gui.size=Marshal.SizeOf(typeof(GuiInfo));
        if(tid==0 || !GetGUIThreadInfo(tid,ref gui) || (gui.flags & 30)!=0)return f;
        f.window=w;f.control=gui.focus;return f;
    }
    Color ink=Color.FromArgb(22,43,66), teal=Color.FromArgb(0,106,97);
    Label Caption(string s,int y,int h,float size,bool bold) {
        Label l=new Label(); l.Text=s; l.SetBounds(24,y,442,h);
        l.Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular);
        l.ForeColor=ink; Controls.Add(l); return l;
    }
    Button ActionButton(string text,int x,int y,int w,EventHandler click) {
        Button b=new Button(); b.SetBounds(x,y,w,40); b.Text=text;
        b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize=0;
        b.BackColor=teal; b.ForeColor=Color.White; b.Click+=click; Controls.Add(b);return b;
    }
    void RestoreWindow(){Show();WindowState=FormWindowState.Normal;Activate();}
    void RefreshState(){
        pauseButton.Text=pauseItem.Text=paused?"Resume":"Pause";
        mode.Text=paused?"Output paused":"Automatic output  •  active field";
        mode.ForeColor=paused?Color.DarkOrange:ink;
        tray.Text=TitleText+(paused?" • paused":connected?" • active":" • waiting for USB");
    }
    void Toggle(){
        paused=!paused;
        if(paused)enter.Checked=false;
        RefreshState();
    }
    public Bridge(string path,bool quiet){
        adb=path; Text=TitleText+" 1.1"; Font=new Font("Segoe UI",10);
        AutoScaleMode=AutoScaleMode.Dpi; AutoScaleDimensions=new SizeF(96,96);
        ClientSize=new Size(490,432);BackColor=Color.White;
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)??SystemIcons.Application;
        Caption("Skorpio USB Bridge",18,40,19,true);
        status=Caption("Looking for USB scanner…",66,51,11,true);
        mode=Caption("",123,31,12,true);
        Caption("Click the desired field and scan. The barcode follows\nkeyboard focus when switching applications.",160,51,10,false);
        enter.Text="Press Enter after each barcode";enter.SetBounds(21,218,440,30);Controls.Add(enter);
        Caption("Pause before using password fields or terminals.",251,30,9,false).ForeColor=Color.DimGray;
        latest=Caption("No scans sent this session",296,57,10,false);
        pauseButton=ActionButton("Pause",24,370,126,delegate{Toggle();});
        ActionButton("Minimize to tray",161,370,194,delegate{Hide();}).BackColor=ink;
        ActionButton("Exit",366,370,100,delegate{Close();}).BackColor=ink;
        tray.Icon=Icon;tray.DoubleClick+=delegate{RestoreWindow();};
        ContextMenuStrip menu=new ContextMenuStrip();
        menu.Items.Add("Open",null,delegate{RestoreWindow();});
        pauseItem=menu.Items.Add("Pause",null,delegate{Toggle();});
        menu.Items.Add("Exit",null,delegate{Close();});
        tray.ContextMenuStrip=menu;RefreshState();tray.Visible=true;
        Resize+=delegate{if(WindowState==FormWindowState.Minimized)Hide();};
        if(quiet){ShowInTaskbar=false;Opacity=0;}
        Shown+=delegate{
            if(quiet){Hide();ShowInTaskbar=true;Opacity=1;}
            Thread worker=new Thread(Watch);worker.IsBackground=true;worker.Start();
        };
        FormClosing+=delegate{
            closing=true;paused=true;tray.Visible=false;tray.Dispose();
            try{Process p=running;if(p!=null)p.Kill();}catch{}
        };
    }
    void UI(Action fn){
        if(closing)return;
        try{Invoke(fn);}catch(InvalidOperationException){}
    }
    void State(string msg,bool ok){
        UI(delegate{
            connected=ok;status.Text=msg;status.ForeColor=ok?teal:Color.DarkOrange;
            RefreshState();
        });
    }
    void Drop(string why){
        latest.Text="Dropped • "+why;
        if(!Visible)tray.ShowBalloonTip(1800,TitleText,latest.Text,ToolTipIcon.Warning);
    }
    void Receive(string s,FocusSample initial,Stopwatch age){
        if(closing || paused || !connected)return;
        if(initial.process==self || initial.window==IntPtr.Zero){
            Drop("click a field in another application.");return;
        }
        foreach(int key in new int[]{16,17,18,91,92})
            if(GetAsyncKeyState(key)<0){Drop("release modifier keys.");return;}
        if(age.ElapsedMilliseconds>350 || !initial.Same(Sample())){
            Drop("focus changed or delivery was delayed. Scan again.");return;
        }
        if(!TypeText(s+(enter.Checked?"\r":""))){
            Toggle();Drop("delivery interrupted. Check the field and resume.");return;
        }
        latest.Text="Sent this session • "+(++count)+"\nLast sent at "+DateTime.Now.ToString("HH:mm:ss")+"  •  "+s.Length+" characters";
    }
    Process Launch(string args){
        ProcessStartInfo info=new ProcessStartInfo(adb,"-d "+args);
        info.UseShellExecute=false;info.CreateNoWindow=true;
        info.RedirectStandardOutput=true;info.RedirectStandardError=true;
        info.WorkingDirectory=Path.GetDirectoryName(adb);
        Process p=Process.Start(info);running=p;
        if(closing){p.Kill();p.Dispose();throw new OperationCanceledException();}
        p.ErrorDataReceived+=delegate{};p.BeginErrorReadLine();return p;
    }
    void Watch(){
        while(!closing){
            try{
                long stamp;
                using(Process clock=Launch("shell date +%s")){
                    if(!clock.WaitForExit(6000)){clock.Kill();throw new TimeoutException();}
                    if(clock.ExitCode!=0 || !long.TryParse(clock.StandardOutput.ReadToEnd().Trim(),out stamp))
                        throw new IOException();
                }
                State("USB detected • preparing…",false);
                // Ignore buffered results, retaining genuine repeated scans.
                using(Process log=Launch("logcat -T 1 -v epoch -s DL-GenericEVLScanner:V *:S")){
                    if(log.WaitForExit(1200))throw new IOException();
                    State("USB connected • ready to scan",true);
                    string line;
                    while(!closing && (line=log.StandardOutput.ReadLine())!=null){
                        string code=Reader.Parse(line,stamp+1);
                        if(paused)continue;
                        if(code!=null){
                            Stopwatch age=Stopwatch.StartNew();
                            FocusSample initial=Sample();
                            UI(delegate{Receive(code,initial,age);});
                        }
                        else if(line.Contains("Code: ") && Reader.Parse(line,0)==null)
                            UI(delegate{Drop("invalid format or length.");});
                    }
                }
            }catch(Exception){ }
            finally{
                Process p=running;running=null;
                try{if(p!=null && !p.HasExited)p.Kill();}catch{}
            }
            if(!closing){State("Waiting for USB • connect one scanner and check ADB authorization.",false);Thread.Sleep(2200);}
        }
    }
    // Public edition: Platform-Tools is obtained directly from Google by the operator.
    static bool HasTools(string folder){
        return File.Exists(Path.Combine(folder,"adb.exe")) &&
            File.Exists(Path.Combine(folder,"AdbWinApi.dll")) &&
            File.Exists(Path.Combine(folder,"AdbWinUsbApi.dll"));
    }
    static string LocateTools(string dir){
        string folder=Path.Combine(dir,"platform-tools");
        if(HasTools(folder) && File.Exists(Path.Combine(folder,"NOTICE.txt")))return Path.Combine(folder,"adb.exe");
        if(MessageBox.Show("Download Android SDK Platform-Tools from Google and extract the ZIP. Select adb.exe from that folder. The files will be copied here for subsequent launches. Continue?",TitleText,MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return null;
        using(OpenFileDialog d=new OpenFileDialog()){
            d.Title="Select adb.exe from the official Platform-Tools folder";
            d.Filter="Android Debug Bridge|adb.exe";
            if(d.ShowDialog()!=DialogResult.OK)return null;
            string origin=Path.GetDirectoryName(d.FileName);
            if(!HasTools(origin) || !File.Exists(Path.Combine(origin,"NOTICE.txt"))){
                MessageBox.Show("Select the complete official Platform-Tools folder (ADB, DLLs and NOTICE.txt).",TitleText);return null;
            }
            try{
                Directory.CreateDirectory(folder);
                foreach(string f in new string[]{"adb.exe","AdbWinApi.dll","AdbWinUsbApi.dll"})
                    File.Copy(Path.Combine(origin,f),Path.Combine(folder,f),true);
                string notice=Path.Combine(origin,"NOTICE.txt");
                if(File.Exists(notice))File.Copy(notice,Path.Combine(folder,"NOTICE.txt"),true);
                return Path.Combine(folder,"adb.exe");
            }catch(Exception ex){MessageBox.Show("Cannot copy Platform-Tools: "+ex.Message,TitleText);return null;}
        }
    }
    static bool TestBridge(){
        FocusSample a=new FocusSample{window=(IntPtr)1,process=2,control=(IntPtr)3};
        FocusSample b=a;b.control=(IntPtr)4;
        FocusSample c=a;c.window=(IntPtr)5;
        return a.Same(a) && !a.Same(b) && !a.Same(c) && !new FocusSample().Same(new FocusSample()) &&
           Stroke('0',false).value.key.flags==4 && Stroke('z',true).value.key.flags==6 &&
           Stroke('\r',false).value.key.vk==13 && Stroke('\r',true).value.key.flags==2 &&
           Marshal.SizeOf(typeof(GuiInfo))==(IntPtr.Size==8?72:48) &&
           Marshal.SizeOf(typeof(Input))==(IntPtr.Size==8?40:28);
    }
    [STAThread] static int Main(string[] args){
        string dir=AppDomain.CurrentDomain.BaseDirectory;
        bool test=args.Length==1 && args[0]=="--test";
        if(!Reader.Test() || !TestBridge()){
            if(!test)MessageBox.Show("Self-test failed. Please reinstall the application.",TitleText);
            return 2;
        }
        if(test)return 0;
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        bool first;
        using(Mutex m=new Mutex(true,@"Local\SkorpioUSBBridge_v1",out first)){
            if(!first){MessageBox.Show("Already running. Check the Windows system tray.",TitleText);return 0;}
            string adb=LocateTools(dir);
            if(adb!=null)Application.Run(new Bridge(adb,Array.IndexOf(args,"--tray")>=0));
        }
        return 0;
    }
}
