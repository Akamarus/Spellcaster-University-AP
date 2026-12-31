using System;using System.Linq;using System.Collections.Generic;
namespace UniversityAP {
 internal static class ApplicantGroup {
  [ThreadStatic] static bool deciding;
  internal static bool Enter(){bool prior=deciding;deciding=true;return prior;}
  internal static void Restore(bool prior){deciding=prior;}
  internal static int Size(int count,int rank)=>deciding||count<=1?count:count+rank;
 }
 public sealed partial class Progress {
 internal static readonly string[] JobsIds={"ProfesseurDeMagie","Goule","GardeChasse","Berger","Diablotin","Fossoyeur","Aubergiste","VoyageurTemporel","Shaman","Changeforme","Naturaliste","Marionnettiste","DompteurCochon","GouteurRoyal","Passeur","Barbier","MageDeCampagne","EnfantDeCoeur","EspritProtecteur","HommeArbre","PretreRitualiste","Enchanteur","ApprentiGuerisseur","Herboriste","Moine","ApprentiSorcier","Page","CroqueMort","MageConscrit","SageFemme","Inventeur","ChasseurDeMonstre","GardienDesAbysses","GardeRoyal","PretreDeLaNature","Exorciste","AgentDesOmbres","GardienDeCimetierre","MaitreConfiseur","ChefDeGuerre","MaitreDesTambours","ChevaucheurDeDragon","InvocateurDElementaires","ChasseurDeFossiles","InvocateurDeVerDeTerre","Armurier","ChasseurDeDemons","ChasseurDePrime","EleveurDeDemonDeCompagnie","InvocateurDEsprits","MaitreDesAntidotes","EmissaireDuTemps","DresseurDeLicorne","MarchandDeSable","GuerrisseurKarmique","CultivateurDePlantesCarnivores","Shinobi","MaitreDesSigils","Gladiateur","ArchivisteAnimalier","BardeCelebre","ConseillerArcanique","HistorienDeLaMagie","Runomancien","ProtecteurDesArbres","MaitreDeRituel","DefenseurDuVillage","DresseurDeCirque","FabricantDEncres","Parfumeur","Cartographe","MaitreBrasseur","Metamorphe","Demoniste","Assassin","Paladin","Templier","MaitreDesRunes","Archidruide","Archimage","FabricantDeGolems","MaitreDesPotions","Elementaliste","MaitreDesPortails","Apothicaire","Pretre","Alchimiste","Calligraphe","Horloger","Inquisiteur"};
 internal static readonly string[] JobsNames={"Magic Teacher","Ghoul","Gamekeeper","Shepherd","Imp","Gravedigger","Innkeeper","Time Traveler","Shaman","Shapeshifter","Naturalist","Puppeteer","Pig Trainer","Royal Taster","Ferryman","Barber","Village Mage","Altar Server","Guardian Spirit","Treefolk","Ritual Priest","Enchanter","Apprentice Healer","Herbalist","Monk","Apprentice Wizard","Page","Undertaker","Conscript Mage","Midwife","Inventor","Monster Hunter","Abyss Keeper","Royal Guard","Nature Priest","Exorcist","Shadow Agent","Cemetery Keeper","Master Confectioner","Warchief","Drum Master","Dragon Rider","Elemental Summoner","Fossil Hunter","Earthworm Summoner","Armorer","Demon Hunter","Bounty Hunter","Pet Demon Breeder","Spirit Summoner","Antidote Master","Time Envoy","Unicorn Trainer","Sandman","Karmic Healer","Carnivorous Plant Grower","Shinobi","Sigil Master","Gladiator","Animal Archivist","Famous Bard","Arcane Advisor","Magic Historian","Runemancer","Tree Guardian","Ritual Master","Village Defender","Circus Trainer","Ink Maker","Perfumer","Cartographer","Master Brewer","Metamorph","Warlock","Assassin","Paladin","Templar","Rune Master","Archdruid","Archmage","Golem Maker","Potion Master","Elementalist","Portal Master","Apothecary","Priest","Alchemist","Calligrapher","Clockmaker","Inquisitor"};
 internal static readonly string[] UtilitiesIds={"SalleDesProfs","Chambre","Foyer","Appartements","SalleCommune","Prison","Stade","Observatoire","SalleDesTrophees","RefectoireLumineux"};
 internal static readonly string[] UtilitiesNames={"Staff Room","Bedroom","Lounge","Apartments","Common Room","Prison","Stadium","Observatory","Trophy Room","Light Refectory"};
 internal static readonly string[] RelicsIds={"Tableaux","Fenetre","GrosSablier","Telescope","HarpeMagique","VaseDeFleur","Chat","MachineACafe","Chaudron","Grimoire","Chaines","Pentacle","Blason","TropheeDeChasse","VitrailSacre","BanniereInquisition","BanniereOrc","BanniereAventurier","BannierePecore","TapisserieDemoniaque","LitABaldaquin","DragonVert","DragonNoir","DragonBlanc","DragonRouge","DragonBleu","DragonViolet","Araignee","CorneDAbondance","BocalLuciole","Phenix","Pegase","Balance","Astrolabe","Terrarium"};
 internal static readonly string[] RelicsNames={"Paintings","Window","Hourglass","Telescope","Magic Harp","Flower Vase","Cat","Coffee Machine","Cauldron","Grimoire","Chains","Pentacle","Coat of Arms","Hunting Trophy","Sacred Window","Inquisition Banner","Orc Banner","Adventurer Banner","Peasant Banner","Demonic Tapestry","Canopy Bed","Green Dragon","Black Dragon","White Dragon","Red Dragon","Blue Dragon","Purple Dragon","Spider","Cornucopia","Firefly Jar","Phoenix","Pegasus","Scales","Astrolabe","Terrarium"};
 internal static readonly string[] SkillsIds={"ANIMAUX","HERBORISME","DRUIDISME","HEROISME","SACREE","VINDICTE","ELEMENTS","PORTAIL","TEMPS","DEMONOLOGIE","NECROMANCIE","ASSASSINAT","RUNES","POTIONS","ENCHANTEMENT"};
 internal static readonly string[] SkillsNames={"Beasts","Herbalism","Druidism","Heroism","Sacred Magic","Retribution","Elements","Portals","Time","Demonology","Necromancy","Assassination","Runes","Potions","Enchantment"};
 internal static readonly string[] Tips={"Druidism 2","","Druidism 4","Heroism 1","","","Enchantment 2","","Necromancy 4","Heroism 2","","Necromancy 1, Herbalism 1","Beasts 1","Beasts 2","Assassination 1, Necromancy 1, Demonology 1","Necromancy 1, Sacred Magic 1","Beasts 1, Herbalism 1, Potions 1","Time 4","Druidism 3, Elements 2","Druidism 3, Beasts 2","Herbalism 3, Elements 2","Enchantment 1, Necromancy 1","Elements 2, Beasts 3","Heroism 1, Potions 1","Demonology 1, Portals 1","Assassination 1, Sacred Magic 1","","Sacred Magic 1","Retribution 1, Druidism 1","Druidism 4, Herbalism 3","Herbalism 1, Demonology 1","Enchantment 5, Heroism 2, Elements 1","Sacred Magic 2","Herbalism 2","Heroism 3, Elements 2, Herbalism 2","Enchantment 1","Heroism 1","Necromancy 1","Heroism 1, Elements 1","Herbalism 2, Sacred Magic 1","Time 2, Druidism 1, Sacred Magic 1","Assassination 4, Beasts 3, Potions 3","Beasts 2, Portals 2, Demonology 2","Heroism 2","Sacred Magic 2, Herbalism 3","Retribution 5, Demonology 5","Portals 4, Time 3","Necromancy 2, Assassination 1","Potions 2, Enchantment 1","","Druidism 3, Beasts 2","Beasts 3, Heroism 3","Portals 3, Elements 3","Time 4, Beasts 3","Necromancy 2, Portals 1, Herbalism 1","Heroism 2, Enchantment 1, Assassination 1","Retribution 2, Demonology 2","Time 2, Assassination 2","Enchantment 2, Demonology 2, Beasts 2","Elements 3, Necromancy 3, Heroism 3","Herbalism 3, Druidism 3, Runes 3","Time 2, Heroism 2","Druidism 2, Beasts 2","Enchantment 2, Herbalism 2","Enchantment 2, Potions 2","Druidism 2, Assassination 2","Runes 2, Assassination 2","Heroism 3, Demonology 3, Runes 3","Assassination 3, Elements 3","Beasts 2, Runes 2","Druidism 5, Portals 3","Elements 5, Time 4","Runes 4, Time 4","Portals 1, Runes 5, Retribution 1","Potions 4, Assassination 3, Druidism 1","Druidism 1","Retribution 1","Beasts 1, Elements 1","Runes 1, Herbalism 1","Elements 1, Potions 1","Heroism 1, Portals 1","Potions 4, Herbalism 2","Runes 3, Beasts 3","Demonology 4","Assassination 4","Sacred Magic 2, Heroism 4, Retribution 2","Sacred Magic 4, Elements 2, Heroism 4","Runes 4","Druidism 5","","Enchantment 4, Runes 1","Potions 4","Elements 4","Portals 4","Herbalism 3, Potions 3","Sacred Magic 3","Potions 3, Enchantment 3, Runes 3","Runes 3, Herbalism 1","Time 2","Retribution 4"};
 internal static readonly string[] Goals={"Grandmaster","Academic","Alumni","Builder","Diplomat","Explorer","University Crest"};
 internal static readonly string[] Maps={"Sewers","Temple","Citadel","Cavern","Interdimensional"};
 internal static readonly int[] RepLevels={10,40,65,80};
 internal static readonly int[] ManaLevels={2000,3000,5000};
 internal static readonly int[] Intake={5,20,30,40,60,80,90,100,115,130,150,175,200,225,250};
 internal static readonly int[] Alumni={20,30,70,85,100,110,120,130,140,150,160,175,190,200,225};
 internal static readonly int[] Diversity={8,12,15,20,25,30,35,40,45,50,55,60,65,70,75};
 internal static readonly int[] Buildings={8,12,18,22,30,32,35,38,40,42,45,48,50,55,60};
 internal static readonly int[] Wins={1,2,3,4,5,7,10,12,15,20};
 // Absent in older saves, which keep their original card grants.
 public bool DrawSpecialists;
 public bool OwesCard(int i)=>HasRoom(i)&&Given[i]<Ranks[i]&&(!DrawSpecialists||i<5);
 public bool Release,Limits,ArtifactLocks,DeathLink;
 public int PressureMode;
 public int Size,Goal,GradGoal,Wide,High,Battles;
 public int[] Ranks=new int[20],Given=new int[20],Levels=new int[20],Best=new int[15],WinsByMap=new int[5];
 public bool[] ExtraPermit=new bool[10],Relic=new bool[35],Focus=new bool[5];
 public int[] Active;
 public static int[] Selection(int size,bool careers=true,bool relics=true,bool factions=true,bool dungeons=true){
  int[] ends={165,175,210,300,320,335,350,365,380,395,405,420,450};
  int[] counts=size==0?new[]{40,10,10,10,0,0,0,0,0,0,0,5,0}:
    size==1?new[]{40,10,20,30,10,10,5,5,5,5,5,5,25}:null;
  var ids=Enumerable.Range(1,125).Where(x=>x<101||x>120||(x<=110?factions:careers)).ToList();
  for(int i=0,start=126;i<ends.Length;start=ends[i++]+1){
   if((i==2||i==10)&&!relics||i==3&&!careers||i==4&&!factions||i==11&&!dungeons)continue;
   ids.AddRange(Enumerable.Range(start,counts==null?ends[i]-start+1:counts[i]));
  }
  return ids.ToArray();
 }
 public bool Enabled(int id)=>!Release||Array.BinarySearch(Active,id)>=0;
 public bool Balanced,GearLocks;
 public int[] Targets=new int[7],Training=new int[4];
 public bool[] Equipment=new bool[10],Friends=new bool[5];
 public bool ArtifactMilestones;
 public void RecordArtifact(string id,Action<int> check){
  if(string.IsNullOrEmpty(id))return;
  int k=Array.IndexOf(RelicsIds,id);
  bool allowed=k<0||!ArtifactLocks||!Enabled(176+k)||Relic[k];
  if(ArtifactMilestones){
   if(allowed)Installed.Add(id);
  }else{
   if(Balanced)Installed.Add(id);
   if(k>=0&&allowed)check(176+k);
  }
 }
 public void CheckArtifactTotals(int count,Action<int> check){
  if(ArtifactMilestones){
   for(int i=0;i<Math.Min(35,Installed.Count)&&Enabled(176+i);i++)check(176+i);
  }
  for(int i=0;i<10;i++)if(count>=2*(i+1))check(396+i);
 }
 public HashSet<string> Installed=new HashSet<string>();
 public int Disciplines=>Best.Count(n=>n>=3);
 public int[] Results()=>new[]{CertifiedCount,Careers.Count,UtilityCount,Allies,Battles,Installed.Count,Disciplines};
 // Keep the original AP slot targets intact for reconnect validation.
 [NonSerialized] internal bool optionalBattles;
 internal void ApplyLocalGoal(string slot){
  optionalBattles=Balanced&&Goal==0&&Pool==null&&!string.IsNullOrEmpty(Key)&&Key==slot;
 }
 int TargetAt(int i)=>i==4&&optionalBattles?0:Targets[i];
 public bool MeetsTargets(){
  int[] actual=Results();
  for(int i=0;i<Targets.Length;i++)if(actual[i]<TargetAt(i))return false;
  return true;
 }
 public string Summary(bool second){
  string[] names={"upgrades","careers","utilities","allies","wins","artifacts","skills"};
  var actual=Results();var parts=new List<string>();
  for(int i=second?3:0;i<(second?7:3);i++)if(TargetAt(i)>0)parts.Add(actual[i]+"/"+TargetAt(i)+" "+names[i]);
  return string.Join("   ",parts.ToArray());
 }
 // A plan can arrive from any world. Allow early use on crowded campuses.
 public static readonly int[] Stages={5,10,20,30,45,60};
 internal static readonly int[] RoomFallback={8,12,18,25,35,45};
 public int NextStage(int stage)=>(Total*Stages[stage]+99)/100;
 public bool ReadyStage(int stage)=>!Balanced||Checks.Count>=NextStage(stage)||Rooms>=RoomFallback[stage];
 public int Available(int received,int axis){
  if(!Balanced)return received;
  int count=0;while(count<received&&count<3&&ReadyStage(count*2+axis))count++;
  return count;
 }
 public int WidthRank=>Available(Wide,0);
 public int HeightRank=>Available(High,1);
 public int RankGoal=>20+10*Size;
 public int CareerGoal=>20+10*Size;
 public int Allies=>Balanced?Friends.Count(x=>x):Enumerable.Range(0,5).Count(i=>Checks.Contains(102+2*i));
 public int CertifiedCount=>Checks.Count(x=>x>=76&&x<=95||x>=126&&x<=165);
 public int UtilityCount=>FacilitiesBuilt+Checks.Count(x=>x>=166&&x<=175);
 public int ColumnLimit=>!Limits||WidthRank>=3?999:7+3*WidthRank;
 public int FloorLimit=>!Limits||HeightRank>=3?999:5+3*HeightRank;
 public bool SizeAllowed(int columns,int floors)=>!Release||!Limits||columns<=ColumnLimit&&floors<=FloorLimit;
 public int CrestFragments,CrestRequired,CrestAvailable;
 public bool SameObjective(Progress other)=>ExpandedPool==other.ExpandedPool&&ArtifactMilestones==other.ArtifactMilestones&&Goal==other.Goal&&GradGoal==other.GradGoal&&
  ClassroomTarget==other.ClassroomTarget&&CrestRequired==other.CrestRequired&&CrestAvailable==other.CrestAvailable;
 public void ReceiveFragment(Action<int> addGold){
  if(!IsValidItem(135))throw new InvalidOperationException("Unexpected crest fragment.");
  addGold(50);
  CrestFragments++;
 }
 public int ClassroomTarget=20;
 public int CreditedRooms=>Built.Count(b=>b)+Math.Min(ClassroomTarget-5,AdvancedBuilt);
 public bool FullGoal(){
  if(Graduated<GradGoal)return false;
  bool faculty=Built.All(b=>b)&&AdvancedBuilt==15;
  switch(Goal){
   case 0:return Balanced?Built.All(b=>b)&&AdvancedBuilt>=ClassroomTarget-5&&MeetsTargets():faculty&&CertifiedCount>=RankGoal&&UtilityCount>=10&&Careers.Count>=CareerGoal;
   case 1:return faculty&&CertifiedCount>=RankGoal;
   case 2:return Careers.Count>=CareerGoal;
   case 3:return faculty&&UtilityCount>=15;
   case 4:return Allies>=3;
   case 5:return Battles>=5;
   case 6:return CrestRequired>0&&CrestFragments>=CrestRequired;
   default:return false;
  }
 }
 public string Objective(){

  string ranks=CertifiedCount+"/"+RankGoal+" upgrades";
  string jobs=Careers.Count+"/"+CareerGoal+" careers";
  switch(Goal){
   case 0:return Balanced?Summary(false):ranks+"   "+UtilityCount+"/10 utilities   "+jobs;
   case 1:return ranks;
   case 2:return jobs;
   case 3:return UtilityCount+"/15 utilities";
   case 4:return Allies+"/3 factions at 50";
   case 6:return CrestFragments+"/"+CrestRequired+" fragments   "+CrestAvailable+" in pool";
   default:return Battles+"/5 dungeon wins";
  }
 }
 internal static int UpgradeCheck(int i,int rank)=>rank==1?76+i:126+i+20*(rank-2);
 public void Assess(int i,Action<int> check){
  if(!HasRoom(i))return;
  for(int n=1;n<=Math.Min(Ranks[i],Levels[i]);n++)check(UpgradeCheck(i,n));
 }
 public void WinFight(int map,Action<int> check){
  Battles++;
  if(map>=0&&map<5){WinsByMap[map]++;check(416+map);}
  for(int i=0;i<10;i++)if(Battles>=Wins[i])check(406+i);
 }
 public void Milestones(Action<int> check){
  for(int i=0;i<15;i++){
   if(Admitted>=Intake[i])check(336+i);
   if(Graduated>=Alumni[i])check(351+i);
   if(Careers.Count>=Diversity[i])check(366+i);
   if(Rooms>=Buildings[i])check(381+i);
   if(Mana[i%5]>=ManaLevels[i/5])check(321+i);
   if(Best[i]>=3)check(421+i);
   if(Best[i]>=5)check(436+i);
  }
 }
}}
