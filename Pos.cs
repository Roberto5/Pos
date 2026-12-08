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
UpdateFrequency.Once;}static System.Action<String>E;static IMyGridTerminalSystem F;List<U>W=new List<U>(),Z=new List<U>();List<string>c
=new List<string>();bool d,e;static G P;Dictionary<string,f>g=new Dictionary<string,f>(StringComparer.OrdinalIgnoreCase);
MyIni R=new MyIni();string T="";TimeSpan h;public void
 Save
(){if(!string.IsNullOrEmpty(Storage)){MyIniParseResult Q;if(!R.TryParse(Storage,out Q)){P.S("Unable to parse Storage: '"+
Q.ToString()+"'"+Storage);Storage="";return;}}foreach(f k in g.Values){state m=k.l==state.start?state.pause:k.l;R.Set(n(k
.o),"StateOfPrinter",m.ToString());for(int q=0;q<k.s.Length;q++)R.Set(n(k.o),"Step"+q,k.s[q]);}Storage=R.ToString();}
public void
 Main
(string u,UpdateType w){h+=Runtime.TimeSinceLastRun;if(!e||h.TotalSeconds>=5){ª();e=true;h=TimeSpan.Zero;}List<string>µ=
new List<string>();List<f>À=º(µ);Á(u,À);Z.Clear();c.Clear();d=false;bool Â=false;Dictionary<MyItemType,MyFixedPoint>Ã=new
Dictionary<MyItemType,MyFixedPoint>();for(int Ä=0;Ä<W.Count;Ä++){Ã[W[Ä].Å]=W[Ä].Æ;}for(int Ç=0;Ç<À.Count;Ç++){f k=À[Ç];bool É=k.È(
);SortedDictionary<string,MyFixedPoint>Ì=Ê(k.Ë);k.Í(Ì,Ã,(MyFixedPoint)k.Î);if(k.l==state.start||k.l==state.waitForWelding
){k.Ï(this);}k.Ð();if(k.l==state.start){k.Ñ?.ForEach(U=>(U as IMyFunctionalBlock).Enabled=true);}else{k.Ñ?.ForEach(U=>(U
as IMyFunctionalBlock).Enabled=false);}bool Ò=(k.l==state.goHome)||(k.l==state.pause)||(k.l==state.start)||(k.l==state.
waitForWelding)||(k.l==state.error);k.Ó();Â=Â||Ò;P.Ô(k.o+": "+k.l+(É?" (blueprint avanzato)":""),"printer");k.Õ();}if(!Â)Runtime.
UpdateFrequency=UpdateFrequency.None;else Runtime.UpdateFrequency=UpdateFrequency.Update10;d=c.Count>0;for(int Ö=0;Ö<µ.Count;Ö++){P.S(
"Errore configurazione: "+µ[Ö]);}if(d){P.Ô("Unsupported blocks:","printer");for(int q=0;q<c.Count;q++){P.Ô(c[q],"printer");}}P.Ô();P.Ø();}state Ý
(string Ù,int Ú){string Û=R.Get(n(Ù),"StateOfPrinter").ToString();if(string.IsNullOrEmpty(Û)&&Ú==1){Û=T;}state Ü;if(Enum.
TryParse(Û,true,out Ü)){return Ü;}if(!string.IsNullOrEmpty(Û)){P.S("Unable to parse StateOfPrinter for '"+Ù+"': "+Û);}return
state.stop;}void â(string Ù,int[]s){string Þ=n(Ù);for(int ß=0;ß<s.Length;ß++){string à=R.Get(Þ,"Step"+ß).ToString();if(string
.IsNullOrEmpty(à)){s[ß]=0;continue;}int á;if(int.TryParse(à,out á)&&á>=0){s[ß]=á;}else{P.S("Unable to parse Step"+ß+
" for '"+Ù+"': "+à);s[ß]=0;}}}void Á(string u,List<f>À){if(string.IsNullOrWhiteSpace(u)){return;}int ã=u.IndexOf(' ');if(ã<0){P.
S("Usa: start <nome>, pause <nome>, stop <nome>, collision <nome>, nextz <nome> oppure prevz <nome>.");return;}string ä=u
.Substring(0,ã).Trim().ToLowerInvariant();string Ù=u.Substring(ã+1).Trim();List<string>å=new List<string>(){"start",
"pause","stop","collision","nextz","prevz"};if(å.Contains(ä)==false){P.S("Comando non riconosciuto: "+ä);return;}f k=null;for(
int Ç=0;Ç<À.Count;Ç++){if(string.Equals(À[Ç].o,Ù,StringComparison.OrdinalIgnoreCase)){k=À[Ç];break;}}if(k==null){P.S(
"Stampante non trovata o configurazione ambigua: "+Ù);return;}switch(ä){case"start":Runtime.UpdateFrequency=UpdateFrequency.Update10;k.æ();break;case"pause":Runtime.
UpdateFrequency=UpdateFrequency.Update100;k.ç();break;case"stop":Runtime.UpdateFrequency=UpdateFrequency.Update100;k.è();break;case
"collision":k.l=state.error;k.Ð();break;case"nextz":k.é(1);break;case"prevz":k.é(-1);break;}}string n(string Ù)=>"Printer:"+Ù;void
ª(){W.Clear();List<IMyTerminalBlock>ê=new List<IMyTerminalBlock>();F.GetBlocks(ê);for(int ë=0;ë<ê.Count;ë++){
IMyTerminalBlock O=ê[ë];int ì=O.InventoryCount;for(int í=0;í<ì;í++){List<MyInventoryItem>î=new List<MyInventoryItem>();O.GetInventory(í)
.GetItems(î);for(int ï=0;ï<î.Count;ï++){MyInventoryItem ð=î[ï];if(ð.Type.TypeId!="MyObjectBuilder_Component"){continue;}U
ñ=null;for(int ò=0;ò<W.Count;ò++){if(W[ò].Å.Equals(ð.Type)){ñ=W[ò];break;}}if(ñ==null){W.Add(new U(ð.Type,ð.Amount));}
else{ñ.Æ+=ð.Amount;}}}}}class ó{public string o;public IMyProjector Ë;}SortedDictionary<string,MyFixedPoint>Ê(IMyProjector ô
){if(!ô.IsProjecting){return new SortedDictionary<string,MyFixedPoint>();}SortedDictionary<string,MyFixedPoint>Ì=new
SortedDictionary<string,MyFixedPoint>();foreach(var õ in ô.RemainingBlocksPerType){if(õ.Value<=0){continue;}string ö=õ.Key.ToString();
int[]ø;if(!ù.ú(ö,out ø)){c.Add(ö);continue;}for(int û=0;û<ø.Length;û+=2){string ý=ù.ü(ø[û]);MyFixedPoint þ=(MyFixedPoint)ø[
û+1]*õ.Value;if(Ì.ContainsKey(ý)){Ì[ý]+=þ;}else{Ì.Add(ý,þ);}}}foreach(KeyValuePair<string,MyFixedPoint>ÿ in Ì){MyItemType
Ā=MyItemType.MakeComponent(ÿ.Key);U ā=null;for(int Ä=0;Ä<Z.Count;Ä++){if(Z[Ä].Å.Equals(Ā)){ā=Z[Ä];break;}}if(ā==null){Z.
Add(new U(Ā,ÿ.Value));}else{ā.Æ+=ÿ.Value;}}d=c.Count>0;return Ì;}List<f>º(List<string>µ){List<IMyProjector>Ă=new List<
IMyProjector>();F.GetBlocksOfType(Ă);List<ó>ă=new List<ó>();for(int Ą=0;Ą<Ă.Count;Ą++){IMyProjector ô=Ă[Ą];if(string.
IsNullOrWhiteSpace(ô.CustomData)||ô.CustomData.IndexOf("[Printer]",StringComparison.OrdinalIgnoreCase)<0){continue;}MyIni ą=new MyIni();
MyIniParseResult Ć;if(!ą.TryParse(ô.CustomData,out Ć)){µ.Add(ô.CustomName+" ha Custom Data INI non valido: "+Ć.ToString());continue;}
string Ù=ą.Get("Printer","name").ToString().Trim();if(string.IsNullOrEmpty(Ù)){µ.Add(ô.CustomName+
" non ha un valore [Printer] name.");continue;}if(Ù.IndexOfAny(new char[]{'[',']','=','\r','\n'})>=0){µ.Add(ô.CustomName+" ha un name non valido: "+Ù);
continue;}string ć;if(!Ĉ(ą,out ć)){µ.Add(ô.CustomName+" ha parametri [Printer] non validi: "+ć);continue;}ă.Add(new ó{o=Ù,Ë=ô});
}Dictionary<string,int>ĉ=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);Dictionary<long,int>Ċ=new
Dictionary<long,int>();for(int ċ=0;ċ<ă.Count;ċ++){ó Č=ă[ċ];int č;ĉ.TryGetValue(Č.o,out č);ĉ[Č.o]=č+1;long Ď=Č.Ë.CubeGrid.EntityId;
Ċ.TryGetValue(Ď,out č);Ċ[Ď]=č+1;}List<f>À=new List<f>();for(int ċ=0;ċ<ă.Count;ċ++){ó Č=ă[ċ];if(ĉ[Č.o]>1){µ.Add(
"nome stampante duplicato '"+Č.o+"'.");continue;}if(Ċ[Č.Ë.CubeGrid.EntityId]>1){µ.Add("più proiettori configurati condividono la stessa griglia ("+Č
.o+").");continue;}f k;if(!g.TryGetValue(Č.o,out k)){k=new f(Č.o,Č.Ë);k.l=Ý(Č.o,ă.Count);â(Č.o,k.s);k.ď=k.l==state.
waitForWelding;k.Đ();g.Add(Č.o,k);}k.Ë=Č.Ë;À.Add(k);}return À;}static bool Ĉ(MyIni R,out string đ){đ=null;if(R.ContainsKey("Printer",
"componentStockThreshold")){int Ē;if(!int.TryParse(R.Get("Printer","componentStockThreshold").ToString(),out Ē)||Ē<0){đ=
"componentStockThreshold deve essere un intero non negativo.";return false;}}string[]ē=new string[]{"rotorVelocityRPM","pistonWorkingVelocity","pistonHomingVelocity"};for(int Ĕ=0;Ĕ<
ē.Length;Ĕ++){string ĕ=ē[Ĕ];if(!R.ContainsKey("Printer",ĕ)){continue;}float Ė=R.Get("Printer",ĕ).ToSingle(float.NaN);if(
float.IsNaN(Ė)||float.IsInfinity(Ė)||Ė<=0){đ=ĕ+" deve essere un numero finito maggiore di zero.";return false;}}if(R.Get(
"Printer","type").ToString()!="rotor"){string[]ė=new string[]{"minXStep","minYStep"};string[]Ę=new string[]{"maxXStep","maxYStep"
};for(int ę=0;ę<ė.Length;ę++){int Ě=0;int ě=0;bool Ĝ=R.ContainsKey("Printer",ė[ę]);bool ĝ=R.ContainsKey("Printer",Ę[ę]);
if(Ĝ&&(!int.TryParse(R.Get("Printer",ė[ę]).ToString(),out Ě)||Ě<0)){đ=ė[ę]+" deve essere un intero non negativo.";return
false;}if(ĝ&&(!int.TryParse(R.Get("Printer",Ę[ę]).ToString(),out ě)||ě<0)){đ=Ę[ę]+" deve essere un intero non negativo.";
return false;}if(Ĝ&&ĝ&&Ě>ě){đ=ė[ę]+" non può superare "+Ę[ę]+".";return false;}}}return true;}class f{public string o;public
IMyProjector Ë;public state l;float Ğ=Program.C;public int Î=Program.A;float ğ=Program.B,Ġ=Program.D,ġ=0,Ģ=0;HashSet<Vector3I>ģ=new
HashSet<Vector3I>(),Ĥ=new HashSet<Vector3I>();HashSet<MyItemType>ĥ=new HashSet<MyItemType>();Dictionary<string,int>Ħ=new
Dictionary<string,int>();TimeSpan ħ;bool Ĩ;public bool ď;public int[]s=new int[]{0,0,0};int ĩ=0;int[]ě=new int[]{0,0,0};List<
IMyShipWelder>Ī=new List<IMyShipWelder>();List<IMyLightingBlock>ī=new List<IMyLightingBlock>();List<IMySensorBlock>Ĭ=new List<
IMySensorBlock>();ĭ Į,į,İ;ı Ĳ;float[]ĳ=new float[3]{0f,0f,0f};typePrinter Ĵ=typePrinter.axis;List<Vector2>ĵ=new List<Vector2>();int?Ķ,
ķ,ĸ,Ĺ;public List<IMyTerminalBlock>Ñ=null;HashSet<string>ĺ=new HashSet<string>();public f(string Ļ,IMyProjector ô){this.o
=Ļ;this.Ë=ô;ļ();}public void æ(){if(!ļ()){this.l=state.error;this.Ľ(false);return;}this.l=state.start;this.Đ();ľ(this.ğ);
this.Ŀ();this.Ľ(true);this.Ó();this.Ĭ.ForEach(ŀ=>ŀ.Enabled=true);if(this.Ĵ==typePrinter.axis){Ł();this.ě[0]=this.ĵ.Count;
this.ě[1]=0;this.ě[2]=ł();if(this.s[0]<=0){this.s[0]=1;this.s[1]=0;this.s[2]=this.ě[2];}else{this.s[0]=Math.Min(this.s[0],
this.ĵ.Count);this.s[1]=0;this.s[2]=Math.Max(0,Math.Min(this.s[2],this.ě[2]));}}else{float Ń=this.s[0]*this.Ģ;this.ě[0]=(int
)(this.İ?.ń??0/Ģ);if(this.İ!=null){this.İ.Ņ=this.ğ;ņ(Ń);}else P.S("pistonZ not found");if(this.į!=null){this.į.Ņ=this.ğ;
this.į.Ň();}else P.S("pistonY not found");if(this.Ĳ!=null){this.Ĳ.ň(this.Ğ);this.ġ=this.Ĳ.ŉ;}else P.S("rotorX not found");}}
bool ļ(){MyIni R=Ŋ(this.Ë);if(R==null){return false;}string ŋ;if(!Program.Ĉ(R,out ŋ)){P.S(o+
" ha parametri [Printer] non validi: "+ŋ);return false;}typePrinter Ō=R.Get("Printer","type").ToString()=="rotor"?typePrinter.rotor:typePrinter.axis;int ō=R.
Get("Printer","componentStockThreshold").ToInt32(Program.A);float Ŏ=R.Get("Printer","rotorVelocityRPM").ToSingle(3f);float?
Ő=ŏ(R,"pistonWorkingVelocity");float?ő=ŏ(R,"pistonHomingVelocity");float Œ=R.Get("Printer","step").ToSingle(2.5f);if(Œ<=0
||float.IsNaN(Œ)||float.IsInfinity(Œ)){Œ=2.5f;}float[]œ=new float[3]{0f,0f,0f};string[]Ŕ=new string[]{"x","y","z"};for(int
q=0;q<Ŕ.Length;q++){float ŕ=R.Get("Printer","gap"+Ŕ[q]).ToSingle(-1f);if(ŕ>0)œ[q]=ŕ;}int?ŗ=Ŗ(R,"minXStep");int?Ř=Ŗ(R,
"maxXStep");int?ř=Ŗ(R,"minYStep");int?Ś=Ŗ(R,"maxYStep");bool ś=this.Ĵ!=Ō||this.Ģ!=Œ||this.Ķ!=ŗ||this.ķ!=Ř||this.ĸ!=ř||this.Ĺ!=Ś;
for(int q=0;q<this.ĳ.Length;q++){ś|=this.ĳ[q]!=œ[q];}if(this.Î!=ō){this.ĥ.Clear();}if(ś){this.s=new int[]{0,0,0};}this.Ĵ=Ō;
this.Î=ō;this.Ğ=Ŏ;this.ğ=Ő??B;this.Ġ=ő??D;this.Ģ=Œ;this.ĳ=œ;this.Ķ=ŗ;this.ķ=Ř;this.ĸ=ř;this.Ĺ=Ś;this.ĺ.Clear();string Ļ=R.
Get("Printer","trigger").ToString();IMyTerminalBlock Ŝ=F.GetBlockWithName(Ļ);if(Ŝ==null){this.Ñ=ŝ(Ļ);}else{this.Ñ=new List<
IMyTerminalBlock>();this.Ñ.Add(Ŝ);}return true;}public void è(){this.l=state.goHome;this.s=new int[]{0,0,0};this.Ľ(false);this.Ĭ.ForEach
(ŀ=>ŀ.Enabled=false);this.ģ.Clear();this.Ĥ.Clear();this.ĥ.Clear();this.ħ=TimeSpan.Zero;this.ď=false;ľ(this.Ġ);if(this.Ĵ==
typePrinter.axis){Vector2 ş=Ş();this.Į?.Š(ş.X-this.ĳ[0]);this.į?.Š(ş.Y-this.ĳ[1]);this.İ?.Š(0);}else{this.į?.š();this.Ĳ?.Ţ();}}
public void ç(){this.l=state.pause;this.Ó();this.Į?.Ţ();this.į?.Ţ();this.İ?.Ţ();this.Ĳ?.Ţ();}public bool é(int ţ){if(this.Ĵ!=
typePrinter.axis){P.S("I comandi nextz e prevz sono disponibili solo per stampanti axis.");return false;}if(this.İ==null){this.Đ();
}if(this.İ==null){P.S(o+": pistone Z non trovato.");return false;}if(this.ĵ.Count==0){Ł();}this.ě[0]=this.ĵ.Count;this.ě[
1]=0;int Ť=ł();this.ě[2]=Ť;int ť=Math.Max(0,Math.Min(this.s[2],Ť));this.s[2]=ť;int Ŧ=Math.Max(0,Math.Min(ť+ţ,Ť));if(Ŧ==ť)
{P.Ô(o+": piano Z già al limite "+ť+".","printer");return false;}this.s[0]=1;this.s[1]=0;this.s[2]=Ŧ;P.Ô(o+": piano Z "+Ŧ
+"/"+Ť+".","printer");return true;}public void Ð(){this.Ó();bool ŧ=false;for(int q=0;q<3;q++)P.Ô("step["+q+"]: "+(this.Ĵ
==typePrinter.axis?this.ě[q]-this.s[q]:this.s[q]),"printer");int Ũ=0,ũ=0;if(Ũ>0){P.Ô("advancement:"+(ũ*100/Ũ)+"%",
"printer");}if(this.ĩ>0&&this.Ë.IsProjecting){int Ū=0;foreach(var õ in this.Ë.RemainingBlocksPerType){if(õ.Value>0){Ū+=õ.Value;}}
int ū=Math.Max(0,this.ĩ-Ū);int Ŭ=Math.Min(100,(int)((double)ū*100/this.ĩ));P.Ô("printing completed: "+Ŭ+"%","printer");}if(
this.l==state.error){this.Į?.Ţ();this.į?.Ţ();this.İ?.Ţ();this.Ĳ?.Ţ();this.Ľ(false);if(this.Ĵ==typePrinter.axis&&this.Ģ>0){
this.ě[2]=ł();float ť=this.İ==null?0f:this.İ.ŭ;int Ů=(int)Math.Floor((ť+this.ĳ[2])/this.Ģ);this.s[2]=Math.Max(0,Math.Min(Ů,
this.ě[2]));}}if(this.l==state.goHome){ľ(this.Ġ);if(this.Ĵ==typePrinter.axis){Vector2 ş=Ş();ŧ=this.İ?.Š(0)??true;ŧ=ŧ&&(this.
į?.Š(ş.Y-this.ĳ[1])??true);ŧ=ŧ&&(this.Į?.Š(ş.X-this.ĳ[0])??true);}else{if(this.į!=null){if(this.į.ŭ==this.į.ń)ŧ=this.İ?.Š
(0)??true;}else ŧ=this.İ?.Š(0)??true;}if(ŧ)this.l=state.stop;}if(this.l==state.start){if(this.Ĵ==typePrinter.axis){if(
this.ĵ.Count==0){Ł();}int ů=Math.Max(0,Math.Min(this.s[0]-1,this.ĵ.Count-1));Vector2 Ű=this.ĵ[ů];float ű=this.s[2]*this.Ģ-
this.ĳ[2];bool Ų=this.Į?.Š(Ű.X-this.ĳ[0])??true;bool ų=this.į?.Š(Ű.Y-this.ĳ[1])??true;bool Ŵ=ņ(ű);ŧ=Ų&&ų&&Ŵ;if(ŧ){if(ů+1<
this.ĵ.Count){this.s[0]=ů+2;}else if(this.s[2]>0){this.s[0]=1;this.s[2]--;}}}else{if(this.İ!=null){ŧ=ņ(this.s[0]*this.Ģ);if(
this.Ĳ!=null){ŧ=ŧ&&(this.ġ>this.Ĳ.ŉ);this.ġ=this.Ĳ.ŉ;}if(ŧ)this.s[0]++;}}}if(this.l==state.waitForWelding){if(this.Ĵ==
typePrinter.axis)this.į?.Ţ();this.Į?.Ţ();this.İ?.Ţ();}}public void Ó(){Color ŵ;bool I;switch(this.l){case state.goHome:ŵ=new Color(
0,255,0);I=true;break;case state.start:ŵ=new Color(255,255,0);I=true;break;case state.waitForWelding:ŵ=new Color(255,165,
0);I=true;break;case state.pause:ŵ=new Color(0,0,255);I=true;break;case state.error:ŵ=new Color(255,0,0);I=false;break;
default:this.ī.ForEach(Ó=>Ó.Enabled=false);return;}this.ī.ForEach(Ó=>{Ó.Color=ŵ;Ó.BlinkIntervalSeconds=I&&Ó is IMyInteriorLight
?0.5f:0f;Ó.BlinkLength=I?50f:0f;Ó.BlinkOffset=0f;Ó.Enabled=true;});}void Ľ(bool Ŷ)=>this.Ī.ForEach(Ľ=>Ľ.Enabled=Ŷ);public
void Đ(){this.Ī.Clear();this.ī.Clear();this.Ĭ.Clear();List<IMyTerminalBlock>ŷ=Program.ŝ(o);if(ŷ==null)return;foreach(
IMyTerminalBlock O in ŷ){if(O is IMyShipWelder){Ī.Add(O as IMyShipWelder);}if(O is IMyLightingBlock){IMyLightingBlock Ó=O as
IMyLightingBlock;ī.Add(Ó);}if(O is IMySensorBlock){this.Ĭ.Add(O as IMySensorBlock);}}Į=Program.ĭ.Ÿ(o+"_px");į=Program.ĭ.Ÿ(o+"_py");İ=
Program.ĭ.Ÿ(o+"_pz");Ĳ=Program.ı.Ÿ(o+"_rx");}void Ŀ(){ģ.Clear();Ĥ.Clear();ħ=TimeSpan.Zero;List<IMyTerminalBlock>ź=Program.Ź(Ë.
CubeGrid.EntityId);for(int ë=0;ë<ź.Count;ë++){IMySlimBlock O=Ë.CubeGrid.GetCubeBlock(ź[ë].Position);if(O==null){continue;}ģ.Add(
O.Position);if(Ż(O)){Ĥ.Add(O.Position);}}l=Ĥ.Count>0?state.waitForWelding:state.start;ď=l==state.waitForWelding;}public
void Ï(Program ż){if(Ž()){è();return;}bool ž=l==state.waitForWelding;bool ſ=false;List<IMyTerminalBlock>ź=Ź(Ë.CubeGrid.
EntityId);HashSet<Vector3I>ƀ=new HashSet<Vector3I>();Dictionary<Vector3I,IMySlimBlock>Ɓ=new Dictionary<Vector3I,IMySlimBlock>();
for(int ë=0;ë<ź.Count;ë++){IMySlimBlock O=Ë.CubeGrid.GetCubeBlock(ź[ë].Position);if(O==null){continue;}Vector3I Ƃ=O.
Position;ƀ.Add(Ƃ);Ɓ[Ƃ]=O;bool ƃ=!ģ.Contains(Ƃ);if(ƃ&&Ż(O)){Ĥ.Add(Ƃ);if(!ž){l=state.waitForWelding;ſ=true;}}}ģ.Clear();foreach(
Vector3I Ƃ in ƀ){ģ.Add(Ƃ);}if(ſ){ħ=TimeSpan.Zero;return;}if(!ž&&l!=state.waitForWelding){return;}if(ď){ď=false;return;}if(ž){ħ+=
ż.Runtime.TimeSinceLastRun;if(ħ.TotalSeconds<5){return;}}bool Ƅ=true;List<Vector3I>ū=new List<Vector3I>();foreach(
Vector3I Ƃ in Ĥ){IMySlimBlock O;if(!Ɓ.TryGetValue(Ƃ,out O)){ū.Add(Ƃ);continue;}if(Ż(O)){Ƅ=false;}else{ū.Add(Ƃ);}}for(int ë=0;ë<ū
.Count;ë++){Ĥ.Remove(ū[ë]);}if(Ƅ&&Ĥ.Count==0&&ĥ.Count==0){l=state.start;ħ=TimeSpan.Zero;}else if(ž){ħ=TimeSpan.Zero;}}
public void Í(SortedDictionary<string,MyFixedPoint>Ì,Dictionary<MyItemType,MyFixedPoint>Ã,MyFixedPoint Ē){if(Ē==(MyFixedPoint)
0){ĥ.Clear();return;}HashSet<MyItemType>ƅ=new HashSet<MyItemType>();foreach(KeyValuePair<string,MyFixedPoint>ÿ in Ì){
MyItemType Ā=MyItemType.MakeComponent(ÿ.Key);ƅ.Add(Ā);MyFixedPoint Ɔ;if(!Ã.TryGetValue(Ā,out Ɔ)){Ɔ=0;}if(Ɔ<Ē){ĥ.Add(Ā);}else if(Ɔ>
Ē){ĥ.Remove(Ā);}}List<MyItemType>Ƈ=new List<MyItemType>();foreach(MyItemType Ā in ĥ){if(!ƅ.Contains(Ā)){Ƈ.Add(Ā);}}for(
int û=0;û<Ƈ.Count;û++){ĥ.Remove(Ƈ[û]);}if(ĥ.Count>0&&l==state.start){l=state.waitForWelding;ħ=TimeSpan.Zero;}}public void Õ
(){if(this.ĥ.Count>0){P.Ô(o+": aspettando risorse","printer");foreach(MyItemType Ā in ĥ){P.Ô(Ā.SubtypeId+"\n","printer");
}}}public bool È(){Dictionary<string,int>ƈ=new Dictionary<string,int>();bool É=false;int Ɖ=0;foreach(var õ in Ë.
RemainingBlocksPerType){string ö=õ.Key.ToString();ƈ[ö]=õ.Value;if(õ.Value>0){Ɖ+=õ.Value;}}if(ĩ==0&&Ɖ>0){ĩ=Ɖ;}if(Ĩ){foreach(KeyValuePair<string
,int>Ƌ in Ħ){int Ɗ;if(!ƈ.TryGetValue(Ƌ.Key,out Ɗ)){Ɗ=0;}if(Ɗ<Ƌ.Value){É=true;break;}}}Ħ.Clear();foreach(KeyValuePair<
string,int>ƌ in ƈ){Ħ.Add(ƌ.Key,ƌ.Value);}Ĩ=true;return É;}bool Ž(){if(!Ë.IsProjecting){return false;}foreach(var õ in Ë.
RemainingBlocksPerType){if(õ.Value>0){return false;}}return true;}bool Ż(IMySlimBlock O){Dictionary<string,int>ƍ=new Dictionary<string,int>();
O.GetMissingComponents(ƍ);return ƍ.Count>0||!O.IsFullIntegrity;}int ł(){if(this.İ==null||this.Ģ<=0){return 0;}return(int)
Math.Floor(this.İ.ń/this.Ģ);}Vector2 Ş(){if(this.ĵ.Count==0){Ł();}return this.ĵ[0];}void Ł(){this.ĵ.Clear();List<float>Ə=Ǝ(
this.Į?.ń??0f,this.Ķ,this.ķ,"X");List<float>Ɛ=Ǝ(this.į?.ń??0f,this.ĸ,this.Ĺ,"Y");int ƒ=Ƒ(Ə,(Ə[0]+Ə[Ə.Count-1])/2f);int Ɠ=Ƒ(Ɛ
,(Ɛ[0]+Ɛ[Ɛ.Count-1])/2f);int Ɣ=Ə.Count*Ɛ.Count;HashSet<int>ƕ=new HashSet<int>();int ŭ=ƒ;int Ɩ=Ɠ;Ɨ(ŭ,Ɩ,Ə,Ɛ,ƕ);int[]Ƙ=new
int[]{1,0,-1,0};int[]ƙ=new int[]{0,-1,0,1};int ƚ=1;while(this.ĵ.Count<Ɣ){for(int ţ=0;ţ<Ƙ.Length;ţ++){for(int ƛ=0;ƛ<ƚ;ƛ++){ŭ
+=Ƙ[ţ];Ɩ+=ƙ[ţ];Ɨ(ŭ,Ɩ,Ə,Ɛ,ƕ);if(this.ĵ.Count==Ɣ){return;}}if(ţ%2==1){ƚ++;}}}}void Ɨ(int ŭ,int Ɩ,List<float>Ə,List<float>Ɛ,
HashSet<int>ƕ){if(ŭ<0||ŭ>=Ə.Count||Ɩ<0||Ɩ>=Ɛ.Count){return;}int Ɯ=Ɩ*Ə.Count+ŭ;if(ƕ.Add(Ɯ)){this.ĵ.Add(new Vector2(Ə[ŭ],Ɛ[Ɩ]));}
}List<float>Ǝ(float Ɲ,int?Ě,int?ě,string ƞ){List<float>Ɵ=new List<float>();Ɲ=Math.Max(0f,Ɲ);int Ơ=(int)Math.Floor(Ɲ/this.
Ģ);for(int ß=0;ß<=Ơ;ß++){Ɵ.Add(Math.Min(Ɲ,ß*this.Ģ));}if(Ɵ[Ɵ.Count-1]<Ɲ){Ɵ.Add(Ɲ);}int ơ=Ɵ.Count-1;if((Ě.HasValue&&Ě.
Value>ơ||ě.HasValue&&ě.Value>ơ)&&this.ĺ.Add(ƞ)){P.Ô(o+": limiti "+ƞ+" oltre la corsa; uso i passi raggiungibili.","printer");
}int Ƣ=Math.Max(0,Math.Min(Ě??0,ơ));int ƣ=Math.Max(0,Math.Min(ě??ơ,ơ));List<float>Ƥ=new List<float>();for(int ß=Ƣ;ß<=ƣ;ß
++){Ƥ.Add(Ɵ[ß]);}return Ƥ;}int?Ŗ(MyIni R,string ĕ){if(!R.ContainsKey("Printer",ĕ)){return null;}return R.Get("Printer",ĕ).
ToInt32(0);}float?ŏ(MyIni R,string ĕ){if(!R.ContainsKey("Printer",ĕ)){return null;}return R.Get("Printer",ĕ).ToSingle(0f);}void
ľ(float?ƥ){if(!ƥ.HasValue){return;}if(this.Į!=null)this.Į.Ņ=ƥ.Value;if(this.į!=null)this.į.Ņ=ƥ.Value;if(this.İ!=null)this
.İ.Ņ=ƥ.Value;}bool ņ(float Ű){if(this.İ==null){return true;}float Ƨ=Math.Max(this.İ.Ʀ,Math.Min(Ű,this.İ.ń));this.Ľ(Ƨ<=
this.İ.ŭ);return this.İ.Š(Ƨ);}int Ƒ(List<float>Ƥ,float Ű){int ƨ=0;float Ʃ=Math.Abs(Ƥ[0]-Ű);for(int ƪ=1;ƪ<Ƥ.Count;ƪ++){float
ƫ=Math.Abs(Ƥ[ƪ]-Ű);if(ƫ<Ʃ){ƨ=ƪ;Ʃ=ƫ;}}return ƨ;}}class U{public MyItemType Å;public MyFixedPoint Æ;public U(MyItemType Ĵ,
MyFixedPoint þ){Å=Ĵ;Æ=þ;}public override string ToString()=>$"{Å.SubtypeId} : {Æ}";}class ĭ{List<Ƭ>ƭ=new List<Ƭ>();float Ʈ;public
float Ņ{get{return Ʈ;}set{Ʈ=value;for(int q=0;q<this.ƭ.Count;q++){this.ƭ[q].Ņ=value;for(int Ư=0;Ư<this.ƭ[q].ư.Count;Ư++){this
.ƭ[q].ư[Ư].Ņ=value;}}}}public float ŭ{get{float Ʊ=0;foreach(Ƭ Ņ in this.ƭ)Ʊ+=Ņ.ŭ;return Ʊ;}}public float ń=0,Ʀ=0;String Ļ
;bool Ʋ=true;static bool Ƴ=false;ĭ(String Ļ,float ƴ=-1,float Ƶ=-1,bool ƶ=false){this.Ļ=Ļ;IMyPistonBase Ʒ=(IMyPistonBase)F
.GetBlockWithName(Ļ);List<IMyTerminalBlock>Ƹ;if(Ʒ==null){Ƹ=ŝ(Ļ);if((Ƹ==null)||(Ƹ.Count==0)){if(!ƶ){throw new System.
InvalidOperationException("'"+Ļ+"' not found");}else{return;}}foreach(IMyTerminalBlock ƹ in Ƹ){if(!(ƹ is IMyPistonBase))throw new System.
InvalidOperationException("'"+ƹ.CustomName+"' is not a piston");}}else{if(Ʒ is IMyPistonBase)Ƹ=new List<IMyTerminalBlock>();else throw new System
.InvalidOperationException("'"+Ļ+"' is not a piston");Ƹ.Add(Ʒ);}if(Ƶ<0)Ƶ=(Ƹ[0]as IMyPistonBase).HighestPosition*Ƹ.Count;
if(ƴ<0)ƴ=(Ƹ[0]as IMyPistonBase).LowestPosition;this.ń=Ƶ;this.Ʀ=ƴ;foreach(IMyTerminalBlock ƹ in Ƹ){float ƺ=Ƶ;if(Ƶ>(ƹ as
IMyPistonBase).HighestPosition){ƺ=(ƹ as IMyPistonBase).HighestPosition;Ƶ-=(ƹ as IMyPistonBase).HighestPosition;}MyIni R=Ŋ(ƹ);bool ƻ=R
!=null&&R.Get("Piston","reverse").ToBoolean(false);Ƭ Ƽ=new Ƭ(ƹ as IMyPistonBase,ƴ,ƺ,ƻ,R);string ƽ=R==null?"":R.Get(
"Piston","parallel").ToString().Trim();if(!string.IsNullOrEmpty(ƽ)){if(ĭ.Ƴ)P.Ô("parallel '"+ƽ+"'");IMyPistonBase ƾ=(
IMyPistonBase)F.GetBlockWithName(ƽ);List<IMyTerminalBlock>ƿ;if(ƾ==null){ƿ=ŝ(ƽ);}else{ƿ=new List<IMyTerminalBlock>();ƿ.Add(ƾ);}if(ƿ==
null)P.S(ƽ+" not found");else foreach(IMyTerminalBlock ǀ in ƿ){MyIni ǁ=Ŋ(ǀ);bool ǂ=ǁ!=null&&ǁ.Get("Piston","reverse").
ToBoolean(false);Ƽ.ư.Add(new Ƭ(ǀ as IMyPistonBase,ƴ,ƺ,ǂ,ǁ));}}if(Ƽ.Ņ!=0)this.Ņ=Ƽ.Ņ;this.Ʀ+=Ƽ.ƴ-ƴ;this.ń+=Ƽ.Ƶ-ƺ;this.ƭ.Add(Ƽ);}if(
ĭ.Ƴ){P.Ô("'"+this.Ļ+"' x='"+this.ŭ+"'");P.Ô("limit "+this.Ʀ+"->"+this.ń);}}public static ĭ Ÿ(string Ļ,float ƴ=-1,float Ƶ=
-1){ĭ ǃ=new ĭ(Ļ,ƴ,Ƶ,ƶ:true);return ǃ.ƭ.Count==0?null:ǃ;}public void š(){if(this.Ņ<0)this.Ņ=-this.Ņ;this.ň(this.Ņ);}public
void Ň(){if(this.Ņ>0)this.Ņ=-this.Ņ;this.ň(this.Ņ);}void ň(float Ņ){float Ǆ=Ņ;int æ=0;int Ģ=1;bool ŧ=true,ǅ=true;if(Ņ<0){æ=
this.ƭ.Count-1;Ģ=-1;ǅ=false;}for(int q=æ;((q<this.ƭ.Count)&&(q>=0));q+=Ģ){if(ǅ){if((ŧ||!this.Ʋ)&&(this.ƭ[q].ŭ<this.ƭ[q].Ƶ)){
ŧ=false;Ǆ=Ņ;}else Ǆ=0;}else{if((ŧ||!this.Ʋ)&&(this.ƭ[q].ŭ>this.ƭ[q].ƴ)){ŧ=false;Ǆ=Ņ;}else Ǆ=0;}this.ƭ[q].ň(Ǆ);for(int ǆ=0
;ǆ<this.ƭ[q].ư.Count;ǆ++)this.ƭ[q].ư[ǆ].ň(Ǆ);}if(ĭ.Ƴ)P.Ô("Piston "+this.Ļ+" on at V "+Ņ);}public void Ţ(){for(int q=0;q<
this.ƭ.Count;q++){this.ƭ[q].Ţ();for(int ǆ=0;ǆ<this.ƭ[q].ư.Count;ǆ++)this.ƭ[q].ư[ǆ].Ţ();}if(ĭ.Ƴ)P.Ô("Piston "+this.Ļ+" off");
}public bool Š(float ŭ){if(ĭ.Ƴ)P.Ô("go at "+ŭ+" position");bool ŧ=true;for(int q=0;q<this.ƭ.Count;q++){float Ǉ=0;if((ŭ<=
this.ƭ[q].Ƶ)&&(ŭ>=0)){Ǉ=ŭ;}else{if(ŭ<0)Ǉ=0;else Ǉ=this.ƭ[q].Ƶ;}ŭ-=this.ƭ[q].Ƶ;ŧ=ŧ&&this.ƭ[q].Š(Ǉ);for(int ǆ=0;ǆ<this.ƭ[q].ư.
Count;ǆ++){bool ǈ=this.ƭ[q].ư[ǆ].Š(Ǉ);ŧ=ŧ&&ǈ;}}return ŧ;}}class Ƭ{IMyPistonBase ƭ;bool ƻ=false;public float ŭ{get{float Ʒ=((
float)Math.Round(this.ƭ.CurrentPosition*10)/10);if(this.ƻ)Ʒ=this.Ƶ-Ʒ;return Ʒ;}}public float Ņ=0;public List<Ƭ>ư=new List<Ƭ>(
);public readonly float Ƶ,ƴ;public Ƭ(IMyPistonBase Ƽ,float ƴ=-1,float Ƶ=-1,bool ƻ=false,MyIni R=null){this.ƭ=Ƽ;this.ƻ=ƻ;
float ǉ=ƴ;float Ǌ=Ƶ;float ǋ=ƴ;float ǌ=Ƶ;bool Ǎ=false;bool ǎ=false;if(R!=null&&R.ContainsKey("Piston","min")){string Ė=R.Get(
"Piston","min").ToString().Trim();ǋ=R.Get("Piston","min").ToSingle(float.NaN);if(!float.IsNaN(ǋ)&&!float.IsInfinity(ǋ)){Ǎ=true;}
else{P.S("Invalid Piston min on '"+Ƽ.CustomName+"': "+Ė);ǋ=ǉ;}}if(R!=null&&R.ContainsKey("Piston","max")){string Ė=R.Get(
"Piston","max").ToString().Trim();ǌ=R.Get("Piston","max").ToSingle(float.NaN);if(!float.IsNaN(ǌ)&&!float.IsInfinity(ǌ)){ǎ=true;}
else{P.S("Invalid Piston max on '"+Ƽ.CustomName+"': "+Ė);ǌ=Ǌ;}}if(Ǎ&&(ǋ<Ƽ.LowestPosition||ǋ>Ƽ.HighestPosition)){P.S(
"Piston min is outside the physical limits on '"+Ƽ.CustomName+"'.");ǋ=ǉ;Ǎ=false;}if(ǎ&&ǌ<Ƽ.LowestPosition){P.S("Piston max is below the physical minimum on '"+Ƽ.
CustomName+"'.");ǌ=Ǌ;ǎ=false;}if(ǎ&&ǌ>Ƽ.HighestPosition){P.S("Piston max exceeds the physical limit on '"+Ƽ.CustomName+
"' and will be clamped.");}if((Ǎ||ǎ)&&ǋ>ǌ){P.S("Piston min is greater than max on '"+Ƽ.CustomName+"'; using inherited limits.");ǋ=ǉ;ǌ=Ǌ;}ƴ=ǋ;Ƶ=ǌ
;if(Ƶ<0)Ƶ=Ƽ.HighestPosition;if(ƴ<0)ƴ=Ƽ.LowestPosition;if(Ƶ>Ƽ.HighestPosition)Ƶ=Ƽ.HighestPosition;this.ƭ.MaxLimit=Ƶ;this.ƭ
.MinLimit=ƴ;this.ƴ=ƴ;this.Ƶ=Ƶ;if(this.ƻ)this.Ņ=-Ƽ.Velocity;else Ņ=Ƽ.Velocity;}public void ň(float Ņ){this.ƭ.Enabled=true;
if(this.ƻ)this.ƭ.Velocity=-Ņ;else this.ƭ.Velocity=Ņ;this.Ņ=Ņ;}public void Ţ()=>this.ƭ.Enabled=false;public bool Š(float ŭ)
{if(ŭ<this.ƴ)ŭ=this.ƴ;if(ŭ>this.Ƶ)ŭ=this.Ƶ;if(ŭ==this.ŭ)this.ƭ.Enabled=false;else{if(this.ƻ)ŭ=this.Ƶ-ŭ;this.ƭ.Enabled=
true;this.ƭ.MoveToPosition(ŭ,Math.Abs(this.Ņ));}return(ŭ==this.ŭ);}}class ı{String Ļ;List<Ǐ>ƭ=new List<Ǐ>();public int ŉ=>
this.ƭ[this.ǐ].ŉ;float Ʈ;float Ņ{get{return Ʈ;}set{Ʈ=value;for(int q=0;q<this.ƭ.Count;q++)this.ƭ[q].Ņ=value;}}static bool Ǒ=
false;int ǐ=0;ı(String Ļ,int ƴ=-361,int Ƶ=361,bool ƶ=false){this.Ļ=Ļ;IMyMotorStator Ʒ=(IMyMotorStator)F.GetBlockWithName(Ļ);
if(Ʒ==null){List<IMyTerminalBlock>ǒ=ŝ(Ļ);if(ǒ==null){if(!ƶ){throw new System.InvalidOperationException("'"+Ļ+"' not found"
);}else{return;}}for(int q=0;q<ǒ.Count;q++){IMyMotorStator Ǔ=ǒ[q]as IMyMotorStator;MyIni R=Ŋ(Ǔ);if(R!=null&&R.Get("Rotor"
,"main").ToBoolean(false))this.ǐ=q;this.ƭ.Add(new Ǐ(Ǔ,ƴ,Ƶ,R));}this.Ņ=this.ƭ[this.ǐ].Ņ;}else{this.ƭ.Add(new Ǐ(Ʒ,ƴ,Ƶ,Ŋ(Ʒ))
);this.Ņ=this.ƭ[0].Ņ;}if(ı.Ǒ){P.Ô("'"+this.Ļ+"' a='"+this.ŉ+"'");P.Ô(ƴ+" -> "+Ƶ);}}public static ı Ÿ(String Ļ,int ƴ=-361,
int Ƶ=361){ı ǔ=new ı(Ļ,ƴ,Ƶ,ƶ:true);return ǔ.ƭ.Count==0?null:ǔ;}public void ň(float Ņ){this.Ņ=Ņ;for(int q=0;q<this.ƭ.Count;q
++){this.ƭ[q].ň(Ņ);}if(ı.Ǒ)P.Ô(this.Ļ+" at V="+Ņ+"RPM");}public void Ţ(){for(int q=0;q<this.ƭ.Count;q++){this.ƭ[q].Ţ();}if
(ı.Ǒ)P.Ô("'"+this.Ļ+"' off");}}class Ǐ{IMyMotorStator ƭ;bool ƻ=false;public int ŉ{get{int ŉ=0;if(this.ƻ)ŉ=360-this.Ǖ;else
ŉ=this.Ǖ;ŉ%=360;return ŉ;}}int Ǖ{get{int ŉ=(int)Math.Round(this.ƭ.Angle*180/Math.PI);ŉ+=this.ǖ;while(ŉ<0)ŉ+=360;while(ŉ>=
360){ŉ-=360;}return ŉ;}}public float Ņ=0;readonly float Ƶ,ƴ;int ǖ=0;bool Ǘ=>this.ƭ.RotorLock;public bool ǘ=false;public Ǐ(
IMyMotorStator Ǔ,float ƴ=-361,float Ƶ=361,MyIni R=null){this.ƭ=Ǔ;this.ƻ=R!=null&&R.Get("Rotor","reverse").ToBoolean(false);if(R!=null)
{string Ǚ=R.Get("Rotor","shift").ToString().Trim();this.ǘ=R.Get("Rotor","LockRotorAfterMovement").ToBoolean(false);if(!
string.IsNullOrEmpty(Ǚ)&&!int.TryParse(Ǚ,out this.ǖ)){P.S("Invalid Rotor shift on '"+Ǔ.CustomName+"': "+Ǚ);}}if(this.ƻ){this.ƭ
.UpperLimitDeg=-ƴ;this.ƭ.LowerLimitDeg=-Ƶ;this.ƴ=-Ƶ;this.Ƶ=-ƴ;}else{this.ƭ.UpperLimitDeg=Ƶ;this.ƭ.LowerLimitDeg=ƴ;this.ƴ=
ƴ;this.Ƶ=Ƶ;}if(this.ƻ)Ņ=-Ǔ.TargetVelocityRPM;else Ņ=Ǔ.TargetVelocityRPM;}public void ň(float Ņ){this.ƭ.Enabled=true;if(
this.Ǘ)this.ƭ.RotorLock=false;if(this.ƻ)this.ƭ.TargetVelocityRPM=-Ņ;else this.ƭ.TargetVelocityRPM=Ņ;this.Ņ=Ņ;}public void Ţ(
){this.ƭ.Enabled=false;if(this.ǘ)this.ƭ.RotorLock=true;}}static MyIni Ŋ(IMyTerminalBlock O){MyIni R=new MyIni();
MyIniParseResult Ć;if(!R.TryParse(O.CustomData,out Ć)){P.S("Invalid CustomData on '"+O.CustomName+"': "+Ć.ToString());return null;}
return R;}static List<IMyTerminalBlock>ŝ(string Ļ){IMyBlockGroup ǚ=F.GetBlockGroupWithName(Ļ);if(ǚ==null){P.S("group '"+Ļ+
"' not found!");return null;}List<IMyTerminalBlock>ê=new List<IMyTerminalBlock>();ǚ.GetBlocks(ê);return ê;}static List<
IMyTerminalBlock>Ź(long Ď){List<IMyTerminalBlock>ê=new List<IMyTerminalBlock>();if(Ď!=0)F.GetBlocksOfType(ê,O=>O.CubeGrid.EntityId==Ď);
return ê;}class G{List<J>Ǜ=new List<J>();List<ǜ>ǝ=new List<ǜ>();static public bool H=false,I=false;static bool Ǟ=true,ǟ=false;
string[]Ǡ=new string[]{"|","/","-","\\","|","/","-","\\"};int ǡ=0;public G(IEnumerable<IMyTerminalBlock>ê=null){if(ê==null)
return;foreach(IMyTerminalBlock O in ê){if(O==null)continue;MyIni R=Ǣ(O);IMyTextSurfaceProvider ǣ=O as IMyTextSurfaceProvider;
if(ǣ!=null){int Ǥ=ǣ.SurfaceCount;bool Ǧ=Ǥ>1&&ǥ(R,Ǥ,O.CustomName);for(int ǧ=0;ǧ<Ǥ;ǧ++){string Þ="Log."+ǧ;string ǩ=Ǩ(R,Þ);
bool Ǫ=Ǥ<=1||(Ǧ?!string.IsNullOrEmpty(ǩ):ǧ==0);if(string.IsNullOrEmpty(ǩ)&&(Ǥ<=1||(!Ǧ&&ǧ==0))){ǩ=Ǩ(R,"Log");}this.ǝ.Add(new
ǜ(ǣ.GetSurface(ǧ),ǩ,Ǫ));}}else{IMyTextSurface ǫ=O as IMyTextSurface;if(ǫ!=null){string ǩ=Ǩ(R,"Log.0");if(string.
IsNullOrEmpty(ǩ))ǩ=Ǩ(R,"Log");this.ǝ.Add(new ǜ(ǫ,ǩ,true));}else{this.S("Block '"+O.CustomName+"' does not provide a text surface.");}
}}}public void Ø()=>this.Ǜ.Clear();public void Ô(){string Ǭ="";if(G.I){Ǭ=Ǡ[ǡ]+"\n";ǡ=(ǡ+1)%Ǡ.Length;}string Ǯ=Ǭ+ǭ(null);
foreach(ǜ ǯ in this.ǝ)ǯ.ǰ.WriteText(ǯ.Ǳ?Ǭ+ǭ(ǯ.o):"");if(G.H)E(Ǯ);}public void Ô(String ǲ,String ǯ="Debug"){int q;if(G.Ǟ||(ǯ==
"Error")){q=this.Ǜ.FindIndex(ŭ=>ŭ.Ļ==ǯ);if(q>-1)this.Ǜ[q].ǳ(ǲ);else this.Ǜ.Add(new J(ǯ,ǲ));}}public void S(String ǲ)=>this.Ô(ǲ,
"Error");MyIni Ǣ(IMyTerminalBlock O){string Ǵ=O.CustomData;if(string.IsNullOrWhiteSpace(Ǵ)||Ǵ.IndexOf("[Log",StringComparison.
OrdinalIgnoreCase)<0){return null;}MyIni R=new MyIni();MyIniParseResult Ć;if(!R.TryParse(Ǵ,out Ć)){this.S("Invalid CustomData on '"+O.
CustomName+"': "+Ć.ToString());return null;}return R;}bool ǥ(MyIni R,int Ǥ,string ǵ){if(R==null)return false;List<string>Ƕ=new
List<string>();R.GetSections(Ƕ);bool Ƿ=false;foreach(string Þ in Ƕ){if(!Þ.StartsWith("Log.",StringComparison.
OrdinalIgnoreCase))continue;Ƿ=true;int ǧ;string Ǹ=Þ.Substring("Log.".Length);if(!int.TryParse(Ǹ,out ǧ)||ǧ<0||ǧ>=Ǥ){this.S(
"Invalid log surface section ["+Þ+"] on '"+ǵ+"'.");}}return Ƿ;}string Ǩ(MyIni R,string Þ){if(R==null)return null;string ǩ=R.Get(Þ,"display").ToString()
.Trim();return string.IsNullOrEmpty(ǩ)?null:ǩ;}string ǭ(string ǩ){StringBuilder ǲ=new StringBuilder();foreach(J U in this
.Ǜ){if(ǩ==null||string.Equals(U.Ļ,ǩ,StringComparison.OrdinalIgnoreCase)){ǲ.Append(G.ǟ?U.ǹ():U.ToString()).Append("\n");}}
return ǲ.ToString();}class ǜ{public IMyTextSurface ǰ;public string o;public bool Ǳ;public ǜ(IMyTextSurface ǫ,string Ļ,bool Ǫ){
this.ǰ=ǫ;this.o=Ļ;this.Ǳ=Ǫ;}}}class J{public String Ļ;List<String>Ǜ=new List<string>();static int Ǻ=10;bool ǻ=true;public J(
string Ļ,String Ǜ){this.Ļ=Ļ;this.Ǜ.Add(Ǜ);}public void ǳ(String Ǜ){if((this.Ǜ.Count>=J.K)&&this.ǻ)this.Ǜ.RemoveAt(0);this.Ǜ.
Add(Ǜ);}public override String ToString(){List<string>U;if(this.Ǜ.Count>J.K)U=this.Ǜ.GetRange(this.Ǜ.Count-J.K,J.K);else U=
this.Ǜ;return this.Ļ+":\n"+String.Join("\n",U.ToArray())+"\n";}public string ǹ()=>this.Ļ+":\n"+String.Join("\n",this.Ǜ.
ToArray())+"\n";public static int K{get{return Ǻ;}set{Ǻ=Math.Max(1,value);}}}
}
static class ù{static string[]Ǽ=new string[]{"BulletproofGlass","Computer","Construction","Detector","Display",
"EngineerPlushie","EngineerPlushieSE2","Explosives","Girder","GravityGenerator","InteriorPlate","LargeTube","Medical","MetalGrid","Motor"
,"PowerCell","PrototechCapacitor","PrototechCircuitry","PrototechCoolingUnit","PrototechFrame","PrototechMachinery",
"PrototechPanel","PrototechPropulsionUnit","RadioCommunication","Reactor","SabiroidPlushie","SmallTube","SolarCell","SteelPlate",
"Superconductor","Thrust","ZoneChip"};const string ǽ="00MyObjectBuilder_AirVent/(null):B5.CK.OA.cU;0OAirVentFan:B5.CK.OA.cU;0YFull:B5.CU.OA.c[45];0Wull:B5.CU.OA.c[45];0OSmallAirVent:B5.CA.O2.c3;10Fan:B5.CA.O2.c3;13Full:B5.CF.O2.c5;11ull:B5.CF.O2.c5;0JtightHangarDoor/(null):B2.C[40].OG.a[40].c[350];0ZAirtightHangarDoorWarfare2A:B2.C[40].OG.a[40].c[350];1PB:B2.C[40].OG.a[40].c[350];1PC:B2.C[40].OG.a[40].c[350];0OSlideDoor/LargeBlockSlideDoor:AF.B2.C[40].E1.O4.a4.cK;0Hssembler/BasicAssembler:B[80].C[40].E4.OA.c[80];0QFoodProcessor:AA.BK.C[40].E2.O4.cU;0QLargeAssembler:B[160].C[80].EA.NA.OK.c[140];14Industrial:B[160].C[80].EA.NA.OK.c[140];0VPrototechAssembler:B[200].C[130].EA.N[80].S2.T1.UK.V[240];0GBasicMissionBlock/LargeBasicMission:BK.CU.DK.KK.O4.cK;0YSmallBasicMission:BA.C5.D4.K2.O2.c2;0ItteryBlock/LargeBlockBatteryBlock:BP.CU.P[80].c[80];1FWarfare2:BP.CU.P[80].c[80];1AReskin:BF.CK.P[40].c[40];1GOffset:BF.CK.P[40].c[40];13PrototechBattery:BP.CU.NG.QK.R3.T1.V[60];0TSmallBlockBatteryBlock:B2.C5.PK.cP;1FWarfare2:B2.C5.PK.cP;1AReskin:B2.C5.PK.cP;13PrototechBattery:B2.C5.N4.Q6.R1.T1.V6;13SmallBatteryBlock:B2.C2.P2.c4;0Heacon/LargeBlockBeacon:BA.CU.LK.X[40].c[80];13Reskin:BA.CU.LK.X[40].c[80];0NSmallBlockBeacon:B1.C1.X4.a1.c2;13Reskin:B1.C1.X4.a1.c2;0HroadcastController/LargeBlockBroadcastController:BA.CU.E4.KA.X5;10SmallBlockBroadcastController:B2.C3.E1.K2.X1;0HuttonPanel/ButtonPanelLarge:BK.CK.KA;13Small:B1.C2.K2;0SLargeBlockAccessPanel3:B3.C8.K3;12ConsoleModuleButtons:BA.C[50].E6.K[50];12InsetButtonPanel:BK.CK.EA.KK;12ModularBridgeButtonPanel:AU.B5.C5.I6.cA;0YuttonPanelPedestal:B5.CA.K5;0XSciFiButtonPanel:BK.CK.E5.KA;18Terminal:B4.CA.E4.K5;0SSmallBlockConsoleModuleButtons:B2.C6.K6;0YuttonPanelPedestal:B5.CA.K5;0SVerticalButtonPanelLarge:B5.CA.K5;1BSmall:B5.CA.K5;0GCameraBlock/LargeCameraBlock:B3.c2;13TopMounted:B3.c2;0SSmallCameraBlock:B3.c2;13TopMounted:B3.c2;0IrgoContainer/LargeBlockBulkContainerA:BA.C[160].E2.K[720].N[50].O[40].a[120];1IB:BA.C[160].E2.K[720].N[50].O[40].a[120];1IC:BA.C[160].E2.K[720].N[50].O[40].a[120];15CargoTerminal:B2.C[40].E1.K[40].N4.O4.aK;1IHalf:B2.CU.E1.KU.N2.O4.aA;15InsetBookshelf:CU.KU;15LabCabinet:A2.CU.E1.KK.O4.a8;19ornerDesk:CU.D4.KU;17rgeContainer:B8.C[80].E1.K[360].NO.OK.a[60];1AIndustrialContainer:B8.C[80].E1.K[360].NO.OK.a[60];16ockerRoom:AA.CU.E4.KU;1FCorner:AA.CU.E4.KP;1Bs:B2.CK.E3.KK;15SmallContainer:B2.C[40].E1.K[40].N4.O4.aK;15WeaponRack:CK.KU;0VSmallBlockLargeContainer:B6.CP.E1.K[75].O8;15MediumContainer:B4.CA.E1.KU.O4;16odularContainer:B5.CK.E1.K[50].O6;15SmallContainer:B1.C1.E1.K3.O1;15WeaponRack:C3.K3;0Hockpit/BuggyCockpit:BK.CP.E4.KU.O2;0OCockpitOpen:B[100].CK.E4.KK.O2;0ODBSmallBlockFighterCockpit:A[40].BK.CK.E4.KF.NA.O1.cK;0OFighterCockpitType2:A[40].BK.CK.E4.KA.N5.O1.cK;0OLargeBlockBathroom:C[40].KU.L2.O4.a8;16Open:CU.KU.L2.O4.a8;0YCaptainChair:BK.CK.E1.KK.O1;15Desk:B6.C[50].E4.K[50];0ZlosedSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0Zockpit:B[100].CK.EA.KK.O2;15Industrial:A[80].B[60].CU.EA.NF.O2.aA.cK;15Seat:A[60].B[100].CK.E8.O1.cU;10nsoleModuleInvertedCorner:C[80].K[80];1BScreens:BA.C[50].EC.K[50];10uch:CU.KU;13Corner:CZ.KZ;0YDesk:CU.KU;12Corner:CK.KK;18Inv:C[60].K[60];0YInsetPlantCouch:AK.CU.KU.aA;0YJumpSeat:CK.KK;16L:CK.KK;16R:CK.KK;0YLabDeskSeat:B6.CU.E4.KU;0YModularBridgeCockpit:AU.B[100].CF.E4.KU.O1.cF;0YOpenSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BK.CU.E6.KU.O2;1IB:BK.CU.E2.KU.O2;0YToilet:CF.KA.L1.O2.a2;0OOpenCockpitLarge:B[100].CU.E6.KU.O2;0ZSmall:BF.CK.E2.KK.O1;0OPassengerBench:CK.KK;0XSeatLarge:CK.KK;11Small:CK.KK;16New:CK.KK;16Offset:CK.KK;0ORoverCockpit:BK.CP.E4.KU.O2;0OSmallBlockCapCockpit:AA.BF.CA.E4.O1.cK;0ZlosedSlopedCockpit:AU.BK.CU.E6.O2.cU;0Zockpit:AU.BF.CA.E5.O1.cA;15Industrial:A[60].BK.CK.E6.NA.O2.aA.cA;0YFlushCockpit:A[40].BK.CK.E5.O2.cK;0YJumpSeat:CK.KK;0YOpenSlopedCockpit:AU.BK.CU.E6.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BF.CK.E4.KK.O1;1IB:BF.CK.E2.KK.O1;0PpeederCockpit:BK.CP.E4.KU.O2;12Compact:BK.CP.E4.KU.O2;0Illector/Collector:BA.C[50].E4.O8.aC.c[45];0ZFlat:B5.CF.E2.O5.a5.cF;0ZSmall:B8.CZ.E2.O8.aC.cZ;0IntractBlock/ContractBlock:BA.CK.E4.O6.cU;0Jveyor/ConveyorTubeDuctSmallT:C2.K2.O1.c2;15T:CO.KG.O6.aE.cM;11SmallT:C2.K2.O1;11T:CO.KG.O6.aE;0PLargeBlockConveyor:CU.KK.O6.aK;17PipeIntersection:CK.KI.O6.aG;1BJunction:CU.KK.O6.aK;1BT:CO.KG.O6.aE;0ZStructural_PlatformConveyor:C[60].OA.aK.c[500];0PSmallBlockConveyor:C4.K4.O1;17Converter:C8.K6.O2.a6;0UShipConveyorHub:CK.KF.O2.aF;0OConnector/ConveyorFrameMedium:CC.K5.O2.a5;16Tube:CK.KE.O6.aC;1A3X:C[60].K[42].OI.a[36];1ACurved:CK.KE.O6.aC;1GMedium:CK.K7.O6.aA;1ADuct:CK.KE.O6.aC.cP;1E3X:C[60].K[42].OI.a[36].c[75];1ECurved:CK.KE.O6.aC.cP;1ESmall:C1.K1.O1.c2;1J3X:C3.K3.O3.c6;1JCurved:C1.K1.O1.c2;1AMedium:CK.KA.O6.aA;1ASmall:C1.K1.O1;1F3X:C3.K3.O3;1FCurved:C1.K1.O1;0YLargeBlockConveyorPipeCorner:CK.KE.O6.aC;1KEnd:CK.KE.O6.aC;1N3X:C[60].K[42].OI.a[36];1KFlange:CK.KE.O6.aC;1Q3X:C[60].K[42].OI.a[36];1KSeamless:CK.KE.O6.aC;1S3X:C[60].K[42].OI.a[36];0OSorter/LargeBlockConveyorSorter:BK.C[120].K[50].O2.a[50];1JIndustrial:BK.C[120].K[50].O2.a[50];0VMediumBlockConveyorSorter:B5.CC.K5.O2.a5;0VSmallBlockConveyorSorter:B5.CC.K5.O2.a5;0HryoChamber/LargeBlockBed:AA.CU.KU.a8;15Free:CU.KK.a8;12CryoChamber:AA.BU.CK.E8.K[40].M3.O8;16LabVat:AK.BU.CA.KU.M3.O8;16Room:AA.BU.CK.E8.K[40].M3.O8;12HalfBed:CG.E3.KE.a6;19Offset:CG.E3.KE.a6;12InsetBed:CU.K[60].a8;0SSmallBlockBunkBed:CF.KK.a5;12CryoChamber:A5.BF.CA.E4.KK.M3.O4;0HubeBlock/AirDuct1:CU.KK.L4.cA;0X2:CU.KK.L4.cA;0XCorner:CU.KK.L4.cA;0XGrate:CA.KA;0XRamp:CU.KK.L4.cA;0XT:CU.KF.L4.c8;0XX:CU.KA.L4.c5;0RngledInteriorWallA:CA.KP;18B:CA.KP;0RrmorCenter:c[140];0Worner:c[120];0VInvCorner:c[135];0VSide:c[130];0QBarredWindow:C3.I1;12Crossed:C4.I2;19Face:C4.I2;1DInv:C4.I2;19Side:C4.I2;1Alope:C6.I3;12Face:C3.I1;16Inv:C3.I1;12Side:C3.I1;16Inv:C3.I1;13lope:C4.I2;0RridgeWindow1x1Face:AI.I8.K4.c2;19Inverted:AC.I5.KC.c6;15Slope:AP.I8.KA.c5;0QCatwalk:CG.I4.aK;0XCorner:CO.I4.aW;0XHalf:CA.I2.aA;11CenterRailing:CE.I2.aG;11OuterRailing:CE.I2.aG;11Railing:CI.I2.aM;0XRailingEnd:CS.I4.a[38];14HalfLeft:CS.I4.a[36];18Right:CS.I4.a[36];0XStraight:CO.I4.aW;0XTriangular:CA.I2.aA;17Railing:CI.I2.aI;0XWall:CK.I4.aQ;0RontinuousRailing2x1Left:CA.K7;1ETip:CA.K7;1ARight:CA.K7;1FTip:CA.K7;17Center:C8.K6;18orner:CG.KC;17Diagonal:CC.K9;18ouble:CG.KC;17Gate:C8.K4;17HalfLeft:C8.K4;1BRight:C8.K4;17Round:CE.KA;17Straight:C8.K6;0Srridor:CU.K[100];0YCorner:CU.K[100];0YDoubleWindow:AC.CP.K[65];0YNarrow:CU.K[100];0YRound:CU.K[100];13Corner:CU.K[100];13T:CP.K[70];14ransition:CU.K[100];13X:CK.K[40];0YT:CP.K[70];0YWindow:A6.CU.K[80];14Roof:A6.CU.K[80];0YX:CK.K[40];0QDeadAstronaut:cD.dD;0UBody01:A1.E1.X1;0Z2:A1.E1.X1;0Z3:A1.E1.X1;0Z4:A1.E1.X1;0Z5:A1.E1.X1;0Z6:A1.E1.X1;0QEmbrasure:CK.NA.cU;0RngineerPlushie:F1;15SE2:G1;0RxtendedWindow:AP.IA;14Corner:AA.I4;1AInverted:A[50].IF;1IRailing:A[50].IF;14Diagonal:AZ.IC;1CRailing:AZ.IC;15ome:AP.IA;14End:AP.IA;14Railing:AP.IA;0QFireCover:CA.c4;0ZCorner:CK.c8;0Rreight1:C8.K6;0YSmall:C8.K6;0X2:CG.KC;0YSmall:CG.KC;0X3:CO.KI;0QGratedHalfStairs:CK.K8.a6;16Mirrored:CK.K8.a6;0WStairs:CM.KG.aC;0QHalfArmorBlock:c1;0USlopeArmorBlock:c1;0UWindow:AA.I4.cA;10Corner:AK.I8.cK;16Inv:AK.I8.cK;10Diagonal:AE.I6.cE;10Inv:AA.I4.cA;10Round:AI.I7.cG;0ReavyHalfArmorBlock:N1.c3;0ZSlopeArmorBlock:N1.c2;0QLargeArmor2x1HalfSlopedPanelHeavyLeft:N3.c9;1NRight:N3.c9;1ILightLeft:c3;1NRight:c3;1DTipPanelHeavyLeft:N3.c9;1QRight:N3.c9;1LLightLeft:c3;1QRight:c3;13SlopedPanelHeavy:N6.cI;1ELight:c5;1ETipHeavy:N6.cI;1HLight:c5;19SideBasePanelHeavy:N4.cC;1RInv:N4.cC;1MLight:c5;1RInv:c5;1DTipPanelHeavy:N2.c6;1QInv:N2.c6;1LLight:c3;1QInv:c3;10CenterPanelHeavy:N5.cF;1BLight:c5;10HalfCenterPanelHeavy:N3.c8;1FLight:c3;14PanelHeavy:N3.c8;19Light:c3;14SlopedPanelHeavy:N3.c9;1FLight:c4;10PanelHeavy:N5.cF;15Light:c5;10QuarterPanelHeavy:N2.c5;1CLight:c2;10SlopedPanelHeavy:N7.cL;1BLight:c6;16SidePanelHeavy:N3.c8;1FLight:c3;0VBarredWindow:CU.IK;171x2:C[60].I[40];17Crossed:C[40].IU;1E1x2:C[80].I[60];1EFace:CU.IK;1IInv:CU.IK;1ESide:CK.IK;1IInv:CK.IK;1Flope:C[50].I[40];17Face:CN.IF;1BInv:CN.IF;17Side:CF.IF;1BInv:CF.IF;18lope:C[40].IP;10l:C6.L1.c5;11Stack:C[60].I8.LA.N4.c[50];11Three:CI.L3.cF;0WlockArmorBlock:cP;15Corner:c4;1B2Base:cA;1CTip:c3;1BInv:cL;1BSquare:c7;1HInverted:cJ;15HalfCorner:c6;19SlopeCorner:c2;1KInverted:cN;1EInverted:cM;1EdCorner:cB;1LBase:cB;15InvCorner2Base:cM;1FTip:cG;15RaisedSlopedCorner:cH;16oundCorner:c4;1GInv:cL;1ASlope:cD;15Slope:cD;1A2Base:cJ;1BTip:c6;1ATransition:cA;1KBase:cG;1OMirrored:cG;1KMirrored:cA;1KTip:c5;1NMirrored:c5;1AdCorner:cD;1HBase:cK;1HTip:c5;16quareSlopedCornerBase:cI;1NTip:c6;1QInv:c9;10BarCounter:A6.CA.KG.O1;1ACorner:AA.CE.KO.O2;10CableRun:CK.KK.c5;18Corner:CU.KU.c8;18Long:C[40].K[40].cA;1COffset:C[40].K[40].cA;18Offset:CK.KK.c5;18Style2:CK.KK.c5;1EOffset:CK.KK.c5;11onduitBoxes:CK.aK;1CInv:CK.aK;17Corner:C6.aA;17Down:C2.a1;17Junction:CF.aK;1FCorner:CK.a[40];1FInv:CF.aK;17Straight:CA.aK;17Transition:CA.aU;1HInv:CA.aU;17Up:CK.a[40];13soleModule:C[50].K[50];1DCorner:CU.KU;13veyorCap:CA.KA;18PipeCap:CA.KA;11ylindricalColumn:CA.KP;10DeskChairless:CU.KU;1DCorner:CK.KK;1JInv:C[60].K[60];10FloorCenter:CA.KA.cK;1BMirrored:CA.KA.cK;15Decal:CA.KA.cK;1AMirrored:CA.KA.cK;15Edge:CA.KA.cK;19Mirrored:CA.KA.cK;15Passage:CA.KA.cK;1CMirrored:CA.KA.cK;16lanSign1:C4.K2;1E0:C4.K2;1E1:C4.K2;1E2:C4.K2;1E3:C4.K2;1E4:C4.K2;1E5:C4.K2;1E6:C4.K2;1E7:C4.K2;1E8:C4.K2;1E9:C4.K2;1D2:C4.K2;1E0:C4.K2;1E1:C4.K2;1D3:C4.K2;1D4:C4.K2;1D5:C4.K2;1D6:C4.K2;1D7:C4.K2;1D8:C4.K2;1D9:C4.K2;15Slab:C[80].K[80].c[160];10HeavyArmorCornerSquare:NF.c[40];1MInverted:N[40].c[112];1AHalfCorner:NC.c[40];1ESlopeCorner:N4.cC;1PInverted:N[45].c[139];1JInverted:N[45].c[133];1JdCorner:N5.c[45];1QBase:NF.c[45];1ARaisedSlopedCorner:NU.c[100];1ASlopeTransition:NI.c[60];1PBase:NZ.c[95];1TMirrored:NZ.c[95];1PMirrored:NI.c[60];1PTip:N9.cU;1SMirrored:N9.cU;1FdCorner:NP.c[75];1MBase:N[40].c[127];1MTip:N6.cN;1BquareSlopedCornerBase:NZ.c[105];1STip:N9.cU;1VInv:NI.c[55];10InsetWall:CA.KP;19Corner:CA.KP;1FInverted:CA.KP;19Pillar:CA.KP;19Slope:C7.KJ;12take2x1SlopeBase:CF.cG;1ETip:C5.c6;16Corner:CA.cA;17ube:CK.cK;16Half:CA.cA;1A2:CA.cA;1ACorner:C4.c4;13eriorWall:CA.KP;10LabDesk:CU.D4.KU.O2;13Sink:CU.KU.O2;12rgeCornerVivarium:A[300].C[100].I[100].K[300].a[50];15Vivarium:A[500].C[100].I[100].K[150].a[50];10ModularBridgeCorner:AK.I5.cK;1J2x1BaseL:AA.I4.cA;1RFloorless:AA.I4.cA;1QR:AA.I4.cA;1RFloorless:AA.I4.cA;1JFloorless:AK.I5.cK;1DEmpty:AU.I6.cA;1DFloor:AU.I6.cA;1DHalfSlopedCorner:AK.I5.cG;1TFloorless:AK.I5.cG;1DRaisedSlopedCorner:AK.I5.cO;1VFloorless:AK.I5.cO;1DSideL:AA.I4.c8;1HR:AA.I4.c8;1ElopedCornerBase:AK.I5.cK;1TFloorless:AK.I5.cK;10NarrowViewport:A5.CA.cC;1E_2x1Base:A5.CA.cK;1MInv:A5.CA.cK;1ITip:A5.CA.c6;1LInv:A5.CA.c6;1FDouble:AA.CA.cA;1FHalfSlope:A5.CA.cM;1OInv:A5.CA.cM;1FSlope:A5.CA.cC;1KInv:A5.CA.cC;10PipesCorner:CK.LC.c5;1BInner:CU.LI.cA;1BOuter:CA.L6.c1;15End:CK.LC.c5;15Junction:CU.LE.cA;15Straight1:CK.LC.c5;1D2:CK.LC.cA;10RoundEdge:CA.KP;19B:CA.KP;19C:CA.KP;1Aorner:C7.KK;1FB:C7.KK;1FInv:CA.KP;1IB:CA.KP;19SlopeBase:C7.KK;1ETip:C6.KF;15HalfEdge:C6.KF;1DCorner:C5.KA;1JB:C5.KA;1JInv:C7.KK;1MB:C7.KK;10SciFiWall:CA.KP;11erverRack1:CK.KU;1A3:CK.KU;11mallCornerVivarium:A[60].CK.I[40].K[60].aA;15Vivarium:A[100].CK.I[40].KU.aA;11tatueEngineer:CU.IU.c[60];12ructural_Frame:c[100];1BPlatform:c[500];1JTriangle:c[250];1BSupportBeam3x3:c[50];1M4x4:c[75];1M5x5:c[100];0VCoverWall:CA.c4;14Half:C6.c2;18Mirrored:C6.c2;0VDeadAstronaut:cD.dD;0VGridBeamBlock:cP;18End:cP;18Half:cC;1CSlope:c7;18Junction:cP;18Round:cD;18Slope:cD;1D2x1Base:cJ;1GTip:c7;18TJunction:cP;0VHalfArmorBlock:cC;0ZSlopeArmorBlock:c4;0WeavyBlockArmorBlock:N[50].c[150];1ACorner:NA.cP;1G2Base:NF.c[55];1HTip:N6.cJ;1GInv:N[50].c[125];1AInvCorner2Base:N[45].c[133];1KTip:NP.c[94];1ARoundCorner:N[40].c[125];1LInv:N[50].c[140];1FSlope:N[50].c[130];1ASlope:NP.c[75];1F2Base:N[40].c[112];1GTip:NC.c[40];10HalfArmorBlock:NP.c[75];14SlopeArmorBlock:N6.cJ;0VInteriorPillar:CA.KP.a4;0VRailStraight:C8.L4.cC;0Xmp:CG.K[70];0WoundArmorPanelCornerHeavy:N5.cF;1GLight:c5;1AFaceHeavy:N4.cC;1ELight:c4;1AHeavy:N8.cO;1AInvertedCornerHeavy:N5.cF;1OLight:c5;1ALight:c8;15_Corner:c4;1CInv:cL;16Slope:cD;0VStairs:CU.K[50];11Short:CK.K[40];12olid:CK.K[40];16Half:CA.KK;1ARailing:CK.KU;16Railing:CU.K[50];16SideL:CA.KK;1AR:CA.KK;1BailingL:CK.KU;1HR:CK.KU;0XeelCatwalk:C5.KR.aK;172Sides:C7.KW.aP;17Corner:C7.KW.aP;17Plate:C7.KN.aH;0ZpStairsCenter:CK.K8.a6;16Left:CK.K8.a6;16RailingCenter:CK.KA.aA;1DLeft:CK.KA.aA;1DRight:CK.KA.aA;17ight:CK.K8.a6;0XorageBin1:C5.K5;152:CF.KF;153:C[40].K[40];0Wymbol0:c4;111:c4;112:c4;113:c4;114:c4;115:c4;116:c4;117:c4;118:c4;119:c4;11A:c4;12nd:c4;12postrophe:c4;11B:c4;11C:c4;12olon:c4;11D:c4;12ot:c4;11E:c4;12xclamationMark:c4;11F:c4;11G:c4;11H:c4;12yphen:c4;11I:c4;11J:c4;11K:c4;11L:c4;11M:c4;11N:c4;11O:c4;11P:c4;11Q:c4;12uestionMark:c4;11R:c4;11S:c4;11T:c4;11U:c4;12nderscore:c4;11V:c4;11W:c4;11X:c4;11Y:c4;11Z:c4;0VWarningSign1:C4.K6;170:C4.K4;171:C4.K4;172:C4.K4;173:C4.K4;174:C4.K4;175:C4.K4;176:C4.K2;162:C4.K6;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K6;167:C4.K2;168:C4.K4;169:C4.K4;16Easter10:C4.K4;1D1:C4.K4;1D3:C4.K4;1C2:C4.K6;1C3:C4.K6;1C9:C4.K4;0WindowEdge:CC.KG.a6;11Square:C8.KC.a4;0QMonolith:c[130].d[130];0QPassage2:CK.K[74].a[48];0YFrame:CA.KZ.aP;0YWall:CE.K[50].aW;0XSciFi:CK.K[74].a[48];12Gate:CA.KZ.aP;12Intersection:CA.KZ.aP;12Tjunction:CG.K[55].a[38];12Wall:CE.K[50].aW;13indow:AG.CG.K[60].a[38];10fiCorner:CK.K[74].a[48];0RipeWorkBlockA:CK.KK.LA;13B:CK.KK.LA;0QRailing2x1Left:CA.a7;10Right:CA.a7;0XCenter:C8.a6;0Yorner:CG.aC;0XDiagonal:CC.a9;0Youble:CG.aC;0XHalfLeft:C8.a4;11Right:C8.a4;0XStraight:C8.a6;0QSabiroidPlushie:Z1;0Rhower:A8.CK.KK.aC;0RmallArmor2x1HalfSlopedPanelHeavyLeft:N1.c2;1NRight:N1.c2;1ILightLeft:c1;1NRight:c1;1DTipPanelHeavyLeft:N1.c2;1QRight:N1.c2;1LLightLeft:c1;1QRight:c1;13SlopedPanelHeavy:N1.c3;1ELight:c1;1ETipHeavy:N1.c3;1HLight:c1;19SideBasePanelHeavy:N1.c3;1RInv:N1.c3;1MLight:c1;1RInv:c1;1DTipPanelHeavy:N1.c2;1QInv:N1.c2;1LLight:c1;1QInv:c1;10Center:c5;16PanelHeavy:N1.c3;1BLight:c1;11orner:c5;10HalfCenterPanelHeavy:N1.c2;1FLight:c1;14PanelHeavy:N1.c2;19Light:c1;14SlopedPanelHeavy:N1.c2;1FLight:c1;10InvCorner:c5;10PanelHeavy:N1.c3;15Light:c1;10QuarterPanelHeavy:N1.c2;1CLight:c1;10Side:c5;11lopedPanelHeavy:N1.c3;1BLight:c1;16SidePanelHeavy:N1.c2;1FLight:c1;0VBarrel:C6.L1.c5;0WlockArmorBlock:c1;15Corner:c1;1B2Base:c1;1CTip:c1;1BInv:c1;1BSquare:c1;1HInverted:c1;15HalfCorner:c1;19SlopeCorner:c1;1KInverted:c1;1EInverted:c1;1EdCorner:c1;1LBase:c1;15InvCorner2Base:c1;1FTip:c1;15RaisedSlopedCorner:c1;16oundCorner:c1;1GInv:c1;1ASlope:c1;15Slope:c1;1A2Base:c1;1BTip:c1;1ATransition:c1;1KBase:c1;1OMirrored:c1;1KMirrored:c1;1KTip:c1;1NMirrored:c1;1AdCorner:c1;1HBase:c1;1HTip:c1;16quareSlopedCornerBase:c1;1NTip:c1;1QInv:c1;10ConsoleModule:C6.K6;1DCorner:C3.K3;1DInvertedCorner:C3.K3;13veyorCap:C2.K2;1BMedium:CA.KA;11ylindricalColumn:C3.K5;10ExtendedWindow:A3.I1;1ECorner:A2.I1;1KInverted:A6.I2;1EDiagonal:A4.I1;1Fome:A6.I2;1EEnd:A3.I1;10FloorCenter:C1.K1.c2;1BMirrored:C1.K1.c2;15Slab:C8.K8.cG;10HeavyArmorCornerSquare:N1.c2;1MInverted:N1.c4;1AHalfCorner:N1.c2;1ESlopeCorner:N1.c2;1PInverted:N1.c5;1JInverted:N1.c5;1JdCorner:N1.c3;1QBase:N1.c3;1ARaisedSlopedCorner:N2.c4;1ASlopeTransition:N1.c3;1PBase:N2.c4;1TMirrored:N2.c4;1PMirrored:N1.c3;1PTip:N1.c2;1SMirrored:N1.c2;1FdCorner:N1.c3;1MBase:N1.c5;1MTip:N1.c2;1BquareSlopedCornerBase:N2.c4;1STip:N1.c2;1VInv:N1.c3;10Intake2x1SlopeBase:C2.c2;1ETip:C1.c2;16Corner:C1.c2;17ube:C2.c2;16Half:C1.c2;1A2:C1.c2;1ACorner:C1.c2;10KitchenCoffeeMachine:C6.K4.O1;17Sink:C6.K4.a2;10RoundEdge:C3.K5;19Corner:C2.K4;1FB:C2.K4;1FInv:C3.K5;1IB:C3.K5;19SlopeBase:C2.K4;1ETip:C2.K2;15HalfEdge:C2.K2;1DCorner:C2.K2;1JB:C2.K2;1JInv:C2.K2;1MB:C2.K2;0VGridBeamBlock:c1;18End:c1;18Half:c1;1CSlope:c1;18Junction:c1;18Round:c1;18Slope:c1;1D2x1Base:c1;1GTip:c1;18TJunction:c1;0VHeavyBlockArmorBlock:N2.c5;1ACorner:N1.c2;1G2Base:N1.c3;1HTip:N1.c2;1GInv:N1.c4;1AInvCorner2Base:N1.c5;1KTip:N1.c5;1ARoundCorner:N1.c4;1LInv:N1.c5;1FSlope:N1.c4;1ASlope:N1.c3;1F2Base:N2.c4;1GTip:N1.c2;0VRoundArmorPanelCornerHeavy:N1.c2;1GLight:c1;1AFaceHeavy:N1.c3;1ELight:c1;1AHeavy:N1.c3;1AInvertedCornerHeavy:N1.c3;1OLight:c1;1ALight:c1;0VStorageBin1:C5.K5;0Wymbol0:c1;111:c1;112:c1;113:c1;114:c1;115:c1;116:c1;117:c1;118:c1;119:c1;11A:c1;12nd:c1;12postrophe:c1;11B:c1;11C:c1;12olon:c1;11D:c1;12ot:c1;11E:c1;12xclamationMark:c1;11F:c1;11G:c1;11H:c1;12yphen:c1;11I:c1;11J:c1;11K:c1;11L:c1;11M:c1;11N:c1;11O:c1;11P:c1;11Q:c1;12uestionMark:c1;11R:c1;11S:c1;11T:c1;11U:c1;12nderscore:c1;11V:c1;11W:c1;11X:c1;11Y:c1;11Z:c1;0VWarningSign1:C4.K6;170:C2.K1;171:C2.K1;172:C2.K1;173:C2.K1;174:C2.K1;175:C2.K1;176:C4.K2;162:C4.K2;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K2;167:C4.K2;168:C2.K1;169:C2.K1;16Easter10:C2.K1;1D1:C2.K1;1D3:C2.K1;1C2:C4.K6;1C3:C4.K6;1C9:C2.K1;0Window1x1Face:A2.I1;15lat:A2.I1;18Inv:A2.I1;14Inv:A2.I1;14Side:A2.I1;18Inv:A2.I1;15lope:A2.I1;132Face:A3.I1;15lat:A3.I1;18Inv:A3.I1;14Inv:A3.I1;14SideLeft:A3.I1;1CInv:A3.I1;18Right:A3.I1;1DInv:A3.I1;15lope:A3.I1;112x3Flat:A8.I2;18Inv:A8.I2;113x3Flat:AC.I3;18Inv:AC.I3;11Round:A2.I1;16Corner:A2.I1;1CInv:A2.I1;16Face:A2.I1;1AInv:A2.I1;16Inv:A2.I1;18wardsCorner:A2.I1;1JInv:A2.I1;0Rtereolith:c[130].d[130];0SorageShelf1:C[50].IA.K[50].a[50].c[50];122:IU.NK.OK.PK;123:IA.J2.YA.dA.eA;0QTruss:IK.aA;0VAngled:IK.aA;11Small:I2.a1;0VFloor:CG.IO.aU;10Angled:CG.IO.aU;16Inverted:CG.IO.aU;10Half:CE.IC.aK;10T:CG.IM.aU;10X:CG.IK.aU;0Wrame:IA.a5;0VHalf:IA.a5;0ZSmall:I1.a1;0VPillar:CA.KP.a4;11Corner:CA.KP.a4;11Diagonal:CC.KU.a6;11Offset:CA.KP.a4;11Slanted:CA.KP.a4;12mall:CA.KP.a4;11T:CC.KU.a6;11X:CF.KZ.a8;0VSloped:IA.a5;11Frame:I6.a3;11Small:I1.a1;0Wmall:I2.a1;0QViewport1:A8.CA.cA;0Y2:A8.CA.cA;0QWindow1x1Face:AO.IB;10lat:AP.IA;13Inv:AP.IA;0ZInv:AO.IB;0ZSide:AH.I9;13Inv:AH.I9;10lope:AZ.IC;0Y2Face:A[40].IF;10lat:A[50].IF;13Inv:A[50].IF;0ZInv:A[40].IF;0ZSideLeft:AQ.ID;17Inv:AQ.ID;13Right:AQ.ID;18Inv:AQ.ID;10lope:A[55].IG;0W2x3Flat:A[140].IP;13Inv:A[140].IP;0W3x3Flat:A[196].I[40];13Inv:A[196].I[40];0WRound:A[45].IF;11Corner:AX.ID;17Inv:AX.ID;11Face:AL.I9;15Inv:AL.I9;11Inv:A[45].IF;13wardsCorner:AK.ID;1EInv:AK.ID;0WWall:AA.CA.c8;10Left:A8.CA.cA;10Right:A8.CA.cA;0GDebugSphere1/DebugSphereLarge:BK.cA;0R2/DebugSphereLarge:BK.cA;0R3/DebugSphereLarge:BK.cA;0Icoy/LargeDecoy:BA.CA.L2.X1.cU;0MSmallDecoy:B1.C1.X1.a2.c2;0MTrussPillarDecoy:BA.CA.L2.X1.cU;0IfensiveCombatBlock/LargeDefensiveCombat:BK.CU.DK.KK.O4.cK;11SmallDefensiveCombat:BA.C5.D4.K2.O2.c2;0Hoor/(null):B2.C[40].E1.KA.O2.a4.c8;0LCorridorRoundDoor:B2.C[50].E2.O4.aA.c[45];12Inv:B2.C[50].E2.O4.aA.c[45];0LLargeBlockAngledDoorA:B2.C[40].E1.O4.cU;15B:B2.C[40].E1.O4.cU;0VBrigDoorA:B2.CU.E1.IK.O2.cA;13B:B2.CU.E1.IK.O2.cA;0VCentredDoor:B2.C[40].E1.O4.cU;16Glass:AA.B2.CF.E1.O4.cU;0VEvenWideDoor:B6.C[70].OA.a[60].c[300];0VGate:BA.C[100].OK.a[100].c[800];0VHalfCentredDoor:B2.C[40].E1.O4.cK;1AGlass:AA.B2.CF.E1.O4.cK;0VLabDoor:AK.B2.CK.E2.IA.O2;12Inv:AK.B2.CK.E2.IA.O2;0VNarrowDoor:B2.C[40].E1.O4.aA.cZ;15Half:B2.C[40].E1.O4.aA.cP;0VOffsetDoor:A6.B2.CZ.E1.O4.a4.cP;0VSmallGate:B6.C[70].OA.a[60].c[300];0LSlidingHatchDoor:AA.B2.C[50].E2.O4.aA.c[40];11Half:AA.B2.C[50].E2.O4.aA.cU;0MmallBlockAngledDoorA:B2.C[40].E1.O2.cK;0VCentredDoor:B2.CU.E1.O2.cA;16Glass:AA.B2.CA.E1.O2.cA;0QDoor:B2.CU.E1.K8.O2.a4.c6;0QSideDoor:A4.B2.CQ.E1.KA.O2.c8;0Hrill/LargeBlockDrill:B5.C[40].LC.O5.c[300];11Reskin:B5.C[40].LC.O5.c[300];0WPrototechDrill:BK.C[200].L[120].N[80].S3.T1.UK.V[200];0MSmallBlockDrill:B1.CU.L4.O1.cW;11Reskin:B1.CU.L4.O1.cW;0GEmissiveBlock/LargeNeonTubesBendDown:C1.K3.a3;1CUp:C4.KC.aC;18Circle:C4.KC.aC;19orner:C2.K6.a6;18Straight1:C2.K6.a6;1G2:C2.K6.a6;1GDown:C3.K9.a9;1GEnd1:C2.K6.a6;1J2:C4.KA.a6;18T:C3.K9.a9;18U:C6.KI.aI;0USmallNeonTubesBendDown:C1.K1.a1;1CUp:C1.K1.a1;18Circle:C1.K1.a1;19orner:C1.K1.a1;18Straight1:C1.K1.a1;1G2:C1.K1.a1;1GDown:C1.K1.a1;1GEnd1:C1.K1.a1;18T:C1.K1.a1;18U:C1.K1.a1;0IotionControllerBlock/EmotionControllerLarge:A6.BK.CU.EC.KA;1KSmall:A1.B5.C3.E1.K1;0HventControllerBlock/EventControllerLarge:BA.CU.E4.KA;1GSmall:B2.C3.E1.K2;0HxhaustBlock/LargeExhaustCap:C8.KA.O2;15Pipe:CA.L2.O4.cF;0TSmallExhaustCap:C2.K2.O1;15Pipe:C1.O2.a2.c2;0ItendedPistonBase/LargePistonBase:B5.CU.LA.OA.c[50];1EReskin:B5.CU.LA.OA.c[50];0ZSmallPistonBase:B1.C5.O2.a4.cA;1EReskin:B1.C5.O2.a4.cA;0GFlightMovementBlock/LargeFlightMovement:BK.CU.DK.KK.O4.cK;10SmallFlightMovement:BA.C5.D4.K2.O2.c2;0HunctionalBlock/LargeBlockAlgaeFarm:A[60].BA.CU.aU.cU;1FReskin:A[60].BA.CU.aU.cU;16ConduitDamaged:CA.aK;16FarmPlot:C[40].K[40].aA;16PrototechMicroEmitter:BK.CK.NA.QA.R5.V[50].dK;16SeparationCharge:B1.H4.LA.O2.cA;0WServicesTerminal:B8.CC.D6.E4.O2.X2.cN;0XmallBlockPrototechMicroEmitter:B4.C4.N2.Q4.R2.VK.d4;16SeparationCharge:B1.H1.L1.O1.c2;0GGravityGenerator/(null):B[40].C[60].J6.L4.O6.c[150];0WSphere/(null):B[40].C[60].J6.L4.O6.c[150];0Hyro/LargeBlockGyro:B5.C[40].L4.N[50].O4.c[600];0VPrototechGyro:B5.C[40].LG.N[50].R1.T1.U2.V[300];0LSmallBlockGyro:B3.C5.L1.O2.cP;0VPrototechGyro:B3.CK.L4.N5.R1.T1.U2.V[70];0GHeatVentBlock/LargeHeatVentBlock:CK.LA.O5.cP;0USmallHeatVentBlock:C1.L1.O1.c2;0HydrogenEngine/LargeHydrogenEngine:B4.C[70].LC.OC.P1.aK.c[100];1EReskin:B4.C[70].LC.OC.P1.aK.c[100];10PrototechReactor:B[100].C[200].QA.SU.T1.V[400].Y[1000].d[400];0VSmallHydrogenEngine:B1.CK.L4.O4.P1.a6.cU;1EReskin:B1.CK.L4.O4.P1.a6.c[40];0GInteriorLight/AirDuctLight:CU.KK.L4.cA;0UCorridorLight:CU.K[100];12NarrowStowage:CU.K[100];12RoundLight:CU.K[100];0ULabEquipment2:A[100].C[50].K[40].L4.O4;0WrgeBlockConduitLight:CF.aK;1GInv:CF.aK;14HalfTrofferLight:CA.KA.c5;1KInv:CA.KA.c5;14InsetAquarium:AA.CU.J1.KU.O1.aA;19Kitchen:A6.CU.KU.L8.O6;19Light:CA.KK.cA;19TerrariumDesert:AA.CU.J1.KU.O1.aA;1IForest:AA.CU.J1.KU.O1.aA;19WallLight:CA.KP;14LightRound:C2;19Square:C2;19_1corner:C3;1A2corner:C6;14TrofferLight:CA.KK.cA;0ZInsetPlanter:AU.CU.KU.O2.aA;0ZLightPanel:CA.K5;0UOffsetLight:C2;0UPassageSciFiLight:CK.K[74].a[48];0USmallBlockInsetLight:C2.K1.c1;14LightRound:C2;19Square:C2;19_1corner:C2;1A2corner:C4;14SmallLight:C2;0ZLight:C2;14Panel:C2.K1;0UTrussPillarLight:C8.KC.a2;1ASmall:C2.K1.a1;0OTurret/LargeInteriorTurret:B5.CK.K6.O2.a1.c4;0GJukebox/Jukebox:B4.CA.E4.KF;0OLargeBlockInsetEntertainmentCorner:BA.CK.E8.KU;0OSmallBlockJukeboxReskin:B2.C2.E1.K4;0ImpDrive/LargeJumpDrive:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];14Reskin:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];0VPrototechJumpDrive:B[300].C[180].JU.QU.RK.T1.V[200].d[1400];0QSmallPrototechJumpDrive:BK.CK.J4.Q8.R4.T1.VF.d[100];0GKitchen/LargeBlockKitchen:A4.CU.KK.L6.O6;0GLCDPanelsBlock/LabEquipment:A4.B6.CF.KF.O1;171:A[40].CU.D4.KK.O4;173:AG.C[50].K[60].OC.Y2.d8;0XrgeBlockBillboard:A4.B6.CA.EA.KA;1ERound:A6.BA.CF.EK.KF;15LabDeskMicroscope:A6.B6.CK.D8.E4.KK;0VMedicalStation:B6.CF.E2.KF.M1.O2;0Hadder2/(null):CK.KA.aA;0OLadderShaft:C[40].K[80].a[50];0Vmall:CK.KA.aA;0OTrussLadder:CK.IK.KA.aU;0IndingGear/LargeBlockLandingGear:CK.O6.c[150];1DReskin:CA.O4.c[60];12MagneticPlate:C[60].OK.c[450];12SmallMagneticPlate:C3.O1.cF;0SSmallBlockLandingGear:C5.O1.c2;1DReskin:C3.O1.c2;12MagneticPlate:CF.O3.c6;12SmallMagneticPlate:C1.O1.c2;0IrgeGatlingTurret/(null):BA.C[40].NF.O8.a6.c[40];0ZAutoCannonTurret:BA.C[40].N6.O4.a4.cK;1FType2:BA.C[40].N6.O4.a4.cK;0ZLargeGatlingTurretReskin:BA.C[40].NF.O8.a6.c[40];0ZSmallGatlingTurret:BA.CU.N5.O4.a6.cF;1HReskin:BA.CU.N5.O4.a6.cF;0LMissileTurret/(null):BA.C[50].L6.NF.OG.c[40];0ZLargeBlockMediumCalibreTurret:BK.C[280].LU.NU.OK.c[300];1SType2:BK.C[280].LU.NU.OK.c[300];14CalibreTurret:BK.C[400].L[40].N[50].OU.c[450];1HType2:BK.C[400].L[40].N[50].OU.c[450];14MissileTurretReskin:BA.C[50].L6.NF.OG.c[40];0ZSmallBlockMediumCalibreTurret:BK.C[100].L6.NA.OA.c[50];1SType2:BK.C[100].L6.NA.OA.c[50];14MissileTurret:BA.C[40].L2.N5.O8.cF;1HReskin:BA.C[40].L2.N5.O8.cF;0IserAntenna/LargeBlockLaserAntenna:A4.B[50].C[40].DU.OG.XK.c[50].d[100];1FType2:A4.B[50].C[40].DU.OG.XK.c[50].d[100];0TSmallBlockLaserAntenna:A2.BU.CA.D5.O5.X5.cA.dA;1FType2:A2.BU.CA.D5.O5.X5.cA.dA;0GMedicalRoom/InsetRefillStation:CU.E4.KK.N2.O6;0SLargeMedicalRoom:BA.C[80].EA.K[240].L5.MF.N[60].aK;18Reskin:BA.C[80].EA.K[240].L5.MF.N[60].aK;0XRefillStation:CA.E4.K9.N2.O6;0SSmallRefillStation:CA.E4.K9.N2.O6;0IrgeBlock/LargeShipMergeBlock:B2.CF.L6.O2.cC;0RSmallShipMergeBlock:B1.C5.O1.a2.c4;10SmallMergeBlock:B1.C3.O1.a1.c2;0HotorAdvancedRotor/LargeAdvancedRotor:LA.cU;14HingeHead:CA.L5.cF;0ZMediumHingeHead:C5.L3.c8;0ZSmallAdvancedRotor:L6.cK;1HSmall:a6.cC;14HingeHead:C2.L1.c3;0TStator/LargeAdvancedStator:B5.CK.L5.O5.cU;15Hinge:B5.CK.L5.O5.cU;10MediumHinge:B3.CF.L3.O3.cK;10SmallAdvancedStator:B3.CF.L3.O3.cK;1JSmall:B1.C5.O1.a1.c6;15Hinge:B1.C5.L1.O1.c6;0LRotor/LargeRotor:LA.cU;0RSmallRotor:a6.cC;0LStator/LargeStator:B5.CK.L5.O5.cU;0SSmallStator:B3.CF.O3.a3.cK;0Muspension/OffroadShortSuspension1x1:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I2x2:CA.L6.O6.aC.cF;1LMirrored:CA.L6.O6.aC.cF;1I3x3:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I5x5:CU.LK.OK.aU.c[45];1Lmirrored:CU.LK.OK.aU.c[45];14mallShortSuspension1x1:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N2x2:C5.O1.a2.c5;1QMirrored:C5.O1.a2.c5;1N3x3:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N5x5:CA.O2.a4.cA;1Qmirrored:CA.O2.a4.cA;19uspension1x1:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I2x2:C7.O1.a2.c8;1LMirrored:C7.O1.a2.c8;1I3x3:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I5x5:CC.O2.a4.cG;1Lmirrored:CC.O2.a4.cG;14uspension1x1:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D2x2:CF.L6.O6.aC.cP;1GMirrored:CF.L6.O6.aC.cP;1D3x3:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D5x5:C[40].LK.OK.aU.c[70];1Gmirrored:C[40].LK.OK.aU.c[70];0WShortSuspension1x1:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B2x2:CA.L6.O6.aC.cF;1EMirrored:CA.L6.O6.aC.cF;1B3x3:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B5x5:CU.LK.OK.aU.c[45];1Emirrored:CU.LK.OK.aU.c[45];0XmallShortSuspension1x1:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G2x2:C5.O1.a2.c5;1JMirrored:C5.O1.a2.c5;1G3x3:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G5x5:CA.O2.a4.cA;1Jmirrored:CA.O2.a4.cA;12uspension1x1:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B2x2:C7.O1.a2.c8;1EMirrored:C7.O1.a2.c8;1B3x3:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B5x5:CC.O2.a4.cG;1Emirrored:CC.O2.a4.cG;0Xuspension1x1:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;162x2:CF.L6.O6.aC.cP;19Mirrored:CF.L6.O6.aC.cP;163x3:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;165x5:C[40].LK.OK.aU.c[70];19mirrored:C[40].LK.OK.aU.c[70];0HyProgrammableBlock/LargeProgrammableBlock:B2.C4.E1.L2.O1.cL;1MReskin:B2.C4.E1.L2.O1.cL;10SmallProgrammableBlock:B2.C2.E1.L2.O1.c2;1MReskin:B2.C2.E1.L2.O1.c2;0GOffensiveCombatBlock/LargeOffensiveCombat:BK.CU.DK.KK.O4.cK;11SmallOffensiveCombat:BA.C5.D4.K2.O2.c2;0HreDetector/LargeOreDetector:BP.C[40].DK.O5.c[50];18Reskin:BP.C[40].DK.O5.c[50];0SSmallBlockOreDetector:B1.C2.D1.O1.c3;0XOreDetectorReskin:B1.C2.D1.O1.c3;0HxygenFarm/LargeBlockOxygenFarm:A[60].BA.CU.aU.cU;1BReskin:A[60].BA.CU.aU.cU;0MGenerator/(null):B5.C5.L2.O4.c[120];0WIrrigationSystem:B5.CK.LA.O6.c[100];0WLargeBlockOxygenGeneratorLab:A[40].B5.CK.L4.O4.c[160];16PrototechOxygenGenerator:BK.C[40].LA.NA.RA.T1.UA.V[150];0WOxygenGeneratorSmall:B3.C8.L2.O1.c8;0WSmallBlockOxygenGeneratorLab:A3.B3.C8.L2.O1.c6;0MTank/(null):B8.C[40].L[40].a[60].c[80];0RLargeBlockOxygenTankLab:B8.C[40].L[40].a[60].c[80];0WHydrogenTank:B8.C[40].L[80].a[60].c[280];18Bulk:B8.C[40].L[80].a[60].c[280];18Industrial:B8.C[40].L[80].a[60].c[280];18Small:B8.C[40].L[40].a[60].c[80];1DLab:B8.C[40].L[40].a[60].c[80];0ROxygenTankSmall:B8.CA.L8.aA.cG;0RSmallHydrogenTank:B4.CK.LK.aU.c[40];18Bulk:B4.CK.LK.aU.c[40];18Lab:B4.CK.LK.aU.c[40];18Small:B4.C2.L1.a2.c3;0WOxygenTankSmall:B4.C1.L1.a1.c2;0GParachute/LgParachute:B2.CP.O3.a5.c9;0QSmParachute:B1.C2.O1.a1.c2;0Issage/(null):CK.K[74].a[48];0IthRecorderBlock/LargePathRecorderBlock:BK.CU.DK.KK.O4.cK;0YSmallPathRecorderBlock:BA.C5.D4.K2.O2.c2;0HistonBase/LargePistonBase:B5.CU.LA.OA.c[50];0RSmallPistonBase:B1.C5.O2.a4.cA;0MTop/LargePistonTop:L8.cA;14Reskin:L8.cA;0QSmallPistonTop:L2.c4;14Reskin:L2.c4;0Hlanter/LargeBlockPlanters:A8.CK.KA.a8;0Hrojector/LargeBlockConsole:B8.CU.EA.KK;0VProjector:B2.C4.L2.O1.cL;0QSmallProjector:B2.C2.L2.O1.c2;0GRadioAntenna/LargeBlockCompactRadioAntenna:B8.CK.LK.X[40].aU.c[40];1MReskin:B8.CK.K[80].X[40].aU.c[40];13RadioAntenna:B8.CU.L[40].X[40].a[60].c[80];1FDish:B8.C[40].I[120].X[40].c[80];0TSmallBlockCompactRadioAntennaReskin:B1.C1.K3.X4.a1.c2;13RadioAntenna:B1.C1.X4.a1.c2;0Heactor/LargeBlockLargeGenerator:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];1CWarfare2:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];0YSmallGenerator:BP.C[40].L8.N4.O6.Y[100].c[80];1CWarfare2:BP.C[40].L8.N4.O6.Y[100].c[80];0OSmallBlockLargeGenerator:BP.C9.L3.N9.O5.Y[95].c[60];1CWarfare2:BP.C9.L3.N9.O5.Y[95].c[60];0YSmallGenerator:BA.CA.L1.N2.O1.Y3.c3;1CWarfare2:BA.CA.L1.N2.O1.Y3.c3;0Ifinery/Blast Furnace:BA.CK.OA.c[120];0PLargePrototechRefinery:BK.C[40].LK.NK.S5.T1.UA.V[675];0URefinery:BK.C[40].LK.NK.OG.c[1200];12Industrial:BK.C[40].LK.NK.OG.c[1200];0PSmallPrototechRefinery:BK.CK.LG.NK.S2.T1.U3.V[70];0JlectorLight/LargeBlockFloodlight:A4.CK.IA.KA.c8;1FAngled:A4.CK.IA.KA.c8;1FCornerL:A4.CK.IA.KA.c8;1LR:A4.CK.IA.KA.c8;16rontLight:A4.CF.KK.L2.c8;0VOffsetSpotlight:A1.C2;0VRotatingLightLarge:C3.O1;18Small:C3.O1;0VSmallBlockFloodlight:A2.C1.I4.K1.c1;1FAngled:A2.C1.I4.K1.c1;1LRotated:A2.C1.I4.K1.c1;1FCornerL:A2.C1.I4.K1.c1;1LR:A2.C1.I4.K1.c1;1FDown:A2.C1.I4.K1.c1;16rontLight:A2.C1.K1.L1.c1;0ImoteControl/LargeBlockRemoteControl:BF.CA.KA.O1;0USmallBlockRemoteControl:B1.C1.K2.O1;0GSafeZoneBlock/SafeZoneBlock:B[120].C[180].JA.N[80].c[800].f5;17Reskin:B[120].C[180].JA.N[80].c[800].f5;0Hearchlight/LargeSearchlight:A4.B5.CK.L2.O4.c5;0SSmallSearchlight:A2.B5.C3.L1.O2.c1;0InsorBlock/LargeBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0SSmallBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0HhipConnector/Connector:BK.C[40].O8.aC.c[150];13Medium:B6.CC.O6.a6.cL;13Small:B4.C4.O1.a2.c7;0ULargeBlockInsetConnector:BK.C[40].O8.aC.c[150];1ISmall:BK.C[40].O8.aC.c[150];14Structural_PlatformConnector:BK.C[40].O8.aC.c[500];0USmallBlockInsetConnector:B4.C4.O1.a2.c7;1IMedium:B6.CC.O6.a6.cL;0KGrinder/LargeShipGrinder:B2.CU.L1.O4.cK;18Reskin:B2.CU.L1.O4.cK;0SSmallShipGrinder:B2.CH.O4.a4.cC;18Reskin:B2.CH.O4.a4.cC;0KWelder/LargeShipWelder:B2.CU.L1.O2.cK;16Reskin:B2.CU.L1.O2.cK;0RSmallShipWelder:B2.CH.O2.a6.cC;16Reskin:B2.CH.O2.a6.cC;0HmallGatlingGun/(null):B1.C1.N2.O1.a6.c4;0WSmallBlockAutocannon:B1.C2.N2.O1.a2.c6;1GType2:B1.C2.N2.O1.a2.c6;11GatlingGunWarfare2:B1.C1.N2.O1.a6.c4;0LMissileLauncher/(null):B1.C2.L4.N1.O1.c4;11LargeBlockLargeCalibreGun:B5.CK.LK.NK.c[250];1QType2:B5.CK.LK.NK.c[250];1BTorpedoLauncher:BK.C[100].L[40].N[50].OA.c[300];16FlareLauncher:B4.CA.LA.cK;16InsetFlareLauncher:B4.CA.LA.cK;16MissileLauncher:B4.C8.LP.NU.O6.cZ;11SmallBlockTorpedoLauncher:BA.CK.L5.N5.O2.cU;16FlareLauncher:B1.C1.L3.c2;16InsetFlareLauncher:B1.C1.L3.c2;16MissileLauncherWarfare2:B1.C2.L4.N1.O1.c4;10Reload/LargeRailgun:B[100].C[150].L[60].P[100].c[350].d[150];17SmallBlockMediumCalibreGun:B1.CA.LA.N5.cP;1XType2:B1.CA.LA.N5.cP;1CRailgun:BK.CK.L6.PA.cP.dK;1DocketLauncherReload:B2.CO.K[50].L8.NA.O4.a[50].c8;0HolarPanel/LargeBlockColorableSolarPanel:A4.B4.CE.IC.bW.c4;1KCorner:A2.B4.C7.I6.bG.c2;1QInverted:A2.B4.C7.I6.bG.c2;11SolarPanel:A4.B4.CE.IC.bW.c4;0RSmallBlockColorableSolarPanel:A1.B1.C2.I4.b8.c2;1KCorner:A1.B1.C2.I2.b4.c1;1QInverted:A1.B1.C2.I2.b4.c1;11SolarPanel:A1.B1.C2.I4.b8.c2;0IundBlock/LargeBlockSoundBlock:B3.C6.K4;0RSmallBlockSoundBlock:B3.C6.K4;0HpaceBall/SpaceBallLarge:BK.CU.J3.c[225];0ZSmall:B7.CA.J1.c[70];0HtoreBlock/AtmBlock:BA.CK.E4.O2.cK;0RStoreBlock:BA.CK.E4.O6.cU;0HurvivalKit/SurvivalKit:B5.C2.E1.M3.O4.c6;13Large:B5.C2.E1.M3.O4.cU;18Reskin:B5.C2.E1.M3.O4.cU;13SmallReskin:B5.C2.E1.M3.O4.c6;0GTargetDummyBlock/TargetDummy:B4.E1.O2.aA.cF;0HerminalBlock/ControlPanel:B1.C1.E1.c1;0ULargeBlockAccessPanel1:B5.CF.K5;1F2:CF.K5.aA;1F4:CA.KA;14SciFiTerminal:B2.C4.E4.K2;15erverRack2:CK.KU;0ZControlPanelPedestal:B1.CA.E1.K5;10rate:CO.O4.a8.cK;0ZFreezer:AA.CK.KK.aA;0USmallBlockAccessPanel1:C8.K2.a2;1F2:C2.K1.a1;1F3:C4.K1.a1;1F4:CA.KA;14FirstAidCabinet:C3.K3;14KitchenFridge:A2.C6.K4.O1;1BMicrowave:A2.C6.K4.O1;1BOven:A4.CC.K8.O1;0ZControlPanel:B1.C1.E1.c1;1BPedestal:B1.CA.E1.K5;0IxtPanel/HoloLCDLarge:B8.CA.O1;0XSmall:B8.C5.O1;0QLargeBlockCorner_LCD_1:B3.C5.E1;1B2:B3.C5.E1;1BFlat_1:B3.C5.E1;1G2:B3.C5.E1;0VCurvedLCDPanel:AA.B6.CK.EA.KK;0VDiagonalLCDPanel:A8.B6.CA.EA.KA;0VFullBlockLCDPanel:A6.B6.CK.EA.KK;0VLCDPanel:A6.B6.C6.EA.K1;133x3:A[50].BA.C[50].E[90].KA;135x3:A[90].BF.C[90].E[150].KF;155:A[150].BP.C[150].E[250].KP;13Wide:AC.BC.CC.EK.K2;0VTextPanel:A2.B6.C6.EA.K1;0QSmallBlockConsoleModuleScreens:B2.C6.E2.K6;12rner_LCD_1:B2.C3.E1;1B2:B2.C3.E1;1BFlat_1:B2.C3.E1;1G2:B2.C3.E1;0VCurvedLCDPanel:A1.B4.C4.E3.K4;0VDiagonalLCDPanel:A1.B4.C4.E3.K4;0VFullBlockLCDPanel:A1.B4.C4.E3.K4;0VLCDPanel:A2.B4.C4.E3.K1;13Wide:A2.B8.C8.E6.K1;0VTextPanel:A1.B4.C4.E3.K1;0QTransparentLCDLarge:AA.B6.C8.EA;14Small:A1.B4.C4.E3;0Hhrust/LargeBlockLargeAtmosphericThrust:C[60].L[50].N[40].O[1100].c[230];1JSciFi:C[60].L[50].N[40].O[1100].c[230];12FlatAtmosphericThrust:CP.LK.NF.O[400].c[90];1NDShape:CP.LK.NF.O[400].c[90];1NRound:CP.LK.NF.O[400].c[90];12HydrogenThrust:C[180].L[40].N[250].c[150];1GIndustrial:C[180].L[40].N[250].c[150];1GReskin:C[180].L[40].N[250].c[150];12ModularThruster:C[100].L[40].c[150].e[960];12Thrust:C[100].L[40].c[150].e[960];18SciFi:C[100].L[40].c[150].e[960];0XPrototechThruster:C[325].L[160].N[250].S5.T1.V[500].W[60];0XSmallAtmosphericThrust:C[50].L8.NA.O[110].cZ;1JSciFi:C[50].L8.NA.O[110].cZ;12FlatAtmosphericThrust:CK.L3.N3.OU.cF;1NDShape:CK.L3.N3.OU.cF;1NRound:CK.L3.N3.OU.cF;12HydrogenThrust:C[60].L8.N[40].cP;1GIndustrial:C[60].L8.N[40].cP;1GReskin:C[60].L8.N[40].cP;12ModularThruster:C[60].L8.cP.e[80];12Thrust:C[60].L8.cP.e[80];18SciFi:C[60].L8.cP.e[80];0NSmallBlockLargeAtmosphericThrust:CU.L4.N8.O[90].cK;1JSciFi:CU.L4.N8.O[90].cK;12FlatAtmosphericThrust:CE.L2.N3.OU.c8;1NDShape:CE.L2.N3.OU.c8;1NRound:CE.L2.N3.OU.c8;12HydrogenThrust:CU.LA.NM.cU;1GIndustrial:CU.LA.NM.cU;1GReskin:CU.LA.NM.cU;12ModularThruster:C2.L5.c5.eC;12Thrust:C2.L5.c5.eC;18SciFi:C2.L5.c5.eC;0XPrototechThruster:CC.L1.N5.S1.T1.VA.W3;0XSmallAtmosphericThrust:CM.L1.N1.OI.c3;1JSciFi:CM.L1.N1.OI.c3;12FlatAtmosphericThrust:CB.L1.N1.O6.c2;1NDShape:CB.L1.N1.O6.c2;1NRound:CB.L1.N1.O6.c2;12HydrogenThrust:CF.L2.N4.c7;1GIndustrial:CF.L2.N4.c7;1GReskin:CF.L2.N4.c7;12ModularThruster:C2.L1.c2.e1;12Thrust:C2.L1.c2.e1;18SciFi:C2.L1.c2.e1;0HimerBlock/TimerBlockLarge:B5.CU.K6;11ReskinLarge:B5.CU.K6;17Small:B1.C3.K2;11Small:B1.C3.K2;0HransponderBlock/LargeBlockTransponder:BA.CK.X5.cU;0XSmallBlockTransponder:B2.C2.X1.c3;0HurretControlBlock/LargeTurretControlBlock:BK.CU.DK.E6.KK.O4.cK;0ZSmallTurretControlBlock:BA.CA.D4.E1.K4.O2.c4;0GUpgradeModule/LargeEffectivenessModule:C[50].O4.aF.c[100].dK;10nergyModule:C[40].O4.PK.aK.c[100];0ZProductivityModule:B[60].C[40].O4.aK.c[100];0GVendingMachine/FoodDispenser:BA.CA.EA.KK.O4;0VVendingMachine:BA.CA.E4.KK.O4;0HirtualMass/VirtualMassLarge:BK.CU.J9.c[90].dK;13Small:B2.C2.J1.c3.d2;0GWarhead/LargeExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B2.CC.H6.IO.aC.cK;10Type2:B2.CC.H6.IO.aC.cK;0OSmallExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B1.C1.H2.I1.a2.c4;10Type2:B1.C1.H2.I1.a2.c4;0Hheel/OffroadRealWheel:C[50].LK.c[70];121x1:CU.LA.cU;15mirrored:CU.LA.cU;122x2:C[40].LF.c[50];15Mirrored:C[40].LF.c[50];125x5:C[70].LU.c[130];15mirrored:C[70].LU.c[130];12mirrored:C[50].LK.c[70];0TSmallRealWheel:CF.L3.c8;171x1:C5.L1.c2;1Amirrored:C5.L1.c2;172x2:CF.L3.c8;1AMirrored:CF.L3.c8;175x5:CP.L5.cF;1Amirrored:CP.L5.cF;17mirrored:CF.L3.c8;0YWheel1x1:C5.L1.c2;132x2:CA.L2.c5;133x3:CF.L3.c8;135x5:CP.L5.cF;0TWheel1x1:CU.LA.cU;0Y2x2:C[40].LF.c[50];0Y3x3:C[50].LK.c[70];0Y5x5:C[70].LU.c[130];0MRealWheel:C[50].LK.c[70];0V1x1:CU.LA.cU;0Ymirrored:CU.LA.cU;0V2x2:C[40].LF.c[50];0YMirrored:C[40].LF.c[50];0V5x5:C[70].LU.c[130];0Ymirrored:C[70].LU.c[130];0Vmirrored:C[50].LK.c[70];0MSmallRealWheel:CF.L3.c8;101x1:C5.L1.c2;13mirrored:C5.L1.c2;102x2:CF.L3.c8;13Mirrored:CF.L3.c8;105x5:CP.L5.cF;13mirrored:CP.L5.cF;10mirrored:CF.L3.c8;0RWheel1x1:C5.L1.c2;0W2x2:CA.L2.c5;0W3x3:CF.L3.c8;0W5x5:CP.L5.cF;0MWheel1x1:CU.LA.cU;0R2x2:C[40].LF.c[50];0R3x3:C[50].LK.c[70];0R5x5:C[70].LU.c[130];0HindTurbine/LargeBlockWindTurbine:B2.CK.IO.K[40].O8;1DReskin:B2.CK.IO.K[40].O8;"
;static Dictionary<string,int[]>ǿ=Ǿ();public static bool ú(string Ȁ,out int[]ø)=>ǿ.TryGetValue(Ȁ,out ø);public static
string ü(int û)=>Ǽ[û];static Dictionary<string,int[]>Ǿ(){Dictionary<string,int[]>ȁ=new Dictionary<string,int[]>();string Ȃ=
string.Empty;int ȃ=0;while(ȃ<ǽ.Length){int ȅ=Ȅ(ǽ[ȃ])*36+Ȅ(ǽ[ȃ+1]);ȃ+=2;int Ȇ=ǽ.IndexOf(':',ȃ);string ȇ=Ȃ.Substring(0,ȅ)+ǽ.
Substring(ȃ,Ȇ-ȃ);ȃ=Ȇ+1;List<int>Ȉ=new List<int>();while(ǽ[ȃ]!=';'){int û=ȉ(ǽ[ȃ]);ȃ++;int þ;if(ǽ[ȃ]=='['){int Ȋ=ǽ.IndexOf(']',ȃ);þ
=int.Parse(ǽ.Substring(ȃ+1,Ȋ-ȃ-1));ȃ=Ȋ+1;}else{þ=Ȅ(ǽ[ȃ]);ȃ++;}Ȉ.Add(û);Ȉ.Add(þ);if(ǽ[ȃ]=='.'){ȃ++;}}ȁ.Add(ȇ,Ȉ.ToArray());
Ȃ=ȇ;ȃ++;}return ȁ;}static int Ȅ(char Ė){if(Ė>='0'&&Ė<='9'){return Ė-'0';}return Ė-'A'+10;}static int ȉ(char Ė){if(Ė>='A'
&&Ė<='Z'){return Ė-'A';}if(Ė>='a'&&Ė<='z'){return Ė-'a'+26;}if(Ė>='0'&&Ė<='9'){return Ė-'0'+52;}return Ė=='-'?62:63;}