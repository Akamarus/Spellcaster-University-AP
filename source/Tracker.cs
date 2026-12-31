using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using AssemblyCSharp;
using UnityEngine;
using ScoutedItemInfo=Archipelago.MultiClient.Net.Models.ScoutedItemInfo;

namespace UniversityAP {
public sealed partial class University {
 bool tracking;
 int category,page;
 static readonly string[] Filters={"All","Classrooms","Upgrades","Utilities","Careers","Skills","Artifacts","Mana","Factions","Dungeons","Students","Campus","Animals"};
 readonly List<int> remaining=new List<int>(600);
 readonly int[] available=new int[Filters.Length],leftByType=new int[Filters.Length];
 static int Category(int n){
  if(n>450)return Progress.LateCategory(n);
  if(n==1||n>=16&&n<=30&&(n-16)%3==0||n>=46&&n<=50||n>=61&&n<=75)return 1;
  if(n>=76&&n<=95||n>=126&&n<=165)return 2;
  if(n==2||n==3||n>=96&&n<=100||n>=166&&n<=175)return 3;
  if(n>=11&&n<=13||n>=111&&n<=120||n>=211&&n<=300||n>=366&&n<=380)return 4;
  if(n>=421)return 5;
  if(n>=176&&n<=210||n>=396&&n<=405)return 6;
  if(n>=16&&n<=45||n>=321&&n<=335)return 7;
  if(n>=101&&n<=110||n>=301&&n<=320)return 8;
  if(n>=406&&n<=420)return 9;
  if(n>=4&&n<=10||n>=51&&n<=57||n>=121&&n<=125||n>=336&&n<=365)return 10;
  return 11;
 }
 void CollectRemaining(){
  Array.Clear(available,0,available.Length);Array.Clear(leftByType,0,leftByType.Length);
  remaining.Clear();
  for(int i=0;i<P.Total;i++){
   int n=P.Release?P.Active[i]:i+1,c=Category(n);
   available[c]++;available[0]++;
   if(P.Checks.Contains(n))continue;
   leftByType[c]++;leftByType[0]++;
   if(category==0||category==c)remaining.Add(n);
  }
 }
 void TrackerKeys(){
  if(Input.GetKeyDown(KeyCode.F4)){
   tracking=!tracking||open||fold;open=fold=big=false;
  }
  if(!tracking||open||fold)return;
  int step=Input.GetKeyDown(KeyCode.LeftBracket)?-1:Input.GetKeyDown(KeyCode.RightBracket)?1:0;
  if(step!=0){
   CollectRemaining();
   do{category=(category+Filters.Length+step)%Filters.Length;}while(category!=0&&leftByType[category]==0);
   page=0;
  }
  if(Input.GetKeyDown(KeyCode.PageUp))page=Math.Max(0,page-1);
  if(Input.GetKeyDown(KeyCode.PageDown))page++;
 }
 string RoomNeed(int i){
  int school=i<5?i:(i-5)/3;
  if(!P.License[school])return "Need "+ItemNames[1+school];
  if(i>=5&&!P.CanPlace(i-5))return "Need "+ItemNames[22+i-5];
  return i>=5&&P.DrawSpecialists?"Draw from "+Names[school]+" and build":"Build the classroom";
 }
 string CheckHint(int n){
  if(n>450)return P.LateHint(n);
  switch(Category(n)){
   case 1:
    if(n==1)return "Build a basic magic classroom";
    if(n<=30)return RoomNeed((n-16)/3);
    if(n<=50){
     if(!P.Individual)return "Build a specialist classroom";
     int start=3*(n-46);
     return string.Join(", ",Enumerable.Range(start,3).Where(i=>!P.HasRoom(i+5)).Select(i=>Progress.RoomNames[i]).ToArray());
    }
    return RoomNeed(n-56);
   case 2:{
    int i=n<126?n-76:(n-126)%20,rank=n<126?1:2+(n-126)/20;
    if(!P.HasRoom(i))return RoomNeed(i);
    if(!P.Release)return P.Plans[i]?"Upgrade the room":"Need upgrade plan";
    string status=P.Levels[i]+" upgrades, "+P.Ranks[i]+" plans";
    if(P.Ranks[i]<rank)return status+" / Need plan "+rank;
    return status+(i>=5&&P.DrawSpecialists?" / Draw from "+Names[(i-5)/3]:" / Upgrade room");
   }
   case 3:
    if(n<=3)return "Build "+(n==2?"a Dormitory":"a Refectory");
    return (n<=100?P.Utilities[n-96]:P.ExtraPermit[n-166])?"Unlocked / Build room":"Need "+ItemNames[n<=100?37+n-96:62+n-166];
   case 4:{
    if(n<111||n>=366)return P.Careers.Count+" distinct careers so far";
    string tip=Progress.Tips[n>=211?n-201:n-111];
    return tip==""?"Graduate into this career":"Magic / "+tip;
   }
   case 5:return "Best student level "+P.Best[(n-421)%15]+" / Train one student";
   case 6:
    if(n>=396)return "Have this many installed at once";
    if(P.ArtifactMilestones)return P.Installed.Count+"/"+(n-175)+" types   /   Any new type counts, even if removed later";
    return P.ArtifactLocks&&!P.Relic[n-176]?"Need "+ItemNames[72+n-176]:"Install in a compatible slot";
   case 7:{
    int i=n>=321?(n-321)%5:n>=41?n-41:n>=31?(n-31)/2:(n-16)/3;
    return P.License[i]?((int)P.Mana[i])+" earned / AP rewards excluded":"Need "+ItemNames[1+i];
   }
   case 8:{
    int i=n>=301?(n-301)%5:(n-101)/2;
    var school=AssemblyCSharp.Ecole.instance;
    float rep;
    return school!=null&&school.reputations!=null&&school.reputations.TryGetValue(Partners[i],out rep)?"Current reputation "+(int)rep:"Raise faction reputation";
   }
   case 9:return "Random event / Battles won "+P.Battles;
   case 10:return (n<=6||n>=51&&n<=53||n>=336&&n<=350)?P.Admitted+" admitted":P.Graduated+" graduated";
   default:return P.Rooms+" rooms built";
  }
 }
 void DrawRemaining(float x,float row,float w,int rows){
  CollectRemaining();
  int pages=Math.Max(1,(remaining.Count+rows-1)/rows);
  page=Math.Min(page,pages-1);
  x+=8;w-=16;
  WingLine(x,0,w,row,"F4 Close    "+P.Checks.Count+"/"+P.Total+" checks    "+leftByType[0]+" left",wingHead,bright);
  WingLine(x,row,w,row,"[  ]   "+Filters[category]+"    "+remaining.Count+" left of "+available[category],wingHead,gold);
  WingLine(x,2*row,w,row,"PgUp / PgDn    Page "+(page+1)+" of "+pages,wingText,dim);
  if(remaining.Count==0)WingLine(x,4*row,w,row,leftByType[0]==0?"All checks complete":"Category complete   /   ] Next",wingHead,green);
  for(int k=0;k<rows&&page*rows+k<remaining.Count;k++){
   int n=remaining[page*rows+k];float y=(3+k*2)*row;
   if(k%2==0)Paint(new Rect(x-6,y,w+12,2*row),new Color(.22f,.32f,.46f,.26f));
   WingLine(x,y,w,row,Label(n),wingHead,bright);
   string hint=CheckHint(n);
   WingLine(x+5,y+row,w-5,row,hint,wingText,hint.Contains("Need ")||Category(n)==9?gold:dim);
  }
  WingLine(x,(3+2*rows)*row,w,row,"F5 Careers    F6 Log    F7 Hide    "+Channel(),wingText,green);
 }
 Task<Dictionary<long,ScoutedItemInfo>> scout;
 float retry,saveDue,warnUntil;
 int lastWarn=-1;
 string saved="First autosave pending";


 void ResetDisplay(){ClearClient();lastWidth=lastHeight=-1;careerUntil=0;careerIndex=0;
  scout=null;retry=0;saveDue=Time.realtimeSinceStartup+60;saved="First autosave pending";
  scroll=Vector2.zero;lastWarn=-1;
 }
 void ResolveSent(){
  if(scout!=null){
   if(!scout.IsCompleted)return;
   var t=scout;scout=null;
   if(t.IsFaulted||t.IsCanceled){Logger.LogWarning("Cannot read sent items: "+t.Exception);retry=Time.realtimeSinceStartup+10;return;}
   foreach(var kv in t.Result){
    int id=(int)(kv.Key-Base);
    if(!P.Checks.Contains(id)||P.Outbox.ContainsKey(id))continue;
    try{
     var v=kv.Value;
     string dest=v.Player==null?"server":v.Player.Alias;
     string text=v.ItemDisplayName+" to "+dest;
     P.Outbox.Add(id,text);AddLine("SENT   "+text+"  /  "+Label(id),true);
     Note("Sent "+text+" / "+Label(id));
    }catch(Exception ex){Logger.LogWarning(ex.Message);}
   }
  }
  if(Time.realtimeSinceStartup<retry||P.Checks.Count==P.Outbox.Count)return;
  retry=Time.realtimeSinceStartup+1;
  var confirmed=session.Locations.AllLocationsChecked;
  var ids=P.Checks.Where(i=>!P.Outbox.ContainsKey(i)&&confirmed.Contains(Base+i)).Select(i=>Base+i).ToArray();
  if(ids.Length>0)scout=session.Locations.ScoutLocationsAsync(ids);
 }
 void AutoSave(){
  if(!Live||Time.realtimeSinceStartup<saveDue||SC_ScriptPrincipal.instance.getIsBuilding())return;
  saveDue=Time.realtimeSinceStartup+60;
  var name=DonneesPersistantes.nomEcole;
  if(string.IsNullOrWhiteSpace(name)||name=="."||name==".."||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0){saved="Save manually: missing school name";return;}
  try{
   var path=SavePath();
   if(File.Exists(path)){
    var previous=File.ReadAllText(path);
    if(previous.Contains(Marker)){
     string folder=Path.Combine(root,"APBackups");
     Directory.CreateDirectory(folder);
     File.Copy(path,Path.Combine(folder,name+".xml"),true);
    }
   }
   SC_ScriptPrincipal.instance.sauvegarder();
  }catch(Exception e){saved="Autosave failed - save manually";Logger.LogWarning(e);}
 }

 GUIStyle large,plain,small,bright,green,dim,gold;
 Rect window=new Rect(20,70,548,560);

 GUIStyle Style(int size,string hex,bool bold=false){
  Color color;ColorUtility.TryParseHtmlString("#"+hex,out color);
  var st=new GUIStyle(GUI.skin.label){fontSize=size,wordWrap=true,richText=false,fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
  st.normal.textColor=color;return st;
 }
 void Paint(Rect box,Color color){
  var old=GUI.color;GUI.color=color;GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=old;
 }
 static string Short(string s,int n){return s.Length<=n?s:s.Substring(0,n-3)+"...";}
 string Channel(){return P.Pool!=null?"LEGACY":Online?"ONLINE":"OFFLINE";}
 void OnGUI(){
  GUI.depth=-3000;
  if(large==null){
   large=Style(20,"FFE2A4",true);plain=Style(15,"F3F6FF");small=Style(13,"C0D3EA");bright=Style(14,"A9DCFF",true);
   green=Style(14,"7BE8BC",true);dim=Style(14,"B9BED0");gold=Style(14,"FFD080",true);
  }
  if(ready&&DonneesPersistantes.demarrageDeCampagne)return;
  if(P!=null&&!open){
   Client();if(!fold)CardOverlay();
  }else if(P==null&&!open){
   if(GUI.Button(new Rect(20,28,250,35),mode==""?"Archipelago   [F8]":mode+"  /  "+Names[start]+"   [F8]"))open=true;
   if(Time.realtimeSinceStartup<toast)GUI.Box(new Rect(20,66,445,36),message);
  }
  if(!open)return;
  window.height=Math.Min(620,Screen.height-36);window.width=Math.Min(560,Screen.width-20);
  Clamp(ref window);
  window=GUI.Window(895620,window,Draw,"");
 }
 void Clamp(ref Rect r){r.x=Mathf.Clamp(r.x,0,Math.Max(0,Screen.width-r.width));r.y=Mathf.Clamp(r.y,0,Math.Max(0,Screen.height-r.height));}
 static readonly string[] StarterNames={"Bestiary","Elemental Dojo","Assassins Arena","Chapel of Heroes","Workshop"};
 string GoalDetail(){
  if(P==null&&Online&&pendingRules!=null)return "Connected   /   "+Progress.Goals[pendingRules.Goal]+"   /   "+pendingRules.Total+" checks. Start Quick Play or load your matching save.";
  if(P==null)return "Connect to Archipelago, then start Quick Play. For a local server run Host-AP.cmd. Load a saved university to resume.";
  if(P.Balanced&&P.Goal==0)return "Grandmaster   /   All 5 basics + "+(P.ClassroomTarget-5)+" specialists and "+P.Target+" graduates. Reach 50 standing per ally and level 3 per discipline. "+P.Summary(false)+"   "+P.Summary(true);
  if(P.Release&&P.Goal==6)return "Reforge the University Crest   /   "+P.Objective()+"   /   "+P.Graduated+"/"+P.Target+" graduates. No building requirements.";
  if(P.Release)return Description(P.Goal,P.Size,P.Target);
  if(P.Campus)return "Build all 20 classrooms and all 5 utilities. Upgrade 15 different classrooms with their plans. Graduate 75 students.";
  if(!P.Expanded)return "Build all five basic classrooms and graduate 50 students.";
  if(P.Individual)return "Build all five basic classrooms and 10 different specialist classrooms. Graduate 75 students.";
  if(P.SpecialistMode)return "Build all five basics, build specialist rooms in three different schools and graduate 75 students.";
  return "Legacy run. Build all five basics, graduate 75 students and collect 3 seals.";
 }
 string ExtraGoal(){
  if(P.Release)return "    "+P.Objective();
  if(P.Campus)return "   "+P.AdvancedBuilt+"/15 specialists   "+P.FacilitiesBuilt+"/5 utilities   "+P.Upgrades+"/15 upgrades";
  if(P.Individual)return "   "+P.AdvancedBuilt+"/10 specialist rooms";
  return !P.Expanded?"":P.SpecialistMode?"   "+P.SpecialistCount+"/3 specialist schools":"   "+P.Seals+"/3 seals";
 }
 void Draw(int id){
  Paint(new Rect(0,0,window.width,window.height),new Color(.04f,.06f,.115f,.99f));
  GUI.Label(new Rect(17,8,400,35),"Archipelago session",large);
  if(GUI.Button(new Rect(window.width-104,8,92,29),"Close   F8"))open=false;
  GUILayout.BeginArea(new Rect(16,43,window.width-32,window.height-56));
  GUILayout.Label(GoalDetail(),plain);
  if(P!=null)GUILayout.Label(Channel()+"     "+P.License.Count(x=>x)+"/5 decks      "+P.Built.Count(x=>x)+"/5 built      "+P.Graduated+"/"+P.Target+" graduates      "+P.Checks.Count+"/"+P.Total+" checks"+ExtraGoal(),gold);
  GUILayout.Space(6);
  bool solo=P!=null&&P.Pool!=null;
  scroll=GUILayout.BeginScrollView(scroll);
   if(P!=null){
    GUILayout.Label(P.Key,bright);GUILayout.Label(saved+"   /   Autosave every minute",small);
    GUILayout.Label(P.Admitted+" admitted     "+P.Graduated+" graduates     "+P.Careers.Count+" careers     "+P.Rooms+" rooms",plain);
    if(solo)GUILayout.Label("Legacy local save. Only the original stored placements are used.",green);
   }
   if(!Online&&!connecting&&!solo){
    GUILayout.Label("Archipelago server",bright);host=GUILayout.TextField(host,160);
    GUILayout.Label("Slot name",small);slot=GUILayout.TextField(slot,40);
    GUILayout.Label("Password (optional)",small);password=GUILayout.PasswordField(password,'*',128);
    if(GUILayout.Button("Connect to Archipelago",GUILayout.Height(30))){Connect();}
   }
   if(retryAt>0&&GUILayout.Button("Stop reconnecting"))retryAt=0;
   if(Online&&GUILayout.Button("Disconnect")){Disconnect();if(P==null)mode="";}
   GUILayout.Label(P==null?"Each new campus needs an Archipelago seed and slot.":"F4 remaining checks. [ ] category. PgUp / PgDn page. F5 careers. F6 log. F7 hide.",small);
   if(P!=null&&GUILayout.Button("Save now",GUILayout.Height(30)))saveDue=0;
  GUILayout.EndScrollView();
  GUILayout.Label(message,small);
  GUILayout.EndArea();GUI.DragWindow(new Rect(0,0,window.width-108,37));
 }








}}

