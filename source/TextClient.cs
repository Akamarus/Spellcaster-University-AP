using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.MessageLog.Messages;
namespace UniversityAP {
internal sealed class ManualGoal {
 object pending;
 float until;
 internal void Reset(){pending=null;until=0;}
 internal bool Handle(string line,object connection,float now,bool eligible,string slot,Action send,Action<string> log){
  bool confirm=line.Equals("/forcegoal confirm",StringComparison.OrdinalIgnoreCase);
  bool armed=pending!=null&&ReferenceEquals(connection,pending)&&now<until;
  Reset();
  if(!line.StartsWith("/forcegoal",StringComparison.OrdinalIgnoreCase))return false;
  if(!eligible||connection==null){
   log("Goal unavailable. Check your connected Quick Play slot and goal status.");
  }else if(line.Equals("/forcegoal",StringComparison.OrdinalIgnoreCase)){
   pending=connection;until=now+60;
   log("WARNING   Report "+slot+" as finished without meeting the goal? This can trigger automatic release. Only with host approval, enter /forcegoal confirm within 60 seconds.");
  }else if(confirm&&armed){
   send();
   log("Manual goal status sent for "+slot+". Check the server for release status.");
  }else log("No goal sent. Enter /forcegoal first to review the confirmation.");
  return true;
 }
}
public sealed partial class University {
 readonly ManualGoal manualGoal=new ManualGoal();
 readonly float[] sizes=new float[250];
 float cachedWidth,total;
 bool dirty=true;
 readonly List<string> lines=new List<string>();
 readonly Queue<KeyValuePair<ArchipelagoSession,string>> incoming=new Queue<KeyValuePair<ArchipelagoSession,string>>();

 Vector2 position;
 bool big,fold,follow=true;
 int unread;
 string draft="";
 GUIStyle received,sent,info,chat,entry;
 void ClearClient(){
  manualGoal.Reset();
  tracking=false;category=page=0;
  big=false;fold=false;dirty=true;lines.Clear();draft="";unread=0;follow=true;position=Vector2.zero;
 }
 void AddLine(string line,bool save=false){
  if(string.IsNullOrEmpty(line))return;
  if(save && P!=null)P.Activity.Add(line);
  dirty=true;lines.Add(line);
  if(lines.Count>250)lines.RemoveAt(0);
  if(!follow||fold)unread++;
 }
 void ItemLine(string text){
  AddLine((P.Pool==null?"RECEIVED   ":"REWARD   ")+text,true);
 }
 void RestoreClient(){
  ClearClient();
  if(P.Activity==null)P.Activity=new List<string>();
  if(P.Activity.Count==0){
   // Earlier releases kept the items in separate lists.
   foreach(var pair in P.Outbox)AddLine("SENT   "+pair.Value+"  /  "+Label(pair.Key),true);
   foreach(var item in P.Inbox)ItemLine(item);
  }else foreach(var line in P.Activity)AddLine(line);
  if(P.Pool!=null)open=false;
 }
 void Listen(ArchipelagoSession owner){
  owner.MessageLog.OnMessageReceived+=msg=>{
   try{
    if(msg.GetType()==typeof(ItemSendLogMessage))return;
    string text=Short(msg.ToString().Replace('\r',' ').Replace('\n',' '),600);
    lock(incoming){
     if(incoming.Count>=128)incoming.Dequeue();
     incoming.Enqueue(new KeyValuePair<ArchipelagoSession,string>(owner,(msg is ChatLogMessage?"CHAT   ":"SERVER   ")+text));
    }
   }catch(Exception e){Logger.LogWarning(e.Message);}
  };
 }
 void Pump(){
  if(P==null||P.Pool!=null)return;
  lock(incoming){
   for(int n=0;n<12&&incoming.Count>0;n++){
    var next=incoming.Dequeue();
    if(next.Key==session)AddLine(next.Value);
   }
  }
 }
 void Submit(){
  if(P==null||P.Pool!=null||!Online||P.Key!=key)return;
  string line=draft.Trim().Replace('\r',' ').Replace('\n',' ');
  if(line.Length==0)return;
  try{
   follow=true;
   if(manualGoal.Handle(line,session,Time.realtimeSinceStartup,
      mode=="AP"&&QuickLive&&!goalSent&&!P.Won,lastSlot,
      ()=>{session.SetGoalAchieved();goalSent=true;},text=>AddLine(text))){
    draft="";return;
   }
   session.Say(line);draft="";
  }
  catch(Exception e){AddLine("ERROR   "+e.Message);}
 }
 void ToggleClient(){
  if(fold){fold=false;big=true;}else big=!big;
  follow=true;unread=0;
 }
 void Client(){
  if(received==null){
   received=Style(16,"82F2BE",true);sent=Style(16,"FFD383",true);
   info=Style(15,"A5D7FF");chat=Style(16,"F2EFFC");
   entry=new GUIStyle(GUI.skin.textField){fontSize=16,richText=false};
  }
  if(fold)return;
  DrawWings();
 }
 // The default overlay never draws a window or hitbox across the middle.
 readonly Vector3[] corners=new Vector3[4];
 GUIStyle wingText,wingHead;
 int wingSize;
 void ReserveMeter(UnityEngine.UI.Slider meter,ref float left,ref float right){
  if(meter==null||!meter.isActiveAndEnabled)return;
  var rect=meter.transform as RectTransform;
  if(rect==null)return;
  var canvas=meter.GetComponentInParent<Canvas>();
  if(canvas==null)return;
  var cam=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
  rect.GetWorldCorners(corners);
  float lo=Screen.width,hi=0,top=0;
  for(int i=0;i<4;i++){
   var pt=RectTransformUtility.WorldToScreenPoint(cam,corners[i]);
   lo=Math.Min(lo,pt.x);hi=Math.Max(hi,pt.x);top=Math.Max(top,pt.y);
  }
  if(top<Screen.height*.8f||lo>=Screen.width*.5f||hi<=Screen.width*.5f||hi-lo>Screen.width*.8f)return;
  left=Math.Min(left,lo-12);right=Math.Max(right,hi+12);
 }
 static void WingGeometry(float width,float height,float left,float right,out float span,out float tall){
  float reserve=Math.Max(width*.17f,Math.Min(width*.31f,height*.305f));
  span=(float)Math.Floor(Math.Min(Math.Min(left,width-right),width*.5f-reserve)-12);
  tall=(float)Math.Floor(7*Math.Max(15,Math.Min(26,Math.Min(height/60,span/29)))+3);
 }
 void WingLine(float x,float y,float w,float h,string value,GUIStyle style,GUIStyle tone){
  if(w<5)return;
  style.normal.textColor=tone.normal.textColor;
  var content=new GUIContent(value);
  if(style.CalcSize(content).x>w){
   int a=0,b=value.Length;
   while(a<b){
    int mid=(a+b+1)/2;
    content.text=value.Substring(0,mid)+"...";
    if(style.CalcSize(content).x<=w)a=mid;else b=mid-1;
   }
   content.text=value.Substring(0,a)+"...";
  }
  GUI.Label(new Rect(x,y,w,h),content,style);
 }
 void DrawWings(){
  if(!big && Event.current.type!=EventType.Repaint)return;
  float left=Screen.width,right=0;
  var ui=SC_Interface.instance;
  if(ui!=null){
   ReserveMeter(ui.jaugeDuMal,ref left,ref right);
   ReserveMeter(ui.jaugeDuMalCiel,ref left,ref right);
  }
  float w,h;WingGeometry(Screen.width,Screen.height,left,right,out w,out h);
  if(w<90)return;
  int size=(int)Math.Max(10,Math.Min(19,(h-3)/7-4));
  if(wingText==null||wingSize!=size){
   wingSize=size;wingText=Style(size,"FFFFFF");wingHead=Style(size,"FFFFFF",true);
   foreach(var st in new[]{wingText,wingHead}){
    st.alignment=TextAnchor.MiddleLeft;st.wordWrap=false;st.clipping=TextClipping.Clip;st.padding=new RectOffset();
   }
  }
  float lx=6,rx=Screen.width-w-6,row=(h-3)/7;
  var bg=new Color(.055f,.058f,.082f,.87f);
  var trim=new Color(.71f,.52f,.25f,.87f);
  int depth=0;
  for(int i=0;i<5;i++){
   int count=0;
   for(int r=i*3;r<i*3+3;r++)if(ShowRoom(P,r))count++;
   depth=Math.Max(depth,count);
  }
  float lh=(4+depth+(P.Release?4:P.Campus?2:0))*row+3;
  float rh=big?Math.Max(h,Math.Min(Screen.height*.48f,540)):h+(P.Balanced&&P.Goal==0?2*row:P.Campus?row:0);
  int rows=Math.Max(1,Math.Min(10,(int)(Screen.height*.55f/row-4)/2));
  if(tracking)rh=(4+2*rows)*row+3;
  Paint(new Rect(lx,0,w,lh),bg);Paint(new Rect(rx,0,w,rh),bg);
  Paint(new Rect(lx,lh-2,w,2),trim);Paint(new Rect(rx,rh-2,w,2),trim);
  float col=(w-12)/5;
  string title=P.Won?(P.Release?Progress.Goals[P.Goal]+" complete":"Academic Mastery complete"):P.Built.Count(b=>b)+"/5 rooms   "+P.Graduated+"/"+P.Target+" grads"+
    (P.Campus?"   "+P.AdvancedBuilt+"/15 specialists":P.Individual?"   "+P.AdvancedBuilt+"/10 specialists":P.SpecialistMode?"   "+P.SpecialistCount+"/3 specialists":P.Expanded?"   "+P.Seals+"/3 seals":"");
  if(P.Release&&!P.Won)title=Progress.Goals[P.Goal]+"   "+P.Graduated+"/"+P.Target+" grads"+(P.Goal==0||P.Goal==1||P.Goal==3?"   "+P.CreditedRooms+"/"+P.ClassroomTarget+" rooms":"");
  WingLine(lx+7,0,w-14,row,title,wingHead,gold);
  if(P.Campus){
   float foot=(4+depth)*row;
   WingLine(lx+7,foot,w-14,row,P.Release?P.Objective():P.Upgrades+"/15 upgrades    "+P.FacilitiesBuilt+"/5 utilities    + plan   * upgraded",wingHead,gold);
  }
  for(int i=0;i<5;i++){
   float x=lx+7+col*i;
   if(i>0)Paint(new Rect(x-4,row,1,(3+depth)*row-2),new Color(.29f,.36f,.46f,.55f));
   WingLine(x,row,col-6,row,w<300?Names[i].Substring(0,3):Names[i],wingHead,P.Built[i]?green:P.License[i]?gold:dim);
   if(P.Campus)WingLine(x,(5+depth)*row,col-4,row,UtilityLabels[i],wingText,P.Checks.Contains(96+i)?green:P.Utilities[i]?gold:dim);
   if(P.Release)for(int j=i;j<10;j+=5)
    WingLine(x,(6+depth+j/5)*row,col-4,row,ExtraShort[j],wingText,P.Checks.Contains(166+j)?green:P.ExtraPermit[j]?gold:dim);
   WingLine(x,2*row,col-6,row,Mark(i)+(P.Built[i]?"Built":P.License[i]?"Ready":"Locked"),wingText,P.Built[i]?green:P.License[i]?gold:dim);
   WingLine(x,3*row,col-6,row,(int)P.Mana[i]+" mana",wingText,P.License[i]?bright:dim);
   int line=4;
   for(int r=i*3;r<i*3+3;r++){
    if(!ShowRoom(P,r))continue;
    bool built=P.Individual&&P.Checks.Contains(61+r);
    string label=Mark(5+r)+Progress.RoomNames[r];
    int original=wingText.fontSize;
    if(wingText.CalcSize(new GUIContent(label)).x>col-6)wingText.fontSize=Math.Max(10,original-2);
    if(wingText.CalcSize(new GUIContent(label)).x>col-6)label=Mark(5+r)+ShortRooms[r];
    WingLine(x,row*line++,col-6,row,label,wingText,!P.License[i]?dim:built?green:gold);
    wingText.fontSize=original;
   }
  }
  string summary=P.Checks.Count+"/"+P.Total+" checks   "+Channel();
  if(tracking){DrawRemaining(rx,row,w,rows);return;}
  WingLine(rx+7,0,w-14,row,summary+"   F4 Checks"+(P.Balanced?"   F5 Careers":"")+(big?"   F6 Live":"   F6 Log")+"   F7 Hide",wingHead,bright);
  if(big){History(rx,row,w,rh);return;}
  if(P.Balanced&&P.Goal==0)WingLine(rx+7,8*row,w-14,row,P.Summary(true),wingHead,gold);
  if(P.Release)WingLine(rx+7,7*row,w-14,row,Hint(),wingText,dim);
  else if(P.Campus){
   int k=(int)(Time.realtimeSinceStartup/6)%10;
   int faction=k%5;
   float score=0;
   if(AssemblyCSharp.Ecole.instance!=null&&AssemblyCSharp.Ecole.instance.reputations!=null)
    AssemblyCSharp.Ecole.instance.reputations.TryGetValue(Partners[faction],out score);
   string rep=P.Checks.Contains(102+2*faction)?"done":((int)score)+"/"+(P.Checks.Contains(101+2*faction)?50:25);
   WingLine(rx+7,7*row,w-14,row,"Bonus   "+Progress.FactionNames[faction]+" "+rep+"    /    "+Progress.JobNames[k]+(P.Checks.Contains(111+k)?" done":" career"),wingText,dim);
  }
  bool warning=Time.realtimeSinceStartup<toast&&(message.Contains("locked")||message.StartsWith("Requires ")||message.StartsWith("Disconnected"));
  int first=FirstVisible(lines.Count,warning);
  int y=1;
  for(int i=first;i<lines.Count;i++)
   WingLine(rx+7,row*y++,w-14,row,lines[i],wingText,Tone(lines[i]));
  if(warning||lines.Count==0)WingLine(rx+7,row*y,w-14,row,warning?message:saved,wingText,warning?gold:dim);
 }
 static readonly string[] UtilityLabels={"Library","Infirmary","Counselor","Psych","Janitor"};
 static readonly string[] ExtraShort={"Staff","Bedroom","Lounge","Apartments","Common","Prison","Stadium","Observatory","Trophies","Light dining"};
 string Mark(int i){if(P.Release)return P.Ranks[i]>0?Math.Min(P.Levels[i],P.Ranks[i])+"/"+P.Ranks[i]+" ":"";return !P.Campus?"":P.Checks.Contains(76+i)?"* ":P.Plans[i]?"+ ":"";}
 static readonly string[] ShortRooms={"Bestiary","Dolmen","Greenh.","Dojo","Interdim.","Temporal","Arena","Demonol.","Crypt","Chapel","Cloister","Truth","Workshop","Potions","Runes"};
 static int FirstVisible(int count,bool warning){return Math.Max(0,count-(warning?5:6));}
 static bool ShowRoom(Progress p,int r){
  return p.Individual?p.RoomLicense[r]:p.SpecialistMode?p.Specialist[r/3]:p.License[r/3];
 }
 GUIStyle Tone(string line){
  if(line.StartsWith("RECEIVED ")||line.StartsWith("REWARD "))return received;
  if(line.StartsWith("SENT ")||line.StartsWith("GOAL "))return sent;
  if(line.StartsWith("CHAT "))return chat;
  return info;
 }
 void FoldPanel(){tracking=false;big=false;fold=!fold;follow=true;}
 void History(float x,float row,float w,float h){
   GUI.BeginGroup(new Rect(x,0,w,h));
   bool online=P.Pool==null&&Online&&P.Key==key;
   float divider=0,top=row+2;
   Rect view=new Rect(divider+8,top,w-divider-16,h-top-42);
   float span=view.width-24;
   if(dirty||cachedWidth!=span){
    cachedWidth=span;total=0;dirty=false;
   for(int i=0;i<lines.Count;i++)total+=sizes[i]=Tone(lines[i]).CalcHeight(new GUIContent(lines[i]),span)+6;
   }
   float bottom=Math.Max(0,total-view.height);
   if(follow){position.y=bottom;unread=0;}
   if(view.Contains(Event.current.mousePosition)&&(Event.current.type==EventType.ScrollWheel||Event.current.type==EventType.MouseDown))follow=false;
   position=GUI.BeginScrollView(view,position,new Rect(0,0,span,Math.Max(total,view.height)),false,true);
   float y=0;
   for(int i=0;i<lines.Count;i++){
    if(y+sizes[i]>position.y&&y<position.y+view.height)
     GUI.Label(new Rect(2,y,span,sizes[i]),lines[i],Tone(lines[i]));
    y+=sizes[i];
   }
   GUI.EndScrollView();
   if(Event.current.type==EventType.Repaint&&!Input.GetMouseButton(0))follow=position.y>=bottom-2;
   if(!follow&&GUI.Button(new Rect(w-135,h-72,105,27),"Latest +"+unread)){follow=true;unread=0;}
   if(online){
    var e=Event.current;
    bool focus=GUI.GetNameOfFocusedControl()=="suap_chat";
    if(focus&&e.type==EventType.KeyDown&&(e.keyCode==KeyCode.Return||e.keyCode==KeyCode.KeypadEnter)){Submit();e.Use();}
    GUI.SetNextControlName("suap_chat");
    draft=GUI.TextField(new Rect(divider+10,h-36,w-divider-90,29),draft,240,entry);
    if(GUI.Button(new Rect(w-74,h-36,64,29),"Send"))Submit();
   }else GUI.Label(new Rect(divider+11,h-33,w-divider-18,28),P.Pool!=null?"Solo   /   Rewards stay on this campus.":"Offline. Checks queued until reconnect. F8 for Session.",small);
    GUI.EndGroup();
 }
 void OnApplicationQuit(){Logger.LogInfo("Unity requested shutdown at "+DateTime.Now.ToString("O"));}
}
}
