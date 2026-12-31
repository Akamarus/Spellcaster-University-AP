using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.IO;
using UniversityAP;
using Newtonsoft.Json;
class TrackerTest {
 static Type t=typeof(University);
 const BindingFlags mask=BindingFlags.Instance|BindingFlags.NonPublic;
 static object u=FormatterServices.GetUninitializedObject(t);
 static void Set(string name,object val){t.GetField(name,mask).SetValue(u,val);}
 static object Call(string name,params object[] args){return t.GetMethod(name,mask).Invoke(u,args);}
 static void Main(string[] files){
 var names=File.ReadAllLines("../../spellcaster_university/checks.py").Skip(2).Take(600).Select(line=>JsonConvert.DeserializeObject<string>(line.Trim().TrimEnd(','))).ToArray();
 for(int i=1;i<=600;i++)if((string)Call("Label",i)!=names[i-1])throw new Exception("label "+i);
 Console.WriteLine("PASS 600 AP names match client");
 var network=t.GetMethod("NetworkRules",BindingFlags.Static|BindingFlags.NonPublic);
 for(int size=0;size<3;size++)for(int bits=0;bits<16;bits++){
  var ids=Progress.Selection(size,(bits&1)>0,(bits&2)>0,(bits&4)>0,(bits&8)>0);
  var input=new Dictionary<string,object>{{"schema",7},{"size",size},{"goal",0},{"graduates",100},{"limits",1},{"locks",0},{"gear",1},{"death_link",0},{"pressure",0},{"gm","35,35,12,3,0,15,10"},{"checks",ids.Length},{"active",string.Join(",",ids)}};
  var parsed=(Progress)network.Invoke(null,new object[]{input});
  if(!parsed.Active.SequenceEqual(ids)||parsed.ClassroomTarget!=20)throw new Exception("slot");
  if(bits==0){
   input["schema"]=8;
   for(int n=4;n<=21;n++){
    input["gm_classrooms"]=n;
    try{
     var custom=(Progress)network.Invoke(null,new object[]{input});
     if(n<5||n>20||custom.ClassroomTarget!=n)throw new Exception("classroom target");
    }catch(TargetInvocationException ex){
     if(n>=5&&n<=20||!ex.InnerException.Message.Contains("classroom target"))throw;
    }
   }
   input.Remove("gm_classrooms");input["schema"]=7;
  }
  input["schema"]=9;input["goal"]=6;
  int available=new[]{30,50,75}[size],required=new[]{20,35,50}[size];
  input["crest_fragments_available"]=available;input["crest_fragments_required"]=required;
  var hunt=(Progress)network.Invoke(null,new object[]{input});
  int gold=0;
  hunt.Graduated=100;
  for(int i=0;i<required;i++){
   if(hunt.Won)throw new Exception("early crest goal");
   hunt.ReceiveFragment(n=>gold+=n);
  }
  if(!hunt.Won||gold!=required*50||parsed.IsValidItem(135))throw new Exception("crest threshold");
  hunt.Graduated=99;
  if(hunt.Won)throw new Exception("early graduation");
  hunt.Graduated++;
  var restored=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(hunt));
  if(!restored.Won||!restored.SameObjective(hunt)||restored.CrestFragments!=required)throw new Exception("crest reload");
  foreach(int invalid in new[]{0,available+1}){
   input["crest_fragments_required"]=invalid;
   try{network.Invoke(null,new object[]{input});throw new Exception("bad crest target accepted");}
   catch(TargetInvocationException ex){if(!ex.InnerException.Message.Contains("Crest settings"))throw;}
  }
  input["crest_fragments_required"]=required;
  Set("P",hunt);
  if((string)Call("Label",180)!="Install Magic Harp")throw new Exception("legacy label");
  hunt.RecordArtifact("HarpeMagique",id=>hunt.Checks.Add(id));
  if(!hunt.Checks.Contains(180))throw new Exception("legacy harp");
  input["schema"]=10;
  var modern=(Progress)network.Invoke(null,new object[]{input});
  Set("P",modern);
  if(!modern.ArtifactMilestones||modern.SameObjective(hunt)||(string)Call("Label",180)!=names[179])
   throw new Exception("artifact rules");
  Action<int> earn=id=>{if(modern.Enabled(id))modern.Checks.Add(id);};
  modern.RecordArtifact("Fenetre",earn);
  modern.RecordArtifact("Fenetre",earn);
  modern.CheckArtifactTotals(2,earn);
  if(modern.Installed.Count!=1||modern.Checks.Contains(177)||modern.Checks.Contains(396)!=modern.Enabled(396))
   throw new Exception("duplicate or simultaneous credit");
  modern=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(modern));
  modern.RecordArtifact("Fenetre",earn);
  for(int j=1;j<=40;j++)modern.RecordArtifact("Other"+j,earn);
  modern.CheckArtifactTotals(1,earn);
  if(modern.Installed.Count!=41||!modern.ArtifactMilestones||
     !modern.Checks.Where(id=>id>=176&&id<=210).OrderBy(id=>id).SequenceEqual(ids.Where(id=>id>=176&&id<=210)))
   throw new Exception("artifact milestones after reload");
  input["goal"]=0;input["gm_classrooms"]=16;input["locks"]=1;
  var gm=(Progress)network.Invoke(null,new object[]{input});
  gm.RecordArtifact("HarpeMagique",id=>{});
  if(!gm.ArtifactMilestones||gm.ClassroomTarget!=16||gm.Installed.Count!=(gm.Enabled(180)?0:1))
   throw new Exception("shuffle");
  gm.Relic[4]=true;
  gm.RecordArtifact("HarpeMagique",id=>{});
  if(gm.Installed.Count!=1)throw new Exception("shuffle after unlock");
  var expanded=Progress.ExpandedSelection(size,(bits&1)>0,(bits&2)>0,(bits&4)>0,(bits&8)>0);
  if(bits==15&&expanded.Length!=new[]{200,450,600}[size])throw new Exception("pool size");
  input["schema"]=11;input["checks"]=expanded.Length;input["active"]=string.Join(",",expanded);
  input["goal"]=6;input["locks"]=0;
  var latest=(Progress)network.Invoke(null,new object[]{input});
  if(!latest.ExpandedPool||!latest.ArtifactMilestones||latest.SameObjective(modern))throw new Exception("new schema");
  if(size>0){
   Action<int> add=id=>{if(latest.Enabled(id))latest.Checks.Add(id);};
   latest.RecordArtifact("DragonVert",add);latest.RecordArtifact("DragonVert",add);
   latest.LateTick(99,24999,99,74,19,2,2,add);
   if(latest.Checks.Contains(553)||latest.Checks.Contains(564)||latest.Checks.Contains(507)||
     latest.Checks.Contains(552)!=((bits&2)>0)||latest.Checks.Contains(560)!=((bits&2)>0))
    throw new Exception("duplicate animals or premature checks");
   latest=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(latest));
   if(!latest.ExpandedPool||latest.Installed.Count!=1)throw new Exception("reload");
   foreach(string line in File.ReadAllLines("../../../ArtifactSources.csv").Skip(1)){
    var row=line.Split(',');
    if(row[2]=="Deck")latest.RecordArtifact(row[0],add);
   }
   latest.Admitted=1000;latest.Graduated=600;
   for(int j=0;j<5;j++){latest.Mana[j]=100000;latest.Reputation(j,100,add);}
   for(int j=0;j<15;j++)latest.Best[j]=5;
   for(int j=76;j<=100;j++)add(j);
   for(int j=126;j<=175;j++)add(j);
   latest.LateTick(500,200000,300,150,60,60,6,add);
   foreach(int n in expanded.Where(x=>x>450))
    if(!latest.Checks.Contains(n))throw new Exception("missing milestone "+n);
   if(latest.Won)throw new Exception("milestones bypassed crest");
  }
  input["checks"]=ids.Length-1;input["active"]=string.Join(",",ids.Where(i=>i!=61));
  try{network.Invoke(null,new object[]{input});throw new Exception("missing mandatory room accepted");}
  catch(TargetInvocationException ex){if(!ex.InnerException.Message.StartsWith("Check list"))throw;}
 }
 Console.WriteLine("PASS 48 expanded presets, animal counts and all late milestones, legacy harp, cumulative types, duplicates, shuffle, simultaneous totals, Crest victory, gold, save reload, 48 valid presets and 48 invalid slot lists");
 var items=JsonConvert.DeserializeObject<string[]>(File.ReadAllText("../../spellcaster_university/items.py").Split(new[]{"ITEMS = "},StringSplitOptions.None)[1]);
 var compiled=(string[])t.GetField("ItemNames",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
 if(!compiled.SequenceEqual(items)||compiled.Count(x=>x!="")!=129)throw new Exception("item names");
 Console.WriteLine("PASS 129 item names match");
 var rewards=new Progress{Balanced=true,GearLocks=true,ArtifactLocks=true};
 Set("P",rewards);
 for(int code=121;code<=134;code++)if(!((string)Call("TrainingReward",code)).StartsWith(items[code]))throw new Exception("training or equipment name");
 for(int code=72;code<=106;code++)if(!((string)Call("NewReward",code)).StartsWith(items[code]))throw new Exception("artifact name");
 if(!rewards.Equipment.All(v=>v)||!rewards.Relic.All(v=>v))throw new Exception("unlock missing");
 Console.WriteLine("PASS 10 equipment and 35 artifact unlocks with no game or hand available");
 var list=new List<int>();
 Set("remaining",list);Set("available",new int[13]);Set("leftByType",new int[13]);
 foreach(var f in files){
 string data=File.ReadAllText(f).Split(new[]{"<!--SUAP1:"},StringSplitOptions.None).Last().Split(new[]{"-->"},StringSplitOptions.None)[0];
 var p=JsonConvert.DeserializeObject<Progress>(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(data)));
 Set("P",p);
 var apply=typeof(Progress).GetMethod("ApplyLocalGoal",mask);
 var config=Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(f)))),"OptionalBattles.txt");
 var slot=File.Exists(config)?File.ReadAllText(config).Trim():null;
 bool old=p.Won;
 apply.Invoke(p,new object[]{slot+"-mismatch"});
 if(old!=p.Won)throw new Exception("unrelated slot");
 apply.Invoke(p,new object[]{slot});
 if(slot!=null&&p.Key==slot&&p.Balanced&&p.Goal==0){
  var reference=JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(p));
  reference.Targets[4]=0;
  if(p.Won!=reference.Won||p.Summary(true).Contains("wins"))throw new Exception("goal");
  Console.WriteLine("PASS local Grandmaster won="+p.Won+" "+p.Summary(false)+" "+p.Summary(true));
  p.Graduated-=p.GradGoal;
  if(p.Won)throw new Exception("graduate gate");
  p.Graduated+=p.GradGoal;
 }
 for(int pass=0;pass<3;pass++){
 if(pass==1){p.Release=p.Individual=p.Campus=true;p.Active=Enumerable.Range(1,600).ToArray();p.Checks.Clear();}
 if(pass==2)p.Checks.UnionWith(p.Active);
 var expected=new HashSet<int>(p.Release?p.Active:Enumerable.Range(1,p.Total).ToArray());expected.ExceptWith(p.Checks);
 var seen=new List<int>();
 for(int c=0;c<=12;c++){
 Set("category",c);Call("CollectRemaining");
 if(c==0){if(!expected.SetEquals(list))throw new Exception("all");continue;}
 seen.AddRange(list);
 foreach(int n in list){
 var label=(string)Call("Label",n);var hint=(string)Call("CheckHint",n);
 if(string.IsNullOrWhiteSpace(label)||string.IsNullOrWhiteSpace(hint))throw new Exception("empty "+n);
 if(pass==0&&p.Total==300&&(c==1||c==9))Console.WriteLine(label+" / "+hint);
 }
 }
 if(!expected.SetEquals(seen)||seen.Count!=expected.Count)throw new Exception("filter");
 if(pass==0)Console.WriteLine("PASS "+p.Checks.Count+"/"+p.Total+" remaining "+seen.Count);
 }
 }
 Console.WriteLine("PASS full catalog and completed worlds");
 }
}

