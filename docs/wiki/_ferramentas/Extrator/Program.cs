using System;using System.IO;using System.Collections.Generic;using System.Globalization;using System.Threading.Tasks;
using RachaBrasil.Data;using RachaBrasil.Garage;using RachaBrasil.Physics;using RachaBrasil.Career;
public static class P{
 static string J(object o){return System.Text.Json.JsonSerializer.Serialize(o);}
 static RunResult Run(CarBuild b,TrackData t,RaceDistance d,float temp=-1f){var s=CarPhysicsCalculator.BuildSpec(b,t);var o=RunOptions.Prediction();o.tireTemp01=temp;return CarPhysicsCalculator.SimulateRun(s,d,DriverProfile.Ideal(),o);}
 public static int Main(string[] a){
  CultureInfo.DefaultThreadCurrentCulture=CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
  var db=StarterCatalog.CreateDatabase();var v=db.GetTrack("velopark");
  if(a[0]=="cars"){var l=new List<object>();foreach(var c in db.cars){var b=CarBuild.CreateStock(c,db);var r1=Run(b,v,RaceDistance.M201);var r2=Run(b,v,RaceDistance.M402);var s=CarPhysicsCalculator.BuildSpec(b,v);
    l.Add(new{c.id,name=c.displayName,year=c.year,price=c.priceBRL,tier=c.careerTier,mult=c.partsCostMultiplier,era=c.era.ToString(),engine=c.engine.engineName,cc=c.engine.displacementCc,cyl=c.engine.cylinders,cv=c.engine.nominalPowerCv,kgfm=c.engine.nominalTorqueKgfm,red=c.engine.redlineRpm,turbo=c.engine.factoryTurbo,bar=c.engine.factoryBoostBar,lim=c.engine.stockInternalsTorqueLimitKgfm,safe=c.engine.stockSafeBoostBar,drive=c.Drivetrain.ToString(),kg=c.chassis.curbWeightKg,front=c.chassis.frontWeightFraction,wb=c.chassis.wheelbaseM,cx=c.chassis.dragCoefficient,tw=c.chassis.stockTireWidthMm,twm=c.chassis.maxTireWidthMm,gears=c.gearbox.gearRatios,fd=c.gearbox.finalDrive,shift=c.gearbox.shiftTimeSec,gbx=c.gearbox.torqueCapacityKgfm,t60=r1.time60ft,t201=r1.elapsedTime,v201=r1.trapSpeedKmh,t402=r2.elapsedTime,v402=r2.trapSpeedKmh,carb=c.carbureted,locked=c.locked});}
   File.WriteAllText(a[1],J(l));Console.WriteLine(l.Count);return 0;}
  if(a[0]=="prep"){var c=db.GetAvailableCar(a[1]);var tasks=new List<Task<string>>();foreach(CarPrep p in Enum.GetValues(typeof(CarPrep))){
     var b=BuildPresets.Create(db,c,p,EventClass.Livre,v,RaceDistance.M201);var r=Run(b,v,RaceDistance.M201);var r2=Run(b,v,RaceDistance.M402);var s=CarPhysicsCalculator.BuildSpec(b,v);
     int cost=0;for(int i=0;i<GameEnumExtensions.PartSlotCount;i++){var q=b.GetPart((PartSlot)i);if(q!=null)cost+=q.GetPrice(c);}
     Console.WriteLine(p.ToLabel()+" cv "+s.dynoPeakPowerCv.ToString("F0")+" kg "+b.WeightKg.ToString("F0")+" pecas "+cost+" 60 "+r.time60ft.ToString("F3")+" 201 "+r.elapsedTime.ToString("F3")+" @ "+r.trapSpeedKmh.ToString("F0")+" 402 "+r2.elapsedTime.ToString("F3")+" @ "+r2.trapSpeedKmh.ToString("F0"));}return 0;}
  if(a[0]=="burn"){var c=db.GetAvailableCar(a[1]);var b=CarBuild.CreateStock(c,db);b.Install(db.GetPart(a[2]));
     for(int i=0;i<=20;i++){float t=i/20f;var s=CarPhysicsCalculator.BuildSpec(b,v);var r=Run(b,v,RaceDistance.M201,t);Console.WriteLine(t.ToString("F2")+" grip "+CarPhysicsCalculator.TireTempGripFactor(s,t).ToString("F4")+" 60 "+r.time60ft.ToString("F3")+" 201 "+r.elapsedTime.ToString("F3"));}
     return 0;}
  // Tempo de 201 m pela temperatura do pneu (de 5 em 5%): gera o burnout.json.
  if(a[0]=="burnjson"){var b=CarBuild.CreateStock(db.GetAvailableCar("chevettao_tubarao"),db);var l=new List<float>();for(int i=0;i<=20;i++)l.Add((float)Math.Round(Run(b,v,RaceDistance.M201,i/20f).elapsedTime,3));File.WriteAllText(a[1],J(new{_nota="Chevettão Tubarão original, pneu de rua, Tchê Park, 201 m; temperatura do pneu na largada de 0 a 100%, de 5 em 5. Refazer com: burnjson <arquivo>",t201=l}));return 0;}
  if(a[0]=="tires"){foreach(var p in db.GetParts(PartSlot.Pneus)){float t=.05f,o=0,h=0;var b=CarBuild.CreateStock(db.GetAvailableCar("chevettao_tubarao"),db);b.Install(p);var s=CarPhysicsCalculator.BuildSpec(b,v);float n=0,ti=-1,tf=-1;while(n<15f){t=CarPhysicsCalculator.UpdateBurnoutTemp(s,t,1f,1/120f,ref o);n+=1/120f;if(ti<0&&t>=p.optimalTempMin)ti=n;if(tf<0&&t>p.optimalTempMax)tf=n;}
     Console.WriteLine(p.displayName+" zona "+p.optimalTempMin+"-"+p.optimalTempMax+" frio "+p.coldGripPenalty+" quente "+p.hotGripPenalty+" entra "+ti.ToString("F1")+"s sai "+tf.ToString("F1")+"s psi "+p.optimalPressurePsi+" mu "+p.baseMu);}return 0;}
  if(a[0]=="burnprep"){var c=db.GetAvailableCar(a[1]);var t0=db.GetTrack(a[3]);var b=BuildPresets.Create(db,c,(CarPrep)int.Parse(a[2]),EventClass.Livre,t0,RaceDistance.M201);Console.WriteLine(a[1]+" "+a[2]+" "+b.GetPart(PartSlot.Pneus).displayName+" "+a[3]);
     foreach(float t in new[]{0f,.05f,.2f,.35f,.5f,.6f,.7f,.8f,.9f,1f}){var r=Run(b,t0,RaceDistance.M201,t);Console.WriteLine("  "+t.ToString("F2")+" 60 "+r.time60ft.ToString("F3")+" 201 "+r.elapsedTime.ToString("F3"));}return 0;}
  if(a[0]=="grid"){var c=db.GetAvailableCar(a[1]);foreach(var t0 in db.tracks){var b=CarBuild.CreateStock(c,db);string l=t0.displayName;foreach(float t in new[]{0f,.05f,.3f,.6f,1f})l+=" | "+t+": "+Run(b,t0,RaceDistance.M201,t).elapsedTime.ToString("F3");Console.WriteLine(l);}return 0;}
  if(a[0]=="wiki"||a[0]=="rapido")return Wiki.Main_(a,db);if(a[0]=="fichas")return Wiki.Fichas(a,db);if(a[0]=="seq")return Wiki.Seqs(a,db);
  return 1;}
}
