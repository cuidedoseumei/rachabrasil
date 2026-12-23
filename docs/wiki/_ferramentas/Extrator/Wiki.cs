// Números para os artigos da wiki: peças, pistas, etapas da carreira e estudos de compra.
// Uso (dentro desta pasta): dotnet run -c Release wiki <pasta-de-saida>
using System;using System.IO;using System.Collections.Generic;using System.Linq;using System.Reflection;using System.Threading.Tasks;
using RachaBrasil.Data;using RachaBrasil.Garage;using RachaBrasil.Physics;using RachaBrasil.Career;using RachaBrasil.Tuning;
public static class Wiki{
 static GameDatabase db;static TrackData velo;
 static string dir;
 static void Save(string n,object o){File.WriteAllText(Path.Combine(dir,n),System.Text.Json.JsonSerializer.Serialize(o));Console.WriteLine(n);}
 static RunResult Run(CarBuild b,TrackData t,RaceDistance d){return CarPhysicsCalculator.SimulateRun(CarPhysicsCalculator.BuildSpec(b,t),d,DriverProfile.Ideal(),RunOptions.Prediction());}
 static object Sum(CarBuild b,TrackData t=null){t=t??velo;var s=CarPhysicsCalculator.BuildSpec(b,t);var e=CarPhysicsCalculator.Evaluate(b,t,RaceDistance.M201);var d=e.dyno;var r=e.predictedRun;var r4=t.supports402?Run(b,t,RaceDistance.M402):null;
  return new{cv=d.peakPowerCv,cvRpm=d.peakPowerRpm,kgfm=d.peakTorqueKgfm,kgfmRpm=d.peakTorqueRpm,bar=d.peakBoostBar,cheia=d.fullBoostRpm,kg=b.WeightKg,t60=r.time60ft,t201=r.elapsedTime,v201=r.trapSpeedKmh,t402=r4?.elapsedTime,v402=r4?.trapSpeedKmh,risco=e.breakdown.totalRisk,falha=e.breakdown.mostLikelyFailure.ToLabel()};}
 static CarBuild Stock(string id){return CarBuild.CreateStock(db.GetAvailableCar(id),db);}
 static TuningManager Shop(CarBuild b){return new TuningManager(db,b,null,velo,RaceDistance.M201);}
 // A largada acertada para a pista, como a prévia da loja faz dos dois lados da comparação.
 static CarBuild L(CarBuild b){BuildPresets.TuneLaunch(b,velo,RaceDistance.M201);return b;}
 // Uma peça sozinha no carro original, medida como na prévia da loja: largada acertada antes e depois.
 static object First(string id){var car=db.GetAvailableCar(id);var baseB=L(Stock(id));
  var rows=new List<(PartData p,float dt,string s)>();var ps=db.parts.Where(p=>p.basePriceBRL>0).ToList();var res=new object[ps.Count];
  Parallel.For(0,ps.Count,i=>{var b=Stock(id);var m=Shop(b);string why;if(!m.BuyOrInstall(ps[i],out why)){res[i]=new{ps[i].id,nome=ps[i].displayName,slot=ps[i].slot.ToString(),nao=why};return;}
   res[i]=new{ps[i].id,nome=ps[i].displayName,slot=ps[i].slot.ToString(),preco=ps[i].GetPrice(car),r=Sum(L(b))};});
  return new{carro=id,original=Sum(baseB),pecas=res};}
 // Caminho de compra: a cada passo, a peça com mais ganho por real (só peças; pneu/peça de baixo risco), sem passar de 1% de quebra.
 static object Path_(string id,int budget,Func<PartData,bool> ok){var car=db.GetAvailableCar(id);var b=L(Stock(id));var steps=new List<object>();int spent=0;float t=Run(b,velo,RaceDistance.M201).elapsedTime;
  for(int k=0;k<14;k++){var ps=db.parts.Where(p=>p.basePriceBRL>0&&ok(p)&&b.GetPart(p.slot)!=p&&spent+p.GetPrice(car)<=budget).ToList();var sc=new (float g,float t,CarBuild b)[ps.Count];
   Parallel.For(0,ps.Count,i=>{var c=b.Clone();var m=Shop(c);string w;if(!m.BuyOrInstall(ps[i],out w)){sc[i]=(-1,0,null);return;}L(c);var e=CarPhysicsCalculator.Evaluate(c,velo,RaceDistance.M201);if(e.breakdown.totalRisk>.01f){sc[i]=(-1,0,null);return;}float n=e.predictedRun.elapsedTime;sc[i]=((t-n)/ps[i].GetPrice(car)*1000f,n,c);});
   int best=-1;for(int i=0;i<ps.Count;i++)if(sc[i].b!=null&&t-sc[i].t>0.02f&&(best<0||sc[i].g>sc[best].g))best=i;if(best<0)break;
   b=sc[best].b;int pr=ps[best].GetPrice(car);spent+=pr;steps.Add(new{ps[best].id,nome=ps[best].displayName,slot=ps[best].slot.ToString(),preco=pr,total=spent,ganho=t-sc[best].t,r=Sum(b)});t=sc[best].t;}
  return new{carro=id,passos=steps};}
 // Sequência fixa, na ordem dada, sempre com a largada acertada depois de cada passo. Marcadores:
 // @prep / @prep+ = preparador novato / experiente; @alcool, @metanol = combustível; @zero = volta ao original;
 // @kit:N = preparação pronta N (CarPrep); @bar:x @ponto:x @giro:x @dif:x @squat:x = só mexe nesse ajuste (sem acertar a largada).
 static object Seq(string id,params string[] ids){var car=db.GetAvailableCar(id);var b=L(Stock(id));var m=Shop(b);var l=new List<object>();int total=0;l.Add(new{nome="Original",preco=0,total,r=Sum(b)});
  foreach(var x in ids){string w="";string nome;int pr=0;float v=0;bool acerta=true;if(x.StartsWith("@")&&x.Contains(':'))v=float.Parse(x.Split(':')[1]);
   if(x=="@alcool"||x=="@metanol"){if(!m.SetFuel(x=="@alcool"?FuelType.Etanol:FuelType.Metanol,out w)){l.Add(new{nome=x,erro=w});continue;}nome=x=="@alcool"?"Álcool no tanque":"Metanol no tanque";}
   else if(x=="@zero"){b=L(Stock(id));m=Shop(b);total=0;nome="Original";}
   else if(x.StartsWith("@kit:")){b=BuildPresets.Create(db,car,(CarPrep)(int)v,EventClass.Livre,velo);m=Shop(b);total=0;nome=((CarPrep)(int)v).ToLabel();acerta=false;}
   else if(x.StartsWith("@")&&x.Contains(':')){acerta=false;nome=x;var t=b.tune;if(x.StartsWith("@bar"))t.boostBar=v;else if(x.StartsWith("@ponto"))t.ignitionTimingDeg=v;else if(x.StartsWith("@giro"))t.twoStepRpm=v;else if(x.StartsWith("@dif"))t.finalDrive=v;else if(x.StartsWith("@squat"))t.antiSquatPct=v;else if(x.StartsWith("@psi"))t.tirePressurePsi=v;TuningRules.ClampTune(b);}
   else if(x.StartsWith("@prep")){var j=m.StartPreparer(x=="@prep"?PreparerLevel.Novato:PreparerLevel.Experiente);if(j==null){l.Add(new{nome=x,erro="sem preparador"});continue;}j.RunToEnd();pr=j.CareerPrice;m.HirePreparer(j,out w);acerta=false;nome=x=="@prep"?"Preparador novato":"Preparador experiente";}
   else{var p=db.GetPart(x);if(p==null){l.Add(new{nome=x,erro="peça não existe"});continue;}if(!m.BuyOrInstall(p,out w)){l.Add(new{nome=x,erro=w});continue;}pr=p.GetPrice(car);nome=p.displayName;}
   if(acerta)L(b);total+=pr;l.Add(new{id=x,nome,preco=pr,total,r=Sum(b),pressao=b.tune.boostBar,ponto=b.tune.ignitionTimingDeg,doisStep=b.tune.twoStepRpm,categoria=CategoryRules.Classify(b).ToString(),avisos=CarPhysicsCalculator.Evaluate(b,velo,RaceDistance.M201).warnings.Select(z=>z.severity+": "+z.message).ToArray()});}
  return new{carro=id,passos=l};}
 // Dados de cada ficha de carro: as preparações prontas e as compras baratas medidas uma a uma.
 // Uso: dotnet run -c Release fichas <pasta> <parte> <partes>  (dá para rodar as partes ao mesmo tempo)
 public static int Fichas(string[] a,GameDatabase d){db=d;dir=a[1];velo=db.GetTrack("velopark");int k=int.Parse(a[2]),n=int.Parse(a[3]);var l=new List<object>();
  var ps=db.parts.Where(p=>p.basePriceBRL>0&&p.basePriceBRL<=5000&&p.slot!=PartSlot.Nitro).ToList();
  for(int i=k;i<db.cars.Count;i+=n){var c=db.cars[i];var b0=L(CarBuild.CreateStock(c,db));float t0=Run(b0,velo,RaceDistance.M201).elapsedTime;var g=new List<(float q,object o)>();
   foreach(var p in ps){var b=CarBuild.CreateStock(c,db);string w;if(!Shop(b).BuyOrInstall(p,out w))continue;L(b);var e=CarPhysicsCalculator.Evaluate(b,velo,RaceDistance.M201);float dt=t0-e.predictedRun.elapsedTime;if(dt<0.03f||e.breakdown.totalRisk>.01f)continue;int pr=p.GetPrice(c);g.Add((dt/pr,new{p.id,nome=p.displayName,slot=p.slot.ToString(),preco=pr,ganho=dt,risco=e.breakdown.totalRisk}));}
   l.Add(new{c.id,compras=g.OrderByDescending(x=>x.q).Take(12).Select(x=>x.o).ToArray(),preparos=((CarPrep[])Enum.GetValues(typeof(CarPrep))).Select(p=>{var b=BuildPresets.Create(db,c,p,EventClass.Livre,velo);return new{nome=p.ToLabel(),r=Sum(b)};}).ToArray()});}
  Save("fichas-"+k+".json",l);return 0;}
 public static int Main_(string[] a,GameDatabase d){db=d;dir=a[1];Directory.CreateDirectory(dir);velo=db.GetTrack("velopark");
  // peças: todos os campos diferentes do padrão
  var def=UnityEngine.ScriptableObject.CreateInstance<PartData>();var fs=typeof(PartData).GetFields(BindingFlags.Public|BindingFlags.Instance).Where(f=>f.FieldType.IsPrimitive||f.FieldType==typeof(string)||f.FieldType.IsEnum||f.FieldType==typeof(float[])).ToArray();
  Save("pecas.json",db.parts.Select(p=>fs.Where(f=>f.Name=="id"||f.Name=="slot"||f.Name=="basePriceBRL"||!Equals(f.GetValue(p),f.GetValue(def))).Select(f=>(k:f.Name,v:f.FieldType.IsEnum?(object)f.GetValue(p).ToString():f.GetValue(p))).Append((k:"selo",v:(object)PartStages.Of(p).ToLabel())).Append((k:"precisa",v:(object)PartStages.Needs(p))).ToDictionary(z=>z.k,z=>z.v)).ToArray());
  Save("kits.json",StageKits.All.Select(k=>new{k.id,nome=k.name,selo=k.stage.ToLabel(),texto=k.description,pecas=k.items.Select(i=>i.partIds.Select(db.GetPart).First(q=>q!=null)).Select(q=>new{q.id,nome=q.displayName,preco=q.basePriceBRL}).ToArray()}).ToArray());
  Save("grupos.json",Enumerable.Range(0,GameEnumExtensions.PartGroupCount).Select(g=>new{grupo=((PartGroup)g).ToLabel(),slots=((PartGroup)g).Slots().Select(s=>new{slot=s.ToString(),nome=s.ToLabel()}).ToArray()}).ToArray());
  var chev=Stock("chevettao_tubarao");var mex=BuildPresets.Create(db,chev.car,CarPrep.Mexido,EventClass.Livre,velo);
  Save("pistas.json",db.tracks.Select(t=>new{t.id,nome=t.displayName,local=t.location,t.supports201,t.supports402,t.supports804,freio201=t.shutdownLength201M,freio402=t.shutdownLength402M,freio804=t.shutdownLength804M,prep=t.prepLevel.ToString(),t.gripCoefficient,t.bumpiness,t.altitudeM,t.ambientTempC,t.isNoPrep,t.enforcesCategories,t.redLightDisqualifies,t.parachuteRequiredSpeedKmh,t.entryFeeBRL,t.basePrizeBRL,t.careerTier,
    tempos=new[]{CarPrep.Original,CarPrep.Mexido,CarPrep.TurboForte}.SelectMany(p=>new[]{"chevettao_tubarao","golzera_quadrado_ap"}.Select(c=>{var b=BuildPresets.Create(db,db.GetAvailableCar(c),p,EventClass.Livre,t);var r=Run(b,t,RaceDistance.M201);var q=t.supports402?Run(b,t,RaceDistance.M402):null;return new{carro=c,prep=p.ToLabel(),t60=r.time60ft,t201=r.elapsedTime,v201=r.trapSpeedKmh,t402=q?.elapsedTime,v402=q?.trapSpeedKmh};})).ToArray()}).ToArray());
  Save("etapas.json",CareerEvents.Create(db).Select(e=>new{nivel=e.level,etapa=e.stage,nome=e.name,pista=e.trackId,dist=(int)e.distance,entrada=e.entryFee,premio=e.prize,piloto=CareerEvents.SkillLabel(e.rivalSkill),e.playerEdge,e.pace,rua=e.street,
    ritmo=new[]{DrivetrainType.FWD,DrivetrainType.RWD,DrivetrainType.AWD}.Select(w=>RivalMatcher.StageTime(db,w,db.GetTrack(e.trackId),e.distance,e.pace)).ToArray()}).ToArray());
  if(a[0]=="rapido")return 0; // só catálogo, pistas e etapas: conferência em poucos segundos
  Save("primeira.json",new[]{"chevettao_tubarao","fusqueta_1600","golzera_quadrado_ap"}.Select(First).ToArray());
  velo=db.GetTrack("reta_011");Save("primeira_reta.json",new[]{"chevettao_tubarao","golzera_quadrado_ap"}.Select(First).ToArray());velo=db.GetTrack("velopark");
  Func<PartData,bool> semTurbo=p=>p.slot!=PartSlot.Turbina;
  Save("caminho.json",new[]{Path_("chevettao_tubarao",25000,semTurbo),Path_("fusqueta_1600",25000,semTurbo),Path_("golzera_quadrado_ap",25000,semTurbo)});
  velo=db.GetTrack("reta_011");Save("caminho_reta.json",new[]{Path_("chevettao_tubarao",25000,semTurbo),Path_("golzera_quadrado_ap",25000,semTurbo)});velo=db.GetTrack("velopark");
  // pneus: cada um na menor e na maior medida, no carro original
  Save("pneus.json",new[]{"velopark","reta_011"}.Select(tk=>{velo=db.GetTrack(tk);var o=new{pista=tk,carros=new[]{"chevettao_tubarao","golzera_quadrado_ap"}.Select(id=>new{carro=id,linhas=db.GetParts(PartSlot.Pneus).SelectMany(q=>{var ws=TireSizes.Allows(q)?TireSizes.WidthsFor(db.GetAvailableCar(id),q):new List<float>{0};return new[]{ws[0],ws[ws.Count-1]}.Distinct().Select(mm=>{var b=Stock(id);b.Install(mm>0?TireSizes.Create(q,mm):q);L(b);return new{q.id,nome=q.displayName,mm,preco=q.GetPrice(b.car),r=Sum(b,velo)};});}).ToArray()}).ToArray()};velo=db.GetTrack("velopark");return o;}).ToArray());
  // estudos de acerto no Chevettão
  var st=new Dictionary<string,object>();
  Func<string,CarPrep,string,float[],Action<CarBuild,float>,object> sweep=(c,p,n,xs,set)=>xs.Select(x=>{var b=BuildPresets.Create(db,db.GetAvailableCar(c),p,EventClass.Livre,velo);set(b,x);return new{x,r=Sum(b)};}).ToArray();
  float[] R(float f,float to,float s){var l=new List<float>();for(float x=f;x<=to+1e-4f;x+=s)l.Add((float)Math.Round(x,3));return l.ToArray();}
  st["diferencial_forte"]=sweep("chevettao_tubarao",CarPrep.AspiradoForte,"",R(2.8f,5.6f,.2f),(b,x)=>b.tune.finalDrive=x);
  st["diferencial_turbo"]=sweep("chevettao_tubarao",CarPrep.TurboForte,"",R(2.4f,5.2f,.2f),(b,x)=>b.tune.finalDrive=x);
  st["calibragem_mexido"]=sweep("golzera_quadrado_ap",CarPrep.TurboForte,"",R(6,30,2),(b,x)=>b.tune.tirePressurePsi=x);
  st["pressao_turbo"]=sweep("golzera_quadrado_ap",CarPrep.TurboDeRua,"",R(.4f,2.4f,.2f),(b,x)=>b.tune.boostBar=x);
  st["ponto"]=sweep("golzera_quadrado_ap",CarPrep.TurboDeRua,"",R(-8,10,1),(b,x)=>b.tune.ignitionTimingDeg=x);
  st["twostep"]=sweep("chevettao_tubarao",CarPrep.TurboForte,"",R(2500,7000,500),(b,x)=>b.tune.twoStepRpm=x);
  st["corte"]=sweep("chevettao_tubarao",CarPrep.AspiradoForte,"",R(5500,8500,250),(b,x)=>b.tune.revLimitRpm=x);
  st["antisquat"]=sweep("opalao_4100",CarPrep.TurboForte,"",R(50,150,10),(b,x)=>{b.Install(db.GetPart("four_link"));b.tune.antiSquatPct=x;});
  st["antisquat_noprep"]=R(50,150,10).Select(x=>{var t=db.GetTrack("reta_011");var b=BuildPresets.Create(db,db.GetAvailableCar("opalao_4100"),CarPrep.TurboForte,EventClass.Livre,t);b.Install(db.GetPart("four_link"));b.tune.antiSquatPct=x;return new{x,r=Sum(b,t)};}).ToArray();
  Save("acerto.json",st);
  // curvas de dinamômetro para os gráficos
  Func<CarBuild,object> curva=b=>{var d=CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(b,velo));return new{d.rpm,cv=d.powerCv,kgfm=d.torqueKgfm,roda=d.wheelPowerCv,bar=d.boostBar};};
  var gol=db.GetAvailableCar("golzera_quadrado_ap");
  Save("curvas.json",new{
   preparos=new[]{CarPrep.Original,CarPrep.Mexido,CarPrep.AspiradoForte,CarPrep.TurboForte}.Select(p=>new{nome=p.ToLabel(),c=curva(BuildPresets.Create(db,db.GetAvailableCar("chevettao_tubarao"),p,EventClass.Livre,velo))}).ToArray(),
   comandos=new[]{"comando_original","comando_272","comando_296"}.Select(p=>{var b=Stock("golzera_quadrado_ap");b.Install(db.GetPart(p));return new{nome=db.GetPart(p).displayName,c=curva(b)};}).ToArray(),
   turbinas=new[]{"turbina_pequena","turbina_media","turbina_grande_roletada"}.Select(p=>{var b=BuildPresets.Create(db,gol,CarPrep.TurboForte,EventClass.Livre,velo);b.Install(db.GetPart(p));b.tune.boostBar=1.5f;return new{nome=db.GetPart(p).displayName,c=curva(b),r=Sum(b)};}).ToArray()});
  // peso, medido só com as peças de alívio e lastro
  Save("peso.json",new[]{"chevettao_tubarao","golzera_quadrado_ap"}.Select(c=>new{carro=c,linhas=new string[]{null}.Concat(db.GetParts(PartSlot.Alivio).Select(q=>q.id)).Select(p=>{var b=Stock(c);if(p!=null){var q=db.GetPart(p);if(q==null)return null;b.Install(q);}return new{p,r=Sum(b)};}).ToArray()}).ToArray());
  Save("combustivel.json",new[]{FuelType.GasolinaPremium,FuelType.Etanol,FuelType.Metanol}.Select(f=>{var b=BuildPresets.Create(db,db.GetAvailableCar("golzera_quadrado_ap"),CarPrep.TurboForte,EventClass.Livre,velo);string w="";b.fuel=f;TuningRules.ClampTune(b);BuildPresets.TuneForTrack(b,velo);return new{f=f.ToString(),bar=b.tune.boostBar,ponto=b.tune.ignitionTimingDeg,r=Sum(b)};}).ToArray());
  return 0;}
 // Arquivo de sequências: uma por linha, "pista carro peça peça @prep ...".
 public static int Seqs(string[] a,GameDatabase d){db=d;dir=a[1];Directory.CreateDirectory(dir);var l=new List<object>();foreach(var line in File.ReadAllLines(a[2])){var p=line.Split(' ',StringSplitOptions.RemoveEmptyEntries);if(p.Length<3||p[0]=="#")continue;velo=db.GetTrack(p[0]);l.Add(new{pista=p[0],s=Seq(p[1],p.Skip(2).ToArray())});}Save(a.Length>3?a[3]:"sequencias.json",l);return 0;}
}
