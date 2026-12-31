using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using AssemblyCSharp;
using HarmonyLib;

namespace UniversityAP {
public sealed partial class University {
 static Etudiant careerStudent;
 static Avenir[] careerOptions;

 void InstallAutoCareers(Harmony h){
  try{
   h.Patch(AccessTools.Method(typeof(Avenir),"choisirUnAvenir"),
    transpiler:new HarmonyMethod(typeof(University),nameof(CaptureShortlist)));
   Patch(h,typeof(SC_PanelAvenir),"choisirAvenir",nameof(PreferCareerCheck),null);
  }catch(Exception ex){Logger.LogWarning("Auto career priority unavailable: "+ex.Message);}
 }

 // The native roll removes entries from its local list. Copy it after the
 // student-specific cap, before removals, without changing the random roll.
 static IEnumerable<CodeInstruction> CaptureShortlist(IEnumerable<CodeInstruction> instructions,
                                                      System.Reflection.MethodBase __originalMethod){
  var code=instructions.ToList();
  var locals=__originalMethod.GetMethodBody().LocalVariables;
  var random=AccessTools.Method(typeof(UnityEngine.Random),"Range",new[]{typeof(float),typeof(float)});
  int roll=code.FindIndex(c=>c.Calls(random));
  if(locals.Count==0||locals[0].LocalType!=typeof(List<Avenir>)||roll<0||
     code.Count(c=>c.Calls(random))!=1||
     !code.Take(roll).Any(c=>c.Calls(AccessTools.Method(typeof(Avenir),"removeLessProbableFuture"))))
   throw new InvalidOperationException("Unsupported graduation method");
  code.InsertRange(roll+1,new[]{
   new CodeInstruction(OpCodes.Ldarg_0),new CodeInstruction(OpCodes.Ldloc_0),
   new CodeInstruction(OpCodes.Call,AccessTools.Method(typeof(University),nameof(RememberCareers)))
  });
  return code;
 }

 static void RememberCareers(Etudiant student,List<Avenir> options){
  careerStudent=null;careerOptions=null;
  if(!QuickLive||options==null||options.Count<2)return;
  careerOptions=options.ToArray();
  careerStudent=student;
 }

 // The Auto button enables automation after rolling the first student.
 // Consume once at confirmation, before the next student can be processed.
 static void PreferCareerCheck(){
  var student=careerStudent;
  var options=careerOptions;
  careerStudent=null;careerOptions=null;
  if(student==null||options==null||!SC_PanelAvenir.automatise||!QuickLive||
     Ecole.instance==null||!ReferenceEquals(student,Ecole.instance.etudiantSurLeDepart))return;
  try{
   student.avenir=ChooseCareer(Self.P,student.avenir,options,a=>a.getPoidsModifie(student));
  }catch(Exception ex){Self.Logger.LogWarning("Keeping original career: "+ex.Message);}
 }

 static Avenir ChooseCareer(Progress p,Avenir rolled,Avenir[] options,Func<Avenir,int> weight){
  if(rolled==null||!options.Contains(rolled)||p.NeedsCareer(rolled.id))return rolled;
  int best=0;
  var chosen=rolled;
  foreach(var option in options){
   if(option==null||!p.NeedsCareer(option.id))continue;
   int score=weight(option);
   if(score>best){chosen=option;best=score;}
  }
  return chosen;
 }
}
}
