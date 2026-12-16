using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
public class Dragon:Form{
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int p);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Box r);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 struct Box{public int l,t,r,b;}
 static string[] labels="倾听 愧疚 关怀 急切 思考 开心 困惑 坚定 害羞".Split(' ');
 static int Mood(string s){
 string[] patterns={"","抱歉|对不起|我错了|我.{0,5}(误解|说错|弄错|疏忽|漏掉)|我的失误|你又错了","别担心|难受|心疼|不舒服|很累|伤心|焦虑|陪着你|辛苦了|照顾好|害怕|失眠","紧急|急死|赶紧|来不及|马上要|快帮|急需|尽快|立刻","想一想|分析一下|推导|为什么|怎么回事|让我想|原理","太好|成功了|搞定|恭喜|哈哈|开心|太棒|谢谢","不太明白|没看懂|不确定|什么意思|没理解|疑惑","加油|一定能|再试一次|坚持|交给我|继续努力","好可爱|害羞|喜欢你|夸我|爱你|脸红"};
 foreach(int i in new[]{3,1,2,8,5,6,7,4}) if(Regex.IsMatch(s,patterns[i]))return i;
 return 0;
 }
 static string root=Path.GetDirectoryName(typeof(Dragon).Assembly.Location);
 static string data=Environment.GetEnvironmentVariable("PLUGIN_DATA")??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DragonCodexAvatar");
 static string statePath=Path.Combine(data,"mood.txt");
 public static void React(string json){
 var obj=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=16777216}.Deserialize<System.Collections.Generic.Dictionary<string,object>>(json);
 bool start=(string)obj["hook_event_name"]=="UserPromptSubmit";
 object value;obj.TryGetValue(start?"prompt":"last_assistant_message",out value);
 int m=Mood(value as string??"");
 if(start&&m==0)m=4;
 Directory.CreateDirectory(data);
 File.WriteAllText(statePath,m.ToString());
 if(Environment.GetEnvironmentVariable("DRAGON_TEST")!="1")
 Process.Start(new ProcessStartInfo(Path.Combine(root,"Dragon.exe"),"show"){UseShellExecute=true,WorkingDirectory=root});
 }
 Image[] faces=new Image[9];
 Random rand=new Random();Timer blink=new Timer{Interval=3300};bool closed;
 int mood=0,manual=-1; bool hidden=false;
 NotifyIcon tray=new NotifyIcon();
 Timer timer=new Timer{Interval=300};
 int ticks;
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08000000;return p;}}
 void DrawFace(Graphics g,int i,int d){
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.DrawImage(faces[i],0,0,d,d);
 if(!closed||i==1||i==5)return;
 int[,] eyes={{126,204,199,184},{0,0,0,0},{120,207,190,184},{121,189,199,179},{113,165,190,173},{0,0,0,0},{133,197,210,161},{115,211,189,195},{116,227,192,211}};
 var state=g.Save();g.ScaleTransform(d/320f,d/320f);g.SmoothingMode=SmoothingMode.AntiAlias;
 for(int k=0;k<4;k+=2){
 var temp=g.Save();g.TranslateTransform(eyes[i,k],eyes[i,k+1]);g.RotateTransform(i==6?-24:i==4?6:-13);
 float h=i==8?11:18;
 using(var b=new LinearGradientBrush(new PointF(0,-h-1),new PointF(0,h+1),Color.FromArgb(241,214,221),Color.FromArgb(255,241,240)))
 g.FillEllipse(b,-23,-h,46,2*h);
 using(var p=new Pen(Color.FromArgb(79,43,67),4))g.DrawBezier(p,-23,0,-12,11,12,11,23,0);
 g.Restore(temp);}
 g.Restore(state);
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;int d=Width;
 DrawFace(g,mood,d);
 var r=new Rectangle(d/6,d+4,d*2/3,Height-d-5);
 g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var p=new GraphicsPath()){
 p.AddArc(r.Left,r.Top,r.Height,r.Height,90,180);
 p.AddArc(r.Right-r.Height,r.Top,r.Height,r.Height,270,180);p.CloseFigure();
 g.FillPath(Brushes.Lavender,p);
 }
 using(var f=new Font("Microsoft YaHei UI",d*.116f,FontStyle.Bold,GraphicsUnit.Pixel))
 TextRenderer.DrawText(g,labels[mood],f,r,Color.FromArgb(69,55,98),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 }
 void Toggle(){hidden=!hidden;if(hidden)Hide();ticks=0;}
 void Tick(object sender,EventArgs args){
 if(hidden)return;
 var h=GetForegroundWindow();int pid;GetWindowThreadProcessId(h,out pid);
 if(h==Handle||pid==Process.GetCurrentProcess().Id)return;
 Box r;
 try{using(var proc=Process.GetProcessById(pid)){
 if(!Regex.IsMatch(proc.ProcessName,"^(ChatGPT|Codex|ChatGPT Desktop)$",RegexOptions.IgnoreCase)||!GetWindowRect(h,out r)||r.r-r.l<390){Hide();return;}
 }}catch{Hide();return;}
 Location=new Point(r.r-Width-40,r.t+100);
 if(!Visible)Show();
 if(manual>=0)return;
 try{int i=int.Parse(File.ReadAllText(statePath));if(i>=0&&i<9&&i!=mood){mood=i;Invalidate();}tray.Text="白龙 · 自动 · "+labels[mood];}catch{}
 }
 Dragon(){
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;
 BackColor=TransparencyKey=Color.Lime;StartPosition=FormStartPosition.Manual;
 int d;using(var g=CreateGraphics())d=(int)(108*g.DpiX/96);
 ClientSize=new Size(d,d+d/4+6);
 var menu=new ContextMenuStrip();
 menu.Items.Add("自动识别",null,(s,e)=>{manual=-1;hidden=false;ticks=0;});
 for(int j=0;j<9;j++){int i=j;menu.Items.Add(labels[j],null,(s,e)=>{manual=mood=i;hidden=false;Invalidate();tray.Text="龙娘 · 手动 · "+labels[i];});}
 menu.Items.Add("隐藏 / 恢复",null,(s,e)=>Toggle());
 menu.Items.Add("退出",null,(s,e)=>Application.Exit());
 ContextMenuStrip=tray.ContextMenuStrip=menu;
 MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Toggle();};
 tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Toggle();};
 tray.Icon=SystemIcons.Information;tray.Text="龙娘 · 等待 ChatGPT 窗口";tray.Visible=true;
 for(int i=0;i<9;i++)faces[i]=Image.FromFile(Path.Combine(root,"face"+i+".png"));
 timer.Tick+=Tick;blink.Tick+=(s,e)=>{closed=!closed;blink.Interval=closed?145:rand.Next(2800,6200);if(Visible)Invalidate();};
 }
 [STAThread] static int Main(string[] args){
 bool owner;using(var mutex=new System.Threading.Mutex(true,"Local\\DragonAvatarCodexV1",out owner)){
 if(!owner)return 0;
 SetProcessDPIAware();Application.EnableVisualStyles();
 using(var w=new Dragon()){
 if(args.Length>0 && args[0]=="test"){
 string[] cases={"你好","我说错了","今天很难受","赶紧帮忙","为什么","成功了","没看懂","加油","喜欢你"};
 for(int i=0;i<9;i++){
 if(Mood(cases[i])!=i)return i+1;
 w.closed=true;using(var img=new Bitmap(320,320)){using(var g=Graphics.FromImage(img))w.DrawFace(g,i,320);img.Save("blink"+i+".png",System.Drawing.Imaging.ImageFormat.Png);}
 }
 }else{w.blink.Start();w.timer.Start();Application.Run();}
 w.tray.Dispose();
 }return 0;}
 }
}
