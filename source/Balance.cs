using System;
using System.Linq;
using AssemblyCSharp;
using UnityEngine;
namespace UniversityAP {
public sealed partial class University {
 static readonly string[] GearIds={"BatonDeShaman","AilesDePapillon","BatonDeCristal","DiademeDePuissance",
  "BatonDeNecromant","AilesInfernales","AureoleSacree","SceptreDeLaLumiere","HibouxMecanique","LunettesDeProtections"};
 const string LockTag="[AP] ";
 static void CardLabel(SC_Carte __instance){
  if(!QuickLive||!Self.P.Balanced||__instance.estUnDeck||__instance.titre==null||__instance.carte==null)return;
  var model=__instance.carte.modeleCarte;
  if(model==null)return;
  var label=__instance.titre;
  string value=label.text;
  if(string.IsNullOrEmpty(value))return;
  bool marked=value.StartsWith(LockTag,StringComparison.Ordinal);
  bool locked=!Self.fold&&Self.CardHint(model.id).StartsWith("Locked",StringComparison.Ordinal);
  if(locked!=marked)label.text=locked?LockTag+value:value.Substring(LockTag.Length);
 }
 static bool GearAllowed(string id){
  if(!QuickLive||!Self.P.GearLocks)return true;
  int i=Array.IndexOf(GearIds,id);
  return i<0||Self.P.Equipment[i]||Locked(ItemNames[125+i]);
 }
 string TrainingReward(int code){
  if(code<=124){
   int i=code-121;
   P.Training[i]=Math.Min(3,P.Training[i]+1);
   return ItemNames[code]+"   ("+P.Training[i]+"/3)";
  }
  int k=code-125;
  P.Equipment[k]=true;
  return ItemNames[code]+" / Draw the equipment";
 }
 static void Teaching(ref float __result){
  if(QuickLive&&Self.P.Balanced)__result*=1+.05f*Self.P.Training[0];
 }
 // Both choices call the group starter again with the remaining applicants.
 static void BeginDecision(out bool __state){__state=ApplicantGroup.Enter();}
 static void EndDecision(bool __state){ApplicantGroup.Restore(__state);}
 static void Admissions(ref int __0){
  if(QuickLive&&Self.P.Balanced)__0=ApplicantGroup.Size(__0,Self.P.Training[1]);
 }
 sealed class Rates {internal Ecole school;internal float silver,gold;}
 static void CardQuality(out Rates __state){
  __state=null;
  if(!QuickLive||!Self.P.Balanced||Self.P.Training[2]==0||Ecole.instance==null)return;
  var e=Ecole.instance;
  __state=new Rates{school=e,silver=e.ratioBonusCarteArgent,gold=e.ratioBonusCarteOr};
  e.ratioBonusCarteArgent+=.04f*Self.P.Training[2];e.ratioBonusCarteOr+=.02f*Self.P.Training[2];
 }
 static void RestoreQuality(Rates __state){
  if(__state==null)return;
  __state.school.ratioBonusCarteArgent=__state.silver;__state.school.ratioBonusCarteOr=__state.gold;
 }
 static void Expedition(SC_DieuDonjon __instance,Etudiant __0){
  if(!QuickLive||!Self.P.Balanced||Self.P.Training[3]==0||__instance==null||__0==null)return;
  var team=__instance.etudiantsDonjon;
  if(team==null||team.Count==0)return;
  var student=team[team.Count-1];
  if(student==null||student.etudiant!=__0)return;
  int points=2*Self.P.Training[3];student.pointsDeVieMax+=points;student.pointsDeVie+=points;
 }
 int lastWidth=-1,lastHeight=-1;
 void ReportGrowth(){
  if(!P.Limits)return;
  int width=P.WidthRank,height=P.HeightRank;
  if(lastWidth>=0&&(lastWidth<width||lastHeight<height))
   AddLine("CAMPUS   Building limit expanded to "+BoundsText(),true);
  lastWidth=width;lastHeight=height;
 }
 string GrowthHint(){
  string detail="Campus "+BoundsText()+"   Width "+P.WidthRank+"/3   Height "+P.HeightRank+"/3";
  int stage=6;
  if(P.Wide>P.WidthRank)stage=Math.Min(stage,2*P.WidthRank);
  if(P.High>P.HeightRank)stage=Math.Min(stage,2*P.HeightRank+1);
  if(stage<6)detail+="   /   "+(stage%2==0?"Width":"Height")+" at "+P.NextStage(stage)+" checks or "+Progress.RoomFallback[stage]+" rooms";
  return detail;
 }
 int careerIndex;
 float careerUntil;
 string CareerHint(){
  for(int j=0;j<100;j++){
   int i=(careerIndex+j)%100;
   int n=i<10?111+i:201+i;
   if(!P.Enabled(n)||P.Checks.Contains(n))continue;
   careerIndex=i;
   string tip=Progress.Tips[i];
   return "F5   "+Label(n)+(tip==""?"   /   No specific magic minimum":"   /   "+tip);
  }
  return "No open named careers";
 }
}
}

