using Map=System.Collections.Generic.Dictionary<string,object>;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Drawing.Imaging;
public class Dragon:Form{
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int p);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Box r);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h,int n); [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h); struct Box{public int l,t,r,b;}
 static readonly string[] locales={"zh-CN","zh-TW","en","ja"};
 static readonly string[] nativeNames={"简体中文","繁體中文","English","日本語"};
 static readonly string[][] strings={
 "倾听|愧疚|关怀|急切|思考|开心|困惑|坚定|害羞|工作|表情|回到自动|重置布局|暂时隐藏|识别前台生成状态和最新回复|让模型选择表情（实验）|隐藏 / 恢复|退出|跟随系统|等你操作|界面工具|工具钩子|界面思考|指定表情|模型选择|自动识别|等待事件|生成中|已读回复|等待回复|等待界面|预览|白龙|已启用|龙娘表情与布局".Split('|'),
 "傾聽|愧疚|關懷|急切|思考|開心|困惑|堅定|害羞|工作|表情|回到自動|重設版面|暫時隱藏|辨識前景生成狀態與最新回覆|讓模型選擇表情（實驗）|隱藏 / 還原|結束|跟隨系統|等你操作|介面工具|工具事件|介面思考|指定表情|模型選擇|自動辨識|等待事件|生成中|已讀回覆|等待回覆|等待介面|預覽|白龍|已啟用|白龍表情與版面".Split('|'),
 "Listening|Sorry|Caring|Urgent|Thinking|Happy|Confused|Focused|Shy|Working|Faces|Auto|Reset layout|Hide|Detect activity and replies in the active window|Let the model pick expressions (experimental)|Hide / Show|Exit|System default|Your turn|Tool on screen|Tool event|Thinking|Requested|Model choice|Automatic|Awaiting event|Generating|Reply read|Awaiting reply|Waiting for UI|Preview|White Dragon|Enabled|Expressions and layout".Split('|'),
 "聞き役|反省|気遣い|焦り|思考中|喜び|困惑|決意|照れ|作業中|表情|自動に戻す|配置を戻す|一時非表示|前面のウィンドウで生成状態と最新の返信を検出|モデルに表情を選ばせる（試験機能）|非表示 / 再表示|終了|システムに従う|操作待ち|ツール表示|ツール通知|思考中|指定の表情|モデル選択|自動認識|通知待ち|生成中|返信を確認|返信待ち|画面待ち|プレビュー|白竜|有効|表情と配置".Split('|')};
 static int lang;
 static string L(int n){return strings[lang][n];}
 static int Locale(string code){
  if(Regex.IsMatch(code,@"^zh-(TW|HK|MO|Hant)",RegexOptions.IgnoreCase))return 1;
  if(code.StartsWith("zh",StringComparison.OrdinalIgnoreCase))return 0;
  return code.StartsWith("ja",StringComparison.OrdinalIgnoreCase)?3:2;
 }
 static string preference="auto";
 static void ReadLanguage(){
  try{preference=File.ReadAllText(Path.Combine(data,"language.cfg")).Trim();}catch(IOException){}catch(UnauthorizedAccessException){}
  if(Array.IndexOf(locales,preference)<0)preference="auto";
  lang=Locale(preference=="auto"?System.Globalization.CultureInfo.CurrentUICulture.Name:preference);
 }
 static string FaceFont(){return new[]{"Microsoft YaHei UI","Microsoft JhengHei UI","Segoe UI","Yu Gothic UI"}[lang];}
 static string[] labels="倾听 愧疚 关怀 急切 思考 开心 困惑 坚定 害羞 工作".Split(' ');
 // Score distinct cues, not repetitions. Ignore code and explicit negation.
 static readonly string[] cues={
 "",
 @"抱歉|对不起|不好意思|我错了|我的(?:失误|疏忽|问题)|我.{0,8}(?:误解|说错|弄错|搞错|看错|写错|算错|理解错|疏忽|忽略|漏掉|漏了|没注意|没说清|判断有误)|你(?:又|说|搞|弄|算)错了|确实是我",
 @"别担心|不用担心|别着急|慢慢来|先休息|休息一下|放轻松|别怕|没关系|别给自己|能理解你|我理解你|难受|心疼|不舒服|很累|好累|太累|伤心|难过|沮丧|焦虑|压力很大|压力太大|陪着你|陪你|抱抱|辛苦了|照顾好|害怕|失眠|睡不着|不开心|不高兴|委屈|别灰心|别难过|不要自责",
 @"紧急|急死|赶紧|来不及|马上要|快帮|急需|尽快|立刻|很急|好急|(?<!别)着急|快点|抓紧|刻不容缓|马上就要|时间不多|快没了|快到期|务必先|先停下|立即停止",
 @"想一想|分析一下|推导|为什么|怎么回事|让我想|原理",
 @"太好|成功了|已成功|成功(?:上传|安装|创建|完成|运行|提交|解决|修复|连接)|(?:上传|安装|提交|创建|连接|运行|编译|部署)成功|搞定|恭喜|哈哈|开心|高兴|快乐|太棒|真棒|谢谢|感谢|不客气|好消息|很不错|真厉害|终于(?:好了|能|可以|跑通)|跑通了|解决了|修好了|做好了|完成了|已(?:经)?(?:完成|做好|修好|修复|解决|上传|提交|创建|通过|恢复正常)|(?:测试|验证|校验|检查|编译|全部|全都)(?:均|都|已|全部|已经)?通过|🎉|🥳|😄",
 @"不太明白|没看懂|不确定|什么意思|没理解|疑惑|没听懂|没弄明白|不太清楚|还不清楚|无法确定|不能确定|无法判断|还不能判断|无法确认|还不能确认|(?<!不)需要确认|想确认一下|(?<!不)需要你确认|你指的是|你说的是|能否补充|可以补充一下|有点奇怪|对不上|还是不行|怎么没了|未能完成|没有跑通|失败了",
 @"加油|一定能|再试一次|坚持|交给我|继续努力|我(?:会|来|再|先|继续|接着|帮你|陪你)(?:继续|再|帮你|把|来|先)?(?:检查|排查|处理|解决|修复|验证|尝试|跟进|查|改|做|测试|帮|带你|找|修|调整|优化|完善|开发)|我会继续|我们(?:一起|继续|一步一步|接着)|一步步来|接下来我|继续(?:开发|排查|完善|推进)|一定可以|有办法|我来把",
 @"好可爱|真可爱|太可爱|你真好|害羞|喜欢你|夸我|夸奖|爱你|脸红|过奖|被你夸|不好意思啦|喜欢我|😘|🥰"
 };
 static int RequestedFace(string text){
  if(string.IsNullOrWhiteSpace(text)||text.Length>100)return -1;
  string cmd=text.Trim().TrimEnd('!','！','。','.','?','？');
  for(int i=0;i<9;i++){
   if(i==4)continue;
   string en=strings[2][i];
   if(Regex.IsMatch(cmd,@"^(?:please )?(?:look|be|act|show|switch to)(?: me)?(?: a)? (?:"+en+@"|"+new[]{"attentive","guilty","caring","urgent","","happy","confused","determined","shy"}[i]+@")(?: face| expression)?$",RegexOptions.IgnoreCase))return i;
   if(Regex.IsMatch(cmd,@"^(?:請)?(?:做出|顯示|切換到|換成)"+strings[1][i]+@"(?:的)?(?:表情|樣子)?$")||Regex.IsMatch(cmd,@"^"+strings[3][i]+@"(?:の)?(?:表情|顔)(?:にして|をして|を見せて)$"))return i;
  }
  if(cmd=="笑って"||cmd=="嬉しそうな顔をして")return 5;
  var match=Regex.Match(text.Trim(),@"^(?:(?:请|你|给我|龙娘|能不能|可以|帮我|现在|白龙)[，, ]*)*(?:做出|摆出|露出|表现出|来|换成|切换到|显示|做|换)(?:一下|一个|个|一副)?[「“ ]*(倾听|愧疚|关怀|急切|开心|困惑|坚定|害羞)[」” ]*(?:的)?(?:样子|表情|脸|模式)?[呀吧嘛吗呢！!。？? ]*$");
  return match.Success?Array.IndexOf(labels,match.Groups[1].Value):-1;
 }
 static bool NeedsAction(string text){
  if(String.IsNullOrWhiteSpace(text))return false;
  if(text.Length>3000)text=text.Substring(0,1200)+"\n"+text.Substring(text.Length-1800);
  text=Regex.Replace(text,@"(?s)\x60{3}.*?(?:\x60{3}|$)|\x60[^\x60\n]*\x60|[*_]", "");
  foreach(string part in Regex.Split(text,@"[。！？!?；;\r\n]+")){
   if(Regex.IsMatch(part,@"請先登入|請你授權|等待你的指令|ログインしてください|承認してください|指示をお待ち"))return true;
   if(Regex.IsMatch(part,@"不用|无需|不必|不需要|不要|不再需要|不要求|举例|例如|示例|已经登录|已授权|已确认|无需等待"))continue;
   if(Regex.IsMatch(part,@"(?:请(?:你|您)?|需要(?:你|您)|等(?:待)?(?:你|您)|麻烦(?:你|您)?|由你|你得|你先|你来|需要用户)(?:先|来|手动|亲自|自己|重新|帮我|完成|进行|一下|点击|打开){0,3}(?:在[^，,]{1,20})?(?:先|手动|完成|点击|重新){0,2}(?:告诉我下一步(?:做什么|怎么做)|登录|登陆|扫码|授权|批准|接管|验证身份|完成验证|操作一下|选择|做出选择|确认(?:一下|后|是否|继续|授权|操作|执行|才能|我才|$)|执行(?:下面|这条|以下|命令)|运行(?:下面|这条|以下|命令)|点击(?:允许|确认|同意)|(?:给出|下达|发送|输入|发出|给我)(?:你的|下一步|下一条|新的|明确的|一个|一条)?(?:指令|命令))|(?:等|等待|收到)(?:你|您|用户)的?(?:下一步|下一条|明确)?(?:指令|命令|授权|批准|确认|选择)|(?:登录|授权|确认|扫码|操作)(?:完成|成功|好)?(?:以后|后|完)[，, ]*(?:请)?(?:告诉我|回复|说一声|我再|我就|我才能|点继续)|(?:是否|要不要|可以让我)(?:继续执行|允许我|授权我)|(?:please sign in|please log in|waiting for your (?:approval|instructions))",RegexOptions.IgnoreCase))return true;
  }
  return false;
 }
 static int Mood(string s){
 if(String.IsNullOrWhiteSpace(s))return 0;
 if(s.Length>16000)s=s.Substring(0,8000)+"\n"+s.Substring(s.Length-8000);
 s=Regex.Replace(s,@"(?s)\x60{3}.*?(?:\x60{3}|$)|\x60[^\x60\n]*\x60|https?://\S+"," ");
 s=Regex.Replace(s,@"(?:不需要|无需|不用|不要|不必|并不|不太|并非|不是|不)(?:很|那么)?(?:着急|急需|急|紧急|赶紧|尽快|立刻|马上|喜欢你|害羞)|(?:如果|假如|一旦)(?:测试|上传|安装)?(?:成功了?|通过)"," ");
 s=Regex.Replace(s,@"(?:还没|没有|尚未|未|没|无法|不能)(?:能)?(?:成功了?|完成了?|解决了?|搞定|修好了?|通过)","失败了");
 int requested=RequestedFace(s);
 if(requested>=0)return requested;
 if(Regex.IsMatch(s,@"急得|急坏了|急死我|快告诉我.{0,10}马上改|我(?:都|真的|好)?急了|我现在很急切|急切地"))return 3;
 if(NeedsAction(s))return 6;
 int best=0,score=0;
 foreach(int i in new[]{1,8,3,2,5,6,7,4}){
 var seen=new System.Collections.Generic.HashSet<string>();
 int first=-1;
 foreach(Match m in Regex.Matches(s,cues[i])){
 if(i==5&&m.Index>0&&"不没未无".IndexOf(s[m.Index-1])>=0)continue;
 if(first<0)first=m.Index;
 seen.Add(m.Value);
 }
 if(first<0)continue;
 int points=(i==4?1:i==7?4:i==1||i==8?9:7)+(first<42?3:0)+Math.Min(2,seen.Count-1);
 if(points>score){score=points;best=i;}
 }
 if(best==0){
  string[] extra={"",@"sorry|apologi[sz]e|my mistake|抱歉|對不起|ごめん|すみません|申し訳",@"don't worry|take care|別擔心|辛苦了|大丈夫|無理しない",@"urgent|hurry|急需|趕快|急いで|至急","",@"thank you|great job|congratulations|well done|謝謝|成功了|ありがとう|やった|おめでとう",@"not sure|不確定|わかりません",@"keep going|let's try again|加油|頑張",@"blushing|害羞|照れ"};
  for(int i=1;i<extra.Length;i++)if(extra[i]!=""&&Regex.IsMatch(s,@"(?<![a-z])(?:"+extra[i]+@")(?![a-z])",RegexOptions.IgnoreCase))return i;
 }
 return best;
 }
 static string root=Path.GetDirectoryName(typeof(Dragon).Assembly.Location);
 static string data=Environment.GetEnvironmentVariable("DRAGON_TEST_DIR")??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DragonCodexAvatar");
 static string statePath=Path.Combine(data,"mood.txt");
 static readonly string codexHome=Environment.GetEnvironmentVariable("CODEX_HOME")??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex");
 static readonly string config=Path.Combine(codexHome,"config.toml");
 static readonly Regex section=new Regex(@"^\[\s*plugins\s*\.\s*(['""])dragon-avatar@dragon-local\1\s*\]\s*(?:#.*)?$");
 static readonly Regex flag=new Regex(@"^enabled\s*=\s*(true|false)\s*(?:#.*)?$");
 static bool IsEnabled(){
 try{
 bool ours=false;
 using(var f=new FileStream(config,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
 using(var reader=new StreamReader(f)){
 string line;
 while((line=reader.ReadLine())!=null){
 line=line.Trim();
 if(line.StartsWith("[")){ours=section.IsMatch(line);continue;}
 if(!ours)continue;
 var m=flag.Match(line);if(m.Success)return m.Groups[1].Value=="true";
 }}
 }catch(IOException){}catch(UnauthorizedAccessException){}
 return false;
 }
 static bool HasInstance(){
 System.Threading.Mutex m;
 if(!System.Threading.Mutex.TryOpenExisting(instanceName,out m))return false;
 m.Dispose();return true;
 }
 const string instanceName="Local\\DragonAvatarCodexV1130";
 static string TurnKey(object value){
 if(value==null||string.IsNullOrEmpty(value.ToString()))return "-";
 using(var sha=System.Security.Cryptography.SHA256.Create())
 return Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value.ToString()))).Substring(0,16);
 }
 static int FinishedMood(string text){
 int i=Mood(text);return i==4?0:i;
 }
 static string[] ReadMood(){
 try{return File.ReadAllText(statePath).Trim().Split('|');}
 catch(IOException){}catch(UnauthorizedAccessException){}
 return new[]{"0"};
 }
 static void ClearBusy(){
 if(ReadMood()[0]!="busy")return;
 try{File.WriteAllText(statePath,"0");}catch(IOException){}catch(UnauthorizedAccessException){}
 }

 static string aiOff=Path.Combine(data,"model-off.txt");
 static bool ModelEnabled(){return !File.Exists(aiOff);}
 static readonly string[] choices={"listening","guilty","caring","urgent","","happy","confused","determined","shy"};
 static readonly System.Web.Script.Serialization.JavaScriptSerializer rpc=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=1048576};
 static string Get(Map d,string k){return d!=null&&d.ContainsKey(k)?d[k] as string:null;}
 static Map Child(Map d,string k){return d!=null&&d.ContainsKey(k)?d[k] as Map:null;}
 static bool TryChoice(string[] s,out int i){
  i=0;return s.Length==4&&int.TryParse(s[3],out i)&&i>=0&&i<choices.Length&&i!=4;
 }
 static void Locked(Action action){
  using(var m=new System.Threading.Mutex(false,@"Local\DragonAvatarModel110")){
   try{if(!m.WaitOne(2000))return;}catch(System.Threading.AbandonedMutexException){}
   try{action();}finally{m.ReleaseMutex();}
  }
 }
 public static string Prompt(string json){
  string output=null;
  Locked(delegate{
   ReactCore(json);
   if(!ModelEnabled()||!IsEnabled())return;
   var state=ReadMood();
   if(state.Length!=3||state[0]!="busy"||state[1]=="-"||state[2].StartsWith("!"))return;
   string hint="White Dragon avatar: if set_dragon_emotion is available and permitted, before your final answer call it once with turn="+state[1]+" and the emotion matching your reply in context. Honor direct expression requests (urgent for urgency). Use confused when blocked on user login, approval or instructions. Use listening for neutral. Respect opt-outs. Skip silently if unavailable. Do not alter the reply for this.";
   output=rpc.Serialize(new{hookSpecificOutput=new{hookEventName="UserPromptSubmit",additionalContext=hint}});
  });
  return output;
 }
 static object Pick(Map p){
  Map a=Child(p,"arguments");
  string token=Get(a,"turn"),choice=Get(a,"emotion");
  int index=Array.IndexOf(choices,choice);
  bool saved=false;
  if(Get(p,"name")=="set_dragon_emotion"&&a!=null&&a.Count==2&&index>=0&&index!=4&&token!=null&&token!="-"){
   Locked(delegate{
    if(!IsEnabled()||!ModelEnabled())return;
    string[] s=ReadMood();
    if(s.Length!=3||s[2].StartsWith("!")||s[0]!="busy"||s[1]!=token||DateTime.UtcNow-File.GetLastWriteTimeUtc(statePath)>TimeSpan.FromHours(3))return;
    File.WriteAllText(statePath,String.Join("|",s)+"|"+index);saved=true;
   });
  }
  return new{isError=!saved,content=new[]{new{type="text",text=saved?"Queued for end of turn.":"Not queued. Inactive, stale or invalid choice. Do not retry."}}};
 }
 static object Dispatch(string method,Map p){
  if(method=="initialize"){
   string v=Get(p,"protocolVersion");
   if(v!="2025-11-25"&&v!="2025-06-18"&&v!="2025-03-26"&&v!="2024-11-05")v="2025-11-25";
   return new{protocolVersion=v,capabilities=new{tools=new{}},serverInfo=new{name="dragon-avatar",version="1.13.0"}};
  }
  if(method=="ping")return new Map();
  if(method=="tools/list")return new{tools=new[]{new{
   name="set_dragon_emotion",description="Queue one local avatar expression for the current reply. Use only the turn token from this turn's White Dragon prompt. No message text. Thinking is automatic.",
   inputSchema=new{type="object",properties=new{turn=new{type="string",pattern="^[A-Za-z0-9+/]{16}$"},emotion=new{type="string",@enum=Array.FindAll(choices,v=>v.Length>0)}},required=new[]{"turn","emotion"},additionalProperties=false},
   annotations=new{readOnlyHint=false,destructiveHint=false,openWorldHint=false}
  }}};
  if(method=="tools/call")return Pick(p);
  return null;
 }
 static int Serve(){
  try{
   using(var input=new StreamReader(Console.OpenStandardInput(),System.Text.Encoding.UTF8))
   using(var output=new StreamWriter(Console.OpenStandardOutput(),new System.Text.UTF8Encoding(false)){AutoFlush=true}){
    string line;
    while((line=input.ReadLine())!=null){
     object id=null,response;
     try{
      var req=rpc.Deserialize<Map>(line);
      if(!req.TryGetValue("id",out id))continue;
      object result=Dispatch(Get(req,"method"),Child(req,"params"));
      if(result==null)response=new{jsonrpc="2.0",id,error=new{code=-32601,message="Unknown method"}};
      else response=new{jsonrpc="2.0",id,result};
     }catch(Exception){response=new{jsonrpc="2.0",id,error=new{code=-32600,message="Invalid request"}};}
     output.WriteLine(rpc.Serialize(response));
    }
   }
  }catch(IOException){}
  return 0;
 }

 public static void React(string json){Locked(delegate{ReactCore(json);});}
 static readonly string toolsPath=Path.Combine(data,"active-tools.txt");
 static string[] ActiveCalls(string key){
  try{
   if(DateTime.UtcNow-File.GetLastWriteTimeUtc(toolsPath)>TimeSpan.FromMinutes(30))return new string[0];
   string[] lines=File.ReadAllLines(toolsPath);
   if(lines.Length>1&&(key==null||lines[0]==key))return lines;
  }catch(IOException){}catch(UnauthorizedAccessException){}
  return new string[0];
 }
 static void ToolEvent(Map obj,bool start){
  string name=Get(obj,"tool_name")??"";
  if(name.EndsWith("set_dragon_emotion",StringComparison.OrdinalIgnoreCase))return;
  string[] state=ReadMood();
  string key=TurnKey(Get(obj,"turn_id"));
  bool paired=state.Length>=2&&state[0]=="busy"&&DateTime.UtcNow-File.GetLastWriteTimeUtc(statePath)<TimeSpan.FromHours(3);
  if(paired&&key!="-"&&state[1]!="-"&&state[1]!=key)return;
  if(!paired){
   if(!start&&!File.Exists(toolsPath))return;
   Directory.CreateDirectory(data);
   state=new[]{"tool",key};
  }
  var lines=new System.Collections.Generic.List<string>(ActiveCalls(state[1]));
  if(lines.Count==0)lines.Add(state[1]);
  string id=TurnKey(Get(obj,"tool_use_id")??Get(obj,"call_id")??name);
  int j=lines.IndexOf(id,1);
  if(start&&j<0)lines.Add(id);
  else if(!start&&j>=0)lines.RemoveAt(j);
  else return;
  if(lines.Count==1)File.Delete(toolsPath);
  else File.WriteAllLines(toolsPath,lines);
 }
 bool working;
 static void ReactCore(string json){
 if(!IsEnabled())return;
 var obj=new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=16777216}.Deserialize<System.Collections.Generic.Dictionary<string,object>>(json);
 string ev=(string)obj["hook_event_name"];
 if(ev=="PreToolUse"||ev=="PostToolUse"){EnsureAvatar();ToolEvent(obj,ev=="PreToolUse");return;}
 if(ev=="SessionStart"&&!HasInstance())ClearBusy();
 if(ev!="SessionStart"&&ev!="UserPromptSubmit"&&ev!="Stop"&&ev!="Interrupt")return;
 if(ev!="SessionStart"){
 bool start=ev=="UserPromptSubmit";
 object value;obj.TryGetValue(start?"prompt":"last_assistant_message",out value);
 object turn;obj.TryGetValue("turn_id",out turn);
 string key=TurnKey(turn);
 Directory.CreateDirectory(data);
 if(start){
 if(File.Exists(toolsPath))File.Delete(toolsPath);
 int face=RequestedFace(value as string);
 File.WriteAllText(statePath,"busy|"+key+"|"+(face>=0?"!"+face:FinishedMood(value as string??"").ToString()));
 }else{
 string[] prior=ReadMood();
 if(prior.Length>=2&&prior[0]=="busy"&&prior[1]!="-"&&key!="-"&&prior[1]!=key)return;
 if(File.Exists(toolsPath))File.Delete(toolsPath);
 int m=0;bool selected=false;
 if(ev=="Stop"){
 if(prior[0]=="busy"&&prior.Length==4&&prior[1]==key&&ModelEnabled()&&TryChoice(prior,out m)){
 selected=true;
 }else m=FinishedMood(value as string??"");
 if(m==0&&prior.Length==3&&prior[0]=="busy")int.TryParse(prior[2],out m);
 }
 string result=selected?m+"|model":m.ToString();
 if(ev=="Stop"){
  int face;
  if(prior.Length>=3&&prior[0]=="busy"&&prior[2].StartsWith("!")&&int.TryParse(prior[2].Substring(1),out face)&&face>=0&&face<9&&face!=4)result=face+"|request";
  else if(NeedsAction(value as string))result="6|action";
 }
 File.WriteAllText(statePath,result);
 }
 }
 EnsureAvatar();
 }
 static void EnsureAvatar(){
  if(Environment.GetEnvironmentVariable("DRAGON_TEST")=="1")return;
  try{
   if(HasInstance()||!IsEnabled())return;
   using(var p=Process.Start(new ProcessStartInfo(Path.Combine(root,"Dragon.exe"),"auto"){UseShellExecute=true,WorkingDirectory=root})){}
  }catch(Exception ex){
   try{Directory.CreateDirectory(data);File.WriteAllText(Path.Combine(data,"launch-error.log"),DateTime.UtcNow.ToString("o")+" "+ex.GetType().Name+" "+ex.HResult);}catch{}
  }
 }
 Image[] faces=new Image[10];
 Random rand=new Random();Timer blink=new Timer{Interval=3300};bool closed;
 DateTime previewEnds;
 // Read UI Automation from one validated foreground window, on a worker thread.
 // Only the derived state crosses the thread boundary. No screenshots, clipboard, or input values.
 sealed class ReplyView {
  readonly UA.IUIAutomation ui;
  readonly Func<bool> allowed;
  readonly Rectangle bounds;
  const UA.TreeScope Below=UA.TreeScope.TreeScope_Descendants;
  const UA.TreeScope Self=UA.TreeScope.TreeScope_Element;
  const int Kind=30003,Name=30005,Role=30101,Offscreen=30022,Button=50000,Text=50020,Edit=50004,Document=50030;
  public const int ExplicitThinking=-6,Working=-5,Waiting=-4,Missing=-3,Idle=-2,Thinking=-1;
  public ReplyView(Rectangle b,Func<bool> gate){
   allowed=gate;bounds=b;
   ui=new UA.CUIAutomation();
   try{var newer=(UA.IUIAutomation6)ui;newer.ConnectionTimeout=1200;newer.TransactionTimeout=1800;}catch{}
  }
  UA.IUIAutomationCondition Eq(int prop,object value){return ui.CreatePropertyCondition(prop,value);}
  UA.IUIAutomationCondition Both(UA.IUIAutomationCondition a,UA.IUIAutomationCondition b){return ui.CreateAndCondition(a,b);}
  UA.IUIAutomationCondition Names(params string[] names){
   return ui.CreateOrConditionFromArray(Array.ConvertAll(names,s=>Eq(Name,s)));
  }
  UA.IUIAutomationCondition ActivityNames(params string[] names){
   var variants=new System.Collections.Generic.HashSet<string>();
   foreach(string name in names){
    string stem=name.TrimEnd('.','…');
    variants.Add(stem);variants.Add(stem+"…");variants.Add(stem+"...");
   }
   return Names(new System.Collections.Generic.List<string>(variants).ToArray());
  }
  bool Visible(UA.IUIAutomationElement el){
   if(el==null||el.CurrentIsOffscreen!=0)return false;
   var r=el.CurrentBoundingRectangle;
   return r.right>r.left&&r.bottom>r.top&&bounds.IntersectsWith(Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom));
  }
  UA.IUIAutomationElement Last(UA.IUIAutomationElement scope,UA.IUIAutomationCondition query){
   if(!allowed())return null;
   var items=scope.FindAll(Below,query);
   for(int i=items.Length-1;i>=0&&i>=items.Length-12;i--){
    var el=items.GetElement(i);if(Visible(el))return el;
   }
   return null;
  }
  bool Same(UA.IUIAutomationElement a,UA.IUIAutomationElement b){return a!=null&&b!=null&&ui.CompareElements(a,b)!=0;}
  static bool Excluded(UA.IUIAutomationElement el){
   int type=el.CurrentControlType;
   if(type==Button||type==Edit||type==50003||type==50007||type==50011||type==50009||el.CurrentIsPassword!=0)return true;
   string role=el.CurrentAriaRole??"";
   return Regex.IsMatch(role,@"^(textbox|searchbox|navigation|menu|menubar|toolbar|dialog|complementary|tablist|tree|code)$",RegexOptions.IgnoreCase);
  }
  int ReadReply(UA.IUIAutomationElement scope,UA.IUIAutomationElement marker){
   var walker=ui.RawViewWalker;
   var parent=walker.GetParentElement(marker);
   for(int depth=0;depth<9&&parent!=null&&allowed();depth++,parent=walker.GetParentElement(parent)){
    if(Same(parent,scope)||parent.CurrentControlType==Document||parent.CurrentAriaRole=="main")break;
    if(Excluded(parent))continue;
    // Do not use a container that spans the input, several turns or a user message.
    var forbidden=ui.CreateOrConditionFromArray(new[]{
     Eq(Kind,Edit),Eq(Role,"textbox"),Eq(Role,"navigation"),Eq(Role,"article"),
     Names("你说：","你说:","You said:","You said","你说","编辑消息","编辑提示","Edit message","Edit prompt","编辑提示词")
    });
    if(parent.FindFirst(Below,forbidden)!=null)break;
    var cache=ui.CreateCacheRequest();cache.AddProperty(30001);cache.AddProperty(Offscreen);
    var nodes=parent.FindAllBuildCache(Below,Eq(Kind,Text),cache);
    var footer=marker.CurrentBoundingRectangle;
    var parts=new System.Collections.Generic.List<string>();int length=0;
    for(int k=nodes.Length-1;k>=0&&length<1200&&parts.Count<20&&allowed();k--){
     var text=nodes.GetElement(k);var r=text.CachedBoundingRectangle;
     if(text.CachedIsOffscreen!=0||r.bottom<=r.top||r.right<=r.left||r.bottom>footer.top+6||
        !bounds.IntersectsWith(Rectangle.FromLTRB(r.left,r.top,r.right,r.bottom)))continue;
     var p=walker.GetParentElement(text);bool safe=false;
     for(int j=0;j<14&&p!=null;j++){
      if(Same(p,parent)){safe=true;break;}
      if(Excluded(p))break;
      p=walker.GetParentElement(p);
     }
     if(!safe||!allowed()||!Visible(text))continue;
     string line=(text.CurrentName??"").Trim();
     if(line.Length==0||line=="ChatGPT"||line=="ChatGPT 说："||line=="ChatGPT said:")continue;
     parts.Add(line.Length>1200?line.Substring(0,1200):line);length+=line.Length;
    }
    if(parts.Count>0&&allowed()){
     parts.Reverse();return FinishedMood(String.Join(" ",parts.ToArray()));
    }
    if(parent.CurrentAriaRole=="article")break;
   }
   return Idle;
  }
  public static int Activity(string label){
   string s=(label??"").Trim();
   if(Regex.IsMatch(s,@"^(正在思考|思考中|考え中|Thinking)(?:[.…\s]*|[（(]\d+.*)$",RegexOptions.IgnoreCase))return Thinking;
   if(Regex.IsMatch(s,@"^(作業中|検索中|コードを実行中|画像を生成中|正在搜尋|正在執行|正在使用工具|正在(?:使用工具|使用浏览器|调用插件|运行工具|调用函数|使用\s*\d+\s*个工具|运行\s*\d+\s*条命令|读取文件|检查文件|查找文件|分析图片|执行工具|使用终端|工作|搜索|检索|浏览|上网|联网|绘制图片|查阅|访问网页|绘图|画图|创建图像|创建图片|生成图像|生成图片|生成图表|编辑图像|编写代码|写代码|运行代码|执行代码|运行命令|执行命令|运行脚本|编辑文件|修改文件|调用工具)|搜索中|绘图中|代码执行中|Working\b|Searching\b|Browsing\b|Creating (?:an? )?image|Generating (?:an? )?image|(?:Writing|Running|Executing|Editing) (?:a |the )?(?:code|command|script|file)|Running (?:a )?tool|Using (?:a |the |\d+ )?tools?|Executing commands?)",RegexOptions.IgnoreCase))return Working;
   return Idle;
  }
  public static int ToolRow(string label,string icon,bool active){
   if(!active)return Idle;
   string s=(label??"").Trim().TrimEnd('.','…').Trim();
   if(Activity(s)==Thinking)return Thinking;
   if(Regex.IsMatch(icon??"",TrueIcon,RegexOptions.IgnoreCase)||Regex.IsMatch(s,@"^(🔧|🛠|扳手$|wrench$|工具调用中$|使用工具中$)",RegexOptions.IgnoreCase))return Working;
   if(Regex.IsMatch(s,@"^(?:正在)?(?:(?:列出|检查|查看|读取|解析|提取|扫描|查找|分析|整理)(?:附件|上传的文件|文件夹|文档|文件|目录|模板|工作区|项目|表格|图片)(?:内容|列表|结构|信息|格式|样式|目录|路径|中的文件)?|(?:运行|执行)(?:命令|代码|脚本|测试)|(?:生成|创建|编辑|修改|保存|导出|写入)(?:图片|文件|文档|表格|图像|代码)|搜索网页|浏览网页|List(?:ing)? (?:attachment contents|attachments|files))$",RegexOptions.IgnoreCase))return Working;
   if(Regex.IsMatch(s,@"^(?:执行|编辑|运行|检查|生成|读取|打开|修改|创建|搜索|调用)了|已完成|已结束|已执行|已运行"))return Idle;
   if(s.Length<=64&&Regex.IsMatch(s,@"^(?:正在)?(?:检查|核对|查看|查找|搜索|读取|分析|解析|定位|扫描|列出|提取|整理|编译|运行|执行|验证|测试|修复|修改|调整|更新|创建|生成|写入|编辑|预览|对比|比较|安装|打包|构建|检查并修复|渲染|导出|保存|上传|下载|获取|打开|加载|确认|审查|排查|处理|准备|绘制|检索|浏览|查询|推送|添加|补充|重跑|复查|重建|检测|匹配|筛选|Inspecting |Checking |Reading |Listing |Testing |Building |Reviewing |Updating |Running |Verifying |Editing |Writing |Generating |Searching )\s*[^，。！？；：、“”「」\r\n!?]{2,60}$",RegexOptions.IgnoreCase))return Working;
   return Activity(s);
  }
  const string TrueIcon=@"(?:^|[\s_-])(?:wrench|tool-call|tool-use|tool-activity)(?:$|[\s_-])";
  public static int RowSignal(string label,string icon,bool button,bool live){
   string s=Regex.Replace(label??"", @"[\u200B-\u200F\uFEFF]","").Trim();
   if(Activity(s)==Thinking)return ExplicitThinking;
   if(Regex.IsMatch(s,@"^(打开文件|添加附件|添加文件|上传文件|搜索聊天|查看全部|创建项目|打开菜单|添加照片和文件|打开链接|下载文件|添加文件和照片)$"))return Idle;
   bool marked=Regex.IsMatch(icon??"",TrueIcon,RegexOptions.IgnoreCase)||Regex.IsMatch(s,@"^(🔧|🛠|扳手$|wrench$)",RegexOptions.IgnoreCase);
   if(button&&!live&&!marked&&Activity(s)!=Working)return Idle;
   if(ToolRow(s,icon,true)!=Working)return Idle;
   return marked||live||Activity(s)==Working?Working:Caption;
  }
  const int Caption=-7;
  public static int ResolveRows(int thinking,int work,bool caption){
   int result=Latest(thinking,work);
   return result==Idle&&caption?Working:result;
  }
  public static int Latest(int thinkingY,int workingY){
   if(thinkingY==int.MinValue&&workingY==int.MinValue)return Idle;
   return thinkingY>=workingY?ExplicitThinking:Working;
  }
  int ToolIndicator(UA.IUIAutomationElement main,UA.IUIAutomationElement footer,UA.IUIAutomationElement status,UA.IUIAutomationElement live){
   var controls=ui.CreateOrConditionFromArray(new[]{Eq(Role,"status"),Eq(Role,"progressbar"),Eq(Role,"img"),Eq(Kind,50006),Eq(Kind,50012),Eq(Kind,Button),Eq(Kind,Text)});
   var all=main.FindAll(Below,Both(controls,Eq(Offscreen,false)));
   int limit=footer==null?bounds.Top:footer.CurrentBoundingRectangle.bottom;
   int thinkingY=int.MinValue,workingY=int.MinValue;bool caption=false;
   foreach(var indicator in new[]{status,live}){
    if(indicator==null)continue;
    int y=indicator.CurrentBoundingRectangle.top;
    if(y<limit)continue;
    int state=RowSignal(indicator.CurrentName,null,indicator.CurrentControlType==Button,indicator.CurrentAriaRole=="status");
    if(state==ExplicitThinking)thinkingY=Math.Max(thinkingY,y);
    if(state==Working)workingY=Math.Max(workingY,y);
   }
   int count=all.Length;
   for(int n=count-1;n>=0&&n>=count-40&&allowed();n--){
    var el=all.GetElement(n);
    if(!Visible(el)||el.CurrentBoundingRectangle.top<limit)continue;
    bool image=el.CurrentControlType==50006||el.CurrentAriaRole=="img";
    string label=el.CurrentName??"";
    if(!image&&(label.Length==0||label.Length>128))continue;
    int result=RowSignal(label,image?el.CurrentClassName+" "+el.CurrentAutomationId:null,el.CurrentControlType==Button,el.CurrentAriaRole=="status"||el.CurrentAriaRole=="progressbar"); if(result==Caption)caption=true;
    int top=el.CurrentBoundingRectangle.top;
    if(result==ExplicitThinking)thinkingY=Math.Max(thinkingY,top);
    if(result==Working)workingY=Math.Max(workingY,top);
   }
   return ResolveRows(thinkingY,workingY,caption);
  }
  public int Observe(IntPtr handle){
   if(!allowed())return Missing;
   var window=ui.ElementFromHandle(handle);
   if(window==null)return Missing;
   var doc=window.FindFirst(Below,Both(Eq(Kind,Document),Eq(Offscreen,false)))??window;
   var main=doc.FindFirst(Below,Eq(Role,"main"))??doc;
   var wait=Both(ui.CreateOrConditionFromArray(new[]{Eq(Role,"status"),Eq(Kind,Button),Eq(Role,"alert"),Eq(Role,"dialog")}),
     Names("承認待ち","許可する","等待你的核准","需要你的確認","等待你的操作","等待用户操作","等待你的批准","等待批准","等待审批","需要你的操作","等待你的确认","需要你的确认","等待你登录","等待你的指令","请接管浏览器","接管浏览器","允许一次","本次允许","Waiting for approval","Awaiting approval","Waiting for your input","Waiting for you","Take over browser","Allow once"));
   if(Last(doc,wait)!=null)return Waiting;
   var stop=Both(Eq(Kind,Button),Names("生成を停止","停止する","停止產生","停止回覆","停止生成","停止生成回复","停止生成回答","停止","停止回答","停止回复","停止流式传输","停止输出","停止任务","中断","中断任务","Stop","Stop generating","Stop streaming","Stop response","Stop generating response","Stop task","Interrupt","停止生成 (Esc)","停止生成（Esc）","Stop (Esc)"));
   bool generating=Last(main,stop)!=null;
   var live=Last(main,Eq(Role,"status"));

   var thinking=Both(ui.CreateOrConditionFromArray(new[]{Eq(Kind,Text),Eq(Role,"status"),Eq(Kind,Button)}),
       ActivityNames("正在思考","正在思考…","正在思考...","思考中","思考中…","正在生成","正在生成…","正在工作","正在工作…","正在搜索","正在搜索网页","正在搜索网络","正在搜索互联网","正在联网搜索","正在浏览","正在写代码","正在绘制图片","正在运行脚本","正在修改文件","Creating an image","Generating an image","Executing code","Running a command","正在搜索网络","正在浏览网页","正在生成图片","正在创建图片","正在生成图像","正在创建图像","正在绘图","正在编写代码","正在运行代码","正在执行代码","正在执行命令","正在运行命令","正在编辑文件","正在调用工具","Searching the web","Creating image","Generating image","Writing code","Running code","Running command","Working","Thinking","Thinking...","Thinking…","Working…","Generating…"));
   var status=Last(main,thinking);
   var explicitRow=Last(main,ActivityNames("正在思考","思考中","考え中","Thinking"));
   if(explicitRow!=null&&(status==null||explicitRow.CurrentBoundingRectangle.top>=status.CurrentBoundingRectangle.top))status=explicitRow;
   var actions=Both(Eq(Kind,Button),Names("点赞","点踩","顶","踩","喜欢","不喜欢","好评","差评","好回答","差回答","回复不错","回复不好","好的回答","不好的回答","有帮助","没有帮助","给此回复点赞","给此回复点踩","喜欢此回复","不喜欢此回复","赞同","不赞同","回答得好","回答得不好","复制回复","复制回答","复制响应","重新生成","Good response","Bad response","Good answer","Bad answer","Like response","Dislike response","Copy response","Copy answer","Regenerate","Read aloud","朗读"));
   var footer=Last(main,actions);
   if(generating||status!=null||(live!=null&&ToolRow(live.CurrentName,null,true)!=Idle)){
    int latest=ToolIndicator(main,footer,status,live);
    if(latest!=Idle)return latest;
   }
   if(status==null){
    var copy=Last(main,Both(Eq(Kind,Button),Names("复制","Copy")));
    if(copy!=null&&allowed()&&(footer==null||copy.CurrentBoundingRectangle.top>footer.CurrentBoundingRectangle.bottom)){
     var group=ui.RawViewWalker.GetParentElement(copy);
     var peers=Both(Eq(Kind,Button),Names("分享","分享回复","Share","Share response","重新尝试","Retry"));
     var share=group==null||Same(group,main)?null:Last(group,peers);
     if(share!=null&&Math.Abs(share.CurrentBoundingRectangle.top-copy.CurrentBoundingRectangle.top)<14)footer=copy;
    }
   }
   if(status!=null&&(footer==null||status.CurrentBoundingRectangle.top>=footer.CurrentBoundingRectangle.bottom))return Activity(status.CurrentName)==Working?Working:Thinking;
   if(live!=null&&Activity(live.CurrentName)==Thinking)return ExplicitThinking; if(generating)return Thinking;
   if(footer!=null&&allowed())return ReadReply(main,footer);
   return Same(doc,window)&&Same(main,window)?Missing:Idle;
  }
 }
 volatile bool listening=true;
 volatile int viewEpoch;
 bool scanning;
 IntPtr watched;
 int view=ReplyView.Missing;
 DateTime nextScan=DateTime.MinValue;
 int quiet;
 bool fromRequest,fromAction;
 bool fromModel;
 string SourceLabel(){return view==ReplyView.Waiting||fromAction?L(19):working?(view==ReplyView.Working?L(20):L(21)):view==ReplyView.ExplicitThinking?L(22):fromRequest?L(23):fromModel?L(24):!listening?(eventSeen?L(25):L(26)):view==ReplyView.Thinking?L(27):view>=0?L(28):view==ReplyView.Idle?L(29):eventSeen?L(25):L(30);}
 void PauseView(){
  if(watched!=IntPtr.Zero){watched=IntPtr.Zero;viewEpoch++;}
  view=ReplyView.Missing;quiet=0;nextScan=DateTime.MinValue;
 }
 int foundDelay(){return busy?300:570;}
 void Scan(IntPtr h,Rectangle area){
  if(!listening||h==IntPtr.Zero||ResolveHost(GetForegroundWindow(),h)!=h||popup.Visible||!Visible)return;
  if(watched!=h){PauseView();watched=h;}
  if(scanning||DateTime.UtcNow<nextScan)return;
  int epoch=viewEpoch;scanning=true;nextScan=DateTime.UtcNow.AddMilliseconds(foundDelay());
  System.Threading.ThreadPool.QueueUserWorkItem(_=>{
   int found=ReplyView.Missing;
   Func<bool> ok=()=>listening&&epoch==viewEpoch&&ResolveHost(GetForegroundWindow(),h)==h&&IsWindowVisible(h)&&!IsIconic(h);
   try{if(ok()&&IsEnabled())found=new ReplyView(area,ok).Observe(h);}catch(Exception){found=ReplyView.Missing;}
   try{BeginInvoke((MethodInvoker)delegate{
    scanning=false;
    if(!ok()||!active||hidden||!Visible||popup.Visible||watched!=h)return;
    if(found==ReplyView.ExplicitThinking||found==ReplyView.Working||view==ReplyView.Working||found==ReplyView.Thinking||found==ReplyView.Waiting){quiet=0;}
    else if((view==ReplyView.Thinking||view>0)&&found<0&&++quiet<3)return;else if(found>=0)quiet=0;
    int previous=view;view=found;
    if(previous!=view){RefreshMood();if(popup.Visible)picker.Invalidate();}
   });}catch(InvalidOperationException){}
  });
 }

 bool eventSeen;
 int mood=0,manual=-1; bool hidden=false,busy;
 void RefreshMood(){
 string[] state=ReadMood();
 busy=view==ReplyView.ExplicitThinking||view==ReplyView.Working||view==ReplyView.Thinking||(state[0]=="busy"&&DateTime.UtcNow-File.GetLastWriteTimeUtc(statePath)<TimeSpan.FromHours(3));
 working=view==ReplyView.Working||view!=ReplyView.ExplicitThinking&&ActiveCalls(state.Length>=2&&state[0]=="busy"?state[1]:null).Length>1;
 busy=busy||working;
 int pick=0;
 bool oldModel=fromModel;
 bool fresh=!busy&&state.Length==2&&DateTime.UtcNow-File.GetLastWriteTimeUtc(statePath)<TimeSpan.FromSeconds(20);
 fromAction=fresh&&state[1]=="action";
 fromRequest=fresh&&state[1]=="request"&&int.TryParse(state[0],out pick)&&pick>=0&&pick<9&&pick!=4;
 fromModel=!busy&&state.Length==2&&state[1]=="model"&&int.TryParse(state[0],out pick)&&pick>=0&&pick<9&&pick!=4&&DateTime.UtcNow-File.GetLastWriteTimeUtc(statePath)<TimeSpan.FromSeconds(20)&&ModelEnabled();
 if(oldModel!=fromModel&&popup.Visible)picker.Invalidate();
 bool wasPreview=manual>=0;
 bool before=eventSeen;eventSeen=File.Exists(statePath);
 if(busy||DateTime.UtcNow>=previewEnds)manual=-1;
 if(popup.Visible&&(before!=eventSeen||wasPreview!=(manual>=0)))picker.Invalidate();
 int i;
 if(view==ReplyView.Waiting)i=6;
 else if(working)i=9;
 else if(busy)i=4;
 else if(manual>=0)i=manual;
 else if(fromRequest||fromModel)i=pick;
 else if(fromAction)i=6;
 else if(view>0)i=view;
 else if(state.Length==2)i=0;
 else if(!int.TryParse(state[0],out i)||i<0||i>=9||i==4||DateTime.UtcNow-File.GetLastWriteTimeUtc(statePath)>TimeSpan.FromSeconds(20))i=0;
 if(i!=mood){mood=i;Render();if(popup.Visible)picker.Invalidate();}
 string title=L(32)+" · "+(view==ReplyView.Waiting?L(19):working?(view==ReplyView.Working?L(20):L(21)):view==ReplyView.ExplicitThinking?L(22):busy?L(27):manual>=0?L(31):SourceLabel())+" · "+L(i);
 if(tray.Text!=title)tray.Text=title;
 }
 NotifyIcon tray=new NotifyIcon();
 Timer timer=new Timer{Interval=125};
 bool active;
 DateTime lastWrite=DateTime.MinValue;
 int offTicks;
 static bool DesktopRunning(){
 foreach(string app in new[]{"Codex","ChatGPT","ChatGPT Desktop"}){
 try{var list=Process.GetProcessesByName(app);bool any=list.Length>0;foreach(var p in list)p.Dispose();if(any)return true;}catch{}
 }
 return false;
 }
 void SyncSwitch(bool force){
 DateTime t;
 try{t=File.GetLastWriteTimeUtc(config);}catch{t=DateTime.MinValue;}
 if(!force&&t==lastWrite)return;
 lastWrite=t;
 bool on=IsEnabled();
 if(active==on)return;
 active=on;offTicks=0;
 if(!active){
 PauseView();ClearBusy();
 FinishDrag(false);blink.Stop();feedback.Stop();closed=tapped=false;
 popup.Hide();Hide();tray.Visible=false;return;
 }
 hidden=false;blink.Start();Pin();
 }
 int poll;

 int diameter, pad;
 int normal,percent=100,grip,startD,startPad;
 bool hover;
 Rectangle resizeArea;
 readonly string scaleFile=Path.Combine(data,"scale.txt");
 void SetScale(int value){
 percent=Math.Max(60,Math.Min(220,value));
 diameter=(int)Math.Round(normal*percent/100.0);
 pad=(int)Math.Ceiling(diameter/9f);
 ClientSize=new Size(diameter+2*pad,(int)Math.Ceiling(diameter*142/108f)+2*pad);
 }
 void SaveScale(){
 try{Directory.CreateDirectory(data);File.WriteAllText(scaleFile,percent.ToString());}
 catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void ResetScale(){
 var area=Screen.FromRectangle(Bounds).WorkingArea;
 Point center=new Point(Left+Width/2,Top+Width/2);
 SetScale(100);SaveScale();
 if(placed){Location=Constrain(new Point(center.X-Width/2,center.Y-Width/2),area);SavePosition();}
 else Pin();
 Render();
 }
 int GripRadius(){return Math.Max(9,(int)Math.Round(normal*.09));}
 Point GripPoint(int side){
 int inset=(int)Math.Round(diameter*.34);
 return new Point(Width/2+side*inset,Width/2+inset);
 }
 int HitGrip(Point pt){
 int side=pt.X<Width/2?-1:1;
 Point c=GripPoint(side);int dx=c.X-pt.X,dy=c.Y-pt.Y,r=GripRadius()+2;
 return dx*dx+dy*dy<=r*r?side:0;
 }
 void DrawGrip(Graphics g,int side){
 Point pt=GripPoint(side);
 float x=pt.X-pad,y=pt.Y-pad,r=GripRadius();
 using(var b=new SolidBrush(grip==side?Color.FromArgb(99,76,153):Color.FromArgb(135,112,182)))
 using(var rim=new Pen(Color.White,r*.14f))
 using(var line=new Pen(Color.White,r*.14f)){
 g.FillEllipse(b,x-r,y-r,2*r,2*r);g.DrawEllipse(rim,x-r,y-r,2*r,2*r);
 line.StartCap=line.EndCap=LineCap.Round;
 float a=.44f*r;
 g.DrawLine(line,x-side*a,y-a,x+side*a,y+a);
 foreach(int sign in new[]{-1,1}){
 float u=x+sign*side*a,v=y+sign*a;
 g.DrawLine(line,u,v,u-sign*side*a*.8f,v);
 g.DrawLine(line,u,v,u,v-sign*a*.8f);
 }}
 }
 protected override void OnMouseEnter(EventArgs e){
 base.OnMouseEnter(e);hover=true;Render();
 }
 protected override void OnMouseLeave(EventArgs e){
 base.OnMouseLeave(e);hover=false;overMenu=false;if(!pressed){Cursor=Cursors.Hand;Render();}
 }
 readonly string positionFile=Path.Combine(data,"position.txt");
 bool placed,pressed,dragging;
 Point down,initial;
 Point Constrain(Point pos,Rectangle area){
 return new Point(Math.Max(area.Left,Math.Min(pos.X,area.Right-Width)),
 Math.Max(area.Top,Math.Min(pos.Y,area.Bottom-Height)));
 }
 void RestorePosition(){
 try{
 string[] parts=File.ReadAllText(positionFile).Split(',');
 if(parts.Length!=2)return;
 Point pt=new Point(int.Parse(parts[0]),int.Parse(parts[1]));
 Rectangle bounds=new Rectangle(pt,Size);
 foreach(var screen in Screen.AllScreens)if(screen.WorkingArea.IntersectsWith(bounds)){
 Location=Constrain(pt,Screen.FromRectangle(bounds).WorkingArea);placed=true;return;
 }
 }catch(IOException){}catch(UnauthorizedAccessException){}catch(FormatException){}catch(OverflowException){}
 }
 void SavePosition(){
 try{Directory.CreateDirectory(data);File.WriteAllText(positionFile,placed?Left+","+Top:"default");}
 catch(IOException){}catch(UnauthorizedAccessException){}
 }
 protected override void OnMouseDown(MouseEventArgs e){
 base.OnMouseDown(e);
 if(e.Button!=MouseButtons.Left)return;
 if(OnButton(e.Location)){menuPress=true;return;}
 if(popup.Visible)popup.Hide();
 grip=HitGrip(e.Location);startD=diameter;startPad=pad;resizeArea=Screen.FromRectangle(Bounds).WorkingArea;
 initial=Location;down=PointToScreen(e.Location);pressed=true;dragging=false;Capture=true;
 }
 void MoveToPointer(Point pt){
 int dx=pt.X-down.X,dy=pt.Y-down.Y;
 if(!dragging){
 var threshold=SystemInformation.DragSize;
 if(Math.Abs(dx)<Math.Max(4,threshold.Width)&&Math.Abs(dy)<Math.Max(4,threshold.Height))return;
 dragging=true;if(grip==0)Cursor=Cursors.SizeAll;
 }
 if(grip!=0){
 double change=(grip*dx+dy)/1.68;
 int next=(int)Math.Round((startD+change)*100/normal);
 SetScale(next);
 int left=initial.X+startPad-pad+(grip<0?startD-diameter:0);
 Location=Constrain(new Point(left,initial.Y+startPad-pad),resizeArea);
 Render();return;
 }
 Location=Constrain(new Point(initial.X+dx,initial.Y+dy),Screen.FromPoint(pt).WorkingArea);
 }
 protected override void OnMouseMove(MouseEventArgs e){
 base.OnMouseMove(e);if(pressed){MoveToPointer(PointToScreen(e.Location));return;}
 bool inside=OnButton(e.Location);if(inside!=overMenu){overMenu=inside;Render();}
 int side=HitGrip(e.Location);
 Cursor=side<0?Cursors.SizeNESW:side>0?Cursors.SizeNWSE:Cursors.Hand;
 }
 void FinishDrag(bool allowTap){
 if(!pressed)return;
 pressed=false;Capture=false;Cursor=Cursors.Hand;
 if(dragging){placed=true;SavePosition();if(grip!=0)SaveScale();}
 else if(allowTap&&grip==0)Tap();
 dragging=false;grip=0;Render();
 }
 protected override void OnMouseUp(MouseEventArgs e){
 if(e.Button==MouseButtons.Right){OpenPicker();return;}
 if(menuPress&&e.Button==MouseButtons.Left){menuPress=false;if(OnButton(e.Location))OpenPicker();return;}
 if(pressed&&e.Button==MouseButtons.Left)FinishDrag(true);
 base.OnMouseUp(e);
 }
 protected override void OnMouseCaptureChanged(EventArgs e){
 base.OnMouseCaptureChanged(e);if(!Capture&&pressed)FinishDrag(false);
 }
 void Place(Rectangle area){
 if(placed||pressed)return;
 int top=area.Top+100+(int)(diameter*.40);
 int y=Math.Max(area.Top+pad,Math.Min(top,area.Bottom-Height));
 Point dest=new Point(area.Right-diameter-40-pad,y-pad);
 if(Location!=dest)Location=dest;
 }
 void Pin(){Place(Screen.PrimaryScreen.WorkingArea);}
 void ResetPosition(){placed=false;SavePosition();Pin();}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08080000;return p;}}
 readonly Bitmap[,] blinkFrames=new Bitmap[10,11];
 int lid;
 readonly Stopwatch blinkTime=new Stopwatch();
 static readonly int[] eyeTop={143,0,140,120,115,0,121,144,145,130};
 void LoadFaces(){
  for(int i=0;i<faces.Length;i++){
   faces[i]=Image.FromFile(Path.Combine(root,"face"+i+".png"));
   if(i==1||i==5)continue;
   using(var sheet=new Bitmap(Path.Combine(root,"lid"+i+".png"))){
    blinkFrames[i,10]=new Bitmap(Path.Combine(root,"closed"+i+".png"));
    for(int j=1;j<=9;j++){
     var b=blinkFrames[i,j]=(Bitmap)faces[i].Clone();
     using(var g=Graphics.FromImage(b)){
      g.CompositingMode=CompositingMode.SourceCopy;
      g.InterpolationMode=InterpolationMode.NearestNeighbor;
      g.PixelOffsetMode=PixelOffsetMode.Half;
      g.DrawImage(sheet,new Rectangle(60,eyeTop[i],200,110),0,110*(j-1),200,110,GraphicsUnit.Pixel);
     }
    }
   }
  }
 }
 void DrawFace(Graphics g,int i,int d){
  g.InterpolationMode=InterpolationMode.HighQualityBicubic;
  Image sprite=(Image)blinkFrames[i,closed?lid:0]??faces[i];
  g.DrawImage(sprite,new Rectangle(0,0,d,d),0,0,320,320,GraphicsUnit.Pixel);
 }
 void StartBlink(){
  blink.Stop();closed=true;lid=1;blinkTime.Restart();blink.Interval=15;blink.Start();
  if(Visible)Render();
 }
 void BlinkTick(object sender,EventArgs e){
  if(!closed){StartBlink();return;}
  double ms=blinkTime.Elapsed.TotalMilliseconds;
  if(ms>=285){
   blinkTime.Reset();closed=false;lid=0;blink.Interval=rand.Next(2900,6300);
  }else{
   double phase=ms<115?ms/115:ms<155?1:(285-ms)/130;
   int next=(int)Math.Round(phase*phase*(3-2*phase)*10);
   if(ms<115&&next<1)next=1;
   if(next==lid)return;
   lid=next;
  }
  if(Visible)Render();
 }
 [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr dst,ref Point loc,ref Size size,IntPtr src,ref Point origin,int key,ref Blend blend,int flags);
 [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend{public byte op,flags,alpha,format;}
 [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
 static GraphicsPath Pill(RectangleF r){
 var p=new GraphicsPath();p.AddArc(r.Left,r.Top,r.Height,r.Height,90,180);
 p.AddArc(r.Right-r.Height,r.Top,r.Height,r.Height,270,180);p.CloseFigure();return p;
 }
 static void Star(Graphics g,float x,float y,float r,Color c){
 PointF[] points=new PointF[8];
 for(int i=0;i<8;i++){double a=i*Math.PI/4;float len=(i%2==0?r:r*.37f);points[i]=new PointF(x+(float)Math.Cos(a)*len,y+(float)Math.Sin(a)*len*1.18f);}
 using(var b=new SolidBrush(c))g.FillPolygon(b,points);
 }
 bool tapped;
 Timer feedback=new Timer{Interval=460};
 void Tap(){
 tapped=true;feedback.Stop();feedback.Start();StartBlink();
 }
 sealed class Picker:Control{
 readonly Dragon owner;
 readonly float scale;
 int hot=-1;
 static readonly Color ink=Color.FromArgb(55,45,80),violet=Color.FromArgb(109,78,166);
 public Picker(Dragon w){
 owner=w;scale=Math.Min(w.normal/108f,Math.Min(Screen.PrimaryScreen.WorkingArea.Height/285f,Screen.PrimaryScreen.WorkingArea.Width/394f));
 Size=new Size((int)Math.Ceiling(376*scale),(int)Math.Ceiling(253*scale));
 BackColor=Color.FromArgb(252,251,255);Margin=Padding.Empty;DoubleBuffered=true;TabStop=true;
 AccessibleName=L(34);
 }
 public static GraphicsPath Round(RectangleF r,float radius){
 float d=radius*2;var p=new GraphicsPath();
 p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);
 p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
 static RectangleF BoxAt(int id){
 if(id==10)return new RectangleF(242,11,120,27);
 if(id>=11)return new RectangleF(50+(id-11)*164,205,124,36);
 return new RectangleF(10+72*(id%5),48+73*(id/5),68,69);
 }
 static void TextAt(Graphics g,string s,RectangleF box,float size,Color c,bool bold){
 using(var b=new SolidBrush(c))
 using(var f=new Font(FaceFont(),size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap})
 g.DrawString(s,f,b,box,fmt);
 }
 static void Tile(Graphics g,RectangleF box,Color color,int radius){
 using(var path=Round(box,radius))using(var b=new SolidBrush(color))g.FillPath(b,path);
 }
 public void PaintMenu(Graphics g){
 g.Clear(BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 g.ScaleTransform(scale,scale);
 using(var p=Round(new RectangleF(.5f,.5f,375,252),15))
 using(var pen=new Pen(Color.FromArgb(211,202,232),1))g.DrawPath(pen,p);
 TextAt(g,L(10),new RectangleF(14,10,44,28),14,ink,true);
 Star(g,61,24,3.5f,Color.FromArgb(169,147,214));
 var pale=Color.FromArgb(239,233,252);
 var auto=BoxAt(10);
 bool on=owner.manual<0;
 Tile(g,auto,on?violet:hot==10?Color.FromArgb(224,214,250):pale,13);
 TextAt(g,!on?L(11):owner.SourceLabel(),auto,12,on?Color.White:violet,true);
 for(int i=0;i<10;i++){
 var r=BoxAt(i);
 bool selected=owner.manual<0?i==owner.mood:i==owner.manual;
 if(selected||hot==i)Tile(g,r,selected?Color.FromArgb(231,222,252):pale,11);
 g.DrawImage(owner.faces[i],r.X+14,r.Y+5,40,40);
 TextAt(g,L(i),new RectangleF(r.X,r.Y+45,68,21),lang==2?11:12,selected?violet:ink,selected);
 if(selected){
 using(var b=new SolidBrush(violet))g.FillEllipse(b,r.Right-19,r.Y+32,13,13);
 using(var pen=new Pen(Color.White,1.4f))g.DrawLines(pen,new PointF[]{new PointF(r.Right-16,r.Y+38),new PointF(r.Right-13.5f,r.Y+41),new PointF(r.Right-9,r.Y+36)});
 }}
 using(var pen=new Pen(Color.FromArgb(227,220,241)))g.DrawLine(pen,16,198,360,198);
 for(int i=11;i<13;i++){
 var r=BoxAt(i);if(hot==i)Tile(g,r,pale,10);
 float x=r.X+19,y=r.Y+18;
 using(var p=new Pen(violet,1.45f)){
 p.StartCap=p.EndCap=LineCap.Round;
 if(i==11){g.DrawArc(p,x-6,y-6,12,12,-145,300);g.DrawLines(p,new[]{new PointF(x-5,y-8),new PointF(x-5,y-3),new PointF(x,y-3)});}
 else{g.DrawBezier(p,x-7,y,x-4,y-7,x+4,y-7,x+7,y);g.DrawBezier(p,x-7,y,x-4,y+7,x+4,y+7,x+7,y);g.DrawLine(p,x-6,y+6,x+6,y-6);}
 }
 TextAt(g,i==11?L(12):L(13),new RectangleF(r.X+28,r.Y,92,r.Height),12,ink,false);
 }}
 protected override void OnPaint(PaintEventArgs e){PaintMenu(e.Graphics);}
 int Hit(Point pt){for(int i=0;i<13;i++)if(BoxAt(i).Contains(pt.X/scale,pt.Y/scale))return i;return -1;}
 protected override void OnMouseMove(MouseEventArgs e){
 base.OnMouseMove(e);int h=Hit(e.Location);if(h!=hot){hot=h;Cursor=h<0?Cursors.Default:Cursors.Hand;Invalidate();}}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hot=-1;Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){
 base.OnMouseUp(e);if(e.Button==MouseButtons.Left)owner.Choose(Hit(e.Location));}
 public void TestClick(int x,int y){OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,x,y,0));}
 }
 Picker picker;
 sealed class Palette:Form{
 public Palette(Picker content){
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
 AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.Manual;
 Padding=Padding.Empty;BackColor=content.BackColor;ClientSize=content.Size;
 content.Dock=DockStyle.Fill;Controls.Add(content);
 using(var path=Picker.Round(new RectangleF(0,0,Width,Height),Width*15f/376))Region=new Region(path);
 }
 public void TestDeactivate(){OnDeactivate(EventArgs.Empty);}
 public void TestEscape(){var msg=new Message();ProcessCmdKey(ref msg,Keys.Escape);}
 protected override void OnDeactivate(EventArgs e){base.OnDeactivate(e);if(Visible)Hide();}
 protected override bool ProcessCmdKey(ref Message msg,Keys key){
 if(key==Keys.Escape){Hide();return true;}return base.ProcessCmdKey(ref msg,key);
 }
 protected override void OnFormClosing(FormClosingEventArgs e){
 if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();return;}base.OnFormClosing(e);
 }
 }
 Palette popup;
 bool menuPress;
 bool overMenu;
 RectangleF ButtonBox(){float u=diameter/108f;return new RectangleF(81*u,116*u,26*u,26*u);}
 bool OnButton(Point pt){return ButtonBox().Contains(pt.X-pad,pt.Y-pad);}
 void Choose(int id){
 if(id<0||id>12||!active)return;
 popup.Hide();
 if(id==11){ResetScale();ResetPosition();Tick(null,null);}
 else if(id==12)Toggle();
 else{manual=id==10?-1:id;previewEnds=DateTime.UtcNow.AddSeconds(5);RefreshMood();}
 }
 void BuildMenu(){
 picker=new Picker(this);
 popup=new Palette(picker);
 popup.VisibleChanged+=(s,e)=>{overMenu=false;Render();};
 var outside=new Timer{Interval=25};
 outside.Tick+=(s,e)=>{
 if(!popup.Visible){outside.Stop();return;}
 if(Control.MouseButtons!=MouseButtons.None&&!popup.Bounds.Contains(Control.MousePosition)&&!Bounds.Contains(Control.MousePosition))popup.Hide();
 };
 popup.VisibleChanged+=(s,e)=>{if(popup.Visible)outside.Start();else outside.Stop();};
 Disposed+=(s,e)=>{outside.Dispose();popup.Dispose();};
 var trayMenu=new ContextMenuStrip();
 string off=Path.Combine(data,"foreground-off.txt");
 listening=!File.Exists(off);
 var access=new ToolStripMenuItem(L(14)){Checked=listening,CheckOnClick=true};
 access.CheckedChanged+=(s,e)=>{
  listening=access.Checked;PauseView();RefreshMood();
  try{Directory.CreateDirectory(data);if(listening){if(File.Exists(off))File.Delete(off);}else File.WriteAllText(off,"off");}catch(IOException){}catch(UnauthorizedAccessException){}
 };
 trayMenu.Items.Add(access);
 var model=new ToolStripMenuItem(L(15)){Checked=ModelEnabled(),CheckOnClick=true};
 model.Click+=(sender,args)=>{
  try{Directory.CreateDirectory(data);if(model.Checked)File.Delete(aiOff);else File.WriteAllText(aiOff,"off");}
  catch(IOException){}catch(UnauthorizedAccessException){}
  model.Checked=ModelEnabled();RefreshMood();
 };
 trayMenu.Items.Add(model);
 trayMenu.Items.Add(L(16),null,(s,e)=>Toggle());
 trayMenu.Items.Add(L(17),null,(s,e)=>Application.Exit());
 var language=new ToolStripMenuItem("Language / 语言 / 言語");
 var toggle=trayMenu.Items[2];var exitItem=trayMenu.Items[3];
 trayMenu.Items.Insert(0,language);
 Action translate=delegate{
  access.Text=L(14);model.Text=L(15);toggle.Text=L(16);exitItem.Text=L(17);picker.AccessibleName=L(34);
  for(int i=0;i<language.DropDownItems.Count;i++){
   var item=(ToolStripMenuItem)language.DropDownItems[i];
   item.Text=i==0?L(18):nativeNames[i-1];
   item.Checked=preference==(string)item.Tag;
  }
 };
 foreach(string code in new[]{"auto","zh-CN","zh-TW","en","ja"}){
  var choice=new ToolStripMenuItem(){Tag=code};
  choice.Click+=delegate{
   preference=(string)choice.Tag;lang=Locale(preference=="auto"?System.Globalization.CultureInfo.CurrentUICulture.Name:preference);
   try{Directory.CreateDirectory(data);File.WriteAllText(Path.Combine(data,"language.cfg"),preference);}catch(IOException){}catch(UnauthorizedAccessException){}
   translate();picker.Invalidate();RefreshMood();if(Visible)Render();
  };
  language.DropDownItems.Add(choice);
 }
 translate();
 tray.ContextMenuStrip=trayMenu;
 }
 void OpenPicker(){
 if(!active||hidden)return;
 if(popup.Visible){popup.Hide();return;}
 var area=Screen.FromRectangle(Bounds).WorkingArea;
 int x=Math.Max(area.Left,Math.Min(Right-pad-popup.Width,area.Right-popup.Width));
 int y=Bottom-pad+6;
 if(y+popup.Height>area.Bottom){
 if(Top+pad-6-popup.Height>=area.Top)y=Top+pad-6-popup.Height;
 else {y=Math.Max(area.Top,area.Bottom-popup.Height);
 if(Left-popup.Width>=area.Left)x=Left-popup.Width;else if(Right+popup.Width<=area.Right)x=Right;}
 }
 popup.Location=new Point(x,y);picker.Invalidate();popup.Show(this);popup.Activate();Render();
 }
 Bitmap Frame(){
 var img=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb);
 using(var g=Graphics.FromImage(img)){
 g.TranslateTransform(pad,pad);g.SmoothingMode=SmoothingMode.AntiAlias;
 int d=diameter;float u=d/108f;
 RectangleF r=new RectangleF(1*u,116*u,75*u,26*u);
 for(int j=8;j>0;j--){
 float q=j*u;
 using(var b=new SolidBrush(Color.FromArgb(2+(8-j),57,43,94))){
 g.FillEllipse(b,-q,3*u-q,d+2*q,d+2*q);
 var sh=r;sh.Offset(0,2*u);sh.Inflate(q*.65f,q*.65f);
 using(var shape=Pill(sh))g.FillPath(b,shape);
 }}
 using(var b=new SolidBrush(Color.FromArgb(255,253,251,255)))g.FillEllipse(b,-1.6f*u,-1.6f*u,d+3.2f*u,d+3.2f*u);
 DrawFace(g,mood,d);
 if(hover||grip!=0){DrawGrip(g,-1);DrawGrip(g,1);}
 if(tapped){Star(g,94*u,14*u,8*u,Color.White);Star(g,94*u,14*u,5.8f*u,Color.FromArgb(238,167,76));Star(g,103*u,26*u,3*u,Color.FromArgb(173,147,229));}
 using(var shape=Pill(r))
 using(var fill=new LinearGradientBrush(r,Color.FromArgb(255,254,252,255),Color.FromArgb(255,240,236,253),90f))
 using(var pen=new Pen(Color.FromArgb(213,205,233),u*.85f)){g.FillPath(fill,shape);g.DrawPath(pen,shape);}
 Color accent=Color.FromArgb(156,138,196);
 Star(g,14*u,129*u,2.5f*u,accent);Star(g,63*u,129*u,2.5f*u,accent);
 var button=ButtonBox();
 bool expanded=overMenu||popup.Visible;
 using(var fill=new SolidBrush(expanded?Color.FromArgb(116,89,172):Color.FromArgb(246,243,255)))
 using(var edge=new Pen(Color.FromArgb(206,196,230),u))
 using(var dot=new SolidBrush(expanded?Color.White:Color.FromArgb(98,77,146))){
 g.FillEllipse(fill,button);g.DrawEllipse(edge,button);
 for(int j=-1;j<=1;j++)g.FillEllipse(dot,(92.55f+5.2f*j)*u,127.55f*u,2.9f*u,2.9f*u);
 }
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 using(var f=new Font(FaceFont(),(lang==2?9.6f:12.5f)*u,FontStyle.Bold,GraphicsUnit.Pixel))
 using(var b=new SolidBrush(Color.FromArgb(76,60,106)))
 using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
 g.DrawString(grip!=0&&dragging?percent+"%":L(mood),f,b,r,fmt);
 }
 return img;
 }
 void Render(){
 if(!active||hidden||IsDisposed||!IsHandleCreated)return;
 using(var img=Frame()){
 var dc=CreateCompatibleDC(IntPtr.Zero);var bmp=img.GetHbitmap(Color.FromArgb(0));var old=SelectObject(dc,bmp);
 try{
 var loc=Location;var sz=Size;var origin=Point.Empty;var blend=new Blend{alpha=255,format=1};
 if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref loc,ref sz,dc,ref origin,0,ref blend,2))throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
 }finally{SelectObject(dc,old);DeleteObject(bmp);DeleteDC(dc);}
 }}
 protected override void OnShown(EventArgs e){base.OnShown(e);Render();}
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr hwnd);
 [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr hwnd,int attribute,out int value,int size);
 IntPtr lastHost,trayHost;
 static bool VisibleHost(IntPtr h,out Rectangle area){
 area=Rectangle.Empty;
 if(h==IntPtr.Zero||!IsWindowVisible(h)||IsIconic(h))return false;
 Box r;if(!GetWindowRect(h,out r)||r.r-r.l<320||r.b-r.t<200)return false;
 try{
 int cloak;
 if(DwmGetWindowAttribute(h,14,out cloak,4)==0&&cloak!=0)return false;
 int pid;GetWindowThreadProcessId(h,out pid);
 using(var proc=Process.GetProcessById(pid)){
 if(!Regex.IsMatch(proc.ProcessName,"^(ChatGPT|Codex|ChatGPT Desktop)$",RegexOptions.IgnoreCase))return false;
 }
 area=Rectangle.FromLTRB(r.l,r.t,r.r,r.b);
 return area.IntersectsWith(Screen.FromRectangle(area).Bounds);
 }catch{return false;}
 }
 void Withdraw(){
 PauseView();
 if(popup.Visible)popup.Hide();
 if(pressed)FinishDrag(false);
 hover=overMenu=menuPress=false;
 if(Visible||IsWindowVisible(Handle))Hide();
 lastHost=IntPtr.Zero;
 }
 void Toggle(){if(!active)return;hidden=!hidden;if(hidden)Withdraw();else Tick(null,null);}
 void ShowAvatar(){
 if(!Visible){Show();Render();}if(!IsWindowVisible(Handle)){ShowWindow(Handle,4);Render();}
 RefreshMood();
 }
 System.Threading.EventWaitHandle wakeSignal;
 void RecoverAvatar(){
  hidden=false;placed=false;
  if(popup.Visible)popup.Hide();
  if(pressed)FinishDrag(false);
  placed=false;
  Withdraw();
 }
 void Tick(object sender,EventArgs args){
 if(wakeSignal!=null&&wakeSignal.WaitOne(0)){SyncSwitch(true);if(active)RecoverAvatar();}
 SyncSwitch(++poll%36==0);
 if(!active){
 if(++offTicks%48==0&&(!DesktopRunning()||!File.Exists(Path.Combine(root,"plugin.json"))))Application.Exit();
 return;
 }
 Follow(GetForegroundWindow());
 }
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int cx,int cy,uint flags);
 [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd,uint cmd);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int WindowStyleOf(IntPtr hwnd,int index);
 bool AboveHost(IntPtr host){
  if((WindowStyleOf(Handle,-20)&8)==0)return false;
  IntPtr cursor=Handle;
  for(int n=0;n<64;n++){
   cursor=GetWindow(cursor,3); // GW_HWNDPREV
   if(cursor==IntPtr.Zero)return true;
   if(cursor==host)return false;
  }
  return false;
 }
 void RaiseAvatar(IntPtr host){
  if(popup.Visible||!Visible||!IsWindowVisible(Handle)||!active||hidden)return;
  if(!AboveHost(host)&&GetForegroundWindow()==host)
   SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x0013); // TOPMOST, no move/size/activation
 }
 void FitHost(Rectangle area){
  if(!placed)Place(area);
  if(!area.Contains(Bounds)){
   Point dest=Constrain(Location,area);
   if(dest!=Location)Location=dest;
  }
 }
 [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
 static bool DialogClass(IntPtr h){
  var cls=new System.Text.StringBuilder(128);
  return GetClassName(h,cls,cls.Capacity)>0&&cls.ToString()=="#32770";
 }
 static IntPtr ResolveHost(IntPtr h,IntPtr previous){
  if(h==IntPtr.Zero)return h;
  IntPtr owner=GetAncestor(h,3); // GA_ROOTOWNER
    if(owner!=IntPtr.Zero&&owner!=h&&IsWindowVisible(owner))return owner;
  IntPtr direct=GetWindow(h,4); // GW_OWNER
  if(direct!=IntPtr.Zero&&IsWindowVisible(direct))return direct;
  if(!DialogClass(h))return h;
  int pid,prior;
  GetWindowThreadProcessId(h,out pid);
  GetWindowThreadProcessId(previous,out prior);
  return previous!=h&&pid!=0&&pid==prior?previous:IntPtr.Zero;
 }
 void DuringDialog(Rectangle dialog){
  if(popup.Visible)popup.Hide();
  if(pressed)FinishDrag(false);
  if(hidden||Bounds.IntersectsWith(dialog)){if(Visible)Hide();return;}
  ShowAvatar();
 }
 void Follow(IntPtr h){
 if(!active)return;
 if(tray.Visible&&trayHost!=IntPtr.Zero&&!IsWindowVisible(trayHost)){
 tray.Visible=false;trayHost=IntPtr.Zero;
 }
 int pid;
 GetWindowThreadProcessId(h,out pid);
 if(h!=IntPtr.Zero&&pid==ownPid&&(popup.Visible||pressed||h==Handle))h=lastHost;
 Rectangle area;
 IntPtr host=ResolveHost(h,lastHost);
 if(!VisibleHost(host,out area)||DialogClass(host)){Withdraw();return;}
 if(host!=h){
  Box r;
  if(host!=lastHost||!GetWindowRect(h,out r)){Withdraw();return;}
  DuringDialog(Rectangle.FromLTRB(r.l,r.t,r.r,r.b));
  if(Visible&&!hidden)Scan(host,area);
  return;
 }
 lastHost=trayHost=h;
 if(!tray.Visible)tray.Visible=true;
 if(hidden)return;
 if(pressed)return;
 Rectangle usable=Rectangle.Intersect(area,Screen.FromHandle(h).WorkingArea);
 if(usable.IsEmpty||usable.Width<1||usable.Height<1){Withdraw();return;}
 FitHost(usable);
 ShowAvatar();RaiseAvatar(h);Scan(h,area);
 }
 static int ownPid=Process.GetCurrentProcess().Id;
 Dragon(){
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;
 StartPosition=FormStartPosition.Manual;
 int d;using(var g=CreateGraphics())d=(int)(108*g.DpiX/96);
 normal=d;int saved=100;
 try{int value;if(int.TryParse(File.ReadAllText(scaleFile),out value))saved=value;}
 catch(IOException){}catch(UnauthorizedAccessException){}
 SetScale(saved);
 RestorePosition();
 Cursor=Cursors.Hand;
 ReadLanguage();BuildMenu();
 feedback.Tick+=(s,e)=>{feedback.Stop();tapped=false;Render();};
 tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Toggle();};
 tray.Icon=SystemIcons.Information;tray.Text=L(32)+" · "+L(33);tray.Visible=false;
 LoadFaces();
 Disposed+=(sender,args)=>{blink.Dispose();timer.Dispose();feedback.Dispose();foreach(var f in faces)if(f!=null)f.Dispose();foreach(var f in blinkFrames)if(f!=null)f.Dispose();};
 timer.Tick+=Tick;blink.Tick+=BlinkTick;
 }
 // Close only a verified previous installation's own Windows Forms windows on upgrade.
 delegate bool WindowVisitor(IntPtr hwnd,IntPtr arg);
 [DllImport("user32.dll")] static extern bool EnumThreadWindows(int id,WindowVisitor cb,IntPtr arg);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder name,int count);
 [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,uint msg,IntPtr wp,IntPtr lp);
 static void RetirePrevious(){
 string parent=Path.Combine(codexHome,@"plugins\cache\dragon-local\dragon-avatar");
 foreach(var p in Process.GetProcessesByName("Dragon"))using(p){
 try{
 if(p.Id==ownPid||p.SessionId!=Process.GetCurrentProcess().SessionId)continue;
 string exe=p.MainModule.FileName;
 if(!Array.Exists(new[]{"1.1.0","1.2.0","1.3.0","1.4.0","1.5.0","1.6.0","1.7.0","1.8.0","1.9.0","1.10.0","1.11.0","1.12.0","1.12.1","1.12.2","1.12.3","1.12.4","1.12.5","1.12.6","1.12.7","1.12.8","1.12.9","1.12.10","1.12.11"},v=>string.Equals(exe,Path.Combine(parent,v,"Dragon.exe"),StringComparison.OrdinalIgnoreCase)))continue;
 foreach(ProcessThread t in p.Threads)EnumThreadWindows(t.Id,(hwnd,arg)=>{
 var cls=new System.Text.StringBuilder(256);GetClassName(hwnd,cls,256);
 int pid;GetWindowThreadProcessId(hwnd,out pid);
 if(pid==p.Id&&cls.ToString().StartsWith("WindowsForms10.Window."))PostMessage(hwnd,0x10,IntPtr.Zero,IntPtr.Zero);
 return true;},IntPtr.Zero);
 }catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
 }
 }
 [STAThread] static int Main(string[] args){
 if(args.Length==1&&args[0]=="--mcp"){EnsureAvatar();return Serve();}
 bool owner;using(var mutex=new System.Threading.Mutex(true,instanceName,out owner)){
 if(args.Length>0&&args[0]=="upgrade")RetirePrevious();
 bool recover=args.Length>0&&(args[0]=="show"||args[0]=="upgrade");
 using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,instanceName+"Restore")){
 if(recover)wake.Set();
 if(!owner)return 0;
 SetProcessDPIAware();Application.EnableVisualStyles();
 using(var w=new Dragon()){
 if(args.Length>0 && args[0]=="check"){
 w.SyncSwitch(true);if(!w.active)return 18;
 w.Pin();w.Show();w.ShowAvatar();w.Render();w.mood=2;
 var fg=GetForegroundWindow();
 if(!SetWindowPos(w.Handle,new IntPtr(-2),0,0,0,0,0x0013))return 97;
 if(w.AboveHost(fg))return 98;
 w.RaiseAvatar(fg);
 if((WindowStyleOf(w.Handle,-20)&8)==0||GetForegroundWindow()!=fg)return 99;
 using(var a=w.Frame())a.Save("avatar.png",ImageFormat.Png);
 if(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DRAGON_TEST_DIR")))return 19;
 w.ResetPosition();
 var click=new MouseEventArgs(MouseButtons.Left,1,55,55,0);
 w.OnMouseDown(click);w.OnMouseMove(new MouseEventArgs(MouseButtons.Left,0,56,56,0));w.OnMouseUp(click);
 if(!w.tapped||!w.closed||w.hidden||!IsWindowVisible(w.Handle))return 20;
 using(var a=w.Frame())a.Save("tap.png",ImageFormat.Png);
 w.tapped=false;Point target=new Point(w.Left-100,w.Top+60);
 w.OnMouseDown(click);w.OnMouseMove(new MouseEventArgs(MouseButtons.Left,0,-45,115,0));w.OnMouseUp(click);
 w.ShowAvatar();w.Pin();if(!w.placed||w.tapped||w.Location!=target)return 21;
 w.Toggle();if(IsWindowVisible(w.Handle))return 22;w.Toggle();w.ShowAvatar();if(!IsWindowVisible(w.Handle))return 23;
 if(w.Location!=target)return 24;
 w.placed=false;w.Pin();w.RestorePosition();if(!w.placed||w.Location!=target)return 25;
 w.ResetPosition();w.RestorePosition();if(w.placed||w.Location==target)return 26;
 using(var dialog=new Form()){
  dialog.Show(w);
  if(ResolveHost(dialog.Handle,w.Handle)!=w.Handle)return 104;
  if(ResolveHost(w.Handle,w.Handle)!=w.Handle)return 105;
  var original=w.Bounds;
  w.DuringDialog(new Rectangle(original.Right+5,original.Top,400,300));
  if(!w.Visible||w.Bounds!=original)return 106;
  w.DuringDialog(original);
  if(w.Visible||w.Bounds!=original||w.hidden)return 107;
  w.ShowAvatar();
  if(!w.Visible||w.Bounds!=original)return 108;
 }
 var testArea=new Rectangle(20,20,w.Width+400,w.Height+200);
 w.placed=true;w.Location=new Point(testArea.Right-30,50);w.FitHost(testArea);
 if(!testArea.Contains(w.Bounds))return 95;
 w.Location=new Point(60,70);w.FitHost(testArea);if(w.Location!=new Point(60,70))return 96; w.hidden=true;w.placed=true;w.RecoverAvatar();if(w.hidden||w.placed)return 94;
 w.closed=false;w.OnMouseEnter(EventArgs.Empty);
 using(var a=w.Frame())a.Save("handles.png",ImageFormat.Png);
 foreach(int side in new[]{-1,1}){
 w.Location=new Point(300,200);w.placed=true;
 foreach(int delta in new[]{65,900,-900}){
 Point c=w.GripPoint(side);
 var downEvent=new MouseEventArgs(MouseButtons.Left,1,c.X,c.Y,0);
 w.OnMouseDown(downEvent);
 w.OnMouseMove(new MouseEventArgs(MouseButtons.Left,0,c.X+side*delta,c.Y+delta,0));
 if(w.grip!=side||!w.dragging||w.tapped)return 27;
 if(delta==65)using(var a=w.Frame())a.Save("resizing.png",ImageFormat.Png);
 w.OnMouseUp(downEvent);
 if(delta==65&&w.percent<=100||delta==900&&w.percent!=220||delta==-900&&w.percent!=60)return 28;
 if(w.grip!=0||w.dragging||!Screen.FromRectangle(w.Bounds).WorkingArea.Contains(w.Bounds))return 29;
 }
 using(var other=new Dragon()){if(other.percent!=60||other.Location!=w.Location)return 30;other.tray.Dispose();}
 w.ResetScale();if(w.percent!=100||w.diameter!=w.normal)return 31;
 }
 w.OnMouseLeave(EventArgs.Empty);w.ResetPosition();
 w.mood=4;
 using(var img=w.Frame())img.Save("button.png",ImageFormat.Png);
 using(var img=new Bitmap(w.picker.Width,w.picker.Height)){
 using(var gfx=Graphics.FromImage(img))w.picker.PaintMenu(gfx);
 img.Save("menu.png",ImageFormat.Png);}
 var selector=(ToolStripMenuItem)w.tray.ContextMenuStrip.Items[0];
 for(int k=0;k<4;k++){
  selector.DropDownItems[k+1].PerformClick();ReadLanguage();
  if(lang!=k||strings[k].Length!=35)return 130;
  using(var preview=new Bitmap(w.picker.Width,w.picker.Height)){using(var g=Graphics.FromImage(preview))w.picker.PaintMenu(g);preview.Save("lang"+k+".png",ImageFormat.Png);}
 }
 selector.DropDownItems[0].PerformClick();
 if(RequestedFace("Look happy")!=5||RequestedFace("請顯示關懷")!=2||RequestedFace("笑って")!=5||Mood("Thank you")!=5)return 131;
 var box=w.ButtonBox();var button=new MouseEventArgs(MouseButtons.Left,1,w.pad+(int)(box.X+box.Width/2),w.pad+(int)(box.Y+box.Height/2),0);
 w.OnMouseDown(button);w.OnMouseUp(button);Application.DoEvents();
 if(!w.popup.Visible||w.pressed||w.picker.Size!=w.popup.Size)return 38;
 if(w.picker.Bounds!=w.popup.ClientRectangle||w.popup.AutoScroll)return 42;
 using(var snap=new Bitmap(w.popup.Width,w.popup.Height)){w.popup.DrawToBitmap(snap,w.popup.ClientRectangle);snap.Save("actual.png",ImageFormat.Png);}
 w.picker.TestClick(w.picker.Width/2,w.picker.Height-4);
 if(!w.popup.Visible||w.manual>=0)return 43;
 w.picker.TestClick(w.picker.Width*44/376,w.picker.Height*155/253);
 if(w.manual!=5||w.popup.Visible)return 39;
 w.previewEnds=DateTime.UtcNow.AddSeconds(-1);w.RefreshMood();if(w.manual!=-1)return 44;
 w.OpenPicker();Application.DoEvents();w.popup.TestEscape();if(w.popup.Visible)return 45;
 w.OnMouseUp(new MouseEventArgs(MouseButtons.Right,1,55,55,0));Application.DoEvents();
 if(!w.popup.Visible)return 46;
 w.popup.TestDeactivate();if(w.popup.Visible)return 47;
 w.Choose(10);if(w.manual!=-1)return 40;
 React("{\"hook_event_name\":\"PreToolUse\",\"turn_id\":\"solo\",\"tool_use_id\":\"x\"}");
 w.RefreshMood();if(w.mood!=9)return 101;
 React("{\"hook_event_name\":\"PostToolUse\",\"turn_id\":\"solo\",\"tool_use_id\":\"x\"}");
 w.RefreshMood();if(w.mood==9)return 102;
 foreach(string title in new[]{"检查 Dragon.cs 工具状态逻辑","核对插件安装目录","运行窗口回归测试","列出附件内容","🔧 列出附件内容","读取文档结构…","Listing attachment contents"}){
 w.view=ReplyView.ToolRow(title,null,true);w.RefreshMood();if(w.mood!=9)return 109;
 w.view=ReplyView.ToolRow("正在思考",null,true);w.RefreshMood();if(w.mood!=4)return 110;
}
if(ReplyView.ToolRow("任意工具","lucide lucide-wrench",true)!=ReplyView.Working||
 ReplyView.ToolRow("列出附件内容","wrench",false)!=ReplyView.Idle||
 ReplyView.ToolRow("请帮我列出附件内容",null,true)!=ReplyView.Idle||
 ReplyView.ToolRow("已列出附件内容",null,true)!=ReplyView.Idle)return 111;
foreach(string caption in new[]{"正在使用工具：浏览器","正在运行 2 条命令","正在搜索网页…","正在生成图片","正在编写代码","正在执行命令","Searching the web","Creating an image","Running code"}){
 w.view=ReplyView.Activity(caption);w.RefreshMood();if(w.mood!=9)return 91;

 w.view=ReplyView.Activity("正在思考");w.RefreshMood();if(w.mood!=4)return 92;
}
if(ReplyView.Activity("已完成搜索")!=ReplyView.Idle||ReplyView.Activity("请帮我画图")!=ReplyView.Idle)return 93;
w.view=ReplyView.Thinking;w.RefreshMood();if(w.mood!=4)return 65;
 w.view=5;w.RefreshMood();if(w.mood!=5)return 66;
 w.PauseView();
 w.lastHost=IntPtr.Zero;w.Follow(IntPtr.Zero);if(IsWindowVisible(w.Handle))return 41;
 w.ShowAvatar();
 Environment.SetEnvironmentVariable("DRAGON_TEST","1");
 w.closed=false;
 React("{\"hook_event_name\":\"UserPromptSubmit\",\"turn_id\":\"A\",\"prompt\":\"太棒了\"}");
 w.RefreshMood();if(!w.busy||w.mood!=4)return 32;
 React("{\"hook_event_name\":\"PreToolUse\",\"turn_id\":\"A\",\"tool_use_id\":\"1\"}");
 w.RefreshMood();if(w.mood!=9)return 91;
 if(ReplyView.RowSignal("添加附件",null,true,false)!=ReplyView.Idle||ReplyView.RowSignal("打开文件",null,true,false)!=ReplyView.Idle)return 117;
 if(ReplyView.RowSignal("正在思考…",null,false,false)!=ReplyView.ExplicitThinking)return 118;
 w.view=ReplyView.ResolveRows(170,int.MinValue,true);w.RefreshMood();if(w.mood!=4)return 119;
 w.view=ReplyView.ResolveRows(170,350,true);w.RefreshMood();if(w.mood!=9)return 120;
 w.view=ReplyView.Latest(920,320);w.RefreshMood();if(w.mood!=4)return 112;
 var dialogAway=new Rectangle(w.Right+10,w.Top,400,300);
 w.DuringDialog(dialogAway);if(w.mood!=4||w.view!=ReplyView.ExplicitThinking)return 113;
 w.view=ReplyView.Latest(320,920);w.RefreshMood();if(w.mood!=9)return 114;
 w.DuringDialog(dialogAway);if(w.mood!=9||w.view!=ReplyView.Working)return 115;
 if(ReplyView.ToolRow("执行了 2 条命令",null,true)!=ReplyView.Idle)return 116;
 w.view=ReplyView.Thinking;
 React("{\"hook_event_name\":\"PreToolUse\",\"turn_id\":\"A\",\"tool_use_id\":\"2\"}");
 React("{\"hook_event_name\":\"PostToolUse\",\"turn_id\":\"A\",\"tool_use_id\":\"1\"}");
 w.RefreshMood();if(w.mood!=9)return 92;
 w.view=ReplyView.Waiting;w.RefreshMood();if(w.mood!=6)return 93;
 w.view=ReplyView.Thinking;
 React("{\"hook_event_name\":\"PostToolUse\",\"turn_id\":\"A\",\"tool_use_id\":\"2\"}");
 w.RefreshMood();if(w.mood!=4)return 94;
 React("{\"hook_event_name\":\"PreToolUse\",\"turn_id\":\"A\",\"tool_use_id\":\"3\",\"tool_name\":\"mcp__dragon__set_dragon_emotion\"}");
 w.RefreshMood();if(w.mood!=4)return 95;
 React("{\"hook_event_name\":\"PreToolUse\",\"turn_id\":\"B\",\"tool_use_id\":\"4\"}");
 w.RefreshMood();if(w.mood!=4)return 96;
 w.view=ReplyView.Missing;
 using(var a=w.Frame())a.Save("thinking.png",ImageFormat.Png);
 React("{\"hook_event_name\":\"Stop\",\"turn_id\":\"B\",\"last_assistant_message\":\"抱歉\"}");
 w.RefreshMood();if(w.mood!=4)return 33;
 React("{\"hook_event_name\":\"Stop\",\"turn_id\":\"A\",\"last_assistant_message\":\"抱歉\"}");
 w.RefreshMood();if(w.busy||w.mood!=1)return 34;
 w.view=0;w.RefreshMood();if(w.mood!=1)return 70;
 File.SetLastWriteTimeUtc(statePath,DateTime.UtcNow.AddSeconds(-25));
 w.RefreshMood();if(w.mood!=0)return 71;
 File.WriteAllText(statePath,"1|model");w.view=5;w.RefreshMood();if(w.mood!=1||!w.fromModel)return 81;
 w.view=ReplyView.Thinking;w.RefreshMood();if(w.mood!=4)return 82;
 File.SetLastWriteTimeUtc(statePath,DateTime.UtcNow.AddSeconds(-21));w.view=5;w.RefreshMood();if(w.mood!=5||w.fromModel)return 83;
 w.view=0;
 React("{\"hook_event_name\":\"UserPromptSubmit\",\"turn_id\":\"C\",\"prompt\":\"我今天很累\"}");
 w.RefreshMood();if(w.mood!=4)return 72;
 React("{\"hook_event_name\":\"Stop\",\"turn_id\":\"C\",\"last_assistant_message\":\"好的。\"}");
 w.RefreshMood();if(w.mood!=2)return 73;
 w.view=5;w.RefreshMood();if(w.mood!=5)return 74;
 w.view=0;
 w.manual=7;React("{\"hook_event_name\":\"UserPromptSubmit\",\"prompt\":\"今天很急需帮助\"}");
 w.RefreshMood();if(w.mood!=4)return 35;
 w.view=ReplyView.Waiting;w.RefreshMood();if(w.mood!=6)return 84;
 w.view=ReplyView.Thinking;w.RefreshMood();if(w.mood!=4)return 85;
 w.view=0;
 React("{\"hook_event_name\":\"Interrupt\"}");w.RefreshMood();if(w.mood!=0||w.busy)return 36;
 w.manual=-1;w.RefreshMood();if(w.mood!=0)return 37;
 React("{\"hook_event_name\":\"UserPromptSubmit\",\"prompt\":\"做出急切的样子\"}");
 w.RefreshMood();if(w.mood!=4)return 86;
 React("{\"hook_event_name\":\"Stop\",\"last_assistant_message\":\"好的\"}");
 w.view=5;w.RefreshMood();if(w.mood!=3||!w.fromRequest)return 87;
 React("{\"hook_event_name\":\"UserPromptSubmit\",\"prompt\":\"继续吧\"}");
 React("{\"hook_event_name\":\"Stop\",\"last_assistant_message\":\"请先登录 GitHub，我才能继续。\"}");
 w.RefreshMood();if(w.mood!=6||!w.fromAction)return 88;
 w.Close();
 }else if(args.Length>0 && args[0]=="test"){
 for(int i=0;i<10;i++)for(int j=0;j<=10;j++){
  w.closed=j!=0;w.lid=j;
  using(var b=new Bitmap(320,320)){using(var g=Graphics.FromImage(b))w.DrawFace(g,i,320);b.Save("frame"+i+"-"+j+".png",ImageFormat.Png);}
 }
 string[] cases={"你好","我说错了","今天很难受","赶紧帮忙","为什么","成功了","没看懂","加油","喜欢你"};
 for(int i=0;i<9;i++){
 if(Mood(cases[i])!=i)return i+1;
 w.closed=true;w.lid=10;using(var img=new Bitmap(320,320)){using(var g=Graphics.FromImage(img))w.DrawFace(g,i,320);img.Save("blink"+i+".png",System.Drawing.Imaging.ImageFormat.Png);}
 }
 }else{
 w.Pin();w.SyncSwitch(true);
 if(!w.active){w.tray.Dispose();return 0;}
 w.FormClosed+=(s,e)=>Application.ExitThread();
 w.wakeSignal=wake;w.timer.Start();Application.Run();
 }
 w.tray.Dispose();
 }return 0;}
 }
}}