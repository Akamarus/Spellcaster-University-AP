using System;using System.Collections.Generic;using System.Linq;
namespace UniversityAP {
public sealed partial class Progress {
 public string Key;
 public bool Campus;
 public bool[] Utilities=new bool[5], Plans=new bool[20], Delivered=new bool[20], Improved=new bool[20];
 internal static readonly string[] Facilities={"Bibliotheque","Infirmerie","ConseillereOrientation","Psychologue","Concierge"};
 internal static readonly string[] FacilityNames={"Library","Infirmary","Career Counselor","Psychologist","Janitor"};
 internal static readonly string[] FactionNames={"Adventurers","Orcs","Inquisition","Peasants","King"};
 internal static readonly string[] Jobs={"Jardinier","Bibliothecaire","Druide","Garde","Paysan","Erudit","Artisan","Aventurier","Necromancien","Heros"};
 internal static readonly string[] JobNames={"Gardener","Librarian","Druid","Guard","Peasant","Scholar","Artisan","Adventurer","Necromancer","Hero"};
 internal static readonly int[] Cohorts={40,45,55,60,65};
 public int Upgrades=>Checks.Count(n=>n>=76&&n<=95);
 public int FacilitiesBuilt=>Checks.Count(n=>n>=96&&n<=100);
 public bool HasRoom(int i)=>i<5?Built[i]:Checks.Contains(56+i);
 public bool Pending(int i)=>Campus&&Plans[i]&&!Delivered[i]&&HasRoom(i);
 public bool Certified(int i)=>Campus&&Plans[i]&&Improved[i]&&HasRoom(i);
 public bool CanBuildUtility(int i)=>!Campus||Utilities[i];
 public void Reputation(int i,float value,Action<int> check){
  if(!Campus)return;
  LateReputation(i,value);
  if(Release)for(int j=0;j<4;j++)if(value>=RepLevels[j])check(301+j*5+i);
  if(value>=25)check(101+2*i);
  if(value>=50){if(Balanced)Friends[i]=true;check(102+2*i);}
 }
 internal int CareerLocation(string id){
  int i=Array.IndexOf(Jobs,id);
  if(Campus&&i>=0)return 111+i;
  int extra=Release?Array.IndexOf(JobsIds,id):-1;
  return extra>=0?211+extra:0;
 }
 public void Career(string id,Action<int> check){
  int location=CareerLocation(id);
  if(location!=0)check(location);
 }
 internal bool NeedsCareer(string id){
  int n=CareerLocation(id);
  return n!=0&&Enabled(n)&&!Checks.Contains(n);
 }
 public int Start,Applied,Admitted,Graduated,Rooms;
 public bool Starter;
 public bool[] License=new bool[5], Built=new bool[5];
 public double[] Mana=new double[5];
 public HashSet<int> Checks=new HashSet<int>();
 public HashSet<string> Careers=new HashSet<string>();
 public List<int> Local=new List<int>();
 public int[] Pool;
 public List<string> Activity=new List<string>();
 public List<string> Inbox=new List<string>();
 public List<int> Order=new List<int>();
 public Dictionary<int,string> Outbox=new Dictionary<int,string>();
 public bool Expanded;
 public int Seals; // Schema 2 only.
 public bool SpecialistMode;
 public bool Individual;
 public bool[] RoomLicense=new bool[15];
 internal static readonly string[] RoomNames={
  "Bestiary","Dolmen","Greenhouse","Elemental Dojo","Interdimensional Room",
  "Temporal Room","Assassins Arena","Demonology Room","Crypt","Chapel of Heroes",
  "Cloister of the Just","Chamber of Truth","Workshop","Potions Room","Runic Scriptorium"};
 public int AdvancedBuilt=>Enumerable.Range(0,15).Count(r=>CanPlace(r)&&Checks.Contains(61+r));
 public int BuiltIn(int school)=>Enumerable.Range(3*school,3).Count(r=>Checks.Contains(61+r));
 public bool CanPlace(int r)=>r>=0&&r<15&&License[r/3]&&(Individual?RoomLicense[r]:ReadyFor(r/3));
 public bool AcquireRoom(int r,Action<string> draw){
  if(!Individual||r<0||r>=15||RoomLicense[r])return false;
  if(!DrawSpecialists&&License[r/3])draw(Special[r/3][r%3]);
  RoomLicense[r]=true;
  return true;
 }
 public string RoomState(int r){
  if(Checks.Contains(61+r))return "Built";
  return !RoomLicense[r]?"Locked":License[r/3]?"Ready":"Held";
 }
 public bool[] Specialist=new bool[5];
 public int SpecialistCount=>Enumerable.Range(0,5).Count(i=>Checks.Contains(46+i)&&Specialist[i]&&License[i]);
 public bool ReadyFor(int i){return License[i]&&(!SpecialistMode||Specialist[i]);}
 public bool IsValidItem(int id){
  if(id==135)return Release&&Goal==6;
  if(Balanced&&id>=121&&id<=(GearLocks?134:124))return true;
  if(Release&&id>=62&&id<=120)return true;
  if(Campus&&id>=37&&id<=61)return true;
  if(Individual)return (id>=1&&id<=15)||(id>=22&&id<=36);
  return (id>=1&&id<=15)||(Expanded&&(SpecialistMode?id>=17&&id<=21:id==16));
 }
 public bool Acquire(int i,bool advanced,Action<string> draw,string basic){
  bool[] flags=advanced?Specialist:License;
  if((Individual&&advanced)||flags[i]||(advanced&&!SpecialistMode))return false;
  if(!advanced)draw(basic);
  if(Individual){
   if(!DrawSpecialists)for(int k=0;k<3;k++)if(RoomLicense[3*i+k])draw(Special[i][k]);
  }else if(SpecialistMode&&(advanced?License[i]:Specialist[i]))draw(Special[i][0]);
  flags[i]=true;
  return true;
 }
 public int Total=>Release?Active.Length:Campus?125:Individual?75:Expanded?60:30;
 public int Target=>Release?GradGoal:Expanded?75:50;
 public bool Won {get{if(Release)return FullGoal();return Graduated>=Target && (Campus?AdvancedBuilt>=15&&Upgrades>=15&&FacilitiesBuilt>=5:!Expanded||(Individual?AdvancedBuilt>=10:SpecialistMode?SpecialistCount>=3:Seals>=3)) && License.All(x=>x)&&Built.All(x=>x);}}
 internal static readonly string[][] Special={
 new[]{"Bestiaire","Dolmen","Serre"},new[]{"DojoDesElementalistes","SalleInterdimensionelle","Temporelle"},
 new[]{"AreneDesAssassins","SalleDemonologie","Crypte"},new[]{"ChapelleDesHeros","CloitreDesJustes","ChambreDeVerite"},
 new[]{"Atelier","Potions","ScriptoriumRunique"}};
}}
