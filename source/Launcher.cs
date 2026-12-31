using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;

[assembly: AssemblyTitle("Spellcaster University Archipelago")]
[assembly: AssemblyProduct("Spellcaster University AP")]
[assembly: AssemblyVersion("1.3.5.0")]

partial class Prepare {
 static Form window;
 static Label status;
 static Button play;
 static ProgressBar progress;
 static bool busy;

 static void Report(string text){
  if(window==null){Console.WriteLine(text);return;}
  window.Invoke((Action)delegate {status.Text=text;});
 }

 static string Browse(){
  if(window==null)throw new IOException("Steam game not found. Run SpellcasterAP.exe to select the game.");
  return (string)window.Invoke((Func<string>)delegate {
   using(var picker=new OpenFileDialog()){
    picker.Title="Select Spellcaster University.exe in your Steam game folder";
    picker.Filter="Spellcaster University|Spellcaster University.exe";
    picker.RestoreDirectory=true;
    if(picker.ShowDialog(window)!=DialogResult.OK)throw new OperationCanceledException();
    return Path.GetDirectoryName(picker.FileName);
   }
  });
 }

 static Label Caption(string text,int top,int height,float size,Color color,bool bold){
  var label=new Label{Text=text,Left=26,Top=top,Width=474,Height=height,
   ForeColor=color,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular)};
  window.Controls.Add(label);
  return label;
 }

 static void BeginPlay(object sender,EventArgs args){
  if(busy)return;
  busy=true;
  play.Enabled=false;
  play.Text="Starting...";
  progress.Visible=true;
  status.Text="Checking the game files...";
  var worker=new Thread(delegate(){
   string error=null;
   try{
    Ensure(File.Exists(P(root,"mod","UniversityAP.dll")),"Extract the entire Windows ZIP before opening SpellcasterAP.exe. Keep the mod folder beside the launcher.");
    if(Run(new string[0])!=0)error="The game closed unexpectedly. Check Runtime\\Game\\APLogs for details.";
   }catch(Exception ex){
    var cause=ex.GetBaseException();
    if(!(cause is OperationCanceledException))error=cause.Message;
   }
   window.Invoke((Action)delegate {
    busy=false;
    if(!window.Visible && error==null){window.Close();return;}
    window.Show();
    progress.Visible=false;
    play.Enabled=true;
    play.Text="Play";
    status.Text="Ready to try again.";
    if(error!=null)MessageBox.Show(window,error,"Spellcaster University AP",MessageBoxButtons.OK,MessageBoxIcon.Warning);
   });
  });
  worker.IsBackground=true;
  worker.Start();
 }

 [STAThread]
 static int Main(string[] args){
  if(args.Length>0){
   try{return Run(args);}catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
  }
  Application.EnableVisualStyles();
  Application.SetCompatibleTextRenderingDefault(false);
  window=new Form{Text="Spellcaster University AP",StartPosition=FormStartPosition.CenterScreen,
   FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false,ClientSize=new Size(526,290),
   BackColor=Color.FromArgb(22,29,46),AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new SizeF(96,96)};
  var gold=Color.FromArgb(250,202,119);
  bool installed=File.Exists(P(root,"Runtime","Game","ready.txt"));
  Caption("ARCHIPELAGO     /     QUICK PLAY                                   1.3.5",22,24,10,gold,true);
  Caption("Spellcaster University",49,48,23,Color.White,true);
  Caption(installed?"Connect to your room before starting Quick Play or loading a saved campus. Press F8 in game for connection settings.":"First time setup downloads BepInEx and the Archipelago library, then makes a separate game copy. Allow about 7 GB free.",104,64,11,Color.Gainsboro,false);
  status=Caption(installed?"Ready to play.":"Your Steam installation stays unchanged.",170,42,10,Color.LightSkyBlue,false);
  progress=new ProgressBar{Left=28,Top=212,Width=470,Height=5,Visible=false,Style=ProgressBarStyle.Marquee};
  play=new Button{Left=314,Top=230,Width=184,Height=40,Text=installed?"Play":"Install and play",
   Font=new Font("Segoe UI",11,FontStyle.Bold),FlatStyle=FlatStyle.Flat,BackColor=gold,ForeColor=window.BackColor};
  play.Click+=BeginPlay;
  window.Controls.AddRange(new Control[]{progress,play});
  window.AcceptButton=play;
  window.FormClosing+=delegate(object sender,FormClosingEventArgs e){
   if(busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;
  };
  bool first;
  using(var single=new Mutex(true,@"Local\SpellcasterUniversityAPLauncher",out first)){
   if(!first){
    MessageBox.Show("Spellcaster University AP is already open. Switch to the launcher or the game to continue.","Spellcaster University AP");
    return 0;
   }
   Application.Run(window);
  }
  return 0;
 }
}
