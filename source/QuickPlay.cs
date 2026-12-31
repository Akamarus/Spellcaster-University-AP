using System;
using System.Collections.Generic;
using System.Linq;
using AssemblyCSharp;
using UnityEngine;
using static UniversityAP.Progress;
namespace UniversityAP {
public sealed partial class University {
 Progress pendingRules;
 bool newMode;
 static Progress Rules(int size,int goal,int grads,bool limits,bool locks,int[] ids){
  if(size<0||size>2||goal<0||goal>6||grads<1||grads>500||ids.Length==0||
     ids.Any(n=>n<1||n>600)||!ids.SequenceEqual(ids.Distinct().OrderBy(n=>n)))
   throw new Exception("Invalid Quick Play configuration.");
  return new Progress{DrawSpecialists=true,Release=true,Campus=true,Individual=true,Expanded=true,SpecialistMode=true,
   Size=size,Goal=goal,GradGoal=grads,Limits=limits,ArtifactLocks=locks,Active=ids};
 }
 static Progress NetworkRules(IDictionary<string,object> data){
  Func<string,int> val=k=>Convert.ToInt32(data[k]);
  int[] ids=data["active"].ToString().Split(',').Select(int.Parse).ToArray();
  if(ids.Length!=val("checks"))throw new Exception("Incorrect check list.");
  var rules=Rules(val("size"),val("goal"),val("graduates"),val("limits")==1,val("locks")==1,ids);
  rules.ExpandedPool=val("schema")==11;
  rules.ArtifactMilestones=val("schema")>=10;
  if(val("schema")==9||(rules.ArtifactMilestones&&rules.Goal==6)){
   rules.CrestRequired=val("crest_fragments_required");
   rules.CrestAvailable=val("crest_fragments_available");
   if(rules.Goal!=6||rules.CrestRequired<1||rules.CrestRequired>rules.CrestAvailable||
      rules.CrestAvailable>new[]{30,50,75}[rules.Size])
    throw new Exception("Invalid University Crest settings.");
  }else if(rules.Goal==6)throw new Exception("Crest Hunt requires schema 9 or later.");
  else if(val("schema")==8||(rules.ArtifactMilestones&&rules.Goal==0)){
   if(!data.ContainsKey("gm_classrooms"))throw new Exception("Missing Grandmaster classroom target.");
   rules.ClassroomTarget=val("gm_classrooms");
   if(rules.Goal!=0||rules.ClassroomTarget<5||rules.ClassroomTarget>20)
    throw new Exception("Invalid Grandmaster classroom target.");
  }
  if(val("schema")>=7){
   rules.Balanced=true;rules.GearLocks=val("gear")==1;
   var expected=rules.ExpandedPool?Progress.ExpandedSelection(rules.Size,rules.Enabled(111),rules.Enabled(176),rules.Enabled(101),rules.Enabled(406)):Progress.Selection(rules.Size,rules.Enabled(111),rules.Enabled(176),rules.Enabled(101),rules.Enabled(406));
   if(!ids.SequenceEqual(expected))throw new Exception("Check list does not match this Quick Play preset.");
   rules.Targets=data["gm"].ToString().Split(',').Select(int.Parse).ToArray();
   int[] max={60,75,15,5,20,35,15};
   if(rules.Targets.Length!=7||rules.Targets.Where((n,i)=>n<0||n>max[i]).Any())throw new Exception("Invalid Grandmaster settings.");
  }
  rules.DeathLink=val("death_link")==1;rules.PressureMode=val("pressure");
  if(rules.PressureMode<0||rules.PressureMode>2)throw new Exception("Invalid Forces of Evil setting.");
  return rules;
 }
 static string Description(int goal,int size,int grads){
  int n=20+10*size;
  return "Graduate "+grads+". "+new[]{"Build all 20 classrooms and 10 utilities. Earn "+n+" upgrade checks and "+n+" careers.",
   "Build all 20 classrooms and earn "+n+" upgrade checks.","Discover "+n+" different careers.",
   "Build all 20 classrooms and 15 utilities.","Reach 50 reputation with three factions.","Win five dungeon battles."}[goal];
 }
 static bool QuickLive=>Live&&Self.P.Release&&!DonneesPersistantes.demarrageDeCampagne;
 static bool Locked(string reason){
  if(Self.message!="Requires "+reason||Time.realtimeSinceStartup>=Self.warnUntil){
   Self.warnUntil=Time.realtimeSinceStartup+3;Self.Note("Requires "+reason);
  }
  return false;
 }
 static bool ArtifactOK(string id){
  if(!QuickLive||!Self.P.ArtifactLocks)return true;
  int r=Array.IndexOf(RelicsIds,id);
  return r<0||!Self.P.Enabled(176+r)||Self.P.Relic[r]||Locked(ItemNames[72+r]);
 }
 static bool ArtifactPlace(){
  if(!QuickLive||SC_ArtefactManager.instance==null)return true;
  var a=SC_ArtefactManager.instance.artefactAConstruire;return a==null||ArtifactOK(a.name);
 }
 static void Dungeon(SC_DieuDonjon __instance,bool __0){
  if(QuickLive&&__0)Self.P.WinFight((int)__instance.typeDuDonjonActuel,Self.Check);
 }
 static bool Fits(Cellule cell,SC_Salle room){
  if(!QuickLive||!Self.P.Limits||cell==null||room==null||Monde.instance==null)return true;
  int l=cell.x,r=l+Math.Max(1,room.tailleX),b=cell.y,t=b+Math.Max(1,room.tailleY);
  var all=Monde.instance.listeDesSalles;
  if(all==null)return true;
  foreach(var a in all){
   if(a==null||a.cellule==null||a.id=="Entree"||a.id=="EntreeDroite")continue;
   l=Math.Min(l,a.cellule.x);b=Math.Min(b,a.cellule.y);
   r=Math.Max(r,a.cellule.x+Math.Max(1,a.tailleX));t=Math.Max(t,a.cellule.y+Math.Max(1,a.tailleY));
  }
  return Self.P.SizeAllowed(r-l,t-b);
 }
 static bool ValidatePlacement(){
  if(!QuickLive||SC_GestionnaireSalles.instance==null)return true;
  var obj=SC_GestionnaireSalles.instance.batimentAConstruire;
  if(obj==null)return true;
  var room=obj.GetComponent<SC_Salle>();
  if(room==null)return true;
  return PermitRoom(room.id)&&(Fits(SC_ZoneDeConstruction.celluleAvecLeFantome,room)||Locked("a larger footprint. Current limit "+Self.BoundsText()));
 }
 static void Placement(Cellule __instance,SC_Salle __0,ref bool __result){
  if(__result&&QuickLive&&!Fits(__instance,__0))__result=false;
 }
 string BoundsText(){return (P.ColumnLimit>=999?"free":P.ColumnLimit.ToString())+" x "+(P.FloorLimit>=999?"free":P.FloorLimit.ToString());}
 static void FocusMana(RESSOURCES __0,ref float __1){
  if(!QuickLive||Self.giving||__1<=0)return;
  int school=Array.IndexOf(Resources,__0);
  if(school>=0&&Self.P.License[school]&&Self.P.Focus[school])__1*=1.25f;
 }
 string NewReward(int code){
  var e=Ecole.instance;
  if(code<=71){
   int i=code-62;Monde.instance.piocherUneCarte(UtilitiesIds[i]);P.ExtraPermit[i]=true;
   return ItemNames[code];
  }
  if(code<=106){
   int i=code-72;P.Relic[i]=true;
   return ItemNames[code]+" / "+(P.ArtifactLocks?"Draw the artifact":"Already allowed in this seed");
  }
  if(code<=108){
   if(code==107)P.Wide++;else P.High++;
   int stage=(code==107?P.Wide-1:P.High-1)*2+code-107;
   return ItemNames[code]+(stage<6&&!P.ReadyStage(stage)?" / held until "+P.NextStage(stage)+" checks":" / expanded")+"   /   "+BoundsText();
  }
  if(code<=113){P.Focus[code-109]=true;return ItemNames[code];}
  if(code<=115){
   bool tax=code==114;
   var resource=tax?RESSOURCES.OR:Resources[P.Start];
   float balance=0;e.ressources.TryGetValue(resource,out balance);
   int cost=Math.Min(tax?100:75,(int)Math.Max(0,balance*.15f));
   if(cost>0)e.modifier(resource,-cost,true);
   return ItemNames[code]+"   -"+cost+(tax?" gold":" "+Names[P.Start]+" mana");
  }
  int faction=code-116;
  e.modifierReputation(Partners[faction],5);
  return ItemNames[code];
 }
 void QuickTick(){
  var e=Ecole.instance;
  for(int i=0;i<20;i++){
   if(P.OwesCard(i)){
    Monde.instance.piocherUneCarte(ClassId(i));P.Given[i]++;
    AddLine("REWARD   "+ClassName(i)+" card   /   Upgrade "+P.Given[i],true);
   }
   P.Assess(i,Check);
  }
  int count=0,animals=0;
  if(e.nombreArtefactsParId!=null){
   foreach(var pair in e.nombreArtefactsParId){
    if(pair.Value<=0)continue;
    count+=pair.Value;
    if(P.ExpandedPool&&IsAnimal(pair.Key))animals+=pair.Value;
    P.RecordArtifact(pair.Key,Check);
   }
   P.CheckArtifactTotals(count,Check);
  }
  if(e.listeEleve!=null)foreach(var student in e.listeEleve){
   if(student==null||student.niveauMagie==null)continue;
   foreach(var pair in student.niveauMagie){
    int j=(int)pair.Key;if(j>=0&&j<15)P.Best[j]=Math.Max(P.Best[j],pair.Value);
   }
  }
  P.Milestones(Check);
  if(P.ExpandedPool&&P.Size>0){
   float gold=0,prestige=0;
   if(e.ressourcesCumulees!=null)e.ressourcesCumulees.TryGetValue(RESSOURCES.OR,out gold);
   if(e.ressources!=null)e.ressources.TryGetValue(RESSOURCES.PRESTIGE,out prestige);
   int enrolled=e.listeEleve==null?0:e.listeEleve.Count(x=>x!=null&&!x.diplome&&!x.estHorsJeu);
   P.LateTick(e.nombresDeCartesAchetes==null?0:e.nombresDeCartesAchetes.Values.Sum(),gold,prestige,enrolled,e.annee,count,animals,Check);
  }
  if(P.Balanced)ReportGrowth();
 }
 string Hint(){
  if(P.Won&&P.Checks.Count==P.Total)return "Goal complete   /   All checks done";
  if(P.Balanced&&Time.realtimeSinceStartup<careerUntil)return CareerHint();
  int k=(int)(Time.realtimeSinceStartup/7);
  if(P.Balanced&&P.Limits&&k%4==0)return GrowthHint();
  if(P.Balanced&&k%4==1)return CareerHint();
  if(k%4==0&&P.Limits)return "Building limit   "+BoundsText()+"    /    Room labels show upgrades earned / plans";
  int[] list=P.Active;
  int index=(k*37)%list.Length;
  for(int j=0;j<list.Length;j++){
   int n=list[(index+j)%list.Length];
   if(P.Checks.Contains(n))continue;
   string suffix="";
   if(n>=111&&n<=120||n>=211&&n<=300){
    string hint=Tips[n>=211?n-201:n-111];
    if(hint!="")suffix="   /   "+hint;
   }
   return "Open   "+Label(n)+suffix;
  }
  return "All checks complete";
 }
}
}
