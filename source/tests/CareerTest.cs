using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Collections.Generic;
using UniversityAP;
using AssemblyCSharp;
using HarmonyLib;
class CareerTest {
 static Type type=typeof(University);
 static BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic;
 static MethodInfo Method(string key){return type.GetMethod(key,flags);}
 static Avenir Job(string id){
  var a=(Avenir)FormatterServices.GetUninitializedObject(typeof(Avenir));
  a.id=id;return a;
 }
 static void Assert(bool value,string test){if(!value)throw new Exception(test);}
 static void Main(){
  var p=new Progress{Campus=true,Release=true,Active=Progress.Selection(2)};
  var pick=(Func<Progress,Avenir,Avenir[],Func<Avenir,int>,Avenir>)Delegate.CreateDelegate(
    typeof(Func<Progress,Avenir,Avenir[],Func<Avenir,int>,Avenir>),Method("ChooseCareer"));
  var fallback=Job("untracked");var a=Job("Artisan");var b=Job("GardeChasse");
  var list=new[]{fallback,a,b};
  Func<Avenir,int> score=c=>c==a?1:3;
  Assert(pick(p,fallback,list,score)==b,"prefer higher weight");
  Assert(pick(p,a,list,score)==a,"already selected");
  Assert(pick(p,fallback,list,c=>0)==fallback,"zero weight");
  Assert(pick(p,fallback,new[]{a,b},score)==fallback,"stale list");
  Assert(p.Checks.Count==0,"no early checks");
  p.Career(b.id,n=>p.Checks.Add(n));
  Assert(pick(p,fallback,list,score)==a,"skip completed");
  p.Career(a.id,n=>p.Checks.Add(n));
  Assert(pick(p,fallback,list,score)==fallback,"exhausted");
  p.Checks.Clear();
  foreach(var name in new[]{"Jobs","JobsIds"}){
   var ids=(string[])typeof(Progress).GetField(name,flags).GetValue(null);
   for(int i=0;i<ids.Length;i++){
    int id=(name=="Jobs"?111:211)+i;
    var career=Job(ids[i]);var pair=new[]{fallback,career};
    for(int size=0;size<3;size++)foreach(bool enabled in new[]{false,true}){
     p.Active=Progress.Selection(size,enabled);
     bool wanted=enabled&&p.Active.Contains(id);
     Assert((pick(p,fallback,pair,score)==career)==wanted,"wrong career "+id);
     p.Career(ids[i],n=>Assert(n==id,"wrong check"));
     p.Checks.Add(id);
     Assert(pick(p,fallback,pair,score)==fallback,"duplicate");
     p.Checks.Clear();
    }
   }
  }
  Console.WriteLine("PASS 100 named careers x 3 presets x 2 modes, completed checks, weights and fallback");
  var original=typeof(Avenir).GetMethod("choisirUnAvenir");
  var input=PatchProcessor.GetOriginalInstructions(original);
  int n0=input.Count;
  var patched=((IEnumerable<CodeInstruction>)Method("CaptureShortlist").Invoke(null,new object[]{input,original})).ToList();
  Assert(patched.Count==n0+3&&patched.Count(c=>c.Calls(Method("RememberCareers")))==1,"capture");
  Console.WriteLine("PASS shortlist hook on installed Assembly-CSharp");
  var student=(Etudiant)FormatterServices.GetUninitializedObject(typeof(Etudiant));
  student.avenir=fallback;
  type.GetField("careerStudent",flags).SetValue(null,student);
  type.GetField("careerOptions",flags).SetValue(null,list);
  SC_PanelAvenir.automatise=false;
  Method("PreferCareerCheck").Invoke(null,null);
  Assert(student.avenir==fallback&&type.GetField("careerStudent",flags).GetValue(null)==null,"manual");
  Console.WriteLine("PASS manual confirmation preserves career and clears snapshot");
  // Native Unity engine calls cannot be JIT-compiled in standalone .NET.
  // Verify that the game commits the displayed career before advancing.
  var confirm=PatchProcessor.GetOriginalInstructions(typeof(SC_PanelAvenir).GetMethod("choisirAvenir"));
  int commit=confirm.FindIndex(c=>c.Calls(AccessTools.Method(typeof(Ecole),"ajouterAvenir")));
  int next=confirm.FindIndex(c=>c.Calls(AccessTools.Method(typeof(Ecole),"poursuivreFinDeCursus")));
  Assert(commit>0&&next>commit,"commit order");
  Console.WriteLine("PASS native graduation order verified");
 }
}
