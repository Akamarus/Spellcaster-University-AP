using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using UniversityAP;
using Newtonsoft.Json;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
class ReleaseRules {
 static void Expect(bool ok,string why){if(!ok)throw new Exception(why);}
 static Progress Fresh(int size)=>new Progress{DrawSpecialists=true,Release=true,Campus=true,Individual=true,Expanded=true,SpecialistMode=true,
  Size=size,GradGoal=new[]{75,100,150}[size],Active=Progress.Selection(size),Limits=true};
 static void DrawTests(){
  for(int r=0;r<15;r++)for(int order=0;order<2;order++){
   var p=Fresh(1);int school=r/3;var cards=new List<string>();
   if(order==0)p.AcquireRoom(r,cards.Add);else p.Acquire(school,false,cards.Add,"basic");
   Expect(!p.CanPlace(r),"both licenses required");
   p=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(p));
   if(order==1)p.AcquireRoom(r,cards.Add);else p.Acquire(school,false,cards.Add,"basic");
   Expect(!p.AcquireRoom(r,cards.Add)&&!p.Acquire(school,false,cards.Add,"basic"),"duplicate");
   Expect(p.CanPlace(r)&&cards.SequenceEqual(new[]{"basic"}),"license grants");
   p.Built[school]=true;p.Ranks[school]=1;
   Expect(p.OwesCard(school),"basic upgrade");
   p.Checks.Add(61+r);int i=r+5;p.Ranks[i]=3;
   Expect(!p.OwesCard(i),"specialist upgrade grant");
   p.Levels[i]=2;p.Assess(i,n=>p.Checks.Add(n));
   Expect(p.CertifiedCount==2,"earned rank count");
   p.DrawSpecialists=false;Expect(p.OwesCard(i),"1.0.0 upgrade delivery");
  }
  Console.WriteLine("PASS 15 specialist rooms, both orders, reloads, duplicates, upgrades and legacy delivery");
 }
 static void Bounds(){
  var p=Fresh(2);
  Expect(p.SizeAllowed(7,5)&&!p.SizeAllowed(7,6)&&!p.SizeAllowed(8,5),"footprint");
  p.Wide=3;p.High=3;Expect(p.SizeAllowed(50,50),"unlimited");
  Action<int> check=i=>p.Checks.Add(i);
  p.Built[0]=true;p.Levels[0]=3;
  p.Assess(0,check);Expect(p.CertifiedCount==0,"no plan");
  p.Ranks[0]=2;p.Assess(0,check);p.Assess(0,check);Expect(p.CertifiedCount==2,"tier replay");
  p.Graduated=p.GradGoal;p.Admitted=300;p.Graduated=225;p.Rooms=60;
  for(int i=0;i<5;i++){p.Reputation(i,80,check);p.Mana[i]=5000;}
  foreach(string job in Progress.Jobs.Concat(Progress.JobsIds)){p.Careers.Add(job);p.Career(job,check);}
  for(int i=0;i<15;i++)p.Best[i]=5;
  for(int i=0;i<20;i++)p.WinFight(i%5,check);
  p.Milestones(check);
  foreach(int n in Enumerable.Range(301,95).Concat(Enumerable.Range(406,45)).Concat(Enumerable.Range(211,90)))Expect(p.Checks.Contains(n),"missing "+n);
  for(int g=0;g<6;g++){
   p.Goal=g;Expect(p.Won==(g==2||g>=4),"goal "+g);
  }
  p=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(p));
  Expect(p.Won&&p.Levels[0]==3&&p.Ranks[0]==2&&p.Total==450,"restore");
  p.Graduated=149;Expect(!p.Won,"graduation floor");
  Console.WriteLine("PASS 6 goal branches, building footprint, tiers, save round trip, career, dungeon, reputation and skill events");
 }
 static void Take(Progress p,int code){
  if(code<=5)p.License[code-1]=true;
  if(code>=22&&code<=36)p.RoomLicense[code-22]=true;
  if(code>=37&&code<=41)p.Utilities[code-37]=true;
  if(code>=42&&code<=61)p.Ranks[code-42]++;
  if(code>=62&&code<=71)p.ExtraPermit[code-62]=true;
  if(code==107)p.Wide++;
  if(code==108)p.High++;
 }
 static bool Can(Progress p,int id){
  if(id>=16&&id<=30)return p.License[(id-16)/3];
  if(id>=31&&id<=45)return p.License[id<=40?(id-31)/2:id-41];
  if(id>=46&&id<=50)return p.BuiltIn(id-46)==3;
  if(id>=61&&id<=75)return p.CanPlace(id-61);
  if(id>=76&&id<=95)return p.HasRoom(id-76)&&p.Ranks[id-76]>=1;
  if(id>=96&&id<=100)return p.Utilities[id-96];
  if(id>=126&&id<=165)return p.HasRoom((id-126)%20)&&p.Ranks[(id-126)%20]>=2+(id-126)/20;
  if(id>=166&&id<=175)return p.ExtraPermit[id-166];
  if(id>=321&&id<=335)return p.License[(id-321)%5];
  if(id==451||id==459||id==507||id==512)return p.License.All(x=>x);
  if(id>=101&&id<=120||id>=176&&id<=320||id>=366&&id<=380||id>=396)return false;
  if(p.Limits){
   int need=id==14||id==59||id>=381&&id<=383?1:id==15||id==60||id>=384&&id<=387?2:id>=388?3:0;
   if(p.Wide<need||p.High<need)return false;
  }
  if(id>=11&&id<=13)return p.License.All(x=>x);
  return true;
 }
 static void Walk(List<ArchipelagoSession> clients,List<Progress> campuses){
  int idle=0;
  for(int pass=0;pass<100;pass++){
   int changes=0;
   for(int j=0;j<clients.Count;j++){
    var a=clients[j];var p=campuses[j];
    var rewards=a.Items.AllItemsReceived;
    while(p.Applied<rewards.Count){
     Take(p,(int)(rewards[p.Applied++].ItemId-89562000L));changes++;
    }
    var batch=new List<long>();
    foreach(int id in p.Active){
     if(p.Checks.Contains(id)||!Can(p,id))continue;
     if(id>=16&&id<=30&&(id-16)%3==0)p.Built[(id-16)/3]=true;
     p.Checks.Add(id);batch.Add(89562000L+id);
    }
    if(batch.Count>0){a.Locations.CompleteLocationChecks(batch.ToArray());changes+=batch.Count;}
   }
   if(campuses.All(p=>p.AdvancedBuilt==15&&p.UtilityCount==15&&p.CertifiedCount==60&&p.Wide==3&&p.High==3)){
    Console.WriteLine("PASS dependency walk in "+(pass+1)+" passes, without optional locations");return;
   }
   idle=changes==0?idle+1:0;if(idle>18)break;
   Thread.Sleep(150);
  }
  throw new Exception("dependency walk stalled");
 }
 static void Multi(){
  var clients=new List<ArchipelagoSession>();
  var sizes=new List<int>();
  try{
   foreach(string name in new[]{"YourSlot","Partner"}){
    var client=ArchipelagoSessionFactory.CreateSession("127.0.0.1",39687);
    var result=client.TryConnectAndLogin("Spellcaster University",name,ItemsHandlingFlags.AllItems,new Version(0,6,8));
    Expect(result.Successful,"login "+name);
    clients.Add(client);
    var data=((LoginSuccessful)result).SlotData;
    int size=Convert.ToInt32(data["size"]);int[] active=Progress.ExpandedSelection(size,true,true,true,true);
    Expect(Convert.ToInt32(data["schema"])==11&&Convert.ToInt32(data["gear"])==1&&data["gm"].ToString()==(size==2?"45,45,15,4,0,20,12":"20,20,8,2,0,6,6")&&data["active"].ToString()==string.Join(",",active),"slot mismatch");
    sizes.Add(active.Length);
   
   }
   var campuses=new List<Progress>{Fresh(2),Fresh(0)};
   foreach(var campus in campuses)campus.Active=Progress.ExpandedSelection(campus.Size,true,true,true,true);
   Walk(clients,campuses);
   for(int n=0;n<clients.Count;n++)clients[n].Locations.CompleteLocationChecks(campuses[n].Active.Where(id=>!campuses[n].Checks.Contains(id)).Select(i=>89562000L+i).ToArray());
   var send=clients[0].CreateDeathLinkService();var receive=clients[1].CreateDeathLinkService();
   int deaths=0;
   receive.OnDeathLinkReceived+=d=>{if(d.Source=="YourSlot")Interlocked.Increment(ref deaths);};
   send.EnableDeathLink();receive.EnableDeathLink();Thread.Sleep(800);
   send.SendDeathLink(new DeathLink("YourSlot","Disposable local test"));
   Expect(SpinWait.SpinUntil(()=>deaths==1,5000),"DeathLink delivery");
   Console.WriteLine("PASS linked event delivered");
   for(int j=0;j<clients.Count;j++){
    var a=clients[j];int total=sizes[j];
    Expect(SpinWait.SpinUntil(()=>a.Items.AllItemsReceived.Count==total+1,20000),"missing awards");
    var ids=a.Items.AllItemsReceived.Select(it=>it.ItemId-89562000L).ToArray();
    Expect(Enumerable.Range(42,20).All(i=>ids.Count(n=>n==i)==3)&&ids.Count(i=>i==107)==3&&ids.Count(i=>i==108)==3,"tiers");
    Expect(Enumerable.Range(121,4).All(i=>ids.Count(n=>n==i)==3)&&Enumerable.Range(125,10).All(i=>ids.Count(n=>n==i)==1),"training and gear");
    Expect(a.Items.AllItemsReceived.Any(it=>it.Player!=null&&it.Player.Slot!=a.Players.ActivePlayer.Slot&&it.Player.Slot>0),"cross-player");
    a.SetGoalAchieved();Console.WriteLine("PASS "+total+" checks and "+ids.Length+" receipts with cross-slot items");
   }
   Thread.Sleep(1500);
   clients[1].Socket.DisconnectAsync().Wait(5000);
   clients.RemoveAt(1);Thread.Sleep(500);
   var back=ArchipelagoSessionFactory.CreateSession("127.0.0.1",39687);
   clients.Add(back);
   Expect(back.TryConnectAndLogin("Spellcaster University","Partner",ItemsHandlingFlags.AllItems,new Version(0,6,8)).Successful,"reconnect");
   Expect(SpinWait.SpinUntil(()=>back.Items.AllItemsReceived.Count==201&&back.Locations.AllLocationsChecked.Count==200,8000),"resync");
   Console.WriteLine("PASS Partner reconnect, 200 checks and 201 items restored");
   Thread.Sleep(1200);
  }finally{foreach(var a in clients){a.Socket.DisconnectAsync().Wait(5000);Thread.Sleep(400);}}
 }
 static void Balanced(){
  var p=Fresh(1);p.Balanced=true;p.Wide=p.High=3;
  p.Targets=new[]{35,35,12,3,5,15,10};p.GearLocks=true;
  Expect(p.IsValidItem(134)&&!p.IsValidItem(135),"item range");
  int[] gates={15,30,60,90,135,180};
  for(int n=0;n<=180;n++){
   Expect(p.WidthRank+p.HeightRank==gates.Count(g=>g<=n),"timing "+n);
   p.Checks.Add(1001+n);
  }
  p.Checks.Clear();p.Rooms=18;
  Expect(p.HeightRank==1&&p.WidthRank==2,"space fallback");
  for(int i=0;i<5;i++)p.Built[i]=p.License[i]=true;
  for(int i=0;i<15;i++){p.RoomLicense[i]=true;p.Checks.Add(61+i);p.Installed.Add("A"+i);}
  for(int i=0;i<35;i++){p.Careers.Add("Job"+i);p.Checks.Add(i<20?76+i:126+i-20);}
  for(int i=0;i<12;i++)p.Checks.Add(i<5?96+i:166+i-5);
  for(int i=0;i<3;i++)p.Reputation(i,50,id=>{});
  for(int i=0;i<10;i++)p.Best[i]=3;
  p.Graduated=100;p.Battles=5;
  p=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(p));
  Expect(p.Won,"standard goal");
  for(int i=0;i<7;i++){p.Targets[i]++;Expect(!p.Won,"target "+i);p.Targets[i]--;}
  p.Graduated--;Expect(!p.Won,"graduates");p.Graduated++;
  p.Checks.Remove(61);Expect(!p.Won,"faculty");p.Checks.Add(61);
  for(int target=5;target<=20;target++){
   var q=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(p));
   q.ClassroomTarget=target;q.Targets[0]=0;
   q.Checks.RemoveWhere(id=>id>=61&&id<=75);
   q=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(q));
   for(int count=0;count<=15;count++){
    Expect(q.Won==(count+5>=target),"threshold "+target);
    Expect(q.CreditedRooms==Math.Min(target,5+count),"HUD count");
    if(count<15)q.Checks.Add(75-count);
   }
   q.Built[2]=false;
   Expect(!q.Won&&q.CreditedRooms==target-1,"all five basics required");
   q.Built[2]=true;q.Checks.Remove(65);q.Goal=1;
   Expect(!q.Won,"Academic still needs all rooms");
  }
  Console.WriteLine("PASS Grandmaster classroom totals 5-20, missing basics, HUD counts and reload");
  p.Battles=0;p.Targets[4]=0;Expect(p.Won,"optional battles");
  p.Targets[4]=1;Expect(!p.Won,"explicit battle requirement");
  p.Key="test";p.ApplyLocalGoal("different");Expect(!p.Won,"wrong local slot");
  p.ApplyLocalGoal("test");Expect(p.Won&&p.Targets[4]==1,"local goal override preserves slot");
  p.Goal=5;Expect(!p.Won,"Explorer still requires battles");
  p.Goal=0;p.ApplyLocalGoal(null);
  p.Targets=new int[7];Expect(p.Won,"optional targets");
  Console.WriteLine("PASS all construction gates, crowded campus, saved counters, nine Grandmaster requirements");
 }
 static void Main(string[] args){
  if(args.Length>0){Multi();return;}
  for(int size=0;size<3;size++)for(int mask=0;mask<16;mask++){
   var ids=Progress.Selection(size,(mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0);
   Expect(ids.SequenceEqual(ids.Distinct().OrderBy(n=>n))&&ids.All(i=>i>=1&&i<=450),"IDs");
   Expect(ids.Contains(111)==((mask&1)!=0)&&ids.Contains(176)==((mask&2)!=0)&&ids.Contains(101)==((mask&4)!=0)&&ids.Contains(406)==((mask&8)!=0),"category");
   Expect(Enumerable.Range(61,40).Concat(Enumerable.Range(126,50)).All(i=>ids.Contains(i)),"required checks");
  }
  Console.WriteLine("PASS all 48 pool configurations");
  for(int rank=0;rank<=3;rank++)for(int n=0;n<=20;n++){
   int left=ApplicantGroup.Size(n,rank);
   Expect(left==(n>1?n+rank:n),"initial admissions");
   while(left>0){
    bool prior=ApplicantGroup.Enter();
    try{
     bool nested=ApplicantGroup.Enter();
     ApplicantGroup.Restore(nested);
     int next=ApplicantGroup.Size(left-1,rank);
     Expect(next==left-1,"admissions loop");
     left=next;
    }finally{ApplicantGroup.Restore(prior);}
   }
  }
  Console.WriteLine("PASS 84 recruitment groups, including ranks 0-3 and single applicants");
  DrawTests();Bounds();Balanced();
 }
}
