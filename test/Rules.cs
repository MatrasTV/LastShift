using System; using System.IO; using System.Linq; using System.Collections.Generic; using LastShift;
int bad=0; void Is(string n, object a, object b){ var ok=Equals(a,b); if(!ok) bad++; Console.WriteLine($"{(ok?"ok  ":"FAIL")} {n}: {a}{(ok?"":" expected "+b)}"); }
var s=new Score();
Is("scav", s.Kill(Foe.Scav,false,10,0), "+100  Scav");
Is("pmc head 45m", s.Kill(Foe.Pmc,true,45,100), "+350  PMC, headshot, 45 m");
Is("streak 2", s.Kill(Foe.Scav,false,5,103), "+150  Scav, 2 in a row");
Is("streak ends", s.Kill(Foe.Raider,false,5,110), "+250  Raider");
Is("boss", s.Kill(Foe.Boss,true,5,200), "+2250  BOSS KILL, headshot");
Is("points", s.Points, 3100);
for(int i=0;i<500;i++) s.Fight(1);
Is("time capped", s.Points, 3100+240);
var w=s.WaveCleared(3,true); Is("wave", s.Points, 3340+750+500);
s.Factor*=1.5; s.Kill(Foe.Scav,false,5,500); Is("overtime", s.Points, 4590+150);
var r=s.Finish(true,DateTime.Now); Is("survived", r.Points, (int)(4740*1.25)); Is("counts",(r.Kills,r.Headshots,r.Bosses,r.Waves,r.Seconds),(6,2,1,3,500));
var p=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json"); var b=new ScoreBoard(p);
Is("empty board", b.Load().Count,0);
for(int i=1;i<=12;i++) b.Add(r with {Points=i*100, When=DateTime.Now.AddSeconds(i)});
Is("ten kept", b.Load().Count,10); Is("best first", b.Load()[0].Points,1200); Is("too low", b.Add(r with {Points=50}),0); Is("second", b.Add(r with {Points=1150}),2); File.Delete(p);
var calm=new Moment(1,30,1,99,0,false,1,false,60,5,20,0,.5f);
float F(Perk k, Moment m)=>MathF.Round(PerkRules.ShotFactor(new HashSet<Perk>{k},m),3);
Is("nothing", PerkRules.ShotFactor(new HashSet<Perk>(),calm),1f);
foreach(var (k,m,on,off) in new (Perk,Moment,float,float)[]{
 (Perk.Berserker,calm with{Health=.25f},1.75f,1),(Perk.Untouched,calm,1.4f,1.4f),(Perk.LastRounds,calm with{Rounds=3},2,1),(Perk.FirstStrike,calm with{SinceLastShot=3},2.5f,1),
 (Perk.Adrenaline,calm with{SinceKill=2,Streak=9},1.75f,1),(Perk.LowProfile,calm with{Crouched=true},1.35f,1),(Perk.Rooted,calm with{Speed=0},1.3f,1),(Perk.RunAndGun,calm with{Speed=3},1.45f,1),
 (Perk.LuckyShot,calm with{Roll=.05f},4,1),(Perk.Precision,calm with{SemiAuto=true},1.5f,1),(Perk.HotStart,calm with{WaveAge=5},2,1),(Perk.ClosingTime,calm with{EnemiesLeft=2},2,1),
 (Perk.CloseQuarters,calm with{Nearest=5},1.6f,1),(Perk.Marksman,calm with{Nearest=40},1.7f,1),(Perk.Snowball,calm with{WavesCleared=5},1.4f,1)}){ Is(k+" on",F(k,m),on); Is(k+" off",F(k,calm),off); }
Is("untouched when hurt",F(Perk.Untouched,calm with{Health=.5f}),1f);
Is("fresh run first shot (infinite)",F(Perk.FirstStrike,calm with{SinceLastShot=float.PositiveInfinity}),2.5f);
Is("unique names", GunList.All.Select(g=>g.Name).Distinct().Count(), GunList.All.Length);
Is("steps", string.Join(",",GunList.All.GroupBy(g=>g.Step).Select(g=>g.Count())), "15,16,19,18,22,27,24");
string P(string t)=>System.Text.RegularExpressions.Regex.Replace(t,"<[^>]+>","").Replace("\n"," | ");
Is("ammo",P(AmmoText.Describe("M855A1",49,44,1)),"M855A1 | 49 damage, 44 penetration | Good up to armor class 4");
Is("buckshot",P(AmmoText.Describe("Buck",37,1,8)),"Buck | 8 x 37 damage, 1 penetration | Weak against armor");
Is("best",P(AmmoText.Describe("X",70,70,1)),"X | 70 damage, 70 penetration | Good up to armor class 6");
string K(params string[] kinds)=>string.Join(",",HealOrder.Pick(kinds.Select((k,n)=>(Id:$"{n}",k)).ToDictionary(x=>x.Id,x=>x.k)).Select(x=>x??"-"));
Is("keys start",K(HealOrder.Ai2,HealOrder.Bandage,HealOrder.Tourniquet,HealOrder.Tourniquet),"0,2,1");
Is("keys car kit",K(HealOrder.CarKit,HealOrder.Tourniquet,HealOrder.Tourniquet),"0,1,2");
Is("keys calok",K(HealOrder.Ifak,HealOrder.Calok,HealOrder.Tourniquet),"0,1,2");
Is("keys splint",K(HealOrder.Ifak,HealOrder.Calok,HealOrder.Tourniquet,HealOrder.Splint),"0,1,3");
Is("keys grizzly",K(HealOrder.Grizzly,HealOrder.Calok,HealOrder.Calok,HealOrder.Propital),"0,1,3");
Is("keys calok gone",K(HealOrder.Ifak,HealOrder.Tourniquet,HealOrder.Splint),"0,1,2");
Is("keys one left",K(HealOrder.Tourniquet),"-,0,-");
Is("keys nothing",K(),"-,-,-");
var call=new RollCall(); call.Want("boss"); call.Want("scav"); call.Want("scav"); call.Want("scav");
call.See("a","scav"); call.See("b","scav"); call.See("a","scav");
Is("roll missing",string.Join(",",call.Missing()),"boss,scav");
call.See("c","boss"); Is("roll boss came",string.Join(",",call.Missing()),"scav");
call.See("d","scav"); call.See("e","scav"); Is("roll one too many",$"{call.Missing().Count} {call.Seen} {call.Expected}","0 5 4");
call.Clear(); call.Want("scav"); call.Want("scav"); call.See("x","scav"); call.StopWaiting(); Is("roll gave up",$"{call.Missing().Count} {call.Expected}","0 1");
var camp=new CampingRules(); void Stay(float seconds, float x=0, float y=0, float z=0){ for(float t=0;t<seconds-.01f;t+=.25f) camp.Tick(x,y,z,.25f); }
camp.Tick(0,0,0,.25f); Stay(24.5f); Is("camp quiet",(camp.Warns,camp.Stacks),(false,0));
Stay(1); Is("camp warns",(camp.Warns,camp.Stacks,camp.SecondsLeft),(true,0,10));
Stay(10); Is("camp first stack",(camp.Stacks,camp.DamagePerSecond),(1,2f));
Stay(10); Is("camp stacks up",camp.Stacks,3);
Stay(5,4); Is("camp 4 m aside keeps stacking",(camp.Stacks,camp.ToGo),(4,3f));
Stay(200); Is("camp most",camp.Stacks,CampingRules.MostStacks);
camp.Tick(0,0,6.9f,.25f); Is("camp not far enough",camp.Stacks,CampingRules.MostStacks);
camp.Tick(0,0,7.1f,.02f); Is("camp cleared at once",(camp.Warns,camp.Stacks),(false,0));
Stay(36,0,0,7.1f); Is("camp new spot counts too",camp.Stacks,1);
camp.Tick(0,3,7.1f,.02f); Is("camp other floor",camp.Stacks,0);
camp.Reset(); camp.Tick(50,0,0,.02f); for(int i=0;i<480;i++) camp.Tick(50+3*MathF.Sin(i*.25f),0,0,.25f); Is("camp strafing does not help",camp.Stacks,CampingRules.MostStacks);
camp.Reset(); var most=0; for(int i=0;i<480;i++){ camp.Tick(i*.25f*1.5f,0,0,.25f); most=Math.Max(most,camp.Stacks+(camp.Warns?1:0)); } Is("camp walking is fine",most,0);
camp.Reset(); Is("camp reset",(camp.Warns,camp.Stacks),(false,0));
foreach(var (n,x,y,z,on) in new[]{("yard spawn",10.5f,0f,-43.6f,true),("gate_o spawn",12.6f,1.2f,52.7f,true),("gate_o spawn 2",10.2f,1.1f,58.8f,true),("office upstairs",15.2f,4.6f,47.5f,false),("office ground",20f,1.1f,44f,false),
 ("main hall",8.1f,.1f,-8.6f,false),("hall by the yard door",16.7f,.1f,-35f,false),("yard lobby",16f,.1f,-39f,false),("lab corridor",30f,0f,-39.5f,false),("gate 13 hall",45f,.2f,-48f,false),("gate m tunnel",-19.3f,.3f,-38.5f,false),("office stairs",9f,2.8f,42.5f,false),("north west hall",2f,1.1f,63f,false)}) Is("closed: "+n,ClosedAreas.Contain(x,y,z),on);
string Kl(Cause c,string who=null,bool self=false,string gun=null,string ammo=null,string part=null,float m=0,float h=-1)=>P(KillerText.Describe(c,who,self,gun,ammo,part,m,h));
Is("killer shot",Kl(Cause.Shot,"Vasya (Scav)",false,"AKM","PS","head",23.4f,.42f),"KILLED BY | Vasya (Scav) | AKM, PS | Hit in the head  -  23 m away  -  had 42% health left");
Is("killer died too",Kl(Cause.Shot,"Killa",false,"RPK-16",null,"chest",5,0),"KILLED BY | Killa | RPK-16 | Hit in the chest  -  5 m away  -  died too");
Is("killer hammer",Kl(Cause.Melee,"Tagilla",false,"Dead Blow",null,"chest",1,1),"KILLED BY | Tagilla | Dead Blow | Hit in the chest  -  1 m away  -  had 100% health left");
Is("killer blast",Kl(Cause.Blast,"Bob (USEC)",false,"M4A1","M855","chest",12,1),"KILLED BY | Bob (USEC) | Explosion | 12 m away  -  had 100% health left");
Is("killer own grenade",Kl(Cause.Blast,"Me",true),"KILLED BY | YOURSELF | Your own explosion");
Is("killer camping",Kl(Cause.Camping,"Vasya (Scav)"),"KILLED BY | CAMPING | You stayed around the same spot for too long");
Is("killer bled",Kl(Cause.Bleeding,"Vasya (Scav)",false,"AKM","PS","head",40,1),"KILLED BY | Vasya (Scav) | You bled out after their hit | 40 m away  -  had 100% health left");
Is("killer nobody",Kl(Cause.Bleeding),"KILLED BY | BLOOD LOSS"); Is("killer unknown",Kl(Cause.Unknown),"KILLED BY | SOMETHING UNKNOWN");
Is("legacy score request", LastShiftServer.Prapor.Message(null,true,100,1,1,1000).EndsWith("100 points, 1 wave cleared, 1 kill. 1,000 roubles."),true);
Is("Russian pay", LastShiftServer.Prapor.Message("ru",false,100,2,3,500).EndsWith("Пройдено волн: 2\nУбийств: 3\nВыплата: 500 руб."),true);
Strings.Russian=true;
Is("Russian card",Strings.Get("Tourniquet stash"),"Запас жгутов");
Is("unknown text",Strings.Get("Unknown gun"),"Unknown gun");
Is("Russian ammo",P(AmmoText.Describe("M855A1",49,44,1)),"M855A1 | Урон: 49, пробитие: 44 | Пробивает броню до класса 4");
var ru=new Score();
Is("Russian kill",ru.Kill(Foe.Pmc,true,45,100),"+350  ЧВК, в голову, 45 м");
Is("same points",ru.Points,350);
Is("Russian camping",Kl(Cause.Camping,""),"ПРИЧИНА СМЕРТИ | ШТРАФ ЗА КЕМПИНГ | Вы слишком долго не меняли позицию");
Strings.Russian=false;
Is("back to English",Strings.Get("Tourniquet stash"),"Tourniquet stash");
Console.WriteLine(bad==0?"ALL GOOD":bad+" FAILED");
