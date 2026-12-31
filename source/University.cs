using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading;
using AssemblyCSharp;
using static UniversityAP.Progress;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Newtonsoft.Json;

namespace UniversityAP {
[BepInPlugin("dev.jackburke.spellcaster.ap","Spellcaster University AP","1.3.3")]
public sealed partial class University : BaseUnityPlugin {
 const long Base=89562000;
 const string Game="Spellcaster University";
 internal static University Self;
 internal Progress P;
 internal static readonly string[] Names={"Nature","Arcane","Shadow","Light","Alchemy"};
 internal static readonly string[] Basic={"SalleDeLaNature","SalleArcanes","SalleOmbre","SalleDeLaLumiere","SalleAlchimie"};
 static readonly ECOLES[] Schools={ECOLES.NATURE,ECOLES.ARCANE,ECOLES.OMBRE,ECOLES.LUMIERE,ECOLES.ALCHIMIE};
 static readonly RESSOURCES[] Resources={RESSOURCES.NATURE,RESSOURCES.ARCANE,RESSOURCES.OMBRE,RESSOURCES.LUMIERE,RESSOURCES.ALCHIMIE};
 static readonly string[] Infra={"Dortoir","Refectoire","SalleDesProfs"};
 internal bool ready,loading,giving,fault;
 internal string mode="",message="Connect to Archipelago before starting Quick Play.",key="";
 string root,optionalBattleSlot;
 internal int start;

 bool campus=true,expanded=true,specialistMode=true,individual=true;
 
 static bool Live {get{return Self!=null && Self.ready && !DonneesPersistantes.demarrageDeCampagne && !Self.loading && Self.P!=null && !Self.fault && SC_ScriptPrincipal.instance!=null && !SC_ScriptPrincipal.instance.chargementEnCours;}}
 void Awake(){
  Self=this;
  // Unity Mono lacks dynamic IL generation for the bundled Json.NET.
  var reflector=typeof(JsonConvert).Assembly.GetType("Newtonsoft.Json.Serialization.JsonTypeReflector");
  reflector?.GetField("_dynamicCodeGeneration",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)?.SetValue(null,false);
  root=Path.Combine(Paths.GameRootPath,"UniversityAP");
  Directory.CreateDirectory(Path.Combine(root,"Saves"));
  string slotFile=Path.Combine(root,"OptionalBattles.txt");
  if(File.Exists(slotFile))optionalBattleSlot=File.ReadAllText(slotFile).Trim();
  MetaData.finalPath=root;MetaData.pathFixed=true;
  var h=new Harmony("dev.jackburke.suap");
  Patch(h,typeof(MetaData),"setPath",nameof(PathGuard));
  Patch(h,typeof(SC_ScriptPrincipal),"initialisation",nameof(Begin),nameof(Ready));
  Patch(h,typeof(SC_ScriptPrincipal),"charger",nameof(Read),nameof(Loaded));
  Patch(h,typeof(SC_ScriptPrincipal),"sauvegarder",null,nameof(Write));
  Patch(h,typeof(SC_ScriptPrincipal),"retourAuMenuPrincipal",nameof(Leave));
  Patch(h,typeof(Ecole),"modifierLeMal",nameof(Evil));
  Patch(h,typeof(SC_Interface),"selectionDeck",nameof(Deck));
  Patch(h,typeof(SC_Carte),"jouer",nameof(Play));
  Patch(h,typeof(Cellule),"construireSalle",nameof(Build));
  Patch(h,typeof(Personnel),"getModificateurPedagogie",null,nameof(Teaching));
  Patch(h,typeof(Ecole),"demarrerLeRecrutementDesEleves",nameof(Admissions));
  Patch(h,typeof(SC_DieuDonjon),"installerUnEtudiant",null,nameof(Expedition));
  h.Patch(AccessTools.Method(typeof(SC_Interface),"ajouterUneCarteAuChoix"),
   prefix:new HarmonyMethod(typeof(University),nameof(CardQuality)),finalizer:new HarmonyMethod(typeof(University),nameof(RestoreQuality)));
  Patch(h,typeof(Etudiant),"declencherLaMort",null,nameof(LostStudent));
  Patch(h,typeof(SC_Carte),"Update",null,nameof(CardLabel));
  Patch(h,typeof(SC_Carte),"OnMouseOver",null,nameof(Hover));
  Patch(h,typeof(SC_DieuDonjon),"finirCombat",null,nameof(Dungeon));
  Patch(h,typeof(SC_SlotArtefact),"OnMouseDown",nameof(ArtifactPlace));
  Patch(h,typeof(SC_ZoneDeConstruction),"clickDeValidation",nameof(ValidatePlacement));
  Patch(h,typeof(Cellule),"peutAccueillirBatiment",null,nameof(Placement));
  Patch(h,typeof(SC_Salle),"augmenterNiveau",null,nameof(Upgraded));
  Patch(h,typeof(Cellule),"finaliserSalle",null,nameof(Built));
  foreach(string decision in new[]{"validerRecrutementEleve","invaliderRecrutementEleve"})
   h.Patch(AccessTools.Method(typeof(Ecole),decision),
    prefix:new HarmonyMethod(typeof(University),nameof(BeginDecision)),
    postfix:decision=="validerRecrutementEleve"?new HarmonyMethod(typeof(University),nameof(Admit)):null,
    finalizer:new HarmonyMethod(typeof(University),nameof(EndDecision)));
  Patch(h,typeof(Ecole),"ajouterAvenir",null,nameof(Grad));
  InstallAutoCareers(h);
  h.Patch(AccessTools.Method(typeof(Ecole),"modifier",new[]{typeof(RESSOURCES),typeof(float),typeof(bool)}),prefix:new HarmonyMethod(typeof(University),nameof(FocusMana)),postfix:new HarmonyMethod(typeof(University),nameof(Mana)));
  Logger.LogInfo("SUAP online. Dedicated saves: "+root);
 }
 static void Patch(Harmony h,Type t,string method,string before=null,string after=null){
  h.Patch(AccessTools.Method(t,method),before==null?null:new HarmonyMethod(typeof(University),before),after==null?null:new HarmonyMethod(typeof(University),after));
 }
 static bool PathGuard(){MetaData.finalPath=Self.root;MetaData.pathFixed=true;return false;}
 static void Leave(){careerStudent=null;careerOptions=null;if(Self.P!=null&&Self.P.Release){Self.pendingRules=null;Self.mode="";Self.Disconnect();}Self.retryAt=0;Self.ready=false;Self.P=null;Self.loading=false;Self.fault=false;Self.ResetDisplay();Self.announced=false;Self.goalSent=false;}
 static void Begin(SC_ScriptPrincipal __instance){if(!__instance.initialisationDone){Leave();Self.loading=true;}}
 static void Ready(){Self.loading=false;Self.ready=true;}
 static void Loaded(){Self.loading=false;}
 static string SavePath(){return Path.Combine(MetaData.finalPath,"Saves",DonneesPersistantes.nomEcole,"save.xml");}
 const string Marker="<!--SUAP1:";
 static void Read(){
  var u=Self;u.loading=true;u.P=null;
  try{
   var raw=File.ReadAllText(SavePath());
   int i=raw.LastIndexOf(Marker,StringComparison.Ordinal);
   if(i<0){u.mode="";u.pendingRules=null;u.newMode=false;u.Disconnect();return;}
   int from=i+Marker.Length;
   var json=Encoding.UTF8.GetString(Convert.FromBase64String(raw.Substring(from,raw.IndexOf("-->",from,StringComparison.Ordinal)-from)));
   u.P=JsonConvert.DeserializeObject<Progress>(json);
   if(u.P==null||string.IsNullOrEmpty(u.P.Key))throw new Exception("Invalid AP state");
   u.P.ApplyLocalGoal(u.optionalBattleSlot);
   if(u.P.Pool!=null){u.Disconnect();u.mode="Legacy";u.key=u.P.Key;u.start=u.P.Start;}
   else if(u.key!=u.P.Key||(u.pendingRules!=null&&!u.pendingRules.SameObjective(u.P))){u.mode="";u.key="";u.Disconnect();u.open=true;}
   u.newMode=u.P.Release;u.pendingRules=null;u.campus=u.P.Campus;u.individual=u.P.Individual;u.expanded=u.P.Expanded;u.specialistMode=u.P.SpecialistMode;u.announced=u.P.Won;u.RestoreClient();u.saveDue=Time.realtimeSinceStartup+60;u.saved="Loaded from disk";
   u.Note("Restored "+u.P.Checks.Count+" checks - "+u.P.Key);
  }catch(Exception e){u.Error(e);}
 }
 static void Write(){
  var u=Self;
  if(u.P==null||u.loading||u.fault||DonneesPersistantes.demarrageDeCampagne)return;
  try{
   var path=SavePath();
   string json=JsonConvert.SerializeObject(u.P);
   File.AppendAllText(path,"\n"+Marker+Convert.ToBase64String(Encoding.UTF8.GetBytes(json))+"-->",new UTF8Encoding(false));
   u.saved="Saved "+DateTime.Now.ToString("h:mm:ss tt");u.saveDue=Time.realtimeSinceStartup+60;
  }catch(Exception e){u.Error(e);}
 }
 void Error(Exception e){fault=true;open=true;message="AP stopped. Reload a backup. "+e.Message;Logger.LogError(e);}
 void Note(string s){message=s;Logger.LogInfo(s);toast=Time.realtimeSinceStartup+6;}
 static int Index(string id){
  int i=Array.IndexOf(Basic,id);if(i>=0)return i;
  for(int j=0;j<5;j++)if(Array.IndexOf(Special[j],id)>=0)return j;
  return -1;
 }
 static bool Permit(int i){
  if(!Live||i<0||Self.P.License[i])return true;
  if(Self.lastWarn!=i||Time.realtimeSinceStartup>=Self.warnUntil){Self.lastWarn=i;Self.warnUntil=Time.realtimeSinceStartup+4;Self.Note("Requires "+ItemNames[1+i]+".");}return false;
 }
  static bool PermitRoom(string id){
  if(QuickLive){
   int u=Array.IndexOf(UtilitiesIds,id);
   if(u>=0&&!Self.P.ExtraPermit[u])return Locked(ItemNames[62+u]);
  }
  int facility=Array.IndexOf(Facilities,id);
  if(Live&&facility>=0&&!Self.P.CanBuildUtility(facility)){
   if(Self.lastWarn!=60+facility||Time.realtimeSinceStartup>=Self.warnUntil){
    Self.lastWarn=60+facility;Self.warnUntil=Time.realtimeSinceStartup+4;
    Self.Note("Requires "+ItemNames[37+facility]+".");
   }
   return false;
  }
  int i=Index(id);
  if(!Permit(i))return false;
  if(!Live||i<0||id==Basic[i])return true;
  int room=3*i+Array.IndexOf(Special[i],id);
  if(Self.P.CanPlace(room))return true;
  if(Self.P.Individual){
   if(Self.lastWarn!=30+room||Time.realtimeSinceStartup>=Self.warnUntil){
    Self.lastWarn=30+room;Self.warnUntil=Time.realtimeSinceStartup+4;
    Self.Note("Requires "+ItemNames[22+room]+".");
   }
   return false;
  }
  if(Self.lastWarn!=10+i||Time.realtimeSinceStartup>=Self.warnUntil){
   Self.lastWarn=10+i;Self.warnUntil=Time.realtimeSinceStartup+4;
   Self.Note("Requires "+Names[i]+" Specialist License.");
  }
  return false;
 }
 static bool Deck(ECOLES __0){return Permit(Array.IndexOf(Schools,__0));}
 static bool Play(SC_Carte __instance){
  if(!Live||__instance.carte==null||__instance.carte.modeleCarte==null)return true;
  var c=__instance.carte.modeleCarte;
  if(c.typeCarte==TYPE_CARTE.EQUIPEMENT&&!GearAllowed(c.id))return false;
  if(c.typeCarte==TYPE_CARTE.ARTEFACT)return ArtifactOK(c.id);
  return c.typeCarte!=TYPE_CARTE.SALLE||PermitRoom(c.id);
 }
 static bool Build(GameObject __0){
  if(!Live||__0==null)return true;
  var room=__0.GetComponent<SC_Salle>();return room==null||PermitRoom(room.id);
 }
 static bool Evil(ref float __0){
  if(!Live||__0<=0)return true;
  if(!Self.P.Release||Self.P.PressureMode==0)return false;
  if(Self.P.PressureMode==1)__0*=.5f;
  return true;
 }
 static void Built(SC_Salle __0){
  if(!Live||__0==null||__0.id=="Entree"||__0.id=="EntreeDroite")return;
  var p=Self.P;p.Rooms++;
  if(p.Release){
   int u=Array.IndexOf(UtilitiesIds,__0.id);
   if(u>=0&&p.ExtraPermit[u])Self.Check(166+u);
  }
  int facility=Array.IndexOf(Facilities,__0.id);
  if(p.Campus&&facility>=0&&p.Utilities[facility])Self.Check(96+facility);
  int i=Array.IndexOf(Basic,__0.id);
  if(i>=0&&p.License[i]){p.Built[i]=true;Self.Check(1);Self.Check(16+i*3);}
  if(__0.id=="Dortoir")Self.Check(2);
  if(__0.id=="Refectoire")Self.Check(3);
  Self.Steps(p.Rooms,14,10,20);
  if(p.Expanded){
   Self.Steps(p.Rooms,58,5,15,25);
   int j=Index(__0.id);
   if(i<0&&j>=0){
    int room=3*j+Array.IndexOf(Special[j],__0.id);
    if(!p.CanPlace(room))return;
    if(p.Individual)Self.Check(61+room);
    if(!p.Individual||p.BuiltIn(j)==3)Self.Check(46+j);
   }
  }
 }
 static readonly FACTIONS[] Partners={FACTIONS.AVENTURIER,FACTIONS.ORC,FACTIONS.INQUISITEUR,FACTIONS.PAYSAN,FACTIONS.ROI};
 static string ClassName(int i){return i<5?Names[i]+" Room":RoomNames[i-5];}
 static string ClassId(int i){return i<5?Basic[i]:Special[(i-5)/3][(i-5)%3];}
 static void Upgraded(SC_Salle __instance,int __0){
  // The loader also calls augmenterNiveau to reconstruct saved rooms.
  if(!Live||!Self.P.Campus||__instance==null||__0<=0)return;
  for(int i=0;i<20;i++)if(__instance.id==ClassId(i)&&Self.P.HasRoom(i)){
   if(Self.P.Release)Self.P.Levels[i]=Math.Min(3,Self.P.Levels[i]+__0);
   Self.P.Improved[i]=true;break;
  }
 }
 float nextCampusPoll;
 void CampusTick(){
  if(!P.Campus||Time.realtimeSinceStartup<nextCampusPoll)return;
  nextCampusPoll=Time.realtimeSinceStartup+.4f;
  var reps=Ecole.instance.reputations;
  if(reps!=null)for(int i=0;i<5;i++){
   float score;if(reps.TryGetValue(Partners[i],out score))P.Reputation(i,score,Check);
  }
  if(SC_ScriptPrincipal.instance.getIsBuilding())return;
  if(P.Release){QuickTick();return;}
  for(int i=0;i<20;i++){
   if(P.Pending(i)){
    Monde.instance.piocherUneCarte(ClassId(i));
    P.Delivered[i]=true;
    AddLine("REWARD   "+ClassName(i)+" card   /   Upgrade your existing room",true);
   }
   if(P.Certified(i))Check(76+i);
  }
 }
 static void Admit(){if(!Live)return;Self.Steps(++Self.P.Admitted,4,10,25,50);if(Self.P.Expanded)Self.Steps(Self.P.Admitted,51,15,35,75);}
 static void Grad(Avenir __0){
  if(!Live)return;
  var p=Self.P;Self.Steps(++p.Graduated,7,1,10,25,50);
  if(p.Expanded)Self.Steps(p.Graduated,54,5,15,35,75);
  if(p.Campus){Self.Steps(p.Graduated,121,Cohorts);if(__0!=null)p.Career(__0.id,Self.Check);}
  if(__0!=null&&p.Careers.Add(__0.id))Self.Steps(p.Careers.Count,11,3,5,10);
 }
 static void Mana(RESSOURCES __0,float __1){
  if(!Live||Self.giving||__1<=0)return;
  int i=Array.IndexOf(Resources,__0);if(i<0||!Self.P.License[i])return;
  double amount=Self.P.Mana[i]+=__1;
  if(amount>=250)Self.Check(17+3*i);
  if(amount>=1000)Self.Check(18+3*i);
  if(Self.P.Expanded){if(amount>=100)Self.Check(31+i*2);if(amount>=500)Self.Check(32+i*2);if(amount>=1500)Self.Check(41+i);}
 }
 void Steps(int n,int first,params int[] goals){for(int j=0;j<goals.Length;j++)if(n>=goals[j])Check(first+j);}
 string Label(int id){
  if(id>=46 && id<=50 && P!=null && !P.Individual)return "Build a "+Names[id-46]+" specialist classroom";
  if(id>=176&&id<=210&&P!=null&&!P.ArtifactMilestones)return "Install "+Progress.RelicsNames[id-176];
  return CheckNames[id-1];
 }
 void Check(int id){
  if(!P.Enabled(id)||!P.Checks.Add(id))return;
  P.Order.Add(id);AddLine("CHECK   "+Label(id)+"   ("+P.Checks.Count+"/"+P.Total+")",true);
  if(P.Pool!=null)P.Local.Add(P.Pool[id-1]);
  Note("Check "+P.Checks.Count+"/"+P.Total+" - "+Label(id));
 }
 void Grant(int code,string source="Starting inventory"){
  var e=Ecole.instance; string desc;
  giving=true;
  try{
   if(!P.IsValidItem(code))throw new Exception("Unknown reward for this save.");
   if(code==135){
    P.ReceiveFragment(amount=>e.modifier(RESSOURCES.OR,amount,true));
    desc=ItemNames[code]+" (+50 gold) "+P.CrestFragments+"/"+P.CrestRequired;
   }else if(code>=121)desc=TrainingReward(code);
   else if(code>=62)desc=NewReward(code);
   else if(code>=42&&P.Release){
    int i=code-42;
    if(P.Ranks[i]>=3)return;
    P.Ranks[i]++;P.Plans[i]=true;
    desc=ItemNames[code]+" "+P.Ranks[i]+"/3"+(P.DrawSpecialists&&i>=5?(P.Levels[i]>=P.Ranks[i]?" (already upgraded)":" / draw from "+Names[(i-5)/3]):P.HasRoom(i)?"":" (held)");
   }else if(code>=42){
    int i=code-42;
    if(P.Plans[i])return;
    P.Plans[i]=true;desc=ClassName(i)+" Upgrade"+(P.HasRoom(i)?"":" (card after construction)");
   }else if(code>=37){
    int i=code-37;
    if(P.Utilities[i])return;
    Monde.instance.piocherUneCarte(Facilities[i]);
    P.Utilities[i]=true;desc=ItemNames[code];
   }else if(code>=22){
    int r=code-22;
    if(!P.AcquireRoom(r,k=>Monde.instance.piocherUneCarte(k)))return;
    desc=ItemNames[code]+(P.License[r/3]?(P.DrawSpecialists?" / draw from "+Names[r/3]:" + card"):" (waiting for "+Names[r/3]+" deck)");
   }else if(code>=17){
    int j=code-17;
    if(!P.Acquire(j,true,k=>Monde.instance.piocherUneCarte(k),Basic[j]))return;
    desc=Names[j]+" Specialist License"+(P.License[j]?" + "+StarterNames[j]:" (waiting for "+Names[j]+" License)");
   }
   else if(code==16 && P.Expanded){P.Seals++;desc="University Seal ("+P.Seals+" collected, 3 required)";}
   else if(code>=1&&code<=5){
    int j=code-1;if(!P.Acquire(j,false,k=>Monde.instance.piocherUneCarte(k),Basic[j]))return;
    desc=ItemNames[code]+(P.SpecialistMode&&P.Specialist[j]?" + "+StarterNames[j]:"");
    if(P.Individual)for(int k=3*j;k<3*j+3;k++)if(P.RoomLicense[k])desc+=(P.DrawSpecialists?" / unlocked: ":" + ")+RoomNames[k];
   }else if(code>=11&&code<=15){e.modifier(Resources[code-11],100,true);desc=ItemNames[code];}
   else{
    desc=code==8&&!P.Release?"Utility Room Card":ItemNames[code];
    if(code==6||code==10)e.modifier(RESSOURCES.OR,code==6?500:100,true);
    if(code==7){var available=Enumerable.Range(0,5).Where(j=>P.License[j]).ToArray();int room=available[P.Applied%available.Length];Monde.instance.piocherUneCarte(Basic[room]);desc+=" ("+Names[room]+" room)";}
    if(code==8){Monde.instance.piocherUneCarte(Infra[P.Applied%(P.Release?2:3)]);desc+=" ("+new[]{"Dormitory","Refectory","Teachers lounge"}[P.Applied%(P.Release?2:3)]+")";}
    if(code==9)for(int j=0;j<5;j++)if(P.License[j])e.modifier(Resources[j],200,true);
   }
   P.Inbox.Add(desc+"  /  "+source);ItemLine(P.Inbox.Last());Note("Received "+desc+"  /  "+source);
  }finally{giving=false;}
 }

 ArchipelagoSession session;
 volatile bool connecting;
 volatile Action result;
 internal string host="127.0.0.1:38281",slot="YourSlot",password="";
 internal bool Online {get{return session!=null&&session.Socket.Connected;}}
 float nextSend,toast;
 bool goalSent,announced,open=true;
 Vector2 scroll;

 void Disconnect(){
  manualGoal.Reset();
  scout=null;
  retryAt=0;links=null;Interlocked.Exchange(ref incomingDeaths,0);
  var old=session;session=null;ShutdownSocket(old);
  goalSent=false;
 }
 internal void Connect(bool automatic=false){
  if(connecting||Online||(P!=null&&P.Pool!=null))return;
  Disconnect();connecting=true;if(!automatic)retryStep=0;
  string url=host.Trim(),player=slot.Trim(),pass=password;string endpoint=url;
  message="Connecting to "+url;
  ThreadPool.QueueUserWorkItem(_=>{
   ArchipelagoSession s=null;
   try{
    Uri uri=ServerAddress.Parse(url);
    s=ArchipelagoSessionFactory.CreateSession(uri);Listen(s);
    s.Socket.ErrorReceived+=(ex,txt)=>Logger.LogWarning(txt+" "+ex);var login=s.TryConnectAndLogin(Game,player,ItemsHandlingFlags.AllItems,new Version(0,6,8),password:pass.Length==0?null:pass);
    if(!login.Successful)throw new Exception(string.Join(" ",((LoginFailure)login).Errors));
    var ok=(LoginSuccessful)login;
    int schema=Convert.ToInt32(ok.SlotData["schema"]);
    if(schema<1||schema>11)throw new Exception("Update the APWorld or mod.");
    var rules=schema>=6?NetworkRules(ok.SlotData):null;
    int first=Convert.ToInt32(ok.SlotData["starting_school"]);
    if(first<0||first>4)throw new Exception("Invalid starting school.");
    string id=s.RoomState.Seed+" / "+ok.Team+" / "+ok.Slot;
    result=()=>{
     connecting=false;
     if(P!=null&&(P.Key!=id||P.Expanded!=(schema>=2)||P.SpecialistMode!=(schema>=3)||P.Individual!=(schema>=4)||P.Campus!=(schema>=5)||P.Release!=(schema>=6)||(schema>=6&&(!P.Active.SequenceEqual(rules.Active)||!P.SameObjective(rules)||P.Limits!=rules.Limits||P.ArtifactLocks!=rules.ArtifactLocks||P.DeathLink!=rules.DeathLink||P.PressureMode!=rules.PressureMode||P.Size!=rules.Size||P.Balanced!=rules.Balanced||P.GearLocks!=rules.GearLocks||!P.Targets.SequenceEqual(rules.Targets))))){ShutdownSocket(s);Note("Wrong AP seed or slot for this save.");return;}
     lastHost=endpoint;lastSlot=player;lastPass=pass;retryStep=0;
     pendingRules=rules;newMode=rules!=null;campus=schema>=5;individual=schema>=4;expanded=schema>=2;specialistMode=schema>=3;session=s;mode="AP";start=first;key=id;nextSend=0;
     Note("Connected - "+player+" - "+Names[first]);open=false;
    };
   }catch(Exception ex){
    ShutdownSocket(s);
    string err=ex.GetBaseException().Message;
    result=()=>{connecting=false;if(automatic)ScheduleRetry();else open=true;Note("Connection failed: "+err);};
   }
  });
 }
 void Sync(){
  if(!Online||mode!="AP"||P.Key!=key)return;
  var items=session.Items.AllItemsReceived;
  if(P.Applied<items.Count){
   int code=checked((int)(items[P.Applied].ItemId-Base));
   if(!P.IsValidItem(code))throw new Exception("Unknown item ID. Check APWorld version.");
   var it=items[P.Applied];
   string source="Server";
   try{source="From "+(it.Player==null?"server":it.Player.Alias)+" at "+it.LocationDisplayName;}catch{}
   Grant(code,source);P.Applied++;
  }
  ResolveSent();
  if(Time.realtimeSinceStartup<nextSend)return;
  nextSend=Time.realtimeSinceStartup+1.5f;
  var sent=new HashSet<long>(session.Locations.AllLocationsChecked);
  var pending=P.Checks.Select(n=>Base+n).Where(id=>!sent.Contains(id)).ToArray();
  if(pending.Length>0)session.Locations.CompleteLocationChecksAsync(pending);
  if(P.Won&&!goalSent){session.SetGoalAchieved();goalSent=true;Note("Goal sent to Archipelago");}
 }
 void Update(){
  Pump();
  if(P!=null&&!DonneesPersistantes.demarrageDeCampagne)TrackerKeys();
  if(P!=null&&P.Balanced&&Input.GetKeyDown(KeyCode.F5)){
   tracking=false;big=false;fold=false;
   if(careerUntil>Time.realtimeSinceStartup)careerIndex=(careerIndex+1)%100;
   careerUntil=Time.realtimeSinceStartup+12;
  }
  if(P!=null&&Input.GetKeyDown(KeyCode.F6)){tracking=false;open=false;ToggleClient();}
  if(Input.GetKeyDown(KeyCode.F8)){open=!open;scroll=Vector2.zero;}
  if(Input.GetKeyDown(KeyCode.F7))FoldPanel();
  if(result!=null){var a=result;result=null;a();}
  NetworkTick();
  if(DonneesPersistantes.demarrageDeCampagne)return;
  if(fault||loading||!ready||SC_ScriptPrincipal.instance==null||!SC_ScriptPrincipal.instance.initialisationDone||
    SC_ScriptPrincipal.instance.chargementEnCours||Ecole.instance==null||SC_MainDeCartes.instance==null||SC_Interface.instance==null||Monde.instance==null)return;
  try{
   if(P==null){
    if(mode!="AP"||!Online)return;
    if(newMode){
     if(pendingRules==null)return;
     P=pendingRules;pendingRules=null;P.Key=key;P.Start=start;
    }else P=new Progress{Campus=campus,Individual=individual,Key=key,Start=start,Expanded=expanded,SpecialistMode=specialistMode};
    P.ApplyLocalGoal(optionalBattleSlot);
    announced=false;
   }
   if(!P.Starter){
    Grant(P.Start+1);
    Monde.instance.piocherUneCarte("Dortoir");
    Monde.instance.piocherUneCarte("Refectoire");
    P.Starter=true; P.Inbox.Add("Dormitory + Refectory  /  Starting inventory");ItemLine(P.Inbox.Last());
    Note("Starter pack - "+Names[P.Start]+", Dormitory, Refectory");

    saveDue=Time.realtimeSinceStartup+15;
   }
   if(P.Pool!=null){
    if(P.Applied<P.Local.Count){Grant(P.Local[P.Applied],P.Applied<P.Order.Count?"Reward for "+Label(P.Order[P.Applied]):"Solo reward");P.Applied++;}
   }else {
    if(Online&&P.Key==key)Link(session);
    try{Sync();}catch(Exception){if(Online)throw;NetworkTick();}
    if(P.Release)ReceiveLoss();
   }

   CampusTick();
   if(P.Won&&!announced){announced=true;string win=(P.Release?Goals[P.Goal]:"Academic Mastery")+" achieved!";AddLine("GOAL   "+win);Note(win);saveDue=0;}
   AutoSave();
  }catch(Exception ex){Error(ex);}
 }
 void OnDestroy(){Logger.LogInfo("Plugin unloading");Disconnect();}

}
}
