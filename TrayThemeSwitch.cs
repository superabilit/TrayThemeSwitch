using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.IO;
using System.Threading;
using System.Diagnostics;

sealed class TrayThemeSwitch : ApplicationContext {
    const string Key=@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    const string Apps="AppsUseLightTheme", SystemMode="SystemUsesLightTheme";
    static readonly string Link=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"TrayThemeSwitch.lnk");
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr window,uint msg,IntPtr wp,string lp,uint flags,uint timeout,out IntPtr result);
    readonly NotifyIcon tray=new NotifyIcon();
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly ToolStripMenuItem toggle=new ToolStripMenuItem(), startup=new ToolStripMenuItem("开机自启");
    readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=1500};
    readonly Icon moon=MakeIcon(true), sun=MakeIcon(false);
    bool? light;
    static Icon MakeIcon(bool isMoon){
        using(var b=new Bitmap(64,64))
        using(var g=Graphics.FromImage(b)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            if(isMoon){
                g.FillEllipse(Brushes.White,5,5,54,54);
                g.CompositingMode=CompositingMode.SourceCopy;
                g.FillEllipse(Brushes.Transparent,23,-4,49,49);
            }else using(var p=new Pen(Color.Black,5)){
                g.TranslateTransform(32,32);
                g.DrawEllipse(p,-13,-13,26,26);
                for(int i=0;i<8;i++){g.DrawLine(p,0,21,0,30);g.RotateTransform(45);}
            }
            IntPtr h=b.GetHicon();
            try{return (Icon)Icon.FromHandle(h).Clone();}finally{DestroyIcon(h);}
        }
    }
    sealed class Palette:ProfessionalColorTable {
        public Color bg,hover;
        public override Color ToolStripDropDownBackground {get{return bg;}}
        public override Color ImageMarginGradientBegin {get{return bg;}}
        public override Color ImageMarginGradientMiddle {get{return bg;}}
        public override Color ImageMarginGradientEnd {get{return bg;}}
        public override Color MenuItemSelected {get{return hover;}}
        public override Color MenuItemBorder {get{return hover;}}
        public override Color MenuBorder {get{return hover;}}
    }
    static int Read(RegistryKey k,string name){return (int)k.GetValue(name,1);}
    void RefreshTheme(){
        bool value;
        using(var k=Registry.CurrentUser.OpenSubKey(Key)) value=Read(k,SystemMode)!=0;
        if(light==value)return;
        light=value;
        tray.Icon=value?sun:moon;
        toggle.Text=value?"切换到深色模式":"切换到浅色模式";
        tray.Text="单击"+toggle.Text;
        menu.Renderer=new ToolStripProfessionalRenderer(new Palette{
            bg=value?Color.White:Color.FromArgb(36,39,44),
            hover=value?Color.FromArgb(215,231,248):Color.FromArgb(66,73,82)});
        foreach(ToolStripItem item in menu.Items)item.ForeColor=value?Color.Black:Color.White;
    }
    static void Apply(RegistryKey k,int next){
        object old=k.GetValue(Apps);
        k.SetValue(Apps,next,RegistryValueKind.DWord);
        try{k.SetValue(SystemMode,next,RegistryValueKind.DWord);}
        catch{
            if(old==null)k.DeleteValue(Apps,false);else k.SetValue(Apps,old,RegistryValueKind.DWord);
            throw;
        }
    }
    void Switch(){
        using(var k=Registry.CurrentUser.OpenSubKey(Key,true))Apply(k,Read(k,SystemMode)==0?1:0);
        RefreshTheme();
        ThreadPool.QueueUserWorkItem(delegate{
            IntPtr result;
            SendMessageTimeout(new IntPtr(0xffff),0x1a,IntPtr.Zero,"ImmersiveColorSet",2,500,out result);
        });
    }
    static void ChangeStartup(){
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic lnk=shell.CreateShortcut(Link);
        if(File.Exists(Link)){
            if(!String.Equals((string)lnk.TargetPath,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))
                throw new IOException("同名快捷方式属于其他程序。");
            File.Delete(Link);
        }else{
            lnk.TargetPath=Application.ExecutablePath;
            lnk.WorkingDirectory=Application.StartupPath;
            lnk.Save();
        }
    }
    static void RunSafe(Action a){
        try{a();}catch(Exception e){MessageBox.Show(e.Message,"主题切换",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    }
    TrayThemeSwitch(){
        menu.Items.AddRange(new ToolStripItem[]{toggle,startup,new ToolStripMenuItem("打开颜色设置",null,delegate{RunSafe(delegate{Process.Start("ms-settings:colors");});}),new ToolStripSeparator(),new ToolStripMenuItem("退出",null,delegate{ExitThread();})});
        foreach(ToolStripItem item in menu.Items)if(!(item is ToolStripSeparator))item.Padding=new Padding(4,6,12,6);
        menu.Opening+=delegate{startup.Checked=File.Exists(Link);};
        startup.Click+=delegate{RunSafe(ChangeStartup);};
        toggle.Click+=delegate{RunSafe(Switch);};
        tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)RunSafe(Switch);};
        tray.ContextMenuStrip=menu;
        RefreshTheme();
        tray.Visible=true;
        timer.Tick+=delegate{RefreshTheme();};
        timer.Start();
    }
    protected override void Dispose(bool disposing){
        if(disposing){timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();sun.Dispose();moon.Dispose();}
        base.Dispose(disposing);
    }
    [STAThread] static void Main(){
        bool first;
        using(var mutex=new Mutex(true,@"Local\TrayThemeSwitch_03E7CA",out first)){
            if(!first)return;
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            using(var app=new TrayThemeSwitch())Application.Run(app);
        }
    }
}
