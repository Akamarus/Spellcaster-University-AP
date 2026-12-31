using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UniversityAP;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using System.Threading;
class SpecialistRules {
 static void Expect(bool ok,string why){if(!ok)throw new Exception(why);}
 static Progress RoundTrip(Progress p)=>JsonConvert.DeserializeObject<Progress>(JsonConvert.SerializeObject(p));
 static void VerifySave(string file){
  var raw=System.IO.File.ReadAllText(file);
  var blob=raw.Split(new[]{"<!--SUAP1:"},StringSplitOptions.None).Last().Split(new[]{"-->"},StringSplitOptions.None)[0];
  var json=System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(blob));
  var prev=Newtonsoft.Json.Linq.JObject.Parse(json);
  var p=RoundTrip(JsonConvert.DeserializeObject<Progress>(json));
  Expect((bool)prev["Won"]==p.Won&&((int?)prev["Total"]??30)==p.Total&&p.Checks.Count==prev["Checks"].Count(),"legacy mismatch");
  Console.WriteLine("PASS legacy "+p.Checks.Count+"/"+p.Total+" won="+p.Won);
 }
 static void Main(string[] files){foreach(var file in files)VerifySave(file);}
}
