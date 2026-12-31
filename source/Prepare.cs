using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Diagnostics;

class Prepare {
 [System.Runtime.InteropServices.DllImport("kernel32.dll",SetLastError=true)]
 static extern bool IsProcessInJob(IntPtr process,IntPtr job,out bool inJob);
 [System.Runtime.InteropServices.DllImport("kernel32.dll",SetLastError=true)]
 static extern bool QueryInformationJobObject(IntPtr job,int kind,IntPtr data,uint size,out uint used);
 static string LaunchPolicy(){
  if(IntPtr.Size!=8)return "unknown";
  var block=System.Runtime.InteropServices.Marshal.AllocHGlobal(144);
  try{
   uint used;
   if(!QueryInformationJobObject(IntPtr.Zero,9,block,144,out used))return "unavailable";
   int limits=System.Runtime.InteropServices.Marshal.ReadInt32(block,16);
   return (limits&0x2000)!=0?"kill on job close":"no kill on job close";
  }finally{System.Runtime.InteropServices.Marshal.FreeHGlobal(block);}
 }
 static string JobStatus(Process process){
  bool grouped;
  return IsProcessInJob(process.Handle,IntPtr.Zero,out grouped)?grouped.ToString():"unknown";
 }
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string P(params string[] parts){return Path.Combine(parts);}
 static void Copy(string path,string dir){
  if(File.Exists(path)){File.Copy(path,P(dir,Path.GetFileName(path)),true);return;}
  string sub=P(dir,Path.GetFileName(path));
  Directory.CreateDirectory(sub);
  foreach(string f in Directory.GetFileSystemEntries(path))Copy(f,sub);
 }
 static void Ensure(bool value,string message){if(!value)throw new IOException(message);}
 static string Game(){
  var steam=P(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
  var libs=new List<string>{steam};
  string vdf=P(steam,"steamapps","libraryfolders.vdf");
  if(File.Exists(vdf))foreach(string line in File.ReadLines(vdf)){
   var m=Regex.Match(line,"\"path\"\\s+\"([^\"]+)\"");
   if(m.Success)libs.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
  }
  foreach(string library in libs){
   string game=P(library,"steamapps","common","Spellcaster University");
   if(File.Exists(P(game,"Spellcaster University_Data","Managed","Assembly-CSharp.dll")))return game;
  }
  Console.WriteLine("I couldn't find Spellcaster University. In Steam, right-click the game and choose Manage > Browse local files.");
  Console.Write("Paste the folder path here and press Enter: ");
  var folder=(Console.ReadLine()??"").Trim().Trim('"');
  Ensure(Directory.Exists(folder)&&File.Exists(P(folder,"Spellcaster University.exe"))&&File.Exists(P(folder,"Spellcaster University_Data","Managed","Assembly-CSharp.dll")),"Check the folder path and run Play.cmd again.");
  return Path.GetFullPath(folder);
 }
 static string Find(string hash,params string[] files){
  foreach(var f in files)if(Valid(f,hash))return f;
  string name=Path.GetFileName(files[0]);
  string url=name.EndsWith(".zip")
   ? "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/"+name
   : "https://api.nuget.org/v3-flatcontainer/archipelago.multiclient.net/6.7.1/"+name;
  string cache=P(root,"Runtime","Packages");
  Directory.CreateDirectory(cache);
  string dest=P(cache,name);
  if(Valid(dest,hash))return dest;
  string temp=dest+"."+Guid.NewGuid()+".part";
  try{
   Console.WriteLine("Downloading "+name+" ...");
   System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls12;
   using(var client=new System.Net.WebClient()){
    string proxy=Environment.GetEnvironmentVariable("HTTPS_PROXY");
    if(!String.IsNullOrWhiteSpace(proxy))client.Proxy=new System.Net.WebProxy(proxy);
    client.Headers["User-Agent"]="Spellcaster-University-AP/1.3.4";
    client.DownloadFile(url,temp);
   }
   Ensure(Valid(temp,hash),"File verification failed.");
   File.Copy(temp,dest,true);
   return dest;
  }catch(Exception e){
   throw new IOException(e.Message+"\nDownload "+url+"\nPut the unopened file beside Play.cmd and try again.");
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 static bool Valid(string path,string hash){
  if(!File.Exists(path))return false;
  using(var stream=File.OpenRead(path))using(var sha=SHA256.Create())
   return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","")==hash;
 }
 static void InstallGame(string dir){
  var game=Game();
  string loader="BepInEx_win_x64_5.4.23.5.zip";
  string package="archipelago.multiclient.net.6.7.1.nupkg";
  var b=Find("82F9878551030F54657792C0740D9D51A09500EEAE1FBA21106B0C441E6732C4",P(root,loader));
  var ap=Find("1C4B1B68AED577B8932C4918C3D8290B82076ECF1E97C84612182362851CD37B",P(root,package));
  Console.WriteLine("Preparing a separate copy of the game (about 7 GB)...");
  foreach(var f in new[]{"Spellcaster University.exe","UnityPlayer.dll","UnityCrashHandler64.exe","MonoBleedingEdge","Spellcaster University_Data"})Copy(P(game,f),dir);
  using(var z=ZipFile.OpenRead(b))foreach(var e in z.Entries){
   var path=Path.GetFullPath(P(dir,e.FullName));
   Ensure(path.StartsWith(dir+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),"Invalid loader path.");
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   if(e.Name.Length>0)e.ExtractToFile(path,true);
  }
  var plugins=P(dir,"BepInEx","plugins","UniversityAP");
  Directory.CreateDirectory(plugins);
  using(var z=ZipFile.OpenRead(ap))foreach(var f in new[]{"Archipelago.MultiClient.Net.dll","Newtonsoft.Json.dll"})
   z.GetEntry("lib/net45/"+f).ExtractToFile(P(plugins,f),true);
 }
 static void InstallServer(string dir){
  var ap=P(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"Archipelago");
  Ensure(File.Exists(P(ap,"ArchipelagoServer.exe")),"Install Archipelago 0.6.8 in ProgramData first.");
  Console.WriteLine("Preparing local Archipelago server...");
  foreach(var f in new[]{"lib","data","ArchipelagoServer.exe","manifest.json"})Copy(P(ap,f),dir);
  foreach(var f in Directory.GetFiles(ap,"python*.dll"))Copy(f,dir);
  Directory.CreateDirectory(P(dir,"custom_worlds"));
 }
 static string NewRoom(string dir){
  string program=P(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"Archipelago","ArchipelagoGenerate.exe");
  Ensure(File.Exists(program),"Install Archipelago 0.6.8 including its generator.");
  if(!File.Exists(P(dir,"ArchipelagoGenerate.exe")))Copy(program,dir);
  string dest=P(dir,"Rooms",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
  Directory.CreateDirectory(dest);
  var info=new ProcessStartInfo(P(dir,"ArchipelagoGenerate.exe"),
     "--player_files_path \""+P(root,"Players")+"\" --outputpath \""+dest+"\"");
  info.WorkingDirectory=dir;info.UseShellExecute=false;
  using(var gen=Process.Start(info)){gen.WaitForExit();Ensure(gen.ExitCode==0,"Archipelago generation failed. Check Players YAML.");}
  return Directory.GetFiles(dest,"AP_*.zip").Single();
 }
 static string SelectRoom(string dir){
  string rooms=P(dir,"Rooms");Directory.CreateDirectory(rooms);
  var files=Directory.GetFiles(rooms,"AP_*.zip",SearchOption.AllDirectories).OrderByDescending(path=>path).ToArray();
  Console.WriteLine("N   Generate a new Archipelago room from Players");
  for(int i=0;i<files.Length;i++)Console.WriteLine((i+1)+"   "+Path.GetFileName(files[i])+"   "+File.GetLastWriteTime(files[i]));
  Console.Write("Type N or a room number to host. Enter cancels. ");
  var choice=Console.ReadLine();
  if(string.IsNullOrWhiteSpace(choice))return null;
  if(choice.Trim().ToUpperInvariant()=="N")return NewRoom(dir);
  int n;Ensure(int.TryParse(choice,out n)&&n>0&&n<=files.Length,"Invalid room number.");
  return files[n-1];
 }
 static int Main(string[] args){
  try{
   bool server=args.Contains("server");
   string dir=P(root,"Runtime",server?"LocalServer":"Game");
   string mark=P(dir,"SUAP-owned.txt"), ready=P(dir,"ready.txt");
   if(Directory.Exists(dir))Ensure(File.Exists(mark)&&!File.GetAttributes(dir).HasFlag(FileAttributes.ReparsePoint),"Existing runtime directory is not managed by this launcher.");
   else{Directory.CreateDirectory(dir);File.WriteAllText(mark,"Spellcaster University AP");}
   if(!File.Exists(ready)){
    if(server)InstallServer(dir);else InstallGame(dir);
    File.WriteAllText(ready,"1.3.4");
   }
   if(server){
    Copy(P(root,"spellcaster_university.apworld"),P(dir,"custom_worlds"));
    File.Copy(P(root,"Sample.zip"),P(dir,"Sample-130.zip"),true);
   }else {
    foreach(var current in Process.GetProcessesByName("Spellcaster University")){
     string active=null;
     try{active=current.MainModule.FileName;}catch{}
     if(string.Equals(active,P(dir,"Spellcaster University.exe"),StringComparison.OrdinalIgnoreCase)){
      Console.WriteLine("The AP game is already open.");return 0;
     }
    }
    var folder=P(dir,"BepInEx","plugins","UniversityAP");
    if(args.Contains("setup")&&!File.Exists(P(root,"mod","UniversityAP.dll")))return 0;
    Copy(P(root,"mod","UniversityAP.dll"),folder);

   }
   if(args.Contains("setup"))return 0;
   string room=P(dir,"Sample-130.zip");
   if(server&&args.Contains("generate")){Console.WriteLine(NewRoom(dir));return 0;}
   if(server&&args.Contains("rooms")){room=SelectRoom(dir);if(room==null)return 0;}
   string exe=server?"ArchipelagoServer.exe":"Spellcaster University.exe";
   var start=new ProcessStartInfo(P(dir,exe),server?"--host 127.0.0.1 --port 38281 \""+room+"\"":"");
   start.WorkingDirectory=dir;start.UseShellExecute=false;
   if(server)Console.WriteLine("Keep open. Connect in Play.cmd to 127.0.0.1:38281 using your YAML name (default YourSlot).");
   if(server){using(var host=Process.Start(start)){host.WaitForExit();return host.ExitCode;}}
   string logs=P(dir,"APLogs");
   Directory.CreateDirectory(logs);
   string prefix=P(logs,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
   start.Arguments="-logFile \""+prefix+".unity.log\"";
   string trace=prefix+".session.log";
   var policy=LaunchPolicy();
   File.WriteAllText(trace,DateTimeOffset.Now.ToString("o")+" launcher job policy "+policy+"\r\n");
   if(policy=="kill on job close")Console.WriteLine("This session may close the game when the host exits. Launch Play.cmd from Windows File Explorer for independent play.");
   Console.WriteLine("Keep this window open while playing. Game logs are in Runtime\\Game\\APLogs.");
   using(var game=Process.Start(start)){
    try{
     File.AppendAllText(trace,"PID "+game.Id+"  Windows job membership "+JobStatus(game)+"\r\n");
     while(!game.WaitForExit(30000)){
      game.Refresh();
      File.AppendAllText(trace,DateTimeOffset.Now.ToString("o")+" running, working set MiB "+(game.WorkingSet64/1048576)+" private MiB "+(game.PrivateMemorySize64/1048576)+"\r\n");
     }
    }catch(Exception ex){Console.Error.WriteLine(ex.Message);game.WaitForExit();}
    string result=DateTimeOffset.Now.ToString("o")+" exit "+game.ExitCode+" (0x"+game.ExitCode.ToString("X8")+")";
    File.AppendAllText(trace,result+"\r\n");
    var pluginLog=P(dir,"BepInEx","LogOutput.log");
    if(File.Exists(pluginLog)){
     File.Copy(pluginLog,prefix+".plugin.log",true);
     File.AppendAllText(trace,"Unity shutdown callback recorded "+File.ReadLines(pluginLog).Any(line=>line.Contains("Unity requested shutdown at "))+"\r\n");
    }
    Console.WriteLine(result);
    return game.ExitCode==0?0:1;
   }
  }catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
 }
}
