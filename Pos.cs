// R e a d m e
// -----------
// 
// # Printer Monitoring
// 
// ## Configuration
// 
// ### Custom Data Projector
// 
// Each projector to be managed must have the following Custom Data:
// 
// ```ini
// [Printer]
// name=printer1
// ;optional
// step=2.5 ;2.5 for large blocks, 0.5 for small ones
// type=axis ; axis or rotor
// ; optional XY limits for axis, expressed in steps
// minXStep=2
// maxXStep=12
// minYStep=1
// maxYStep=8
// componentStockThreshold=10 ;component threshold below which the printer stops waiting, 0 disables
// ; piston and rotor speeds
// rotorVelocityRPM=3
// pistonWorkingVelocity=0.5
// pistonHomingVelocity=1
// triggerblock=<nameoftriggerblock> ; a block (or group) that will enabled when printer start
// ```
// 
// ### Required Groups
// 
// | Field | Group Name |
// | --- | --- |
// | `pistonX` | `<name>_px` |
// | `pistonY` | `<name>_py` |
// | `pistonZ` | `<name>_pz` |
// | `rotorX` | `<name>_rx` |
// 
// An additional group named `<name>` can contain welders, sensors, and lights.
// 
// ### Custom Data Pistons
// 
// ```ini
// [Piston]
// min=0
// max=10
// reverse=true ;inverts piston operation, useful if mounted in reverse
// parallel=<name> ;the name of a parallel piston. the parallel piston will behave identically to this piston.
// ```
// 
// ### Light States
// 
// | State | Meaning | Lights |
// | --- | --- | --- |
// | `stop` | Printer stopped; in `axis` mode, X/Y are at the center of the scanning area and Z at 0. | Off |
// | `goHome` | Movement towards the initial position. | Flashing green |
// | `start` | Operational state: checking position and monitoring construction. | Flashing yellow |
// | `pause` | Actuator movement stopped by `pause()`. | Flashing blue |
// | `error` | The `collision` command stops pistons, rotor, and welders; in `axis` mode saves the current Z level for recovery. | Fixed red |
// | `waitForWelding` | Waiting for incomplete blocks detected on the grid to complete. | Flashing yellow |
// 
// ### Name
// The name must be unique, not contain brackets, `=`, or line breaks, and each printer must use a distinct grid. Printers without `name`, with duplicate names, or on the same grid are ignored and reported on the Programmable Block.
// 
// ### Type
// 
// #### axis
// Simple 3-axis printer. Home position has Z pistons at 0, while welding starts at maximum position. Pistons can be mounted in reverse using the `reverse` option.
// 
// #### rotor
// The `rotor` type printer consists of a central X rotor, a radial Y piston, and a Z piston. The Y piston is controlled by a sensor that extends when a block is detected and retracts when none is detected. The script controls the Z piston, waits for a rotor turn, and then increases the step. This type only works with small grids.
// 
// ### Projection Limits
// The optional `minXStep`, `maxXStep`, `minYStep`, and `maxYStep` values apply only to `axis` printers. They represent counts of `step` increments from the completely retracted piston position (step `0`); if not specified, the scan uses the full行程. Values are limited to reachable ranges.
// 
// ### Component Stock Threshold
// The script monitors component levels. If one or more essential components for construction are below the `componentStockThreshold` level, the printer stops. Setting the value to `0` only stops the printer if a terminal block is incomplete.
// 
// ## Commands
// 
// - `start <name>` starts monitoring the printer.
// - `pause <name>` pauses monitoring.
// - `stop <name>` stops monitoring and returns the printer to the home position.
// - `nextz <name>` selects the next Z level of an `axis` printer.
// - `prevz <name>` selects the previous Z level of an `axis` printer.
// - `collision <name>` warns the script of a collision between the welder and the ship. Use this command in a sensor.
// 
// ## Todo
// - Improve LCD support in log
// 
// 
// 
// Only blocks whose name contains [Pos] are considered. A single-surface display
// can route a category with this CustomData:
// 
// [Log]
// display = Debug
// 
// For blocks with multiple surfaces, configure each surface separately using its
// zero-based index:
// 
// [Log.1]
// display = Debug
// 
// [Log.3]
// display = Error
// 
// If no indexed sections are present, a multi-surface block uses surface 0 by
// default (and shows all categories unless [Log] display is set). Once an indexed
// section is present, only surfaces with their own [Log.N] display setting show
// logs; unconfigured surfaces stay blank. The display name must match a log
// category, such as Debug or Error. A single-surface display without a setting
// continues to show all categories.
// 
    public enum state
    {
        stop,
        goHome,
        start,
        pause,
        error,
        waitForWelding,
    }
    public enum typePrinter
    {
        axis,
        rotor
    }
    const int A=10;const float B=0.5f,C=3f,D=1f;public
 Program(){E=Echo;F=GridTerminalSystem;G.H=true;G.I=true;J.K=20;
List<IMyTerminalBlock>N=new List<IMyTerminalBlock>();F.GetBlocksOfType(N,O=>O.CustomName.IndexOf("[Pos]",StringComparison.
OrdinalIgnoreCase)>=0);P=new G(N);if(!string.IsNullOrEmpty(Storage)){MyIniParseResult Q;if(!R.TryParse(Storage,out Q)){P.S(
"Unable to parse Storage: "+Q.ToString());Storage="";return;}}T=R.Get("Printer","StateOfPrinter").ToString();Runtime.UpdateFrequency=
UpdateFrequency.Once;U=new W("[Printer]");}static System.Action<String>E;static IMyGridTerminalSystem F;List<c>d=new List<c>(),e=new
List<c>();List<string>f=new List<string>();bool g,h;static G P;static W U;Dictionary<string,k>l=new Dictionary<string,k>(
StringComparer.OrdinalIgnoreCase);MyIni R=new MyIni();string T="";TimeSpan m;public void
 Save
(){if(!string.IsNullOrEmpty(Storage)){MyIniParseResult Q;if(!R.TryParse(Storage,out Q)){P.S("Unable to parse Storage: '"+
Q.ToString()+"'"+Storage);Storage="";return;}}foreach(k n in l.Values){state q=n.o==state.start?state.pause:n.o;R.Set(s(n
.u),"StateOfPrinter",q.ToString());for(int w=0;w<n.ª.Length;w++)R.Set(s(n.u),"Step"+w,n.ª[w]);}Storage=R.ToString();}
public void
 Main
(string µ,UpdateType º){U.À("");m+=Runtime.TimeSinceLastRun;if(!h||m.TotalSeconds>=5){Á();h=true;m=TimeSpan.Zero;}List<
string>Â=new List<string>();List<k>Ä=Ã(Â);Å(µ,Ä);e.Clear();f.Clear();g=false;bool Æ=false;Dictionary<MyItemType,MyFixedPoint>Ç
=new Dictionary<MyItemType,MyFixedPoint>();for(int È=0;È<d.Count;È++){Ç[d[È].É]=d[È].Ê;}for(int Ë=0;Ë<Ä.Count;Ë++){k n=Ä[
Ë];bool Í=n.Ì();SortedDictionary<string,MyFixedPoint>Ð=Î(n.Ï);n.Ñ(Ð,Ç,(MyFixedPoint)n.Ò);if(n.o==state.start||n.o==state.
waitForWelding){n.Ó(this);}n.Ô();if(n.o==state.start){n.Õ?.ForEach(c=>(c as IMyFunctionalBlock).Enabled=true);}else{n.Õ?.ForEach(c=>(c
as IMyFunctionalBlock).Enabled=false);}bool Ö=(n.o==state.goHome)||(n.o==state.pause)||(n.o==state.start)||(n.o==state.
waitForWelding)||(n.o==state.error);n.Ø();Æ=Æ||Ö;U.À(n.u+": "+n.o+(Í?" (blueprint avanzato)":""));n.Ù();}if(!Æ)Runtime.UpdateFrequency
=UpdateFrequency.None;else Runtime.UpdateFrequency=UpdateFrequency.Update10;g=f.Count>0;for(int Ú=0;Ú<Â.Count;Ú++){P.S(
"Errore configurazione: "+Â[Ú]);}if(g){U.À("Unsupported blocks:");for(int w=0;w<f.Count;w++){U.À(f[w]);}}P.Û();P.Ü();}state á(string Ý,int Þ){
string ß=R.Get(s(Ý),"StateOfPrinter").ToString();if(string.IsNullOrEmpty(ß)&&Þ==1){ß=T;}state à;if(Enum.TryParse(ß,true,out à)
){return à;}if(!string.IsNullOrEmpty(ß)){P.S("Unable to parse StateOfPrinter for '"+Ý+"': "+ß);}return state.stop;}void æ
(string Ý,int[]ª){string â=s(Ý);for(int ã=0;ã<ª.Length;ã++){string ä=R.Get(â,"Step"+ã).ToString();if(string.IsNullOrEmpty
(ä)){ª[ã]=0;continue;}int å;if(int.TryParse(ä,out å)&&å>=0){ª[ã]=å;}else{P.S("Unable to parse Step"+ã+" for '"+Ý+"': "+ä)
;ª[ã]=0;}}}void Å(string µ,List<k>Ä){if(string.IsNullOrWhiteSpace(µ)){return;}int ç=µ.IndexOf(' ');if(ç<0){P.S(
"Usa: start <nome>, pause <nome>, stop <nome>, collision <nome>, nextz <nome> oppure prevz <nome>.");return;}string è=µ.Substring(0,ç).Trim().ToLowerInvariant();string Ý=µ.Substring(ç+1).Trim();List<string>é=new List<
string>(){"start","pause","stop","collision","nextz","prevz"};if(é.Contains(è)==false){P.S("Comando non riconosciuto: "+è);
return;}k n=null;for(int Ë=0;Ë<Ä.Count;Ë++){if(string.Equals(Ä[Ë].u,Ý,StringComparison.OrdinalIgnoreCase)){n=Ä[Ë];break;}}if(n
==null){P.S("Stampante non trovata o configurazione ambigua: "+Ý);return;}switch(è){case"start":Runtime.UpdateFrequency=
UpdateFrequency.Update10;n.ê();break;case"pause":Runtime.UpdateFrequency=UpdateFrequency.Update100;n.ë();break;case"stop":Runtime.
UpdateFrequency=UpdateFrequency.Update100;n.ì();break;case"collision":n.o=state.error;n.Ô();break;case"nextz":n.í(1);break;case"prevz":
n.í(-1);break;}}string s(string Ý)=>"Printer:"+Ý;void Á(){d.Clear();List<IMyTerminalBlock>î=new List<IMyTerminalBlock>();
F.GetBlocks(î);for(int ï=0;ï<î.Count;ï++){IMyTerminalBlock O=î[ï];int ð=O.InventoryCount;for(int ñ=0;ñ<ð;ñ++){List<
MyInventoryItem>ò=new List<MyInventoryItem>();O.GetInventory(ñ).GetItems(ò);for(int ó=0;ó<ò.Count;ó++){MyInventoryItem ô=ò[ó];if(ô.Type
.TypeId!="MyObjectBuilder_Component"){continue;}c õ=null;for(int ö=0;ö<d.Count;ö++){if(d[ö].É.Equals(ô.Type)){õ=d[ö];
break;}}if(õ==null){d.Add(new c(ô.Type,ô.Amount));}else{õ.Ê+=ô.Amount;}}}}}class ø{public string u;public IMyProjector Ï;}
SortedDictionary<string,MyFixedPoint>Î(IMyProjector ù){if(!ù.IsProjecting){return new SortedDictionary<string,MyFixedPoint>();}
SortedDictionary<string,MyFixedPoint>Ð=new SortedDictionary<string,MyFixedPoint>();foreach(var ú in ù.RemainingBlocksPerType){if(ú.Value
<=0){continue;}string û=ú.Key.ToString();int[]ü;if(!ý.þ(û,out ü)){f.Add(û);continue;}for(int ÿ=0;ÿ<ü.Length;ÿ+=2){string ā
=ý.Ā(ü[ÿ]);MyFixedPoint Ă=(MyFixedPoint)ü[ÿ+1]*ú.Value;if(Ð.ContainsKey(ā)){Ð[ā]+=Ă;}else{Ð.Add(ā,Ă);}}}foreach(
KeyValuePair<string,MyFixedPoint>ă in Ð){MyItemType Ą=MyItemType.MakeComponent(ă.Key);c ą=null;for(int È=0;È<e.Count;È++){if(e[È].É.
Equals(Ą)){ą=e[È];break;}}if(ą==null){e.Add(new c(Ą,ă.Value));}else{ą.Ê+=ă.Value;}}g=f.Count>0;return Ð;}List<k>Ã(List<string>
Â){List<IMyProjector>Ć=new List<IMyProjector>();F.GetBlocksOfType(Ć);List<ø>ć=new List<ø>();for(int Ĉ=0;Ĉ<Ć.Count;Ĉ++){
IMyProjector ù=Ć[Ĉ];if(string.IsNullOrWhiteSpace(ù.CustomData)||ù.CustomData.IndexOf("[Printer]",StringComparison.OrdinalIgnoreCase)
<0){continue;}MyIni ĉ=new MyIni();MyIniParseResult Ċ;if(!ĉ.TryParse(ù.CustomData,out Ċ)){Â.Add(ù.CustomName+
" ha Custom Data INI non valido: "+Ċ.ToString());continue;}string Ý=ĉ.Get("Printer","name").ToString().Trim();if(string.IsNullOrEmpty(Ý)){Â.Add(ù.
CustomName+" non ha un valore [Printer] name.");continue;}if(Ý.IndexOfAny(new char[]{'[',']','=','\r','\n'})>=0){Â.Add(ù.
CustomName+" ha un name non valido: "+Ý);continue;}string ċ;if(!Č(ĉ,out ċ)){Â.Add(ù.CustomName+
" ha parametri [Printer] non validi: "+ċ);continue;}ć.Add(new ø{u=Ý,Ï=ù});}Dictionary<string,int>č=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase
);Dictionary<long,int>Ď=new Dictionary<long,int>();for(int ď=0;ď<ć.Count;ď++){ø Đ=ć[ď];int đ;č.TryGetValue(Đ.u,out đ);č[Đ
.u]=đ+1;long Ē=Đ.Ï.CubeGrid.EntityId;Ď.TryGetValue(Ē,out đ);Ď[Ē]=đ+1;}List<k>Ä=new List<k>();for(int ď=0;ď<ć.Count;ď++){ø
Đ=ć[ď];if(č[Đ.u]>1){Â.Add("nome stampante duplicato '"+Đ.u+"'.");continue;}if(Ď[Đ.Ï.CubeGrid.EntityId]>1){Â.Add(
"più proiettori configurati condividono la stessa griglia ("+Đ.u+").");continue;}k n;if(!l.TryGetValue(Đ.u,out n)){n=new k(Đ.u,Đ.Ï);n.o=á(Đ.u,ć.Count);æ(Đ.u,n.ª);n.ē=n.o==state.
waitForWelding;n.Ĕ();l.Add(Đ.u,n);}n.Ï=Đ.Ï;Ä.Add(n);}return Ä;}static bool Č(MyIni R,out string ĕ){ĕ=null;if(R.ContainsKey("Printer",
"componentStockThreshold")){int Ė;if(!int.TryParse(R.Get("Printer","componentStockThreshold").ToString(),out Ė)||Ė<0){ĕ=
"componentStockThreshold deve essere un intero non negativo.";return false;}}string[]ė=new string[]{"rotorVelocityRPM","pistonWorkingVelocity","pistonHomingVelocity"};for(int Ę=0;Ę<
ė.Length;Ę++){string ę=ė[Ę];if(!R.ContainsKey("Printer",ę)){continue;}float Ě=R.Get("Printer",ę).ToSingle(float.NaN);if(
float.IsNaN(Ě)||float.IsInfinity(Ě)||Ě<=0){ĕ=ę+" deve essere un numero finito maggiore di zero.";return false;}}if(R.Get(
"Printer","type").ToString()!="rotor"){string[]ě=new string[]{"minXStep","minYStep"};string[]Ĝ=new string[]{"maxXStep","maxYStep"
};for(int ĝ=0;ĝ<ě.Length;ĝ++){int Ğ=0;int ğ=0;bool Ġ=R.ContainsKey("Printer",ě[ĝ]);bool ġ=R.ContainsKey("Printer",Ĝ[ĝ]);
if(Ġ&&(!int.TryParse(R.Get("Printer",ě[ĝ]).ToString(),out Ğ)||Ğ<0)){ĕ=ě[ĝ]+" deve essere un intero non negativo.";return
false;}if(ġ&&(!int.TryParse(R.Get("Printer",Ĝ[ĝ]).ToString(),out ğ)||ğ<0)){ĕ=Ĝ[ĝ]+" deve essere un intero non negativo.";
return false;}if(Ġ&&ġ&&Ğ>ğ){ĕ=ě[ĝ]+" non può superare "+Ĝ[ĝ]+".";return false;}}}return true;}class k{public string u;public
IMyProjector Ï;public state o;float Ģ=Program.C;public int Ò=Program.A;float ģ=Program.B,Ĥ=Program.D,ĥ=0,Ħ=0;HashSet<Vector3I>ħ=new
HashSet<Vector3I>(),Ĩ=new HashSet<Vector3I>();HashSet<MyItemType>ĩ=new HashSet<MyItemType>();Dictionary<string,int>Ī=new
Dictionary<string,int>();TimeSpan ī;bool Ĭ;public bool ē;public int[]ª=new int[]{0,0,0};int ĭ=0;int[]ğ=new int[]{0,0,0};List<
IMyShipWelder>Į=new List<IMyShipWelder>();List<IMyLightingBlock>į=new List<IMyLightingBlock>();List<IMySensorBlock>İ=new List<
IMySensorBlock>();ı Ĳ,ĳ,Ĵ;ĵ Ķ;float[]ķ=new float[3]{0f,0f,0f};typePrinter ĸ=typePrinter.axis;List<Vector2>Ĺ=new List<Vector2>();int?ĺ,
Ļ,ļ,Ľ;public List<IMyTerminalBlock>Õ=null;HashSet<string>ľ=new HashSet<string>();public k(string Ŀ,IMyProjector ù){this.u
=Ŀ;this.Ï=ù;ŀ();}public void ê(){if(!ŀ()){this.o=state.error;this.Ł(false);return;}this.o=state.start;this.Ĕ();ł(this.ģ);
this.Ń();this.Ł(true);this.Ø();this.İ.ForEach(ń=>ń.Enabled=true);if(this.ĸ==typePrinter.axis){Ņ();this.ğ[0]=this.Ĺ.Count;
this.ğ[1]=0;this.ğ[2]=ņ();if(this.ª[0]<=0){this.ª[0]=1;this.ª[1]=0;this.ª[2]=this.ğ[2];}else{this.ª[0]=Math.Min(this.ª[0],
this.Ĺ.Count);this.ª[1]=0;this.ª[2]=Math.Max(0,Math.Min(this.ª[2],this.ğ[2]));}}else{float Ň=this.ª[0]*this.Ħ;this.ğ[0]=(int
)(this.Ĵ?.ň??0/Ħ);if(this.Ĵ!=null){this.Ĵ.ŉ=this.ģ;Ŋ(Ň);}else P.S("pistonZ not found");if(this.ĳ!=null){this.ĳ.ŉ=this.ģ;
this.ĳ.ŋ();}else P.S("pistonY not found");if(this.Ķ!=null){this.Ķ.Ō(this.Ģ);this.ĥ=this.Ķ.ō;}else P.S("rotorX not found");}}
bool ŀ(){MyIni R=Ŏ(this.Ï);if(R==null){return false;}string ŏ;if(!Program.Č(R,out ŏ)){P.S(u+
" ha parametri [Printer] non validi: "+ŏ);return false;}typePrinter Ő=R.Get("Printer","type").ToString()=="rotor"?typePrinter.rotor:typePrinter.axis;int ő=R.
Get("Printer","componentStockThreshold").ToInt32(Program.A);float Œ=R.Get("Printer","rotorVelocityRPM").ToSingle(3f);float?
Ŕ=œ(R,"pistonWorkingVelocity");float?ŕ=œ(R,"pistonHomingVelocity");float Ŗ=R.Get("Printer","step").ToSingle(2.5f);if(Ŗ<=0
||float.IsNaN(Ŗ)||float.IsInfinity(Ŗ)){Ŗ=2.5f;}float[]ŗ=new float[3]{0f,0f,0f};string[]Ř=new string[]{"x","y","z"};for(int
w=0;w<Ř.Length;w++){float ř=R.Get("Printer","gap"+Ř[w]).ToSingle(-1f);if(ř>0)ŗ[w]=ř;}int?ś=Ś(R,"minXStep");int?Ŝ=Ś(R,
"maxXStep");int?ŝ=Ś(R,"minYStep");int?Ş=Ś(R,"maxYStep");bool ş=this.ĸ!=Ő||this.Ħ!=Ŗ||this.ĺ!=ś||this.Ļ!=Ŝ||this.ļ!=ŝ||this.Ľ!=Ş;
for(int w=0;w<this.ķ.Length;w++){ş|=this.ķ[w]!=ŗ[w];}if(this.Ò!=ő){this.ĩ.Clear();}if(ş){this.ª=new int[]{0,0,0};}this.ĸ=Ő;
this.Ò=ő;this.Ģ=Œ;this.ģ=Ŕ??B;this.Ĥ=ŕ??D;this.Ħ=Ŗ;this.ķ=ŗ;this.ĺ=ś;this.Ļ=Ŝ;this.ļ=ŝ;this.Ľ=Ş;this.ľ.Clear();string Ŀ=R.
Get("Printer","trigger").ToString();IMyTerminalBlock Š=F.GetBlockWithName(Ŀ);if(Š==null){this.Õ=š(Ŀ);}else{this.Õ=new List<
IMyTerminalBlock>();this.Õ.Add(Š);}return true;}public void ì(){this.o=state.goHome;this.ª=new int[]{0,0,0};this.Ł(false);this.İ.ForEach
(ń=>ń.Enabled=false);this.ħ.Clear();this.Ĩ.Clear();this.ĩ.Clear();this.ī=TimeSpan.Zero;this.ē=false;ł(this.Ĥ);if(this.ĸ==
typePrinter.axis){Vector2 ţ=Ţ();this.Ĳ?.Ť(ţ.X-this.ķ[0]);this.ĳ?.Ť(ţ.Y-this.ķ[1]);this.Ĵ?.Ť(0);}else{this.ĳ?.ť();this.Ķ?.Ŧ();}}
public void ë(){this.o=state.pause;this.Ø();this.Ĳ?.Ŧ();this.ĳ?.Ŧ();this.Ĵ?.Ŧ();this.Ķ?.Ŧ();}public bool í(int ŧ){if(this.ĸ!=
typePrinter.axis){P.S("I comandi nextz e prevz sono disponibili solo per stampanti axis.");return false;}if(this.Ĵ==null){this.Ĕ();
}if(this.Ĵ==null){P.S(u+": pistone Z non trovato.");return false;}if(this.Ĺ.Count==0){Ņ();}this.ğ[0]=this.Ĺ.Count;this.ğ[
1]=0;int Ũ=ņ();this.ğ[2]=Ũ;int ũ=Math.Max(0,Math.Min(this.ª[2],Ũ));this.ª[2]=ũ;int Ū=Math.Max(0,Math.Min(ũ+ŧ,Ũ));if(Ū==ũ)
{P.Û(u+": piano Z già al limite "+ũ+".","printer");return false;}this.ª[0]=1;this.ª[1]=0;this.ª[2]=Ū;U.À(u+": piano Z "+Ū
+"/"+Ũ+".");return true;}public void Ô(){this.Ø();bool ū=false;for(int w=0;w<3;w++)U.À("step["+w+"]: "+(this.ĸ==
typePrinter.axis?this.ğ[w]-this.ª[w]:this.ª[w]));int Ŭ=0,ŭ=0;if(Ŭ>0){U.À("advancement:"+(ŭ*100/Ŭ)+"%");}if(this.ĭ>0&&this.Ï.
IsProjecting){int Ů=0;foreach(var ú in this.Ï.RemainingBlocksPerType){if(ú.Value>0){Ů+=ú.Value;}}int ů=Math.Max(0,this.ĭ-Ů);int Ű=
Math.Min(100,(int)((double)ů*100/this.ĭ));U.À("printing completed: "+Ű+"%");}if(this.o==state.error){this.Ĳ?.Ŧ();this.ĳ?.Ŧ()
;this.Ĵ?.Ŧ();this.Ķ?.Ŧ();this.Ł(false);if(this.ĸ==typePrinter.axis&&this.Ħ>0){this.ğ[2]=ņ();float ũ=this.Ĵ==null?0f:this.
Ĵ.ű;int Ų=(int)Math.Floor((ũ+this.ķ[2])/this.Ħ);this.ª[2]=Math.Max(0,Math.Min(Ų,this.ğ[2]));}}if(this.o==state.goHome){ł(
this.Ĥ);if(this.ĸ==typePrinter.axis){Vector2 ţ=Ţ();ū=this.Ĵ?.Ť(0)??true;ū=ū&&(this.ĳ?.Ť(ţ.Y-this.ķ[1])??true);ū=ū&&(this.Ĳ?.
Ť(ţ.X-this.ķ[0])??true);}else{if(this.ĳ!=null){if(this.ĳ.ű==this.ĳ.ň)ū=this.Ĵ?.Ť(0)??true;}else ū=this.Ĵ?.Ť(0)??true;}if(
ū)this.o=state.stop;}if(this.o==state.start){if(this.ĸ==typePrinter.axis){if(this.Ĺ.Count==0){Ņ();}int ų=Math.Max(0,Math.
Min(this.ª[0]-1,this.Ĺ.Count-1));Vector2 Ŵ=this.Ĺ[ų];float ŵ=this.ª[2]*this.Ħ-this.ķ[2];bool Ŷ=this.Ĳ?.Ť(Ŵ.X-this.ķ[0])??
true;bool ŷ=this.ĳ?.Ť(Ŵ.Y-this.ķ[1])??true;bool Ÿ=Ŋ(ŵ);ū=Ŷ&&ŷ&&Ÿ;if(ū){if(ų+1<this.Ĺ.Count){this.ª[0]=ų+2;}else if(this.ª[2]
>0){this.ª[0]=1;this.ª[2]--;}}}else{if(this.Ĵ!=null){ū=Ŋ(this.ª[0]*this.Ħ);if(this.Ķ!=null){ū=ū&&(this.ĥ>this.Ķ.ō);this.ĥ
=this.Ķ.ō;}if(ū)this.ª[0]++;}}}if(this.o==state.waitForWelding){if(this.ĸ==typePrinter.axis)this.ĳ?.Ŧ();this.Ĳ?.Ŧ();this.
Ĵ?.Ŧ();}}public void Ø(){Color Ź;bool I;switch(this.o){case state.goHome:Ź=new Color(0,255,0);I=true;break;case state.
start:Ź=new Color(255,255,0);I=true;break;case state.waitForWelding:Ź=new Color(255,165,0);I=true;break;case state.pause:Ź=
new Color(0,0,255);I=true;break;case state.error:Ź=new Color(255,0,0);I=false;break;default:this.į.ForEach(Ø=>Ø.Enabled=
false);return;}this.į.ForEach(Ø=>{Ø.Color=Ź;Ø.BlinkIntervalSeconds=I&&Ø is IMyInteriorLight?0.5f:0f;Ø.BlinkLength=I?50f:0f;Ø.
BlinkOffset=0f;Ø.Enabled=true;});}void Ł(bool ź)=>this.Į.ForEach(Ł=>Ł.Enabled=ź);public void Ĕ(){this.Į.Clear();this.į.Clear();this
.İ.Clear();List<IMyTerminalBlock>Ż=Program.š(u);if(Ż==null)return;foreach(IMyTerminalBlock O in Ż){if(O is IMyShipWelder)
{Į.Add(O as IMyShipWelder);}if(O is IMyLightingBlock){IMyLightingBlock Ø=O as IMyLightingBlock;į.Add(Ø);}if(O is
IMySensorBlock){this.İ.Add(O as IMySensorBlock);}}Ĳ=Program.ı.ż(u+"_px");ĳ=Program.ı.ż(u+"_py");Ĵ=Program.ı.ż(u+"_pz");Ķ=Program.ĵ.ż(u
+"_rx");}void Ń(){ħ.Clear();Ĩ.Clear();ī=TimeSpan.Zero;List<IMyTerminalBlock>ž=Program.Ž(Ï.CubeGrid.EntityId);for(int ï=0;
ï<ž.Count;ï++){IMySlimBlock O=Ï.CubeGrid.GetCubeBlock(ž[ï].Position);if(O==null){continue;}ħ.Add(O.Position);if(ſ(O)){Ĩ.
Add(O.Position);}}o=Ĩ.Count>0?state.waitForWelding:state.start;ē=o==state.waitForWelding;}public void Ó(Program ƀ){if(Ɓ()){
ì();return;}bool Ƃ=o==state.waitForWelding;bool ƃ=false;List<IMyTerminalBlock>ž=Ž(Ï.CubeGrid.EntityId);HashSet<Vector3I>Ƅ
=new HashSet<Vector3I>();Dictionary<Vector3I,IMySlimBlock>ƅ=new Dictionary<Vector3I,IMySlimBlock>();for(int ï=0;ï<ž.Count
;ï++){IMySlimBlock O=Ï.CubeGrid.GetCubeBlock(ž[ï].Position);if(O==null){continue;}Vector3I Ɔ=O.Position;Ƅ.Add(Ɔ);ƅ[Ɔ]=O;
bool Ƈ=!ħ.Contains(Ɔ);if(Ƈ&&ſ(O)){Ĩ.Add(Ɔ);if(!Ƃ){o=state.waitForWelding;ƃ=true;}}}ħ.Clear();foreach(Vector3I Ɔ in Ƅ){ħ.Add(
Ɔ);}if(ƃ){ī=TimeSpan.Zero;return;}if(!Ƃ&&o!=state.waitForWelding){return;}if(ē){ē=false;return;}if(Ƃ){ī+=ƀ.Runtime.
TimeSinceLastRun;if(ī.TotalSeconds<5){return;}}bool ƈ=true;List<Vector3I>ů=new List<Vector3I>();foreach(Vector3I Ɔ in Ĩ){IMySlimBlock O;
if(!ƅ.TryGetValue(Ɔ,out O)){ů.Add(Ɔ);continue;}if(ſ(O)){ƈ=false;}else{ů.Add(Ɔ);}}for(int ï=0;ï<ů.Count;ï++){Ĩ.Remove(ů[ï])
;}if(ƈ&&Ĩ.Count==0&&ĩ.Count==0){o=state.start;ī=TimeSpan.Zero;}else if(Ƃ){ī=TimeSpan.Zero;}}public void Ñ(
SortedDictionary<string,MyFixedPoint>Ð,Dictionary<MyItemType,MyFixedPoint>Ç,MyFixedPoint Ė){if(Ė==(MyFixedPoint)0){ĩ.Clear();return;}
HashSet<MyItemType>Ɖ=new HashSet<MyItemType>();foreach(KeyValuePair<string,MyFixedPoint>ă in Ð){MyItemType Ą=MyItemType.
MakeComponent(ă.Key);Ɖ.Add(Ą);MyFixedPoint Ɗ;if(!Ç.TryGetValue(Ą,out Ɗ)){Ɗ=0;}if(Ɗ<Ė){ĩ.Add(Ą);}else if(Ɗ>Ė){ĩ.Remove(Ą);}}List<
MyItemType>Ƌ=new List<MyItemType>();foreach(MyItemType Ą in ĩ){if(!Ɖ.Contains(Ą)){Ƌ.Add(Ą);}}for(int ÿ=0;ÿ<Ƌ.Count;ÿ++){ĩ.Remove(Ƌ
[ÿ]);}if(ĩ.Count>0&&o==state.start){o=state.waitForWelding;ī=TimeSpan.Zero;}}public void Ù(){if(this.ĩ.Count>0){U.À(u+
": aspettando risorse");foreach(MyItemType Ą in ĩ){U.À(Ą.SubtypeId+"\n");}}}public bool Ì(){Dictionary<string,int>ƌ=new Dictionary<string,int>
();bool Í=false;int ƍ=0;foreach(var ú in Ï.RemainingBlocksPerType){string û=ú.Key.ToString();ƌ[û]=ú.Value;if(ú.Value>0){ƍ
+=ú.Value;}}if(ĭ==0&&ƍ>0){ĭ=ƍ;}if(Ĭ){foreach(KeyValuePair<string,int>Ə in Ī){int Ǝ;if(!ƌ.TryGetValue(Ə.Key,out Ǝ)){Ǝ=0;}if
(Ǝ<Ə.Value){Í=true;break;}}}Ī.Clear();foreach(KeyValuePair<string,int>Ɛ in ƌ){Ī.Add(Ɛ.Key,Ɛ.Value);}Ĭ=true;return Í;}bool
Ɓ(){if(!Ï.IsProjecting){return false;}foreach(var ú in Ï.RemainingBlocksPerType){if(ú.Value>0){return false;}}return true
;}bool ſ(IMySlimBlock O){Dictionary<string,int>Ƒ=new Dictionary<string,int>();O.GetMissingComponents(Ƒ);return Ƒ.Count>0
||!O.IsFullIntegrity;}int ņ(){if(this.Ĵ==null||this.Ħ<=0){return 0;}return(int)Math.Floor(this.Ĵ.ň/this.Ħ);}Vector2 Ţ(){if
(this.Ĺ.Count==0){Ņ();}return this.Ĺ[0];}void Ņ(){this.Ĺ.Clear();List<float>Ɠ=ƒ(this.Ĳ?.ň??0f,this.ĺ,this.Ļ,"X");List<
float>Ɣ=ƒ(this.ĳ?.ň??0f,this.ļ,this.Ľ,"Y");int Ɩ=ƕ(Ɠ,(Ɠ[0]+Ɠ[Ɠ.Count-1])/2f);int Ɨ=ƕ(Ɣ,(Ɣ[0]+Ɣ[Ɣ.Count-1])/2f);int Ƙ=Ɠ.Count*
Ɣ.Count;HashSet<int>ƙ=new HashSet<int>();int ű=Ɩ;int ƚ=Ɨ;ƛ(ű,ƚ,Ɠ,Ɣ,ƙ);int[]Ɯ=new int[]{1,0,-1,0};int[]Ɲ=new int[]{0,-1,0,
1};int ƞ=1;while(this.Ĺ.Count<Ƙ){for(int ŧ=0;ŧ<Ɯ.Length;ŧ++){for(int Ɵ=0;Ɵ<ƞ;Ɵ++){ű+=Ɯ[ŧ];ƚ+=Ɲ[ŧ];ƛ(ű,ƚ,Ɠ,Ɣ,ƙ);if(this.Ĺ.
Count==Ƙ){return;}}if(ŧ%2==1){ƞ++;}}}}void ƛ(int ű,int ƚ,List<float>Ɠ,List<float>Ɣ,HashSet<int>ƙ){if(ű<0||ű>=Ɠ.Count||ƚ<0||ƚ
>=Ɣ.Count){return;}int Ơ=ƚ*Ɠ.Count+ű;if(ƙ.Add(Ơ)){this.Ĺ.Add(new Vector2(Ɠ[ű],Ɣ[ƚ]));}}List<float>ƒ(float ơ,int?Ğ,int?ğ,
string Ƣ){List<float>ƣ=new List<float>();ơ=Math.Max(0f,ơ);int Ƥ=(int)Math.Floor(ơ/this.Ħ);for(int ã=0;ã<=Ƥ;ã++){ƣ.Add(Math.Min
(ơ,ã*this.Ħ));}if(ƣ[ƣ.Count-1]<ơ){ƣ.Add(ơ);}int ƥ=ƣ.Count-1;if((Ğ.HasValue&&Ğ.Value>ƥ||ğ.HasValue&&ğ.Value>ƥ)&&this.ľ.Add
(Ƣ)){P.Û(u+": limiti "+Ƣ+" oltre la corsa; uso i passi raggiungibili.","printer");}int Ʀ=Math.Max(0,Math.Min(Ğ??0,ƥ));int
Ƨ=Math.Max(0,Math.Min(ğ??ƥ,ƥ));List<float>ƨ=new List<float>();for(int ã=Ʀ;ã<=Ƨ;ã++){ƨ.Add(ƣ[ã]);}return ƨ;}int?Ś(MyIni R,
string ę){if(!R.ContainsKey("Printer",ę)){return null;}return R.Get("Printer",ę).ToInt32(0);}float?œ(MyIni R,string ę){if(!R.
ContainsKey("Printer",ę)){return null;}return R.Get("Printer",ę).ToSingle(0f);}void ł(float?Ʃ){if(!Ʃ.HasValue){return;}if(this.Ĳ!=
null)this.Ĳ.ŉ=Ʃ.Value;if(this.ĳ!=null)this.ĳ.ŉ=Ʃ.Value;if(this.Ĵ!=null)this.Ĵ.ŉ=Ʃ.Value;}bool Ŋ(float Ŵ){if(this.Ĵ==null){
return true;}float ƫ=Math.Max(this.Ĵ.ƪ,Math.Min(Ŵ,this.Ĵ.ň));this.Ł(ƫ<=this.Ĵ.ű);return this.Ĵ.Ť(ƫ);}int ƕ(List<float>ƨ,float
Ŵ){int Ƭ=0;float ƭ=Math.Abs(ƨ[0]-Ŵ);for(int Ʈ=1;Ʈ<ƨ.Count;Ʈ++){float Ư=Math.Abs(ƨ[Ʈ]-Ŵ);if(Ư<ƭ){Ƭ=Ʈ;ƭ=Ư;}}return Ƭ;}}
class c{public MyItemType É;public MyFixedPoint Ê;public c(MyItemType ĸ,MyFixedPoint Ă){É=ĸ;Ê=Ă;}public override string
ToString()=>$"{É.SubtypeId} : {Ê}";}static string[]ư=new string[]{"|","/","-","\\","|","/","-","\\"};static int Ʊ=0,Ʋ=2;class W{
List<Ƴ>ƴ=new List<Ƴ>();string Ƶ="";public W(string ƶ,string Ʒ=""){if(string.IsNullOrWhiteSpace(ƶ))throw new
ArgumentException("LCD search text cannot be empty.","search");if(F==null)throw new InvalidOperationException(
"The grid terminal system is not initialized.");MyIni ƹ=Ƹ(Ʒ,"LCDHandler configuration");ƺ(ƹ,null,"LCDHandler configuration");List<IMyTerminalBlock>î=new List<
IMyTerminalBlock>();F.GetBlocksOfType(î,O=>O.CustomName.IndexOf(ƶ,StringComparison.OrdinalIgnoreCase)>=0);for(int ï=0;ï<î.Count;ï++){
IMyTerminalBlock O=î[ï];MyIni ƻ;try{ƻ=Ƹ(O.CustomData,O.CustomName);Ƽ ƽ=ƺ(ƹ,ƻ,O.CustomName);ƾ(O,ƽ);}catch(FormatException ĕ){P.S(ĕ.
Message);}}this.ƴ.Sort(ƿ);if(this.ƴ.Count==0)P.S("No text surfaces found for LCD search '"+ƶ+"'.");}public void À(string ǀ,bool
ǁ=false){if(ǀ==null)throw new ArgumentNullException("text");string ǂ=ǁ?this.Ƶ+ǀ:ǀ;if(ǂ!=this.Ƶ){for(int ǃ=0;ǃ<this.ƴ.
Count;ǃ++)this.ƴ[ǃ].Ǆ=0f;}this.Ƶ=ǂ;ǅ();ǆ();}void ƾ(IMyTerminalBlock O,Ƽ ƽ){IMyTextSurfaceProvider Ǉ=O as
IMyTextSurfaceProvider;if(Ǉ!=null){for(int ǈ=0;ǈ<Ǉ.SurfaceCount;ǈ++){this.ƴ.Add(new Ƴ(O,Ǉ.GetSurface(ǈ),ǈ,ƽ));}return;}IMyTextSurface ǉ=O as
IMyTextSurface;if(ǉ!=null){this.ƴ.Add(new Ƴ(O,ǉ,0,ƽ));return;}P.S("Block '"+O.CustomName+"' does not provide a text surface.");}void ǅ
(){for(int ǃ=0;ǃ<this.ƴ.Count;ǃ++){Ƴ Ǌ=this.ƴ[ǃ];if(Ǌ.ǋ.ǌ!="mirror")continue;if(Ǌ.ǋ.Ǎ==1)ǎ(Ǌ,this.Ƶ,null);else{List<
string>ǐ=Ǐ(this.Ƶ,2);ǎ(Ǌ,ǐ[0],ǐ[1]);}}}void ǆ(){int Ǒ=0;for(int ǃ=0;ǃ<this.ƴ.Count;ǃ++){if(this.ƴ[ǃ].ǋ.ǌ=="split")Ǒ+=this.ƴ[ǃ]
.ǋ.Ǎ;}if(Ǒ==0)return;List<string>ǒ=Ǐ(this.Ƶ,Ǒ);int Ǔ=0;for(int ǃ=0;ǃ<this.ƴ.Count;ǃ++){Ƴ Ǌ=this.ƴ[ǃ];if(Ǌ.ǋ.ǌ!="split")
continue;string ǔ=ǒ[Ǔ++];if(Ǌ.ǋ.Ǎ==1)ǎ(Ǌ,ǔ,null);else ǎ(Ǌ,ǔ,ǒ[Ǔ++]);}}static void Ǖ(IMyTextSurface ǉ,string ǀ){ǉ.ContentType=
ContentType.TEXT_AND_IMAGE;ǉ.WriteText(ǀ,false);}static void ǎ(Ƴ Ǌ,string ǔ,string ǖ){if(Ǌ.ǋ.Ǘ){int Ħ=(int)Ʊ/Ʋ;ǔ=ư[Ħ]+"\n"+ǔ;Ʊ=(Ʊ+1
)%(ư.Length*Ʋ);}if(!Ǌ.ǋ.ǘ){if(ǖ==null)Ǖ(Ǌ.Ǚ,ǔ);else ǚ(Ǌ.Ǚ,ǔ,ǖ);return;}Ǜ(Ǌ,ǔ,ǖ);}static void ǚ(IMyTextSurface ǉ,string ǔ,
string ǖ){ǉ.ContentType=ContentType.SCRIPT;Vector2 ǜ=ǉ.TextureSize;Vector2 ǝ=ǉ.SurfaceSize;float Ǟ=ǉ.TextPadding/100f;float ǟ=
ǝ.X*(1f-2f*Ǟ);float Ǡ=ǟ/2f;float ǡ=-ǜ.X/2f+(ǜ.X-ǝ.X)/2f+ǝ.X*Ǟ;float Ǣ=ǡ+Ǡ;List<string>Ǥ=ǣ(ǉ,ǔ,Ǡ);List<string>ǥ=ǣ(ǉ,ǖ,Ǡ);
int Ǧ=Math.Max(Ǥ.Count,ǥ.Count);float ǧ=ǉ.MeasureStringInPixels(new StringBuilder("M"),ǉ.Font,ǉ.FontSize).Y*1.15f;float Ǩ=-
ǜ.Y/2f+(ǜ.Y-ǝ.Y)/2f+ǝ.Y*Ǟ;using(MySpriteDrawFrame ǩ=ǉ.DrawFrame()){for(int Ǫ=0;Ǫ<Ǧ;Ǫ++){float ƚ=Ǩ+Ǫ*ǧ;if(Ǫ<Ǥ.Count)ǫ(ǩ,ǉ,
Ǥ[Ǫ],ǡ,ƚ);if(Ǫ<ǥ.Count)ǫ(ǩ,ǉ,ǥ[Ǫ],Ǣ,ƚ);}}}static void Ǜ(Ƴ Ǌ,string ǔ,string ǖ){IMyTextSurface ǉ=Ǌ.Ǚ;ǉ.ContentType=
ContentType.SCRIPT;Vector2 ǜ=ǉ.TextureSize;Vector2 ǝ=ǉ.SurfaceSize;float Ǟ=ǉ.TextPadding/100f;bool Ǭ=ǖ!=null;float Ǒ=Ǭ?2f:1f;float
ǟ=ǝ.X*(1f-2f*Ǟ);float Ǡ=ǟ/Ǒ;float ǡ=-ǜ.X/2f+(ǜ.X-ǝ.X)/2f+ǝ.X*Ǟ;float Ǣ=ǡ+Ǡ;List<string>Ǥ=ǣ(ǉ,ǔ,Ǡ);List<string>ǥ=Ǭ?ǣ(ǉ,ǖ,Ǡ
):new List<string>();int Ǧ=Math.Max(Ǥ.Count,ǥ.Count);float ǧ=ǉ.MeasureStringInPixels(new StringBuilder("M"),ǉ.Font,ǉ.
FontSize).Y*1.15f;float Ǩ=-ǜ.Y/2f+(ǜ.Y-ǝ.Y)/2f+ǝ.Y*Ǟ;float ǭ=ǝ.Y*(1f-2f*Ǟ);int Ǯ=Math.Max(1,(int)(ǭ/ǧ));bool ǯ=Ǧ>Ǯ;float ǰ=(Ǧ+1)
*ǧ;float Ǳ=ǯ&&ǰ>0?Ǌ.Ǆ%ǰ:0f;using(MySpriteDrawFrame ǩ=ǉ.DrawFrame()){for(int Ǫ=0;Ǫ<Ǧ;Ǫ++){float ƚ=Ǩ+Ǫ*ǧ-Ǳ;if(Ǫ<Ǥ.Count){ǫ(
ǩ,ǉ,Ǥ[Ǫ],ǡ,ƚ);if(ǯ)ǫ(ǩ,ǉ,Ǥ[Ǫ],ǡ,ƚ+ǰ);}if(Ǫ<ǥ.Count){ǫ(ǩ,ǉ,ǥ[Ǫ],Ǣ,ƚ);if(ǯ)ǫ(ǩ,ǉ,ǥ[Ǫ],Ǣ,ƚ+ǰ);}}}}static void ǫ(
MySpriteDrawFrame ǩ,IMyTextSurface ǉ,string ǀ,float ű,float ƚ){MySprite ǲ=MySprite.CreateText(ǀ,ǉ.Font,ǉ.FontColor,ǉ.FontSize,
TextAlignment.LEFT);ǲ.Position=new Vector2(ű,ƚ);ǩ.Add(ǲ);}static List<string>ǣ(IMyTextSurface ǉ,string ǀ,float ǳ){List<string>Q=new
List<string>();string[]Ǵ=ǀ.Replace("\r","").Split('\n');for(int Ǫ=0;Ǫ<Ǵ.Length;Ǫ++){string ǵ=Ǵ[Ǫ];if(ǵ.Length==0){Q.Add("");
continue;}StringBuilder Ƕ=new StringBuilder();for(int Ƿ=0;Ƿ<ǵ.Length;Ƿ++){char Ǹ=ǵ[Ƿ];Ƕ.Append(Ǹ);if(Ƕ.Length>1&&ǉ.
MeasureStringInPixels(Ƕ,ǉ.Font,ǉ.FontSize).X>ǳ){Ƕ.Length--;Q.Add(Ƕ.ToString());Ƕ.Length=0;Ƕ.Append(Ǹ);}}Q.Add(Ƕ.ToString());}return Q;}static
List<string>Ǐ(string ǀ,int ǹ){List<string>ǒ=new List<string>();int ê=0;for(int Ǔ=1;Ǔ<ǹ;Ǔ++){int Ŵ=ǀ.Length*Ǔ/ǹ;int Ǻ=ǀ.
Length-(ǹ-Ǔ);int ǻ=Math.Max(ê,Math.Min(Ŵ,Ǻ));int Ǽ=Math.Min(Ǻ,Ŵ+Math.Max(1,ǀ.Length/ǹ/3));for(int ǽ=ǻ;ǽ<Ǽ;ǽ++){if(char.
IsWhiteSpace(ǀ[ǽ])){ǻ=ǽ+1;break;}}ǒ.Add(ǀ.Substring(ê,ǻ-ê));ê=ǻ;}ǒ.Add(ǀ.Substring(ê));return ǒ;}static int ƿ(Ƴ ǔ,Ƴ ǖ){int ǿ=ǔ.Ǿ.
Position.X.CompareTo(ǖ.Ǿ.Position.X);if(ǿ!=0)return ǿ;ǿ=ǔ.Ǿ.Position.Y.CompareTo(ǖ.Ǿ.Position.Y);if(ǿ!=0)return ǿ;ǿ=ǔ.Ǿ.Position
.Z.CompareTo(ǖ.Ǿ.Position.Z);if(ǿ!=0)return ǿ;ǿ=string.Compare(ǔ.Ǿ.CustomName,ǖ.Ǿ.CustomName,StringComparison.
OrdinalIgnoreCase);return ǿ!=0?ǿ:ǔ.Ȁ.CompareTo(ǖ.Ȁ);}static MyIni Ƹ(string Ʒ,string ȁ){if(string.IsNullOrWhiteSpace(Ʒ))return null;MyIni
R=new MyIni();MyIniParseResult Ċ;if(!R.TryParse(Ʒ,out Ċ))throw new FormatException("Invalid LCD Custom Data on '"+ȁ+"': "
+Ċ.ToString());return R;}static Ƽ ƺ(MyIni ƹ,MyIni Ȃ,string ȁ){Ƽ ƽ=new Ƽ();string Ȅ=ȃ(ƹ,Ȃ,"mode");if(!string.IsNullOrEmpty
(Ȅ)){Ȅ=Ȅ.Trim().ToLowerInvariant();if(Ȅ!="mirror"&&Ȅ!="split")throw new FormatException("Invalid LCD mode on '"+ȁ+
"': expected 'mirror' or 'split'.");ƽ.ǌ=Ȅ;}string ǐ=ȃ(ƹ,Ȃ,"columns");if(!string.IsNullOrEmpty(ǐ)){int Ǒ;if(!int.TryParse(ǐ.Trim(),out Ǒ)||(Ǒ!=1&&Ǒ!=2)){
throw new FormatException("Invalid LCD columns on '"+ȁ+"': expected 1 or 2.");}ƽ.Ǎ=Ǒ;}string ȅ=ȃ(ƹ,Ȃ,"scrolling");if(!string.
IsNullOrEmpty(ȅ)){bool Ȇ;if(!bool.TryParse(ȅ.Trim(),out Ȇ))throw new FormatException("Invalid LCD scrolling on '"+ȁ+
"': expected 'true' or 'false'.");ƽ.ǘ=Ȇ;}string I=ȃ(ƹ,Ȃ,"blink");if(!string.IsNullOrEmpty(I)){bool Ȇ;if(!bool.TryParse(I.Trim(),out Ȇ))throw new
FormatException("Invalid LCD blink on '"+ȁ+"': expected 'true' or 'false'.");ƽ.Ǘ=Ȇ;}return ƽ;}static string ȃ(MyIni ƹ,MyIni Ȃ,string ę)
{if(Ȃ!=null&&Ȃ.ContainsKey("LCD",ę))return Ȃ.Get("LCD",ę).ToString();if(ƹ!=null&&ƹ.ContainsKey("LCD",ę))return ƹ.Get(
"LCD",ę).ToString();return"";}class Ƽ{public string ǌ="mirror";public int Ǎ=1;public bool ǘ=false,Ǘ=false;}class Ƴ{public
IMyTerminalBlock Ǿ;public IMyTextSurface Ǚ;public readonly int Ȁ;public Ƽ ǋ;public float Ǆ;public Ƴ(IMyTerminalBlock O,IMyTextSurface ǉ,
int ǈ,Ƽ ƽ){this.Ǿ=O;this.Ǚ=ǉ;this.Ȁ=ǈ;this.ǋ=ƽ;}}}class ı{List<ȇ>Ȉ=new List<ȇ>();float ȉ;public float ŉ{get{return ȉ;}set{ȉ
=value;for(int w=0;w<this.Ȉ.Count;w++){this.Ȉ[w].ŉ=value;for(int Ȋ=0;Ȋ<this.Ȉ[w].ȋ.Count;Ȋ++){this.Ȉ[w].ȋ[Ȋ].ŉ=value;}}}}
public float ű{get{float Ȍ=0;foreach(ȇ ŉ in this.Ȉ)Ȍ+=ŉ.ű;return Ȍ;}}public float ň=0,ƪ=0;String Ŀ;bool ȍ=true;static bool Ȏ=
false;ı(String Ŀ,float ȏ=-1,float Ȑ=-1,bool ȑ=false){this.Ŀ=Ŀ;IMyPistonBase Ȓ=(IMyPistonBase)F.GetBlockWithName(Ŀ);List<
IMyTerminalBlock>ȓ;if(Ȓ==null){ȓ=š(Ŀ);if((ȓ==null)||(ȓ.Count==0)){if(!ȑ){throw new System.InvalidOperationException("'"+Ŀ+"' not found")
;}else{return;}}foreach(IMyTerminalBlock Ȕ in ȓ){if(!(Ȕ is IMyPistonBase))throw new System.InvalidOperationException("'"+
Ȕ.CustomName+"' is not a piston");}}else{if(Ȓ is IMyPistonBase)ȓ=new List<IMyTerminalBlock>();else throw new System.
InvalidOperationException("'"+Ŀ+"' is not a piston");ȓ.Add(Ȓ);}if(Ȑ<0)Ȑ=(ȓ[0]as IMyPistonBase).HighestPosition*ȓ.Count;if(ȏ<0)ȏ=(ȓ[0]as
IMyPistonBase).LowestPosition;this.ň=Ȑ;this.ƪ=ȏ;foreach(IMyTerminalBlock Ȕ in ȓ){float ȕ=Ȑ;if(Ȑ>(Ȕ as IMyPistonBase).HighestPosition)
{ȕ=(Ȕ as IMyPistonBase).HighestPosition;Ȑ-=(Ȕ as IMyPistonBase).HighestPosition;}MyIni R=Ŏ(Ȕ);bool Ȗ=R!=null&&R.Get(
"Piston","reverse").ToBoolean(false);ȇ ȗ=new ȇ(Ȕ as IMyPistonBase,ȏ,ȕ,Ȗ,R);string Ș=R==null?"":R.Get("Piston","parallel").
ToString().Trim();if(!string.IsNullOrEmpty(Ș)){if(ı.Ȏ)P.Û("parallel '"+Ș+"'");IMyPistonBase ș=(IMyPistonBase)F.GetBlockWithName(
Ș);List<IMyTerminalBlock>Ț;if(ș==null){Ț=š(Ș);}else{Ț=new List<IMyTerminalBlock>();Ț.Add(ș);}if(Ț==null)P.S(Ș+
" not found");else foreach(IMyTerminalBlock ț in Ț){MyIni Ȝ=Ŏ(ț);bool ȝ=Ȝ!=null&&Ȝ.Get("Piston","reverse").ToBoolean(false);ȗ.ȋ.Add(
new ȇ(ț as IMyPistonBase,ȏ,ȕ,ȝ,Ȝ));}}if(ȗ.ŉ!=0)this.ŉ=ȗ.ŉ;this.ƪ+=ȗ.ȏ-ȏ;this.ň+=ȗ.Ȑ-ȕ;this.Ȉ.Add(ȗ);}if(ı.Ȏ){P.Û("'"+this.Ŀ
+"' x='"+this.ű+"'");P.Û("limit "+this.ƪ+"->"+this.ň);}}public static ı ż(string Ŀ,float ȏ=-1,float Ȑ=-1){ı Ȟ=new ı(Ŀ,ȏ,Ȑ
,ȑ:true);return Ȟ.Ȉ.Count==0?null:Ȟ;}public void ť(){if(this.ŉ<0)this.ŉ=-this.ŉ;this.Ō(this.ŉ);}public void ŋ(){if(this.ŉ
>0)this.ŉ=-this.ŉ;this.Ō(this.ŉ);}void Ō(float ŉ){float ȟ=ŉ;int ê=0;int Ħ=1;bool ū=true,Ƞ=true;if(ŉ<0){ê=this.Ȉ.Count-1;Ħ
=-1;Ƞ=false;}for(int w=ê;((w<this.Ȉ.Count)&&(w>=0));w+=Ħ){if(Ƞ){if((ū||!this.ȍ)&&(this.Ȉ[w].ű<this.Ȉ[w].Ȑ)){ū=false;ȟ=ŉ;}
else ȟ=0;}else{if((ū||!this.ȍ)&&(this.Ȉ[w].ű>this.Ȉ[w].ȏ)){ū=false;ȟ=ŉ;}else ȟ=0;}this.Ȉ[w].Ō(ȟ);for(int ȡ=0;ȡ<this.Ȉ[w].ȋ.
Count;ȡ++)this.Ȉ[w].ȋ[ȡ].Ō(ȟ);}if(ı.Ȏ)P.Û("Piston "+this.Ŀ+" on at V "+ŉ);}public void Ŧ(){for(int w=0;w<this.Ȉ.Count;w++){
this.Ȉ[w].Ŧ();for(int ȡ=0;ȡ<this.Ȉ[w].ȋ.Count;ȡ++)this.Ȉ[w].ȋ[ȡ].Ŧ();}if(ı.Ȏ)P.Û("Piston "+this.Ŀ+" off");}public bool Ť(
float ű){if(ı.Ȏ)P.Û("go at "+ű+" position");bool ū=true;for(int w=0;w<this.Ȉ.Count;w++){float Ȣ=0;if((ű<=this.Ȉ[w].Ȑ)&&(ű>=0)
){Ȣ=ű;}else{if(ű<0)Ȣ=0;else Ȣ=this.Ȉ[w].Ȑ;}ű-=this.Ȉ[w].Ȑ;ū=ū&&this.Ȉ[w].Ť(Ȣ);for(int ȡ=0;ȡ<this.Ȉ[w].ȋ.Count;ȡ++){bool ȣ
=this.Ȉ[w].ȋ[ȡ].Ť(Ȣ);ū=ū&&ȣ;}}return ū;}}class ȇ{IMyPistonBase Ȉ;bool Ȗ=false;public float ű{get{float Ȓ=((float)Math.
Round(this.Ȉ.CurrentPosition*10)/10);if(this.Ȗ)Ȓ=this.Ȑ-Ȓ;return Ȓ;}}public float ŉ=0;public List<ȇ>ȋ=new List<ȇ>();public
readonly float Ȑ,ȏ;public ȇ(IMyPistonBase ȗ,float ȏ=-1,float Ȑ=-1,bool Ȗ=false,MyIni R=null){this.Ȉ=ȗ;this.Ȗ=Ȗ;float Ȥ=ȏ;float ȥ
=Ȑ;float Ȧ=ȏ;float ȧ=Ȑ;bool Ȩ=false;bool ȩ=false;if(R!=null&&R.ContainsKey("Piston","min")){string Ě=R.Get("Piston","min"
).ToString().Trim();Ȧ=R.Get("Piston","min").ToSingle(float.NaN);if(!float.IsNaN(Ȧ)&&!float.IsInfinity(Ȧ)){Ȩ=true;}else{P.
S("Invalid Piston min on '"+ȗ.CustomName+"': "+Ě);Ȧ=Ȥ;}}if(R!=null&&R.ContainsKey("Piston","max")){string Ě=R.Get(
"Piston","max").ToString().Trim();ȧ=R.Get("Piston","max").ToSingle(float.NaN);if(!float.IsNaN(ȧ)&&!float.IsInfinity(ȧ)){ȩ=true;}
else{P.S("Invalid Piston max on '"+ȗ.CustomName+"': "+Ě);ȧ=ȥ;}}if(Ȩ&&(Ȧ<ȗ.LowestPosition||Ȧ>ȗ.HighestPosition)){P.S(
"Piston min is outside the physical limits on '"+ȗ.CustomName+"'.");Ȧ=Ȥ;Ȩ=false;}if(ȩ&&ȧ<ȗ.LowestPosition){P.S("Piston max is below the physical minimum on '"+ȗ.
CustomName+"'.");ȧ=ȥ;ȩ=false;}if(ȩ&&ȧ>ȗ.HighestPosition){P.S("Piston max exceeds the physical limit on '"+ȗ.CustomName+
"' and will be clamped.");}if((Ȩ||ȩ)&&Ȧ>ȧ){P.S("Piston min is greater than max on '"+ȗ.CustomName+"'; using inherited limits.");Ȧ=Ȥ;ȧ=ȥ;}ȏ=Ȧ;Ȑ=ȧ
;if(Ȑ<0)Ȑ=ȗ.HighestPosition;if(ȏ<0)ȏ=ȗ.LowestPosition;if(Ȑ>ȗ.HighestPosition)Ȑ=ȗ.HighestPosition;this.Ȉ.MaxLimit=Ȑ;this.Ȉ
.MinLimit=ȏ;this.ȏ=ȏ;this.Ȑ=Ȑ;if(this.Ȗ)this.ŉ=-ȗ.Velocity;else ŉ=ȗ.Velocity;}public void Ō(float ŉ){this.Ȉ.Enabled=true;
if(this.Ȗ)this.Ȉ.Velocity=-ŉ;else this.Ȉ.Velocity=ŉ;this.ŉ=ŉ;}public void Ŧ()=>this.Ȉ.Enabled=false;public bool Ť(float ű)
{if(ű<this.ȏ)ű=this.ȏ;if(ű>this.Ȑ)ű=this.Ȑ;if(ű==this.ű)this.Ȉ.Enabled=false;else{if(this.Ȗ)ű=this.Ȑ-ű;this.Ȉ.Enabled=
true;this.Ȉ.MoveToPosition(ű,Math.Abs(this.ŉ));}return(ű==this.ű);}}class ĵ{String Ŀ;List<Ȫ>Ȉ=new List<Ȫ>();public int ō=>
this.Ȉ[this.ȫ].ō;float ȉ;float ŉ{get{return ȉ;}set{ȉ=value;for(int w=0;w<this.Ȉ.Count;w++)this.Ȉ[w].ŉ=value;}}static bool Ȭ=
false;int ȫ=0;ĵ(String Ŀ,int ȏ=-361,int Ȑ=361,bool ȑ=false){this.Ŀ=Ŀ;IMyMotorStator Ȓ=(IMyMotorStator)F.GetBlockWithName(Ŀ);
if(Ȓ==null){List<IMyTerminalBlock>ȭ=š(Ŀ);if(ȭ==null){if(!ȑ){throw new System.InvalidOperationException("'"+Ŀ+"' not found"
);}else{return;}}for(int w=0;w<ȭ.Count;w++){IMyMotorStator Ȯ=ȭ[w]as IMyMotorStator;MyIni R=Ŏ(Ȯ);if(R!=null&&R.Get("Rotor"
,"main").ToBoolean(false))this.ȫ=w;this.Ȉ.Add(new Ȫ(Ȯ,ȏ,Ȑ,R));}this.ŉ=this.Ȉ[this.ȫ].ŉ;}else{this.Ȉ.Add(new Ȫ(Ȓ,ȏ,Ȑ,Ŏ(Ȓ))
);this.ŉ=this.Ȉ[0].ŉ;}if(ĵ.Ȭ){P.Û("'"+this.Ŀ+"' a='"+this.ō+"'");P.Û(ȏ+" -> "+Ȑ);}}public static ĵ ż(String Ŀ,int ȏ=-361,
int Ȑ=361){ĵ ȯ=new ĵ(Ŀ,ȏ,Ȑ,ȑ:true);return ȯ.Ȉ.Count==0?null:ȯ;}public void Ō(float ŉ){this.ŉ=ŉ;for(int w=0;w<this.Ȉ.Count;w
++){this.Ȉ[w].Ō(ŉ);}if(ĵ.Ȭ)P.Û(this.Ŀ+" at V="+ŉ+"RPM");}public void Ŧ(){for(int w=0;w<this.Ȉ.Count;w++){this.Ȉ[w].Ŧ();}if
(ĵ.Ȭ)P.Û("'"+this.Ŀ+"' off");}}class Ȫ{IMyMotorStator Ȉ;bool Ȗ=false;public int ō{get{int ō=0;if(this.Ȗ)ō=360-this.Ȱ;else
ō=this.Ȱ;ō%=360;return ō;}}int Ȱ{get{int ō=(int)Math.Round(this.Ȉ.Angle*180/Math.PI);ō+=this.ȱ;while(ō<0)ō+=360;while(ō>=
360){ō-=360;}return ō;}}public float ŉ=0;readonly float Ȑ,ȏ;int ȱ=0;bool Ȳ=>this.Ȉ.RotorLock;public bool ȳ=false;public Ȫ(
IMyMotorStator Ȯ,float ȏ=-361,float Ȑ=361,MyIni R=null){this.Ȉ=Ȯ;this.Ȗ=R!=null&&R.Get("Rotor","reverse").ToBoolean(false);if(R!=null)
{string ȴ=R.Get("Rotor","shift").ToString().Trim();this.ȳ=R.Get("Rotor","LockRotorAfterMovement").ToBoolean(false);if(!
string.IsNullOrEmpty(ȴ)&&!int.TryParse(ȴ,out this.ȱ)){P.S("Invalid Rotor shift on '"+Ȯ.CustomName+"': "+ȴ);}}if(this.Ȗ){this.Ȉ
.UpperLimitDeg=-ȏ;this.Ȉ.LowerLimitDeg=-Ȑ;this.ȏ=-Ȑ;this.Ȑ=-ȏ;}else{this.Ȉ.UpperLimitDeg=Ȑ;this.Ȉ.LowerLimitDeg=ȏ;this.ȏ=
ȏ;this.Ȑ=Ȑ;}if(this.Ȗ)ŉ=-Ȯ.TargetVelocityRPM;else ŉ=Ȯ.TargetVelocityRPM;}public void Ō(float ŉ){this.Ȉ.Enabled=true;if(
this.Ȳ)this.Ȉ.RotorLock=false;if(this.Ȗ)this.Ȉ.TargetVelocityRPM=-ŉ;else this.Ȉ.TargetVelocityRPM=ŉ;this.ŉ=ŉ;}public void Ŧ(
){this.Ȉ.Enabled=false;if(this.ȳ)this.Ȉ.RotorLock=true;}}static MyIni Ŏ(IMyTerminalBlock O){MyIni R=new MyIni();
MyIniParseResult Ċ;if(!R.TryParse(O.CustomData,out Ċ)){P.S("Invalid CustomData on '"+O.CustomName+"': "+Ċ.ToString());return null;}
return R;}static List<IMyTerminalBlock>š(string Ŀ){IMyBlockGroup ȵ=F.GetBlockGroupWithName(Ŀ);if(ȵ==null){P.S("group '"+Ŀ+
"' not found!");return null;}List<IMyTerminalBlock>î=new List<IMyTerminalBlock>();ȵ.GetBlocks(î);return î;}static List<
IMyTerminalBlock>Ž(long Ē){List<IMyTerminalBlock>î=new List<IMyTerminalBlock>();if(Ē!=0)F.GetBlocksOfType(î,O=>O.CubeGrid.EntityId==Ē);
return î;}class G{List<J>ȶ=new List<J>();List<ȷ>ȸ=new List<ȷ>();static public bool H=false,I=false;static bool Ȅ=true,ȹ=false;
string[]Ⱥ=new string[]{"|","/","-","\\","|","/","-","\\"};int Ȼ=0;public G(IEnumerable<IMyTerminalBlock>î=null){if(î==null)
return;foreach(IMyTerminalBlock O in î){if(O==null)continue;MyIni R=ȼ(O);IMyTextSurfaceProvider Ǉ=O as IMyTextSurfaceProvider;
if(Ǉ!=null){int Ƚ=Ǉ.SurfaceCount;bool ȿ=Ƚ>1&&Ⱦ(R,Ƚ,O.CustomName);for(int ǈ=0;ǈ<Ƚ;ǈ++){string â="Log."+ǈ;string Ɂ=ɀ(R,â);
bool Ȇ=Ƚ<=1||(ȿ?!string.IsNullOrEmpty(Ɂ):ǈ==0);if(string.IsNullOrEmpty(Ɂ)&&(Ƚ<=1||(!ȿ&&ǈ==0))){Ɂ=ɀ(R,"Log");}this.ȸ.Add(new
ȷ(Ǉ.GetSurface(ǈ),Ɂ,Ȇ));}}else{IMyTextSurface ǉ=O as IMyTextSurface;if(ǉ!=null){string Ɂ=ɀ(R,"Log.0");if(string.
IsNullOrEmpty(Ɂ))Ɂ=ɀ(R,"Log");this.ȸ.Add(new ȷ(ǉ,Ɂ,true));}else{this.S("Block '"+O.CustomName+"' does not provide a text surface.");}
}}}public void Ü()=>this.ȶ.Clear();public void Û(){string ɂ="";if(G.I){ɂ=Ⱥ[Ȼ]+"\n";Ȼ=(Ȼ+1)%Ⱥ.Length;}string Ʉ=ɂ+Ƀ(null);
foreach(ȷ Ǌ in this.ȸ)Ǌ.Ǚ.WriteText(Ǌ.Ʌ?ɂ+Ƀ(Ǌ.u):"");if(G.H)E(Ʉ);}public void Û(String ǀ,String Ǌ="Debug"){int w;if(G.Ȅ||(Ǌ==
"Error")){w=this.ȶ.FindIndex(ű=>ű.Ŀ==Ǌ);if(w>-1)this.ȶ[w].Ɇ(ǀ);else this.ȶ.Add(new J(Ǌ,ǀ));}}public void S(String ǀ)=>this.Û(ǀ,
"Error");MyIni ȼ(IMyTerminalBlock O){string Ʒ=O.CustomData;if(string.IsNullOrWhiteSpace(Ʒ)||Ʒ.IndexOf("[Log",StringComparison.
OrdinalIgnoreCase)<0){return null;}MyIni R=new MyIni();MyIniParseResult Ċ;if(!R.TryParse(Ʒ,out Ċ)){this.S("Invalid CustomData on '"+O.
CustomName+"': "+Ċ.ToString());return null;}return R;}bool Ⱦ(MyIni R,int Ƚ,string ɇ){if(R==null)return false;List<string>Ɉ=new
List<string>();R.GetSections(Ɉ);bool ɉ=false;foreach(string â in Ɉ){if(!â.StartsWith("Log.",StringComparison.
OrdinalIgnoreCase))continue;ɉ=true;int ǈ;string Ɋ=â.Substring("Log.".Length);if(!int.TryParse(Ɋ,out ǈ)||ǈ<0||ǈ>=Ƚ){this.S(
"Invalid log surface section ["+â+"] on '"+ɇ+"'.");}}return ɉ;}string ɀ(MyIni R,string â){if(R==null)return null;string Ɂ=R.Get(â,"display").ToString()
.Trim();return string.IsNullOrEmpty(Ɂ)?null:Ɂ;}string Ƀ(string Ɂ){StringBuilder ǀ=new StringBuilder();foreach(J c in this
.ȶ){if(Ɂ==null||string.Equals(c.Ŀ,Ɂ,StringComparison.OrdinalIgnoreCase)){ǀ.Append(G.ȹ?c.ɋ():c.ToString()).Append("\n");}}
return ǀ.ToString();}class ȷ{public IMyTextSurface Ǚ;public string u;public bool Ʌ;public ȷ(IMyTextSurface ǉ,string Ŀ,bool Ȇ){
this.Ǚ=ǉ;this.u=Ŀ;this.Ʌ=Ȇ;}}}class J{public String Ŀ;List<String>ȶ=new List<string>();static int Ɍ=10;bool ɍ=true;public J(
string Ŀ,String ȶ){this.Ŀ=Ŀ;this.ȶ.Add(ȶ);}public void Ɇ(String ȶ){if((this.ȶ.Count>=J.K)&&this.ɍ)this.ȶ.RemoveAt(0);this.ȶ.
Add(ȶ);}public override String ToString(){List<string>c;if(this.ȶ.Count>J.K)c=this.ȶ.GetRange(this.ȶ.Count-J.K,J.K);else c=
this.ȶ;return this.Ŀ+":\n"+String.Join("\n",c.ToArray())+"\n";}public string ɋ()=>this.Ŀ+":\n"+String.Join("\n",this.ȶ.
ToArray())+"\n";public static int K{get{return Ɍ;}set{Ɍ=Math.Max(1,value);}}}
}
static class ý{static string[]Ɏ=new string[]{"BulletproofGlass","Computer","Construction","Detector","Display",
"EngineerPlushie","EngineerPlushieSE2","Explosives","Girder","GravityGenerator","InteriorPlate","LargeTube","Medical","MetalGrid","Motor"
,"PowerCell","PrototechCapacitor","PrototechCircuitry","PrototechCoolingUnit","PrototechFrame","PrototechMachinery",
"PrototechPanel","PrototechPropulsionUnit","RadioCommunication","Reactor","SabiroidPlushie","SmallTube","SolarCell","SteelPlate",
"Superconductor","Thrust","ZoneChip"};const string ɏ="00MyObjectBuilder_AirVent/(null):B5.CK.OA.cU;0OAirVentFan:B5.CK.OA.cU;0YFull:B5.CU.OA.c[45];0Wull:B5.CU.OA.c[45];0OSmallAirVent:B5.CA.O2.c3;10Fan:B5.CA.O2.c3;13Full:B5.CF.O2.c5;11ull:B5.CF.O2.c5;0JtightHangarDoor/(null):B2.C[40].OG.a[40].c[350];0ZAirtightHangarDoorWarfare2A:B2.C[40].OG.a[40].c[350];1PB:B2.C[40].OG.a[40].c[350];1PC:B2.C[40].OG.a[40].c[350];0OSlideDoor/LargeBlockSlideDoor:AF.B2.C[40].E1.O4.a4.cK;0Hssembler/BasicAssembler:B[80].C[40].E4.OA.c[80];0QFoodProcessor:AA.BK.C[40].E2.O4.cU;0QLargeAssembler:B[160].C[80].EA.NA.OK.c[140];14Industrial:B[160].C[80].EA.NA.OK.c[140];0VPrototechAssembler:B[200].C[130].EA.N[80].S2.T1.UK.V[240];0GBasicMissionBlock/LargeBasicMission:BK.CU.DK.KK.O4.cK;0YSmallBasicMission:BA.C5.D4.K2.O2.c2;0ItteryBlock/LargeBlockBatteryBlock:BP.CU.P[80].c[80];1FWarfare2:BP.CU.P[80].c[80];1AReskin:BF.CK.P[40].c[40];1GOffset:BF.CK.P[40].c[40];13PrototechBattery:BP.CU.NG.QK.R3.T1.V[60];0TSmallBlockBatteryBlock:B2.C5.PK.cP;1FWarfare2:B2.C5.PK.cP;1AReskin:B2.C5.PK.cP;13PrototechBattery:B2.C5.N4.Q6.R1.T1.V6;13SmallBatteryBlock:B2.C2.P2.c4;0Heacon/LargeBlockBeacon:BA.CU.LK.X[40].c[80];13Reskin:BA.CU.LK.X[40].c[80];0NSmallBlockBeacon:B1.C1.X4.a1.c2;13Reskin:B1.C1.X4.a1.c2;0HroadcastController/LargeBlockBroadcastController:BA.CU.E4.KA.X5;10SmallBlockBroadcastController:B2.C3.E1.K2.X1;0HuttonPanel/ButtonPanelLarge:BK.CK.KA;13Small:B1.C2.K2;0SLargeBlockAccessPanel3:B3.C8.K3;12ConsoleModuleButtons:BA.C[50].E6.K[50];12InsetButtonPanel:BK.CK.EA.KK;12ModularBridgeButtonPanel:AU.B5.C5.I6.cA;0YuttonPanelPedestal:B5.CA.K5;0XSciFiButtonPanel:BK.CK.E5.KA;18Terminal:B4.CA.E4.K5;0SSmallBlockConsoleModuleButtons:B2.C6.K6;0YuttonPanelPedestal:B5.CA.K5;0SVerticalButtonPanelLarge:B5.CA.K5;1BSmall:B5.CA.K5;0GCameraBlock/LargeCameraBlock:B3.c2;13TopMounted:B3.c2;0SSmallCameraBlock:B3.c2;13TopMounted:B3.c2;0IrgoContainer/LargeBlockBulkContainerA:BA.C[160].E2.K[720].N[50].O[40].a[120];1IB:BA.C[160].E2.K[720].N[50].O[40].a[120];1IC:BA.C[160].E2.K[720].N[50].O[40].a[120];15CargoTerminal:B2.C[40].E1.K[40].N4.O4.aK;1IHalf:B2.CU.E1.KU.N2.O4.aA;15InsetBookshelf:CU.KU;15LabCabinet:A2.CU.E1.KK.O4.a8;19ornerDesk:CU.D4.KU;17rgeContainer:B8.C[80].E1.K[360].NO.OK.a[60];1AIndustrialContainer:B8.C[80].E1.K[360].NO.OK.a[60];16ockerRoom:AA.CU.E4.KU;1FCorner:AA.CU.E4.KP;1Bs:B2.CK.E3.KK;15SmallContainer:B2.C[40].E1.K[40].N4.O4.aK;15WeaponRack:CK.KU;0VSmallBlockLargeContainer:B6.CP.E1.K[75].O8;15MediumContainer:B4.CA.E1.KU.O4;16odularContainer:B5.CK.E1.K[50].O6;15SmallContainer:B1.C1.E1.K3.O1;15WeaponRack:C3.K3;0Hockpit/BuggyCockpit:BK.CP.E4.KU.O2;0OCockpitOpen:B[100].CK.E4.KK.O2;0ODBSmallBlockFighterCockpit:A[40].BK.CK.E4.KF.NA.O1.cK;0OFighterCockpitType2:A[40].BK.CK.E4.KA.N5.O1.cK;0OLargeBlockBathroom:C[40].KU.L2.O4.a8;16Open:CU.KU.L2.O4.a8;0YCaptainChair:BK.CK.E1.KK.O1;15Desk:B6.C[50].E4.K[50];0ZlosedSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0Zockpit:B[100].CK.EA.KK.O2;15Industrial:A[80].B[60].CU.EA.NF.O2.aA.cK;15Seat:A[60].B[100].CK.E8.O1.cU;10nsoleModuleInvertedCorner:C[80].K[80];1BScreens:BA.C[50].EC.K[50];10uch:CU.KU;13Corner:CZ.KZ;0YDesk:CU.KU;12Corner:CK.KK;18Inv:C[60].K[60];0YInsetPlantCouch:AK.CU.KU.aA;0YJumpSeat:CK.KK;16L:CK.KK;16R:CK.KK;0YLabDeskSeat:B6.CU.E4.KU;0YModularBridgeCockpit:AU.B[100].CF.E4.KU.O1.cF;0YOpenSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BK.CU.E6.KU.O2;1IB:BK.CU.E2.KU.O2;0YToilet:CF.KA.L1.O2.a2;0OOpenCockpitLarge:B[100].CU.E6.KU.O2;0ZSmall:BF.CK.E2.KK.O1;0OPassengerBench:CK.KK;0XSeatLarge:CK.KK;11Small:CK.KK;16New:CK.KK;16Offset:CK.KK;0ORoverCockpit:BK.CP.E4.KU.O2;0OSmallBlockCapCockpit:AA.BF.CA.E4.O1.cK;0ZlosedSlopedCockpit:AU.BK.CU.E6.O2.cU;0Zockpit:AU.BF.CA.E5.O1.cA;15Industrial:A[60].BK.CK.E6.NA.O2.aA.cA;0YFlushCockpit:A[40].BK.CK.E5.O2.cK;0YJumpSeat:CK.KK;0YOpenSlopedCockpit:AU.BK.CU.E6.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BF.CK.E4.KK.O1;1IB:BF.CK.E2.KK.O1;0PpeederCockpit:BK.CP.E4.KU.O2;12Compact:BK.CP.E4.KU.O2;0Illector/Collector:BA.C[50].E4.O8.aC.c[45];0ZFlat:B5.CF.E2.O5.a5.cF;0ZSmall:B8.CZ.E2.O8.aC.cZ;0IntractBlock/ContractBlock:BA.CK.E4.O6.cU;0Jveyor/ConveyorTubeDuctSmallT:C2.K2.O1.c2;15T:CO.KG.O6.aE.cM;11SmallT:C2.K2.O1;11T:CO.KG.O6.aE;0PLargeBlockConveyor:CU.KK.O6.aK;17PipeIntersection:CK.KI.O6.aG;1BJunction:CU.KK.O6.aK;1BT:CO.KG.O6.aE;0ZStructural_PlatformConveyor:C[60].OA.aK.c[500];0PSmallBlockConveyor:C4.K4.O1;17Converter:C8.K6.O2.a6;0UShipConveyorHub:CK.KF.O2.aF;0OConnector/ConveyorFrameMedium:CC.K5.O2.a5;16Tube:CK.KE.O6.aC;1A3X:C[60].K[42].OI.a[36];1ACurved:CK.KE.O6.aC;1GMedium:CK.K7.O6.aA;1ADuct:CK.KE.O6.aC.cP;1E3X:C[60].K[42].OI.a[36].c[75];1ECurved:CK.KE.O6.aC.cP;1ESmall:C1.K1.O1.c2;1J3X:C3.K3.O3.c6;1JCurved:C1.K1.O1.c2;1AMedium:CK.KA.O6.aA;1ASmall:C1.K1.O1;1F3X:C3.K3.O3;1FCurved:C1.K1.O1;0YLargeBlockConveyorPipeCorner:CK.KE.O6.aC;1KEnd:CK.KE.O6.aC;1N3X:C[60].K[42].OI.a[36];1KFlange:CK.KE.O6.aC;1Q3X:C[60].K[42].OI.a[36];1KSeamless:CK.KE.O6.aC;1S3X:C[60].K[42].OI.a[36];0OSorter/LargeBlockConveyorSorter:BK.C[120].K[50].O2.a[50];1JIndustrial:BK.C[120].K[50].O2.a[50];0VMediumBlockConveyorSorter:B5.CC.K5.O2.a5;0VSmallBlockConveyorSorter:B5.CC.K5.O2.a5;0HryoChamber/LargeBlockBed:AA.CU.KU.a8;15Free:CU.KK.a8;12CryoChamber:AA.BU.CK.E8.K[40].M3.O8;16LabVat:AK.BU.CA.KU.M3.O8;16Room:AA.BU.CK.E8.K[40].M3.O8;12HalfBed:CG.E3.KE.a6;19Offset:CG.E3.KE.a6;12InsetBed:CU.K[60].a8;0SSmallBlockBunkBed:CF.KK.a5;12CryoChamber:A5.BF.CA.E4.KK.M3.O4;0HubeBlock/AirDuct1:CU.KK.L4.cA;0X2:CU.KK.L4.cA;0XCorner:CU.KK.L4.cA;0XGrate:CA.KA;0XRamp:CU.KK.L4.cA;0XT:CU.KF.L4.c8;0XX:CU.KA.L4.c5;0RngledInteriorWallA:CA.KP;18B:CA.KP;0RrmorCenter:c[140];0Worner:c[120];0VInvCorner:c[135];0VSide:c[130];0QBarredWindow:C3.I1;12Crossed:C4.I2;19Face:C4.I2;1DInv:C4.I2;19Side:C4.I2;1Alope:C6.I3;12Face:C3.I1;16Inv:C3.I1;12Side:C3.I1;16Inv:C3.I1;13lope:C4.I2;0RridgeWindow1x1Face:AI.I8.K4.c2;19Inverted:AC.I5.KC.c6;15Slope:AP.I8.KA.c5;0QCatwalk:CG.I4.aK;0XCorner:CO.I4.aW;0XHalf:CA.I2.aA;11CenterRailing:CE.I2.aG;11OuterRailing:CE.I2.aG;11Railing:CI.I2.aM;0XRailingEnd:CS.I4.a[38];14HalfLeft:CS.I4.a[36];18Right:CS.I4.a[36];0XStraight:CO.I4.aW;0XTriangular:CA.I2.aA;17Railing:CI.I2.aI;0XWall:CK.I4.aQ;0RontinuousRailing2x1Left:CA.K7;1ETip:CA.K7;1ARight:CA.K7;1FTip:CA.K7;17Center:C8.K6;18orner:CG.KC;17Diagonal:CC.K9;18ouble:CG.KC;17Gate:C8.K4;17HalfLeft:C8.K4;1BRight:C8.K4;17Round:CE.KA;17Straight:C8.K6;0Srridor:CU.K[100];0YCorner:CU.K[100];0YDoubleWindow:AC.CP.K[65];0YNarrow:CU.K[100];0YRound:CU.K[100];13Corner:CU.K[100];13T:CP.K[70];14ransition:CU.K[100];13X:CK.K[40];0YT:CP.K[70];0YWindow:A6.CU.K[80];14Roof:A6.CU.K[80];0YX:CK.K[40];0QDeadAstronaut:cD.dD;0UBody01:A1.E1.X1;0Z2:A1.E1.X1;0Z3:A1.E1.X1;0Z4:A1.E1.X1;0Z5:A1.E1.X1;0Z6:A1.E1.X1;0QEmbrasure:CK.NA.cU;0RngineerPlushie:F1;15SE2:G1;0RxtendedWindow:AP.IA;14Corner:AA.I4;1AInverted:A[50].IF;1IRailing:A[50].IF;14Diagonal:AZ.IC;1CRailing:AZ.IC;15ome:AP.IA;14End:AP.IA;14Railing:AP.IA;0QFireCover:CA.c4;0ZCorner:CK.c8;0Rreight1:C8.K6;0YSmall:C8.K6;0X2:CG.KC;0YSmall:CG.KC;0X3:CO.KI;0QGratedHalfStairs:CK.K8.a6;16Mirrored:CK.K8.a6;0WStairs:CM.KG.aC;0QHalfArmorBlock:c1;0USlopeArmorBlock:c1;0UWindow:AA.I4.cA;10Corner:AK.I8.cK;16Inv:AK.I8.cK;10Diagonal:AE.I6.cE;10Inv:AA.I4.cA;10Round:AI.I7.cG;0ReavyHalfArmorBlock:N1.c3;0ZSlopeArmorBlock:N1.c2;0QLargeArmor2x1HalfSlopedPanelHeavyLeft:N3.c9;1NRight:N3.c9;1ILightLeft:c3;1NRight:c3;1DTipPanelHeavyLeft:N3.c9;1QRight:N3.c9;1LLightLeft:c3;1QRight:c3;13SlopedPanelHeavy:N6.cI;1ELight:c5;1ETipHeavy:N6.cI;1HLight:c5;19SideBasePanelHeavy:N4.cC;1RInv:N4.cC;1MLight:c5;1RInv:c5;1DTipPanelHeavy:N2.c6;1QInv:N2.c6;1LLight:c3;1QInv:c3;10CenterPanelHeavy:N5.cF;1BLight:c5;10HalfCenterPanelHeavy:N3.c8;1FLight:c3;14PanelHeavy:N3.c8;19Light:c3;14SlopedPanelHeavy:N3.c9;1FLight:c4;10PanelHeavy:N5.cF;15Light:c5;10QuarterPanelHeavy:N2.c5;1CLight:c2;10SlopedPanelHeavy:N7.cL;1BLight:c6;16SidePanelHeavy:N3.c8;1FLight:c3;0VBarredWindow:CU.IK;171x2:C[60].I[40];17Crossed:C[40].IU;1E1x2:C[80].I[60];1EFace:CU.IK;1IInv:CU.IK;1ESide:CK.IK;1IInv:CK.IK;1Flope:C[50].I[40];17Face:CN.IF;1BInv:CN.IF;17Side:CF.IF;1BInv:CF.IF;18lope:C[40].IP;10l:C6.L1.c5;11Stack:C[60].I8.LA.N4.c[50];11Three:CI.L3.cF;0WlockArmorBlock:cP;15Corner:c4;1B2Base:cA;1CTip:c3;1BInv:cL;1BSquare:c7;1HInverted:cJ;15HalfCorner:c6;19SlopeCorner:c2;1KInverted:cN;1EInverted:cM;1EdCorner:cB;1LBase:cB;15InvCorner2Base:cM;1FTip:cG;15RaisedSlopedCorner:cH;16oundCorner:c4;1GInv:cL;1ASlope:cD;15Slope:cD;1A2Base:cJ;1BTip:c6;1ATransition:cA;1KBase:cG;1OMirrored:cG;1KMirrored:cA;1KTip:c5;1NMirrored:c5;1AdCorner:cD;1HBase:cK;1HTip:c5;16quareSlopedCornerBase:cI;1NTip:c6;1QInv:c9;10BarCounter:A6.CA.KG.O1;1ACorner:AA.CE.KO.O2;10CableRun:CK.KK.c5;18Corner:CU.KU.c8;18Long:C[40].K[40].cA;1COffset:C[40].K[40].cA;18Offset:CK.KK.c5;18Style2:CK.KK.c5;1EOffset:CK.KK.c5;11onduitBoxes:CK.aK;1CInv:CK.aK;17Corner:C6.aA;17Down:C2.a1;17Junction:CF.aK;1FCorner:CK.a[40];1FInv:CF.aK;17Straight:CA.aK;17Transition:CA.aU;1HInv:CA.aU;17Up:CK.a[40];13soleModule:C[50].K[50];1DCorner:CU.KU;13veyorCap:CA.KA;18PipeCap:CA.KA;11ylindricalColumn:CA.KP;10DeskChairless:CU.KU;1DCorner:CK.KK;1JInv:C[60].K[60];10FloorCenter:CA.KA.cK;1BMirrored:CA.KA.cK;15Decal:CA.KA.cK;1AMirrored:CA.KA.cK;15Edge:CA.KA.cK;19Mirrored:CA.KA.cK;15Passage:CA.KA.cK;1CMirrored:CA.KA.cK;16lanSign1:C4.K2;1E0:C4.K2;1E1:C4.K2;1E2:C4.K2;1E3:C4.K2;1E4:C4.K2;1E5:C4.K2;1E6:C4.K2;1E7:C4.K2;1E8:C4.K2;1E9:C4.K2;1D2:C4.K2;1E0:C4.K2;1E1:C4.K2;1D3:C4.K2;1D4:C4.K2;1D5:C4.K2;1D6:C4.K2;1D7:C4.K2;1D8:C4.K2;1D9:C4.K2;15Slab:C[80].K[80].c[160];10HeavyArmorCornerSquare:NF.c[40];1MInverted:N[40].c[112];1AHalfCorner:NC.c[40];1ESlopeCorner:N4.cC;1PInverted:N[45].c[139];1JInverted:N[45].c[133];1JdCorner:N5.c[45];1QBase:NF.c[45];1ARaisedSlopedCorner:NU.c[100];1ASlopeTransition:NI.c[60];1PBase:NZ.c[95];1TMirrored:NZ.c[95];1PMirrored:NI.c[60];1PTip:N9.cU;1SMirrored:N9.cU;1FdCorner:NP.c[75];1MBase:N[40].c[127];1MTip:N6.cN;1BquareSlopedCornerBase:NZ.c[105];1STip:N9.cU;1VInv:NI.c[55];10InsetWall:CA.KP;19Corner:CA.KP;1FInverted:CA.KP;19Pillar:CA.KP;19Slope:C7.KJ;12take2x1SlopeBase:CF.cG;1ETip:C5.c6;16Corner:CA.cA;17ube:CK.cK;16Half:CA.cA;1A2:CA.cA;1ACorner:C4.c4;13eriorWall:CA.KP;10LabDesk:CU.D4.KU.O2;13Sink:CU.KU.O2;12rgeCornerVivarium:A[300].C[100].I[100].K[300].a[50];15Vivarium:A[500].C[100].I[100].K[150].a[50];10ModularBridgeCorner:AK.I5.cK;1J2x1BaseL:AA.I4.cA;1RFloorless:AA.I4.cA;1QR:AA.I4.cA;1RFloorless:AA.I4.cA;1JFloorless:AK.I5.cK;1DEmpty:AU.I6.cA;1DFloor:AU.I6.cA;1DHalfSlopedCorner:AK.I5.cG;1TFloorless:AK.I5.cG;1DRaisedSlopedCorner:AK.I5.cO;1VFloorless:AK.I5.cO;1DSideL:AA.I4.c8;1HR:AA.I4.c8;1ElopedCornerBase:AK.I5.cK;1TFloorless:AK.I5.cK;10NarrowViewport:A5.CA.cC;1E_2x1Base:A5.CA.cK;1MInv:A5.CA.cK;1ITip:A5.CA.c6;1LInv:A5.CA.c6;1FDouble:AA.CA.cA;1FHalfSlope:A5.CA.cM;1OInv:A5.CA.cM;1FSlope:A5.CA.cC;1KInv:A5.CA.cC;10PipesCorner:CK.LC.c5;1BInner:CU.LI.cA;1BOuter:CA.L6.c1;15End:CK.LC.c5;15Junction:CU.LE.cA;15Straight1:CK.LC.c5;1D2:CK.LC.cA;10RoundEdge:CA.KP;19B:CA.KP;19C:CA.KP;1Aorner:C7.KK;1FB:C7.KK;1FInv:CA.KP;1IB:CA.KP;19SlopeBase:C7.KK;1ETip:C6.KF;15HalfEdge:C6.KF;1DCorner:C5.KA;1JB:C5.KA;1JInv:C7.KK;1MB:C7.KK;10SciFiWall:CA.KP;11erverRack1:CK.KU;1A3:CK.KU;11mallCornerVivarium:A[60].CK.I[40].K[60].aA;15Vivarium:A[100].CK.I[40].KU.aA;11tatueEngineer:CU.IU.c[60];12ructural_Frame:c[100];1BPlatform:c[500];1JTriangle:c[250];1BSupportBeam3x3:c[50];1M4x4:c[75];1M5x5:c[100];0VCoverWall:CA.c4;14Half:C6.c2;18Mirrored:C6.c2;0VDeadAstronaut:cD.dD;0VGridBeamBlock:cP;18End:cP;18Half:cC;1CSlope:c7;18Junction:cP;18Round:cD;18Slope:cD;1D2x1Base:cJ;1GTip:c7;18TJunction:cP;0VHalfArmorBlock:cC;0ZSlopeArmorBlock:c4;0WeavyBlockArmorBlock:N[50].c[150];1ACorner:NA.cP;1G2Base:NF.c[55];1HTip:N6.cJ;1GInv:N[50].c[125];1AInvCorner2Base:N[45].c[133];1KTip:NP.c[94];1ARoundCorner:N[40].c[125];1LInv:N[50].c[140];1FSlope:N[50].c[130];1ASlope:NP.c[75];1F2Base:N[40].c[112];1GTip:NC.c[40];10HalfArmorBlock:NP.c[75];14SlopeArmorBlock:N6.cJ;0VInteriorPillar:CA.KP.a4;0VRailStraight:C8.L4.cC;0Xmp:CG.K[70];0WoundArmorPanelCornerHeavy:N5.cF;1GLight:c5;1AFaceHeavy:N4.cC;1ELight:c4;1AHeavy:N8.cO;1AInvertedCornerHeavy:N5.cF;1OLight:c5;1ALight:c8;15_Corner:c4;1CInv:cL;16Slope:cD;0VStairs:CU.K[50];11Short:CK.K[40];12olid:CK.K[40];16Half:CA.KK;1ARailing:CK.KU;16Railing:CU.K[50];16SideL:CA.KK;1AR:CA.KK;1BailingL:CK.KU;1HR:CK.KU;0XeelCatwalk:C5.KR.aK;172Sides:C7.KW.aP;17Corner:C7.KW.aP;17Plate:C7.KN.aH;0ZpStairsCenter:CK.K8.a6;16Left:CK.K8.a6;16RailingCenter:CK.KA.aA;1DLeft:CK.KA.aA;1DRight:CK.KA.aA;17ight:CK.K8.a6;0XorageBin1:C5.K5;152:CF.KF;153:C[40].K[40];0Wymbol0:c4;111:c4;112:c4;113:c4;114:c4;115:c4;116:c4;117:c4;118:c4;119:c4;11A:c4;12nd:c4;12postrophe:c4;11B:c4;11C:c4;12olon:c4;11D:c4;12ot:c4;11E:c4;12xclamationMark:c4;11F:c4;11G:c4;11H:c4;12yphen:c4;11I:c4;11J:c4;11K:c4;11L:c4;11M:c4;11N:c4;11O:c4;11P:c4;11Q:c4;12uestionMark:c4;11R:c4;11S:c4;11T:c4;11U:c4;12nderscore:c4;11V:c4;11W:c4;11X:c4;11Y:c4;11Z:c4;0VWarningSign1:C4.K6;170:C4.K4;171:C4.K4;172:C4.K4;173:C4.K4;174:C4.K4;175:C4.K4;176:C4.K2;162:C4.K6;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K6;167:C4.K2;168:C4.K4;169:C4.K4;16Easter10:C4.K4;1D1:C4.K4;1D3:C4.K4;1C2:C4.K6;1C3:C4.K6;1C9:C4.K4;0WindowEdge:CC.KG.a6;11Square:C8.KC.a4;0QMonolith:c[130].d[130];0QPassage2:CK.K[74].a[48];0YFrame:CA.KZ.aP;0YWall:CE.K[50].aW;0XSciFi:CK.K[74].a[48];12Gate:CA.KZ.aP;12Intersection:CA.KZ.aP;12Tjunction:CG.K[55].a[38];12Wall:CE.K[50].aW;13indow:AG.CG.K[60].a[38];10fiCorner:CK.K[74].a[48];0RipeWorkBlockA:CK.KK.LA;13B:CK.KK.LA;0QRailing2x1Left:CA.a7;10Right:CA.a7;0XCenter:C8.a6;0Yorner:CG.aC;0XDiagonal:CC.a9;0Youble:CG.aC;0XHalfLeft:C8.a4;11Right:C8.a4;0XStraight:C8.a6;0QSabiroidPlushie:Z1;0Rhower:A8.CK.KK.aC;0RmallArmor2x1HalfSlopedPanelHeavyLeft:N1.c2;1NRight:N1.c2;1ILightLeft:c1;1NRight:c1;1DTipPanelHeavyLeft:N1.c2;1QRight:N1.c2;1LLightLeft:c1;1QRight:c1;13SlopedPanelHeavy:N1.c3;1ELight:c1;1ETipHeavy:N1.c3;1HLight:c1;19SideBasePanelHeavy:N1.c3;1RInv:N1.c3;1MLight:c1;1RInv:c1;1DTipPanelHeavy:N1.c2;1QInv:N1.c2;1LLight:c1;1QInv:c1;10Center:c5;16PanelHeavy:N1.c3;1BLight:c1;11orner:c5;10HalfCenterPanelHeavy:N1.c2;1FLight:c1;14PanelHeavy:N1.c2;19Light:c1;14SlopedPanelHeavy:N1.c2;1FLight:c1;10InvCorner:c5;10PanelHeavy:N1.c3;15Light:c1;10QuarterPanelHeavy:N1.c2;1CLight:c1;10Side:c5;11lopedPanelHeavy:N1.c3;1BLight:c1;16SidePanelHeavy:N1.c2;1FLight:c1;0VBarrel:C6.L1.c5;0WlockArmorBlock:c1;15Corner:c1;1B2Base:c1;1CTip:c1;1BInv:c1;1BSquare:c1;1HInverted:c1;15HalfCorner:c1;19SlopeCorner:c1;1KInverted:c1;1EInverted:c1;1EdCorner:c1;1LBase:c1;15InvCorner2Base:c1;1FTip:c1;15RaisedSlopedCorner:c1;16oundCorner:c1;1GInv:c1;1ASlope:c1;15Slope:c1;1A2Base:c1;1BTip:c1;1ATransition:c1;1KBase:c1;1OMirrored:c1;1KMirrored:c1;1KTip:c1;1NMirrored:c1;1AdCorner:c1;1HBase:c1;1HTip:c1;16quareSlopedCornerBase:c1;1NTip:c1;1QInv:c1;10ConsoleModule:C6.K6;1DCorner:C3.K3;1DInvertedCorner:C3.K3;13veyorCap:C2.K2;1BMedium:CA.KA;11ylindricalColumn:C3.K5;10ExtendedWindow:A3.I1;1ECorner:A2.I1;1KInverted:A6.I2;1EDiagonal:A4.I1;1Fome:A6.I2;1EEnd:A3.I1;10FloorCenter:C1.K1.c2;1BMirrored:C1.K1.c2;15Slab:C8.K8.cG;10HeavyArmorCornerSquare:N1.c2;1MInverted:N1.c4;1AHalfCorner:N1.c2;1ESlopeCorner:N1.c2;1PInverted:N1.c5;1JInverted:N1.c5;1JdCorner:N1.c3;1QBase:N1.c3;1ARaisedSlopedCorner:N2.c4;1ASlopeTransition:N1.c3;1PBase:N2.c4;1TMirrored:N2.c4;1PMirrored:N1.c3;1PTip:N1.c2;1SMirrored:N1.c2;1FdCorner:N1.c3;1MBase:N1.c5;1MTip:N1.c2;1BquareSlopedCornerBase:N2.c4;1STip:N1.c2;1VInv:N1.c3;10Intake2x1SlopeBase:C2.c2;1ETip:C1.c2;16Corner:C1.c2;17ube:C2.c2;16Half:C1.c2;1A2:C1.c2;1ACorner:C1.c2;10KitchenCoffeeMachine:C6.K4.O1;17Sink:C6.K4.a2;10RoundEdge:C3.K5;19Corner:C2.K4;1FB:C2.K4;1FInv:C3.K5;1IB:C3.K5;19SlopeBase:C2.K4;1ETip:C2.K2;15HalfEdge:C2.K2;1DCorner:C2.K2;1JB:C2.K2;1JInv:C2.K2;1MB:C2.K2;0VGridBeamBlock:c1;18End:c1;18Half:c1;1CSlope:c1;18Junction:c1;18Round:c1;18Slope:c1;1D2x1Base:c1;1GTip:c1;18TJunction:c1;0VHeavyBlockArmorBlock:N2.c5;1ACorner:N1.c2;1G2Base:N1.c3;1HTip:N1.c2;1GInv:N1.c4;1AInvCorner2Base:N1.c5;1KTip:N1.c5;1ARoundCorner:N1.c4;1LInv:N1.c5;1FSlope:N1.c4;1ASlope:N1.c3;1F2Base:N2.c4;1GTip:N1.c2;0VRoundArmorPanelCornerHeavy:N1.c2;1GLight:c1;1AFaceHeavy:N1.c3;1ELight:c1;1AHeavy:N1.c3;1AInvertedCornerHeavy:N1.c3;1OLight:c1;1ALight:c1;0VStorageBin1:C5.K5;0Wymbol0:c1;111:c1;112:c1;113:c1;114:c1;115:c1;116:c1;117:c1;118:c1;119:c1;11A:c1;12nd:c1;12postrophe:c1;11B:c1;11C:c1;12olon:c1;11D:c1;12ot:c1;11E:c1;12xclamationMark:c1;11F:c1;11G:c1;11H:c1;12yphen:c1;11I:c1;11J:c1;11K:c1;11L:c1;11M:c1;11N:c1;11O:c1;11P:c1;11Q:c1;12uestionMark:c1;11R:c1;11S:c1;11T:c1;11U:c1;12nderscore:c1;11V:c1;11W:c1;11X:c1;11Y:c1;11Z:c1;0VWarningSign1:C4.K6;170:C2.K1;171:C2.K1;172:C2.K1;173:C2.K1;174:C2.K1;175:C2.K1;176:C4.K2;162:C4.K2;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K2;167:C4.K2;168:C2.K1;169:C2.K1;16Easter10:C2.K1;1D1:C2.K1;1D3:C2.K1;1C2:C4.K6;1C3:C4.K6;1C9:C2.K1;0Window1x1Face:A2.I1;15lat:A2.I1;18Inv:A2.I1;14Inv:A2.I1;14Side:A2.I1;18Inv:A2.I1;15lope:A2.I1;132Face:A3.I1;15lat:A3.I1;18Inv:A3.I1;14Inv:A3.I1;14SideLeft:A3.I1;1CInv:A3.I1;18Right:A3.I1;1DInv:A3.I1;15lope:A3.I1;112x3Flat:A8.I2;18Inv:A8.I2;113x3Flat:AC.I3;18Inv:AC.I3;11Round:A2.I1;16Corner:A2.I1;1CInv:A2.I1;16Face:A2.I1;1AInv:A2.I1;16Inv:A2.I1;18wardsCorner:A2.I1;1JInv:A2.I1;0Rtereolith:c[130].d[130];0SorageShelf1:C[50].IA.K[50].a[50].c[50];122:IU.NK.OK.PK;123:IA.J2.YA.dA.eA;0QTruss:IK.aA;0VAngled:IK.aA;11Small:I2.a1;0VFloor:CG.IO.aU;10Angled:CG.IO.aU;16Inverted:CG.IO.aU;10Half:CE.IC.aK;10T:CG.IM.aU;10X:CG.IK.aU;0Wrame:IA.a5;0VHalf:IA.a5;0ZSmall:I1.a1;0VPillar:CA.KP.a4;11Corner:CA.KP.a4;11Diagonal:CC.KU.a6;11Offset:CA.KP.a4;11Slanted:CA.KP.a4;12mall:CA.KP.a4;11T:CC.KU.a6;11X:CF.KZ.a8;0VSloped:IA.a5;11Frame:I6.a3;11Small:I1.a1;0Wmall:I2.a1;0QViewport1:A8.CA.cA;0Y2:A8.CA.cA;0QWindow1x1Face:AO.IB;10lat:AP.IA;13Inv:AP.IA;0ZInv:AO.IB;0ZSide:AH.I9;13Inv:AH.I9;10lope:AZ.IC;0Y2Face:A[40].IF;10lat:A[50].IF;13Inv:A[50].IF;0ZInv:A[40].IF;0ZSideLeft:AQ.ID;17Inv:AQ.ID;13Right:AQ.ID;18Inv:AQ.ID;10lope:A[55].IG;0W2x3Flat:A[140].IP;13Inv:A[140].IP;0W3x3Flat:A[196].I[40];13Inv:A[196].I[40];0WRound:A[45].IF;11Corner:AX.ID;17Inv:AX.ID;11Face:AL.I9;15Inv:AL.I9;11Inv:A[45].IF;13wardsCorner:AK.ID;1EInv:AK.ID;0WWall:AA.CA.c8;10Left:A8.CA.cA;10Right:A8.CA.cA;0GDebugSphere1/DebugSphereLarge:BK.cA;0R2/DebugSphereLarge:BK.cA;0R3/DebugSphereLarge:BK.cA;0Icoy/LargeDecoy:BA.CA.L2.X1.cU;0MSmallDecoy:B1.C1.X1.a2.c2;0MTrussPillarDecoy:BA.CA.L2.X1.cU;0IfensiveCombatBlock/LargeDefensiveCombat:BK.CU.DK.KK.O4.cK;11SmallDefensiveCombat:BA.C5.D4.K2.O2.c2;0Hoor/(null):B2.C[40].E1.KA.O2.a4.c8;0LCorridorRoundDoor:B2.C[50].E2.O4.aA.c[45];12Inv:B2.C[50].E2.O4.aA.c[45];0LLargeBlockAngledDoorA:B2.C[40].E1.O4.cU;15B:B2.C[40].E1.O4.cU;0VBrigDoorA:B2.CU.E1.IK.O2.cA;13B:B2.CU.E1.IK.O2.cA;0VCentredDoor:B2.C[40].E1.O4.cU;16Glass:AA.B2.CF.E1.O4.cU;0VEvenWideDoor:B6.C[70].OA.a[60].c[300];0VGate:BA.C[100].OK.a[100].c[800];0VHalfCentredDoor:B2.C[40].E1.O4.cK;1AGlass:AA.B2.CF.E1.O4.cK;0VLabDoor:AK.B2.CK.E2.IA.O2;12Inv:AK.B2.CK.E2.IA.O2;0VNarrowDoor:B2.C[40].E1.O4.aA.cZ;15Half:B2.C[40].E1.O4.aA.cP;0VOffsetDoor:A6.B2.CZ.E1.O4.a4.cP;0VSmallGate:B6.C[70].OA.a[60].c[300];0LSlidingHatchDoor:AA.B2.C[50].E2.O4.aA.c[40];11Half:AA.B2.C[50].E2.O4.aA.cU;0MmallBlockAngledDoorA:B2.C[40].E1.O2.cK;0VCentredDoor:B2.CU.E1.O2.cA;16Glass:AA.B2.CA.E1.O2.cA;0QDoor:B2.CU.E1.K8.O2.a4.c6;0QSideDoor:A4.B2.CQ.E1.KA.O2.c8;0Hrill/LargeBlockDrill:B5.C[40].LC.O5.c[300];11Reskin:B5.C[40].LC.O5.c[300];0WPrototechDrill:BK.C[200].L[120].N[80].S3.T1.UK.V[200];0MSmallBlockDrill:B1.CU.L4.O1.cW;11Reskin:B1.CU.L4.O1.cW;0GEmissiveBlock/LargeNeonTubesBendDown:C1.K3.a3;1CUp:C4.KC.aC;18Circle:C4.KC.aC;19orner:C2.K6.a6;18Straight1:C2.K6.a6;1G2:C2.K6.a6;1GDown:C3.K9.a9;1GEnd1:C2.K6.a6;1J2:C4.KA.a6;18T:C3.K9.a9;18U:C6.KI.aI;0USmallNeonTubesBendDown:C1.K1.a1;1CUp:C1.K1.a1;18Circle:C1.K1.a1;19orner:C1.K1.a1;18Straight1:C1.K1.a1;1G2:C1.K1.a1;1GDown:C1.K1.a1;1GEnd1:C1.K1.a1;18T:C1.K1.a1;18U:C1.K1.a1;0IotionControllerBlock/EmotionControllerLarge:A6.BK.CU.EC.KA;1KSmall:A1.B5.C3.E1.K1;0HventControllerBlock/EventControllerLarge:BA.CU.E4.KA;1GSmall:B2.C3.E1.K2;0HxhaustBlock/LargeExhaustCap:C8.KA.O2;15Pipe:CA.L2.O4.cF;0TSmallExhaustCap:C2.K2.O1;15Pipe:C1.O2.a2.c2;0ItendedPistonBase/LargePistonBase:B5.CU.LA.OA.c[50];1EReskin:B5.CU.LA.OA.c[50];0ZSmallPistonBase:B1.C5.O2.a4.cA;1EReskin:B1.C5.O2.a4.cA;0GFlightMovementBlock/LargeFlightMovement:BK.CU.DK.KK.O4.cK;10SmallFlightMovement:BA.C5.D4.K2.O2.c2;0HunctionalBlock/LargeBlockAlgaeFarm:A[60].BA.CU.aU.cU;1FReskin:A[60].BA.CU.aU.cU;16ConduitDamaged:CA.aK;16FarmPlot:C[40].K[40].aA;16PrototechMicroEmitter:BK.CK.NA.QA.R5.V[50].dK;16SeparationCharge:B1.H4.LA.O2.cA;0WServicesTerminal:B8.CC.D6.E4.O2.X2.cN;0XmallBlockPrototechMicroEmitter:B4.C4.N2.Q4.R2.VK.d4;16SeparationCharge:B1.H1.L1.O1.c2;0GGravityGenerator/(null):B[40].C[60].J6.L4.O6.c[150];0WSphere/(null):B[40].C[60].J6.L4.O6.c[150];0Hyro/LargeBlockGyro:B5.C[40].L4.N[50].O4.c[600];0VPrototechGyro:B5.C[40].LG.N[50].R1.T1.U2.V[300];0LSmallBlockGyro:B3.C5.L1.O2.cP;0VPrototechGyro:B3.CK.L4.N5.R1.T1.U2.V[70];0GHeatVentBlock/LargeHeatVentBlock:CK.LA.O5.cP;0USmallHeatVentBlock:C1.L1.O1.c2;0HydrogenEngine/LargeHydrogenEngine:B4.C[70].LC.OC.P1.aK.c[100];1EReskin:B4.C[70].LC.OC.P1.aK.c[100];10PrototechReactor:B[100].C[200].QA.SU.T1.V[400].Y[1000].d[400];0VSmallHydrogenEngine:B1.CK.L4.O4.P1.a6.cU;1EReskin:B1.CK.L4.O4.P1.a6.c[40];0GInteriorLight/AirDuctLight:CU.KK.L4.cA;0UCorridorLight:CU.K[100];12NarrowStowage:CU.K[100];12RoundLight:CU.K[100];0ULabEquipment2:A[100].C[50].K[40].L4.O4;0WrgeBlockConduitLight:CF.aK;1GInv:CF.aK;14HalfTrofferLight:CA.KA.c5;1KInv:CA.KA.c5;14InsetAquarium:AA.CU.J1.KU.O1.aA;19Kitchen:A6.CU.KU.L8.O6;19Light:CA.KK.cA;19TerrariumDesert:AA.CU.J1.KU.O1.aA;1IForest:AA.CU.J1.KU.O1.aA;19WallLight:CA.KP;14LightRound:C2;19Square:C2;19_1corner:C3;1A2corner:C6;14TrofferLight:CA.KK.cA;0ZInsetPlanter:AU.CU.KU.O2.aA;0ZLightPanel:CA.K5;0UOffsetLight:C2;0UPassageSciFiLight:CK.K[74].a[48];0USmallBlockInsetLight:C2.K1.c1;14LightRound:C2;19Square:C2;19_1corner:C2;1A2corner:C4;14SmallLight:C2;0ZLight:C2;14Panel:C2.K1;0UTrussPillarLight:C8.KC.a2;1ASmall:C2.K1.a1;0OTurret/LargeInteriorTurret:B5.CK.K6.O2.a1.c4;0GJukebox/Jukebox:B4.CA.E4.KF;0OLargeBlockInsetEntertainmentCorner:BA.CK.E8.KU;0OSmallBlockJukeboxReskin:B2.C2.E1.K4;0ImpDrive/LargeJumpDrive:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];14Reskin:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];0VPrototechJumpDrive:B[300].C[180].JU.QU.RK.T1.V[200].d[1400];0QSmallPrototechJumpDrive:BK.CK.J4.Q8.R4.T1.VF.d[100];0GKitchen/LargeBlockKitchen:A4.CU.KK.L6.O6;0GLCDPanelsBlock/LabEquipment:A4.B6.CF.KF.O1;171:A[40].CU.D4.KK.O4;173:AG.C[50].K[60].OC.Y2.d8;0XrgeBlockBillboard:A4.B6.CA.EA.KA;1ERound:A6.BA.CF.EK.KF;15LabDeskMicroscope:A6.B6.CK.D8.E4.KK;0VMedicalStation:B6.CF.E2.KF.M1.O2;0Hadder2/(null):CK.KA.aA;0OLadderShaft:C[40].K[80].a[50];0Vmall:CK.KA.aA;0OTrussLadder:CK.IK.KA.aU;0IndingGear/LargeBlockLandingGear:CK.O6.c[150];1DReskin:CA.O4.c[60];12MagneticPlate:C[60].OK.c[450];12SmallMagneticPlate:C3.O1.cF;0SSmallBlockLandingGear:C5.O1.c2;1DReskin:C3.O1.c2;12MagneticPlate:CF.O3.c6;12SmallMagneticPlate:C1.O1.c2;0IrgeGatlingTurret/(null):BA.C[40].NF.O8.a6.c[40];0ZAutoCannonTurret:BA.C[40].N6.O4.a4.cK;1FType2:BA.C[40].N6.O4.a4.cK;0ZLargeGatlingTurretReskin:BA.C[40].NF.O8.a6.c[40];0ZSmallGatlingTurret:BA.CU.N5.O4.a6.cF;1HReskin:BA.CU.N5.O4.a6.cF;0LMissileTurret/(null):BA.C[50].L6.NF.OG.c[40];0ZLargeBlockMediumCalibreTurret:BK.C[280].LU.NU.OK.c[300];1SType2:BK.C[280].LU.NU.OK.c[300];14CalibreTurret:BK.C[400].L[40].N[50].OU.c[450];1HType2:BK.C[400].L[40].N[50].OU.c[450];14MissileTurretReskin:BA.C[50].L6.NF.OG.c[40];0ZSmallBlockMediumCalibreTurret:BK.C[100].L6.NA.OA.c[50];1SType2:BK.C[100].L6.NA.OA.c[50];14MissileTurret:BA.C[40].L2.N5.O8.cF;1HReskin:BA.C[40].L2.N5.O8.cF;0IserAntenna/LargeBlockLaserAntenna:A4.B[50].C[40].DU.OG.XK.c[50].d[100];1FType2:A4.B[50].C[40].DU.OG.XK.c[50].d[100];0TSmallBlockLaserAntenna:A2.BU.CA.D5.O5.X5.cA.dA;1FType2:A2.BU.CA.D5.O5.X5.cA.dA;0GMedicalRoom/InsetRefillStation:CU.E4.KK.N2.O6;0SLargeMedicalRoom:BA.C[80].EA.K[240].L5.MF.N[60].aK;18Reskin:BA.C[80].EA.K[240].L5.MF.N[60].aK;0XRefillStation:CA.E4.K9.N2.O6;0SSmallRefillStation:CA.E4.K9.N2.O6;0IrgeBlock/LargeShipMergeBlock:B2.CF.L6.O2.cC;0RSmallShipMergeBlock:B1.C5.O1.a2.c4;10SmallMergeBlock:B1.C3.O1.a1.c2;0HotorAdvancedRotor/LargeAdvancedRotor:LA.cU;14HingeHead:CA.L5.cF;0ZMediumHingeHead:C5.L3.c8;0ZSmallAdvancedRotor:L6.cK;1HSmall:a6.cC;14HingeHead:C2.L1.c3;0TStator/LargeAdvancedStator:B5.CK.L5.O5.cU;15Hinge:B5.CK.L5.O5.cU;10MediumHinge:B3.CF.L3.O3.cK;10SmallAdvancedStator:B3.CF.L3.O3.cK;1JSmall:B1.C5.O1.a1.c6;15Hinge:B1.C5.L1.O1.c6;0LRotor/LargeRotor:LA.cU;0RSmallRotor:a6.cC;0LStator/LargeStator:B5.CK.L5.O5.cU;0SSmallStator:B3.CF.O3.a3.cK;0Muspension/OffroadShortSuspension1x1:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I2x2:CA.L6.O6.aC.cF;1LMirrored:CA.L6.O6.aC.cF;1I3x3:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I5x5:CU.LK.OK.aU.c[45];1Lmirrored:CU.LK.OK.aU.c[45];14mallShortSuspension1x1:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N2x2:C5.O1.a2.c5;1QMirrored:C5.O1.a2.c5;1N3x3:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N5x5:CA.O2.a4.cA;1Qmirrored:CA.O2.a4.cA;19uspension1x1:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I2x2:C7.O1.a2.c8;1LMirrored:C7.O1.a2.c8;1I3x3:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I5x5:CC.O2.a4.cG;1Lmirrored:CC.O2.a4.cG;14uspension1x1:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D2x2:CF.L6.O6.aC.cP;1GMirrored:CF.L6.O6.aC.cP;1D3x3:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D5x5:C[40].LK.OK.aU.c[70];1Gmirrored:C[40].LK.OK.aU.c[70];0WShortSuspension1x1:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B2x2:CA.L6.O6.aC.cF;1EMirrored:CA.L6.O6.aC.cF;1B3x3:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B5x5:CU.LK.OK.aU.c[45];1Emirrored:CU.LK.OK.aU.c[45];0XmallShortSuspension1x1:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G2x2:C5.O1.a2.c5;1JMirrored:C5.O1.a2.c5;1G3x3:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G5x5:CA.O2.a4.cA;1Jmirrored:CA.O2.a4.cA;12uspension1x1:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B2x2:C7.O1.a2.c8;1EMirrored:C7.O1.a2.c8;1B3x3:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B5x5:CC.O2.a4.cG;1Emirrored:CC.O2.a4.cG;0Xuspension1x1:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;162x2:CF.L6.O6.aC.cP;19Mirrored:CF.L6.O6.aC.cP;163x3:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;165x5:C[40].LK.OK.aU.c[70];19mirrored:C[40].LK.OK.aU.c[70];0HyProgrammableBlock/LargeProgrammableBlock:B2.C4.E1.L2.O1.cL;1MReskin:B2.C4.E1.L2.O1.cL;10SmallProgrammableBlock:B2.C2.E1.L2.O1.c2;1MReskin:B2.C2.E1.L2.O1.c2;0GOffensiveCombatBlock/LargeOffensiveCombat:BK.CU.DK.KK.O4.cK;11SmallOffensiveCombat:BA.C5.D4.K2.O2.c2;0HreDetector/LargeOreDetector:BP.C[40].DK.O5.c[50];18Reskin:BP.C[40].DK.O5.c[50];0SSmallBlockOreDetector:B1.C2.D1.O1.c3;0XOreDetectorReskin:B1.C2.D1.O1.c3;0HxygenFarm/LargeBlockOxygenFarm:A[60].BA.CU.aU.cU;1BReskin:A[60].BA.CU.aU.cU;0MGenerator/(null):B5.C5.L2.O4.c[120];0WIrrigationSystem:B5.CK.LA.O6.c[100];0WLargeBlockOxygenGeneratorLab:A[40].B5.CK.L4.O4.c[160];16PrototechOxygenGenerator:BK.C[40].LA.NA.RA.T1.UA.V[150];0WOxygenGeneratorSmall:B3.C8.L2.O1.c8;0WSmallBlockOxygenGeneratorLab:A3.B3.C8.L2.O1.c6;0MTank/(null):B8.C[40].L[40].a[60].c[80];0RLargeBlockOxygenTankLab:B8.C[40].L[40].a[60].c[80];0WHydrogenTank:B8.C[40].L[80].a[60].c[280];18Bulk:B8.C[40].L[80].a[60].c[280];18Industrial:B8.C[40].L[80].a[60].c[280];18Small:B8.C[40].L[40].a[60].c[80];1DLab:B8.C[40].L[40].a[60].c[80];0ROxygenTankSmall:B8.CA.L8.aA.cG;0RSmallHydrogenTank:B4.CK.LK.aU.c[40];18Bulk:B4.CK.LK.aU.c[40];18Lab:B4.CK.LK.aU.c[40];18Small:B4.C2.L1.a2.c3;0WOxygenTankSmall:B4.C1.L1.a1.c2;0GParachute/LgParachute:B2.CP.O3.a5.c9;0QSmParachute:B1.C2.O1.a1.c2;0Issage/(null):CK.K[74].a[48];0IthRecorderBlock/LargePathRecorderBlock:BK.CU.DK.KK.O4.cK;0YSmallPathRecorderBlock:BA.C5.D4.K2.O2.c2;0HistonBase/LargePistonBase:B5.CU.LA.OA.c[50];0RSmallPistonBase:B1.C5.O2.a4.cA;0MTop/LargePistonTop:L8.cA;14Reskin:L8.cA;0QSmallPistonTop:L2.c4;14Reskin:L2.c4;0Hlanter/LargeBlockPlanters:A8.CK.KA.a8;0Hrojector/LargeBlockConsole:B8.CU.EA.KK;0VProjector:B2.C4.L2.O1.cL;0QSmallProjector:B2.C2.L2.O1.c2;0GRadioAntenna/LargeBlockCompactRadioAntenna:B8.CK.LK.X[40].aU.c[40];1MReskin:B8.CK.K[80].X[40].aU.c[40];13RadioAntenna:B8.CU.L[40].X[40].a[60].c[80];1FDish:B8.C[40].I[120].X[40].c[80];0TSmallBlockCompactRadioAntennaReskin:B1.C1.K3.X4.a1.c2;13RadioAntenna:B1.C1.X4.a1.c2;0Heactor/LargeBlockLargeGenerator:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];1CWarfare2:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];0YSmallGenerator:BP.C[40].L8.N4.O6.Y[100].c[80];1CWarfare2:BP.C[40].L8.N4.O6.Y[100].c[80];0OSmallBlockLargeGenerator:BP.C9.L3.N9.O5.Y[95].c[60];1CWarfare2:BP.C9.L3.N9.O5.Y[95].c[60];0YSmallGenerator:BA.CA.L1.N2.O1.Y3.c3;1CWarfare2:BA.CA.L1.N2.O1.Y3.c3;0Ifinery/Blast Furnace:BA.CK.OA.c[120];0PLargePrototechRefinery:BK.C[40].LK.NK.S5.T1.UA.V[675];0URefinery:BK.C[40].LK.NK.OG.c[1200];12Industrial:BK.C[40].LK.NK.OG.c[1200];0PSmallPrototechRefinery:BK.CK.LG.NK.S2.T1.U3.V[70];0JlectorLight/LargeBlockFloodlight:A4.CK.IA.KA.c8;1FAngled:A4.CK.IA.KA.c8;1FCornerL:A4.CK.IA.KA.c8;1LR:A4.CK.IA.KA.c8;16rontLight:A4.CF.KK.L2.c8;0VOffsetSpotlight:A1.C2;0VRotatingLightLarge:C3.O1;18Small:C3.O1;0VSmallBlockFloodlight:A2.C1.I4.K1.c1;1FAngled:A2.C1.I4.K1.c1;1LRotated:A2.C1.I4.K1.c1;1FCornerL:A2.C1.I4.K1.c1;1LR:A2.C1.I4.K1.c1;1FDown:A2.C1.I4.K1.c1;16rontLight:A2.C1.K1.L1.c1;0ImoteControl/LargeBlockRemoteControl:BF.CA.KA.O1;0USmallBlockRemoteControl:B1.C1.K2.O1;0GSafeZoneBlock/SafeZoneBlock:B[120].C[180].JA.N[80].c[800].f5;17Reskin:B[120].C[180].JA.N[80].c[800].f5;0Hearchlight/LargeSearchlight:A4.B5.CK.L2.O4.c5;0SSmallSearchlight:A2.B5.C3.L1.O2.c1;0InsorBlock/LargeBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0SSmallBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0HhipConnector/Connector:BK.C[40].O8.aC.c[150];13Medium:B6.CC.O6.a6.cL;13Small:B4.C4.O1.a2.c7;0ULargeBlockInsetConnector:BK.C[40].O8.aC.c[150];1ISmall:BK.C[40].O8.aC.c[150];14Structural_PlatformConnector:BK.C[40].O8.aC.c[500];0USmallBlockInsetConnector:B4.C4.O1.a2.c7;1IMedium:B6.CC.O6.a6.cL;0KGrinder/LargeShipGrinder:B2.CU.L1.O4.cK;18Reskin:B2.CU.L1.O4.cK;0SSmallShipGrinder:B2.CH.O4.a4.cC;18Reskin:B2.CH.O4.a4.cC;0KWelder/LargeShipWelder:B2.CU.L1.O2.cK;16Reskin:B2.CU.L1.O2.cK;0RSmallShipWelder:B2.CH.O2.a6.cC;16Reskin:B2.CH.O2.a6.cC;0HmallGatlingGun/(null):B1.C1.N2.O1.a6.c4;0WSmallBlockAutocannon:B1.C2.N2.O1.a2.c6;1GType2:B1.C2.N2.O1.a2.c6;11GatlingGunWarfare2:B1.C1.N2.O1.a6.c4;0LMissileLauncher/(null):B1.C2.L4.N1.O1.c4;11LargeBlockLargeCalibreGun:B5.CK.LK.NK.c[250];1QType2:B5.CK.LK.NK.c[250];1BTorpedoLauncher:BK.C[100].L[40].N[50].OA.c[300];16FlareLauncher:B4.CA.LA.cK;16InsetFlareLauncher:B4.CA.LA.cK;16MissileLauncher:B4.C8.LP.NU.O6.cZ;11SmallBlockTorpedoLauncher:BA.CK.L5.N5.O2.cU;16FlareLauncher:B1.C1.L3.c2;16InsetFlareLauncher:B1.C1.L3.c2;16MissileLauncherWarfare2:B1.C2.L4.N1.O1.c4;10Reload/LargeRailgun:B[100].C[150].L[60].P[100].c[350].d[150];17SmallBlockMediumCalibreGun:B1.CA.LA.N5.cP;1XType2:B1.CA.LA.N5.cP;1CRailgun:BK.CK.L6.PA.cP.dK;1DocketLauncherReload:B2.CO.K[50].L8.NA.O4.a[50].c8;0HolarPanel/LargeBlockColorableSolarPanel:A4.B4.CE.IC.bW.c4;1KCorner:A2.B4.C7.I6.bG.c2;1QInverted:A2.B4.C7.I6.bG.c2;11SolarPanel:A4.B4.CE.IC.bW.c4;0RSmallBlockColorableSolarPanel:A1.B1.C2.I4.b8.c2;1KCorner:A1.B1.C2.I2.b4.c1;1QInverted:A1.B1.C2.I2.b4.c1;11SolarPanel:A1.B1.C2.I4.b8.c2;0IundBlock/LargeBlockSoundBlock:B3.C6.K4;0RSmallBlockSoundBlock:B3.C6.K4;0HpaceBall/SpaceBallLarge:BK.CU.J3.c[225];0ZSmall:B7.CA.J1.c[70];0HtoreBlock/AtmBlock:BA.CK.E4.O2.cK;0RStoreBlock:BA.CK.E4.O6.cU;0HurvivalKit/SurvivalKit:B5.C2.E1.M3.O4.c6;13Large:B5.C2.E1.M3.O4.cU;18Reskin:B5.C2.E1.M3.O4.cU;13SmallReskin:B5.C2.E1.M3.O4.c6;0GTargetDummyBlock/TargetDummy:B4.E1.O2.aA.cF;0HerminalBlock/ControlPanel:B1.C1.E1.c1;0ULargeBlockAccessPanel1:B5.CF.K5;1F2:CF.K5.aA;1F4:CA.KA;14SciFiTerminal:B2.C4.E4.K2;15erverRack2:CK.KU;0ZControlPanelPedestal:B1.CA.E1.K5;10rate:CO.O4.a8.cK;0ZFreezer:AA.CK.KK.aA;0USmallBlockAccessPanel1:C8.K2.a2;1F2:C2.K1.a1;1F3:C4.K1.a1;1F4:CA.KA;14FirstAidCabinet:C3.K3;14KitchenFridge:A2.C6.K4.O1;1BMicrowave:A2.C6.K4.O1;1BOven:A4.CC.K8.O1;0ZControlPanel:B1.C1.E1.c1;1BPedestal:B1.CA.E1.K5;0IxtPanel/HoloLCDLarge:B8.CA.O1;0XSmall:B8.C5.O1;0QLargeBlockCorner_LCD_1:B3.C5.E1;1B2:B3.C5.E1;1BFlat_1:B3.C5.E1;1G2:B3.C5.E1;0VCurvedLCDPanel:AA.B6.CK.EA.KK;0VDiagonalLCDPanel:A8.B6.CA.EA.KA;0VFullBlockLCDPanel:A6.B6.CK.EA.KK;0VLCDPanel:A6.B6.C6.EA.K1;133x3:A[50].BA.C[50].E[90].KA;135x3:A[90].BF.C[90].E[150].KF;155:A[150].BP.C[150].E[250].KP;13Wide:AC.BC.CC.EK.K2;0VTextPanel:A2.B6.C6.EA.K1;0QSmallBlockConsoleModuleScreens:B2.C6.E2.K6;12rner_LCD_1:B2.C3.E1;1B2:B2.C3.E1;1BFlat_1:B2.C3.E1;1G2:B2.C3.E1;0VCurvedLCDPanel:A1.B4.C4.E3.K4;0VDiagonalLCDPanel:A1.B4.C4.E3.K4;0VFullBlockLCDPanel:A1.B4.C4.E3.K4;0VLCDPanel:A2.B4.C4.E3.K1;13Wide:A2.B8.C8.E6.K1;0VTextPanel:A1.B4.C4.E3.K1;0QTransparentLCDLarge:AA.B6.C8.EA;14Small:A1.B4.C4.E3;0Hhrust/LargeBlockLargeAtmosphericThrust:C[60].L[50].N[40].O[1100].c[230];1JSciFi:C[60].L[50].N[40].O[1100].c[230];12FlatAtmosphericThrust:CP.LK.NF.O[400].c[90];1NDShape:CP.LK.NF.O[400].c[90];1NRound:CP.LK.NF.O[400].c[90];12HydrogenThrust:C[180].L[40].N[250].c[150];1GIndustrial:C[180].L[40].N[250].c[150];1GReskin:C[180].L[40].N[250].c[150];12ModularThruster:C[100].L[40].c[150].e[960];12Thrust:C[100].L[40].c[150].e[960];18SciFi:C[100].L[40].c[150].e[960];0XPrototechThruster:C[325].L[160].N[250].S5.T1.V[500].W[60];0XSmallAtmosphericThrust:C[50].L8.NA.O[110].cZ;1JSciFi:C[50].L8.NA.O[110].cZ;12FlatAtmosphericThrust:CK.L3.N3.OU.cF;1NDShape:CK.L3.N3.OU.cF;1NRound:CK.L3.N3.OU.cF;12HydrogenThrust:C[60].L8.N[40].cP;1GIndustrial:C[60].L8.N[40].cP;1GReskin:C[60].L8.N[40].cP;12ModularThruster:C[60].L8.cP.e[80];12Thrust:C[60].L8.cP.e[80];18SciFi:C[60].L8.cP.e[80];0NSmallBlockLargeAtmosphericThrust:CU.L4.N8.O[90].cK;1JSciFi:CU.L4.N8.O[90].cK;12FlatAtmosphericThrust:CE.L2.N3.OU.c8;1NDShape:CE.L2.N3.OU.c8;1NRound:CE.L2.N3.OU.c8;12HydrogenThrust:CU.LA.NM.cU;1GIndustrial:CU.LA.NM.cU;1GReskin:CU.LA.NM.cU;12ModularThruster:C2.L5.c5.eC;12Thrust:C2.L5.c5.eC;18SciFi:C2.L5.c5.eC;0XPrototechThruster:CC.L1.N5.S1.T1.VA.W3;0XSmallAtmosphericThrust:CM.L1.N1.OI.c3;1JSciFi:CM.L1.N1.OI.c3;12FlatAtmosphericThrust:CB.L1.N1.O6.c2;1NDShape:CB.L1.N1.O6.c2;1NRound:CB.L1.N1.O6.c2;12HydrogenThrust:CF.L2.N4.c7;1GIndustrial:CF.L2.N4.c7;1GReskin:CF.L2.N4.c7;12ModularThruster:C2.L1.c2.e1;12Thrust:C2.L1.c2.e1;18SciFi:C2.L1.c2.e1;0HimerBlock/TimerBlockLarge:B5.CU.K6;11ReskinLarge:B5.CU.K6;17Small:B1.C3.K2;11Small:B1.C3.K2;0HransponderBlock/LargeBlockTransponder:BA.CK.X5.cU;0XSmallBlockTransponder:B2.C2.X1.c3;0HurretControlBlock/LargeTurretControlBlock:BK.CU.DK.E6.KK.O4.cK;0ZSmallTurretControlBlock:BA.CA.D4.E1.K4.O2.c4;0GUpgradeModule/LargeEffectivenessModule:C[50].O4.aF.c[100].dK;10nergyModule:C[40].O4.PK.aK.c[100];0ZProductivityModule:B[60].C[40].O4.aK.c[100];0GVendingMachine/FoodDispenser:BA.CA.EA.KK.O4;0VVendingMachine:BA.CA.E4.KK.O4;0HirtualMass/VirtualMassLarge:BK.CU.J9.c[90].dK;13Small:B2.C2.J1.c3.d2;0GWarhead/LargeExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B2.CC.H6.IO.aC.cK;10Type2:B2.CC.H6.IO.aC.cK;0OSmallExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B1.C1.H2.I1.a2.c4;10Type2:B1.C1.H2.I1.a2.c4;0Hheel/OffroadRealWheel:C[50].LK.c[70];121x1:CU.LA.cU;15mirrored:CU.LA.cU;122x2:C[40].LF.c[50];15Mirrored:C[40].LF.c[50];125x5:C[70].LU.c[130];15mirrored:C[70].LU.c[130];12mirrored:C[50].LK.c[70];0TSmallRealWheel:CF.L3.c8;171x1:C5.L1.c2;1Amirrored:C5.L1.c2;172x2:CF.L3.c8;1AMirrored:CF.L3.c8;175x5:CP.L5.cF;1Amirrored:CP.L5.cF;17mirrored:CF.L3.c8;0YWheel1x1:C5.L1.c2;132x2:CA.L2.c5;133x3:CF.L3.c8;135x5:CP.L5.cF;0TWheel1x1:CU.LA.cU;0Y2x2:C[40].LF.c[50];0Y3x3:C[50].LK.c[70];0Y5x5:C[70].LU.c[130];0MRealWheel:C[50].LK.c[70];0V1x1:CU.LA.cU;0Ymirrored:CU.LA.cU;0V2x2:C[40].LF.c[50];0YMirrored:C[40].LF.c[50];0V5x5:C[70].LU.c[130];0Ymirrored:C[70].LU.c[130];0Vmirrored:C[50].LK.c[70];0MSmallRealWheel:CF.L3.c8;101x1:C5.L1.c2;13mirrored:C5.L1.c2;102x2:CF.L3.c8;13Mirrored:CF.L3.c8;105x5:CP.L5.cF;13mirrored:CP.L5.cF;10mirrored:CF.L3.c8;0RWheel1x1:C5.L1.c2;0W2x2:CA.L2.c5;0W3x3:CF.L3.c8;0W5x5:CP.L5.cF;0MWheel1x1:CU.LA.cU;0R2x2:C[40].LF.c[50];0R3x3:C[50].LK.c[70];0R5x5:C[70].LU.c[130];0HindTurbine/LargeBlockWindTurbine:B2.CK.IO.K[40].O8;1DReskin:B2.CK.IO.K[40].O8;"
;static Dictionary<string,int[]>ɑ=ɐ();public static bool þ(string ɒ,out int[]ü)=>ɑ.TryGetValue(ɒ,out ü);public static
string Ā(int ÿ)=>Ɏ[ÿ];static Dictionary<string,int[]>ɐ(){Dictionary<string,int[]>ɓ=new Dictionary<string,int[]>();string ɔ=
string.Empty;int ɕ=0;while(ɕ<ɏ.Length){int ɗ=ɖ(ɏ[ɕ])*36+ɖ(ɏ[ɕ+1]);ɕ+=2;int ɘ=ɏ.IndexOf(':',ɕ);string ə=ɔ.Substring(0,ɗ)+ɏ.
Substring(ɕ,ɘ-ɕ);ɕ=ɘ+1;List<int>ɚ=new List<int>();while(ɏ[ɕ]!=';'){int ÿ=ɛ(ɏ[ɕ]);ɕ++;int Ă;if(ɏ[ɕ]=='['){int ɜ=ɏ.IndexOf(']',ɕ);Ă
=int.Parse(ɏ.Substring(ɕ+1,ɜ-ɕ-1));ɕ=ɜ+1;}else{Ă=ɖ(ɏ[ɕ]);ɕ++;}ɚ.Add(ÿ);ɚ.Add(Ă);if(ɏ[ɕ]=='.'){ɕ++;}}ɓ.Add(ə,ɚ.ToArray());
ɔ=ə;ɕ++;}return ɓ;}static int ɖ(char Ě){if(Ě>='0'&&Ě<='9'){return Ě-'0';}return Ě-'A'+10;}static int ɛ(char Ě){if(Ě>='A'
&&Ě<='Z'){return Ě-'A';}if(Ě>='a'&&Ě<='z'){return Ě-'a'+26;}if(Ě>='0'&&Ě<='9'){return Ě-'0'+52;}return Ě=='-'?62:63;}