using System;
using System.Linq;
using System.Threading;
using AssemblyCSharp;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using UnityEngine;using static UniversityAP.Progress;

namespace UniversityAP {
public sealed partial class University {
 DeathLinkService links;
 int incomingDeaths;
 bool remoteDeath;
 float retryAt,deathAfter;
 int retryStep;
 string lastHost,lastSlot,lastPass;

 void ScheduleRetry(){
  if(P==null||P.Pool!=null||lastHost==null||P.Key!=key)return;
  int seconds=Math.Min(60,5<<Math.Min(4,retryStep++));
  retryAt=Time.realtimeSinceStartup+seconds;
  AddLine("SERVER   Offline. Retrying in "+seconds+"s. Checks queued.");
 }
 void NetworkTick(){
  if(session!=null&&!Online){
   Disconnect();Note("Disconnected - checks queued.");ScheduleRetry();
  }
  if(retryAt>0&&Time.realtimeSinceStartup>=retryAt&&!connecting&&!Online&&P!=null&&P.Pool==null&&!open){
   retryAt=0;
   if(host.Trim()==lastHost&&slot.Trim()==lastSlot&&password==lastPass)Connect(true);
  }
 }
 void Link(ArchipelagoSession owner){
  if(links!=null||!Online||P==null||!P.Release||!P.DeathLink||P.Pool!=null||P.Key!=key)return;
  links=owner.CreateDeathLinkService();
  links.OnDeathLinkReceived+=death=>{
   if(owner==session&&death.Source!=lastSlot)Interlocked.Increment(ref incomingDeaths);
  };
  links.EnableDeathLink();
 }
 static void LostStudent(){
  if(!QuickLive||Self.links==null||Self.remoteDeath||!Self.Online||!Self.P.DeathLink)return;
  try{
   Self.links.SendDeathLink(new DeathLink(Self.lastSlot,"A student at "+Self.lastSlot+" died."));
   Self.AddLine("DEATHLINK   Student lost. Sent to linked players.");
  }catch(Exception ex){Self.Logger.LogWarning(ex.Message);}
 }
 void ReceiveLoss(){
  if(!P.DeathLink||links==null||incomingDeaths<=0||Time.realtimeSinceStartup<deathAfter)return;
  var school=Ecole.instance;
  if(school.listeEleve==null||SC_ScriptPrincipal.instance.getIsBuilding())return;
  var student=school.listeEleve.FirstOrDefault(a=>a!=null&&!a.diplome&&!a.estHorsJeu&&a.scriptPersonnage!=null);
  if(student==null)return;
  Interlocked.Decrement(ref incomingDeaths);
  deathAfter=Time.realtimeSinceStartup+2;
  remoteDeath=true;
  try{
   student.changeBesoin(BESOIN.HEALTH,-100000f);
   AddLine("DEATHLINK   A linked player died. One student was affected.");
  }finally{remoteDeath=false;}
 }
 static void ShutdownSocket(ArchipelagoSession owner){
  if(owner==null)return;
  try{
   var task=owner.Socket.DisconnectAsync();
   task.ContinueWith(t=>{var ignored=t.Exception;},System.Threading.Tasks.TaskContinuationOptions.OnlyOnFaulted);
  }catch(Exception ex){if(Self!=null)Self.Logger.LogWarning(ex.Message);}
 }
 string cardReason="";
 float hintUntil;
 static void Hover(SC_Carte __instance){
  if(!QuickLive||__instance==null||__instance.carte==null||__instance.carte.modeleCarte==null)return;
  var card=__instance.carte.modeleCarte;
  if(card.typeCarte!=TYPE_CARTE.SALLE&&card.typeCarte!=TYPE_CARTE.ARTEFACT&&card.typeCarte!=TYPE_CARTE.EQUIPEMENT)return;
  Self.cardReason=Self.CardHint(card.id);Self.hintUntil=Time.realtimeSinceStartup+.15f;
 }
 string CardHint(string id){
  int g=Array.IndexOf(GearIds,id);if(g>=0&&P.GearLocks&&!P.Equipment[g])return "Locked   /   Find "+ItemNames[125+g];
  int i=Index(id);
  if(i>=0){
   if(!P.License[i])return "Locked   /   Find "+ItemNames[1+i];
   int r=Basic[i]==id?i:5+3*i+Array.IndexOf(Special[i],id);
   if(r>=5&&!P.RoomLicense[r-5])return "Locked   /   Find "+ItemNames[22+r-5];
   return ClassName(r)+"   /   "+(P.HasRoom(r)?Math.Min(P.Levels[r],P.Ranks[r])+" upgrades credited, "+P.Ranks[r]+" plans":"Ready to build");
  }
  i=Array.IndexOf(Facilities,id);
  if(i>=0&&!P.Utilities[i])return "Locked   /   Find "+ItemNames[37+i];
  i=Array.IndexOf(UtilitiesIds,id);
  if(i>=0&&!P.ExtraPermit[i])return "Locked   /   Find "+ItemNames[62+i];
  i=Array.IndexOf(RelicsIds,id);
  if(i>=0&&P.ArtifactLocks&&P.Enabled(176+i)&&!P.Relic[i])return "Locked   /   Find "+ItemNames[72+i];
  return "";
 }
 void CardOverlay(){
  if(!P.Release||hintUntil<=Time.realtimeSinceStartup||cardReason==""||Event.current.type!=EventType.Repaint)return;
  var pt=Event.current.mousePosition;
  var tone=cardReason.StartsWith("Locked")?gold:green;
  float width=Math.Min(Screen.width-16,tone.CalcSize(new GUIContent(cardReason)).x+18);
  var box=new Rect(Mathf.Clamp(pt.x-width/2,8,Screen.width-width-8),Math.Max(4,pt.y-48),width,30);
  Paint(box,new Color(.03f,.05f,.09f,.97f));box.x+=7;GUI.Label(box,cardReason,tone);
 }
}
}

