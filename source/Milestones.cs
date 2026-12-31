using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversityAP {
 public sealed partial class Progress {
  public bool ExpandedPool;
  enum Stat {Admit,Graduate,Mana0,Mana1,Mana2,Mana3,Mana4,Ranks,Skills,Rep0,Rep1,Rep2,Rep3,Rep4,Utility,Cards,Gold,Prestige,Students,Years,Types,Placed,Animal,ActiveAnimals,Dragon,Bed,Decoration,Shelf,Utensil,Relic,General,Categories,Combined}
  static readonly Stat[] Metrics={Stat.Admit,Stat.Admit,Stat.Admit,Stat.Admit,Stat.Admit,Stat.Admit,Stat.Admit,Stat.Admit,Stat.Graduate,Stat.Graduate,Stat.Graduate,Stat.Graduate,Stat.Graduate,Stat.Graduate,Stat.Graduate,Stat.Graduate,Stat.Mana0,Stat.Mana0,Stat.Mana0,Stat.Mana0,Stat.Mana1,Stat.Mana1,Stat.Mana1,Stat.Mana1,Stat.Mana2,Stat.Mana2,Stat.Mana2,Stat.Mana2,Stat.Mana3,Stat.Mana3,Stat.Mana3,Stat.Mana3,Stat.Mana4,Stat.Mana4,Stat.Mana4,Stat.Mana4,Stat.Ranks,Stat.Ranks,Stat.Ranks,Stat.Ranks,Stat.Ranks,Stat.Skills,Stat.Skills,Stat.Skills,Stat.Skills,Stat.Skills,Stat.Rep0,Stat.Rep1,Stat.Rep2,Stat.Rep3,Stat.Rep4,Stat.Utility,Stat.Utility,Stat.Utility,Stat.Utility,Stat.Utility,Stat.Cards,Stat.Cards,Stat.Cards,Stat.Cards,Stat.Cards,Stat.Gold,Stat.Gold,Stat.Gold,Stat.Gold,Stat.Gold,Stat.Prestige,Stat.Prestige,Stat.Prestige,Stat.Prestige,Stat.Prestige,Stat.Students,Stat.Students,Stat.Students,Stat.Students,Stat.Years,Stat.Years,Stat.Years,Stat.Years,Stat.Years,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Types,Stat.Placed,Stat.Placed,Stat.Placed,Stat.Placed,Stat.Placed,Stat.Placed,Stat.Placed,Stat.Placed,Stat.Animal,Stat.Animal,Stat.Animal,Stat.Animal,Stat.Animal,Stat.Animal,Stat.Animal,Stat.Animal,Stat.ActiveAnimals,Stat.ActiveAnimals,Stat.ActiveAnimals,Stat.Dragon,Stat.Dragon,Stat.Dragon,Stat.Bed,Stat.Bed,Stat.Bed,Stat.Decoration,Stat.Decoration,Stat.Decoration,Stat.Decoration,Stat.Decoration,Stat.Decoration,Stat.Shelf,Stat.Shelf,Stat.Shelf,Stat.Utensil,Stat.Utensil,Stat.Relic,Stat.Relic,Stat.Relic,Stat.Relic,Stat.General,Stat.General,Stat.General,Stat.General,Stat.General,Stat.General,Stat.Categories,Stat.Categories,Stat.Categories,Stat.Categories,Stat.Categories,Stat.Combined,Stat.Combined,Stat.Combined,Stat.Combined,Stat.Combined,Stat.Combined};
  static readonly int[] Goals130={300,400,500,600,700,800,900,1000,250,300,350,400,450,500,550,600,10000,25000,50000,100000,10000,25000,50000,100000,10000,25000,50000,100000,10000,25000,50000,100000,10000,25000,50000,100000,10,20,30,40,50,3,6,9,12,15,100,100,100,100,100,5,8,10,12,15,100,200,300,400,500,25000,50000,100000,150000,200000,100,150,200,250,300,75,100,125,150,20,30,40,50,60,36,38,40,42,44,46,48,50,52,54,56,58,60,25,30,35,40,45,50,55,60,1,2,3,4,5,6,7,8,2,4,6,1,2,3,1,2,3,2,4,6,8,10,12,1,2,3,1,2,1,2,3,4,2,4,6,8,10,12,3,4,5,6,7,50000,100000,200000,300000,400000,500000};
  static readonly int[] Categories130={10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,10,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,7,2,2,2,2,2,5,5,5,5,5,8,8,8,8,8,3,3,3,3,3,11,11,11,11,11,11,11,11,11,11,11,11,11,11,11,10,10,10,10,11,11,11,11,11,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,12,12,12,12,12,12,12,12,12,12,12,12,12,12,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,6,7,7,7,7,7,7};
  static readonly int[] StandardExtra={360,364,371,372,373,374,375,376,387,388,389,196,197,198,199,200,201,202,203,204,205,206,207,208,209,210,401,402,403,404,405};
  static readonly HashSet<int> ExtendedOnly=new HashSet<int>{457,458,465,466,470,474,478,482,486,491,496,506,511,516,521,525,530,541,542,543,550,551,558,559,562,565,574,583,589,599,600};
  static readonly Dictionary<string,int> SlotType=new Dictionary<string,int>(StringComparer.Ordinal){
   {"GOB_BobineTesla",1},
   {"GOB_Transmutateur",1},
   {"GOB_Tourelle",6},
   {"GOB_PresseAImprimer",1},
   {"GOB_Telegraphe",1},
   {"GOB_Climatoradiateur",1},
   {"GOB_GenerateurAPlasma",1},
   {"GOB_DragonMecaGobelin",0},
   {"GOB_Exterminateur",0},
   {"GOB_MecaBaveux",0},
   {"GOB_Fourneau",5},
   {"Tableaux",6},
   {"Chaines",6},
   {"Pentacle",6},
   {"Blason",6},
   {"TropheeDeChasse",6},
   {"BouclierEtArmes",6},
   {"VitrailSacre",6},
   {"BanniereInquisition",6},
   {"BanniereMal",6},
   {"BanniereOrc",6},
   {"BanniereAventurier",6},
   {"BannierePecore",6},
   {"TapisserieDemoniaque",6},
   {"Fenetre",6},
   {"GrosSablier",6},
   {"LitABaldaquin",3},
   {"Lieres",6},
   {"PortraitEleve",6},
   {"Banniere",6},
   {"DragonVert",0},
   {"DragonNoir",0},
   {"DragonBlanc",0},
   {"DragonRouge",0},
   {"DragonTurquoise",0},
   {"DragonBleu",0},
   {"DragonViolet",0},
   {"EpeeArthur",1},
   {"CoffreABras",1},
   {"Araignee",6},
   {"BernardLHermite",4},
   {"Telescope",1},
   {"HarpeMagique",1},
   {"CorneDAbondance",5},
   {"HorlogeSymboles",6},
   {"De20",4},
   {"Poisson",0},
   {"BocalLuciole",1},
   {"LivreTentacule",1},
   {"Vautour",0},
   {"Milaile",0},
   {"VaseDeFleur",4},
   {"StatuetteGrotesque",4},
   {"Tambour",1},
   {"DragonFeerique",0},
   {"Faune",0},
   {"OtarieBaveuse",0},
   {"Serpent",0},
   {"Crevette",0},
   {"Phenix",0},
   {"Chat",0},
   {"ChatBlanc",0},
   {"Pegase",0},
   {"ChienOrc",0},
   {"ArmureMagique",1},
   {"Balance",4},
   {"MachineACafe",4},
   {"Parkofite",4},
   {"Porte",1},
   {"CristalKaydarine",1},
   {"Astrolabe",1},
   {"Gauffres",5},
   {"Raclettes",5},
   {"Chaudron",5},
   {"ServiceEnBois",5},
   {"BoiteChauffante",5},
   {"Terrarium",2},
   {"Bucher",1},
   {"ArmoirePharmacie",2},
   {"CollectionBoules",2},
   {"LicorneEnPot",1},
   {"Mandragorc",1},
   {"Tentacule",1},
   {"GolemInacheve",1},
   {"Alambique",1},
   {"Grimoire",1},
   {"Totem",1},
   {"Schemas",6},
   {"PlanchesHerboriste",6},
   {"PierreRunique",1},
   {"EtagereComposants",2},
   {"EtagereBibliotheque",2},
   {"VitrineTrophees",2},
   {"StatueHeroique",1},
   {"AutelConsacre",1},
   {"CalendrierLunaire",6},
   {"LitCercueil",3},
   {"Ratelier",1},
   {"PlanteCarnivore",1},
   {"Oeil",1},
   {"NidOiseau",0},
   {"AnimalEnBoite",0},
   {"EntSapin",1},
   {"Grochon",0},
   {"LitDevoreur",3},
   {"ArcElfique",6},
   {"PeintureOrc",6},
   {"LitOrc",3},
   {"LitVegetal",3},
   {"LitMedicalise",3},
   {"LitDeLaRepentance",3},
   {"BouleDeCristal",4},
   {"ChapeauMagique",4},
   {"CraneBougie",4},
   {"ComposantesRituelles",4}
  };
  public static int[] ExpandedSelection(int size,bool careers,bool artifacts,bool factions,bool dungeons){
   var ids=Selection(size,careers,artifacts,factions,dungeons).ToList();
   if(size==0)return ids.ToArray();
   if(size==1)foreach(int i in StandardExtra)
    if(artifacts||!(i>=196&&i<=210||i>=401&&i<=405))ids.Add(i);
   for(int n=451;n<=600;n++){
    int c=LateCategory(n);
    if(size==1&&ExtendedOnly.Contains(n)||!artifacts&&(c==6||c==12)||!factions&&c==8)continue;
    ids.Add(n);
   }
   ids.Sort();
   return ids.ToArray();
  }
  public static int LateCategory(int n)=>Categories130[n-451];
  readonly double[] current=new double[(int)Stat.Combined+1];
  public static bool IsAnimal(string id){int t;return id!=null&&SlotType.TryGetValue(id,out t)&&t==0;}
  public void LateReputation(int faction,float value){
   if(ExpandedPool)current[(int)Stat.Rep0+faction]=value;
  }
  public void LateTick(int cards,double gold,double prestige,int enrolled,int year,int installed,int animals,Action<int> check){
   if(!ExpandedPool||Size==0)return;
   current[(int)Stat.Admit]=Admitted;
   current[(int)Stat.Graduate]=Graduated;
   for(int i=0;i<5;i++)current[(int)Stat.Mana0+i]=Mana[i];
   current[(int)Stat.Combined]=Mana.Sum();
   current[(int)Stat.Ranks]=CertifiedCount;
   current[(int)Stat.Skills]=Best.Count(x=>x>=5);
   current[(int)Stat.Utility]=UtilityCount;
   current[(int)Stat.Cards]=cards;
   current[(int)Stat.Gold]=gold;
   current[(int)Stat.Prestige]=prestige;
   current[(int)Stat.Students]=enrolled;
   current[(int)Stat.Years]=year;
   current[(int)Stat.Types]=Installed.Count;
   current[(int)Stat.Placed]=installed;
   current[(int)Stat.ActiveAnimals]=animals;
   current[(int)Stat.Dragon]=0;
   Array.Clear(bySlot,0,7);
   foreach(string id in Installed){
    int t;if(!SlotType.TryGetValue(id,out t))continue;
    bySlot[t]++;
    if(t==0&&(id.StartsWith("Dragon",StringComparison.Ordinal)||id=="GOB_DragonMecaGobelin"))current[(int)Stat.Dragon]++;
   }
   for(int i=0;i<7;i++)current[(int)SlotStats[i]]=bySlot[i];
   current[(int)Stat.Categories]=bySlot.Count(n=>n>0);
   for(int j=0;j<Metrics.Length;j++)
    if(current[(int)Metrics[j]]>=Goals130[j]&&!Checks.Contains(j+451)&&Enabled(j+451))check(j+451);
  }
  readonly int[] bySlot=new int[7];
  static readonly Stat[] SlotStats={Stat.Animal,Stat.General,Stat.Shelf,Stat.Bed,Stat.Relic,Stat.Utensil,Stat.Decoration};
  public string LateHint(int n){
   int j=n-451;var metric=Metrics[j];
   string s=((long)current[(int)metric])+"/"+Goals130[j]+"   /   ";
   switch(metric){
    case Stat.Animal:case Stat.Dragon:return s+"Animal slots: Bestiary, Common Room, Library";
    case Stat.ActiveAnimals:return s+"Keep animals placed at once";
    case Stat.Utensil:return s+"Refectory or Light Refectory";
    case Stat.Bed:return s+"Dormitory or Bedroom";
    case Stat.Decoration:return s+"Dormitory, Refectory or Crypt";
    case Stat.Shelf:return s+"Nature, Shadow or Arcane Room";
    case Stat.Relic:return s+"Staff Room or Trophy Room";
    case Stat.General:return s+"Light Room, Trophy Room or Common Room";
    case Stat.Types:case Stat.Categories:return s+"Different installations count even after removal";
    case Stat.Placed:return s+"Keep these installed at once";
    case Stat.Ranks:return s+"Upgrades with matching plans";
    case Stat.Skills:return s+"Different disciplines across all students";
    case Stat.Utility:return s+"Different utility rooms built";
    case Stat.Students:return s+"Currently enrolled";
    case Stat.Cards:return s+"Buy from any deck";
    case Stat.Gold:return s+"Total university gold earned";
    case Stat.Prestige:return s+"Current university prestige";
    case Stat.Years:return s+"University year";
    case Stat.Admit:return s+"Students admitted";
    case Stat.Graduate:return s+"Students graduated";
   }
   if(metric>=Stat.Rep0&&metric<=Stat.Rep4)return s+"Current faction reputation";
   int school=(int)metric-(int)Stat.Mana0;
   if(school>=0&&school<5&&!License[school])return s+"Unlock this deck";
   return s+"Earn mana through gameplay";
  }
 }
}
