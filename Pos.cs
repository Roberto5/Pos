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
UpdateFrequency.Once;U=new W("[Printer]");}static System.Action<String>E;static IMyGridTerminalSystem F;List<Z>c=new List<Z>(),d=new
List<Z>();List<string>e=new List<string>();bool f,g;static G P;static W U;Dictionary<string,h>k=new Dictionary<string,h>(
StringComparer.OrdinalIgnoreCase);MyIni R=new MyIni();string T="";TimeSpan l;public void
 Save
(){if(!string.IsNullOrEmpty(Storage)){MyIniParseResult Q;if(!R.TryParse(Storage,out Q)){P.S("Unable to parse Storage: '"+
Q.ToString()+"'"+Storage);Storage="";return;}}foreach(h m in k.Values){state o=m.n==state.start?state.pause:m.n;R.Set(q(m
.s),"StateOfPrinter",o.ToString());for(int u=0;u<m.w.Length;u++)R.Set(q(m.s),"Step"+u,m.w[u]);}Storage=R.ToString();}
public void
 Main
(string ª,UpdateType µ){U.º();l+=Runtime.TimeSinceLastRun;if(!g||l.TotalSeconds>=5){À();g=true;l=TimeSpan.Zero;}List<
string>Á=new List<string>();List<h>Ã=Â(Á);Ä(ª,Ã);d.Clear();e.Clear();f=false;bool Å=false;Dictionary<MyItemType,MyFixedPoint>Æ
=new Dictionary<MyItemType,MyFixedPoint>();for(int Ç=0;Ç<c.Count;Ç++){Æ[c[Ç].È]=c[Ç].É;}for(int Ê=0;Ê<Ã.Count;Ê++){h m=Ã[
Ê];bool Ì=m.Ë();SortedDictionary<string,MyFixedPoint>Ï=Í(m.Î);m.Ð(Ï,Æ,(MyFixedPoint)m.Ñ);if(m.n==state.start||m.n==state.
waitForWelding){m.Ò(this);}m.Ó();if(m.n==state.start){m.Ô?.ForEach(Z=>(Z as IMyFunctionalBlock).Enabled=true);m.Õ?.ForEach(Z=>(Z as
IMyFunctionalBlock).Enabled=false);}else{m.Ô?.ForEach(Z=>(Z as IMyFunctionalBlock).Enabled=false);m.Õ?.ForEach(Z=>(Z as IMyFunctionalBlock
).Enabled=true);}bool Ö=(m.n==state.goHome)||(m.n==state.pause)||(m.n==state.start)||(m.n==state.waitForWelding)||(m.n==
state.error);m.Ø();Å=Å||Ö;U.Ù(m.s+": "+m.n+(Ì?" (blueprint avanzato)":""));m.Ú();}if(!Å&&!U.Û)Runtime.UpdateFrequency=
UpdateFrequency.None;else Runtime.UpdateFrequency=UpdateFrequency.Update10;f=e.Count>0;for(int Ü=0;Ü<Á.Count;Ü++){P.S(
"Errore configurazione: "+Á[Ü]);}if(f){U.Ù("Unsupported blocks:");for(int u=0;u<e.Count;u++){U.Ù(e[u]);}}U.Ý(Runtime.TimeSinceLastRun.
TotalSeconds);P.Þ();}state ã(string ß,int à){string á=R.Get(q(ß),"StateOfPrinter").ToString();if(string.IsNullOrEmpty(á)&&à==1){á=T;
}state â;if(Enum.TryParse(á,true,out â)){return â;}if(!string.IsNullOrEmpty(á)){P.S(
"Unable to parse StateOfPrinter for '"+ß+"': "+á);}return state.stop;}void è(string ß,int[]w){string ä=q(ß);for(int å=0;å<w.Length;å++){string æ=R.Get(ä,
"Step"+å).ToString();if(string.IsNullOrEmpty(æ)){w[å]=0;continue;}int ç;if(int.TryParse(æ,out ç)&&ç>=0){w[å]=ç;}else{P.S(
"Unable to parse Step"+å+" for '"+ß+"': "+æ);w[å]=0;}}}void Ä(string ª,List<h>Ã){if(string.IsNullOrWhiteSpace(ª)){return;}int é=ª.IndexOf(' ')
;if(é<0){P.S("Usa: start <nome>, pause <nome>, stop <nome>, collision <nome>, nextz <nome> oppure prevz <nome>.");return;
}string ê=ª.Substring(0,é).Trim().ToLowerInvariant();string ß=ª.Substring(é+1).Trim();List<string>ë=new List<string>(){
"start","pause","stop","collision","nextz","prevz"};if(ë.Contains(ê)==false){P.S("Comando non riconosciuto: "+ê);return;}h m=
null;for(int Ê=0;Ê<Ã.Count;Ê++){if(string.Equals(Ã[Ê].s,ß,StringComparison.OrdinalIgnoreCase)){m=Ã[Ê];break;}}if(m==null){P.
S("Stampante non trovata o configurazione ambigua: "+ß);return;}switch(ê){case"start":Runtime.UpdateFrequency=
UpdateFrequency.Update10;m.ì();break;case"pause":Runtime.UpdateFrequency=UpdateFrequency.Update100;m.í();break;case"stop":Runtime.
UpdateFrequency=UpdateFrequency.Update100;m.î();break;case"collision":m.n=state.error;m.Ó();break;case"nextz":m.ï(1);break;case"prevz":
m.ï(-1);break;}}string q(string ß)=>"Printer:"+ß;class ð{public string s;public IMyProjector Î;}SortedDictionary<string,
MyFixedPoint>Í(IMyProjector ñ){if(!ñ.IsProjecting){return new SortedDictionary<string,MyFixedPoint>();}SortedDictionary<string,
MyFixedPoint>Ï=new SortedDictionary<string,MyFixedPoint>();foreach(var ò in ñ.RemainingBlocksPerType){if(ò.Value<=0){continue;}
string ó=ò.Key.ToString();int[]ô;if(!õ.ö(ó,out ô)){e.Add(ó);continue;}for(int ø=0;ø<ô.Length;ø+=2){string ú=õ.ù(ô[ø]);
MyFixedPoint û=(MyFixedPoint)ô[ø+1]*ò.Value;if(Ï.ContainsKey(ú)){Ï[ú]+=û;}else{Ï.Add(ú,û);}}}foreach(KeyValuePair<string,
MyFixedPoint>ü in Ï){MyItemType ý=MyItemType.MakeComponent(ü.Key);Z þ=null;for(int Ç=0;Ç<d.Count;Ç++){if(d[Ç].È.Equals(ý)){þ=d[Ç];
break;}}if(þ==null){d.Add(new Z(ý,ü.Value));}else{þ.É+=ü.Value;}}f=e.Count>0;return Ï;}List<h>Â(List<string>Á){List<
IMyProjector>ÿ=new List<IMyProjector>();F.GetBlocksOfType(ÿ);List<ð>Ā=new List<ð>();for(int ā=0;ā<ÿ.Count;ā++){IMyProjector ñ=ÿ[ā];
if(string.IsNullOrWhiteSpace(ñ.CustomData)||ñ.CustomData.IndexOf("[Printer]",StringComparison.OrdinalIgnoreCase)<0){
continue;}MyIni Ă=new MyIni();MyIniParseResult ă;if(!Ă.TryParse(ñ.CustomData,out ă)){Á.Add(ñ.CustomName+
" ha Custom Data INI non valido: "+ă.ToString());continue;}string ß=Ă.Get("Printer","name").ToString().Trim();if(string.IsNullOrEmpty(ß)){Á.Add(ñ.
CustomName+" non ha un valore [Printer] name.");continue;}if(ß.IndexOfAny(new char[]{'[',']','=','\r','\n'})>=0){Á.Add(ñ.
CustomName+" ha un name non valido: "+ß);continue;}string Ą;if(!ą(Ă,out Ą)){Á.Add(ñ.CustomName+
" ha parametri [Printer] non validi: "+Ą);continue;}Ā.Add(new ð{s=ß,Î=ñ});}Dictionary<string,int>Ć=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase
);Dictionary<long,int>ć=new Dictionary<long,int>();for(int Ĉ=0;Ĉ<Ā.Count;Ĉ++){ð ĉ=Ā[Ĉ];int Ċ;Ć.TryGetValue(ĉ.s,out Ċ);Ć[ĉ
.s]=Ċ+1;long ċ=ĉ.Î.CubeGrid.EntityId;ć.TryGetValue(ċ,out Ċ);ć[ċ]=Ċ+1;}List<h>Ã=new List<h>();for(int Ĉ=0;Ĉ<Ā.Count;Ĉ++){ð
ĉ=Ā[Ĉ];if(Ć[ĉ.s]>1){Á.Add("nome stampante duplicato '"+ĉ.s+"'.");continue;}if(ć[ĉ.Î.CubeGrid.EntityId]>1){Á.Add(
"più proiettori configurati condividono la stessa griglia ("+ĉ.s+").");continue;}h m;if(!k.TryGetValue(ĉ.s,out m)){m=new h(ĉ.s,ĉ.Î);m.n=ã(ĉ.s,Ā.Count);è(ĉ.s,m.w);m.Č=m.n==state.
waitForWelding;m.č();k.Add(ĉ.s,m);}m.Î=ĉ.Î;Ã.Add(m);}return Ã;}static bool ą(MyIni R,out string Ď){Ď=null;if(R.ContainsKey("Printer",
"componentStockThreshold")){int ď;if(!int.TryParse(R.Get("Printer","componentStockThreshold").ToString(),out ď)||ď<0){Ď=
"componentStockThreshold deve essere un intero non negativo.";return false;}}string[]Đ=new string[]{"rotorVelocityRPM","pistonWorkingVelocity","pistonHomingVelocity"};for(int đ=0;đ<
Đ.Length;đ++){string Ē=Đ[đ];if(!R.ContainsKey("Printer",Ē)){continue;}float ē=R.Get("Printer",Ē).ToSingle(float.NaN);if(
float.IsNaN(ē)||float.IsInfinity(ē)||ē<=0){Ď=Ē+" deve essere un numero finito maggiore di zero.";return false;}}if(R.Get(
"Printer","type").ToString()!="rotor"){string[]Ĕ=new string[]{"minXStep","minYStep"};string[]ĕ=new string[]{"maxXStep","maxYStep"
};for(int Ė=0;Ė<Ĕ.Length;Ė++){int ė=0;int Ę=0;bool ę=R.ContainsKey("Printer",Ĕ[Ė]);bool Ě=R.ContainsKey("Printer",ĕ[Ė]);
if(ę&&(!int.TryParse(R.Get("Printer",Ĕ[Ė]).ToString(),out ė)||ė<0)){Ď=Ĕ[Ė]+" deve essere un intero non negativo.";return
false;}if(Ě&&(!int.TryParse(R.Get("Printer",ĕ[Ė]).ToString(),out Ę)||Ę<0)){Ď=ĕ[Ė]+" deve essere un intero non negativo.";
return false;}if(ę&&Ě&&ė>Ę){Ď=Ĕ[Ė]+" non può superare "+ĕ[Ė]+".";return false;}}}return true;}class h{public string s;public
IMyProjector Î;public state n;float ě=Program.C;public int Ñ=Program.A;float Ĝ=Program.B,ĝ=Program.D,Ğ=0,ğ=0;HashSet<Vector3I>Ġ=new
HashSet<Vector3I>(),ġ=new HashSet<Vector3I>();HashSet<MyItemType>Ģ=new HashSet<MyItemType>();Dictionary<string,int>ģ=new
Dictionary<string,int>();TimeSpan Ĥ;bool ĥ;public bool Č;public int[]w=new int[]{0,0,0};int Ħ=0;int[]Ę=new int[]{0,0,0};List<
IMyShipWelder>ħ=new List<IMyShipWelder>();List<IMyLightingBlock>Ĩ=new List<IMyLightingBlock>();List<IMySensorBlock>ĩ=new List<
IMySensorBlock>();Ī ī,Ĭ,ĭ;Į į;float[]İ=new float[3]{0f,0f,0f};typePrinter ı=typePrinter.axis;List<Vector2>Ĳ=new List<Vector2>();int?ĳ,
Ĵ,ĵ,Ķ;public List<IMyTerminalBlock>Ô=null,Õ=null;HashSet<string>ķ=new HashSet<string>();public h(string ĸ,IMyProjector ñ)
{this.s=ĸ;this.Î=ñ;Ĺ();}public void ì(){if(!Ĺ()){this.n=state.error;this.ĺ(false);return;}this.n=state.start;this.č();Ļ(
this.Ĝ);this.ļ();this.ĺ(true);this.Ø();this.ĩ.ForEach(Ľ=>Ľ.Enabled=true);if(this.ı==typePrinter.axis){ľ();this.Ę[0]=this.Ĳ.
Count;this.Ę[1]=0;this.Ę[2]=Ŀ();if(this.w[0]<=0){this.w[0]=1;this.w[1]=0;this.w[2]=this.Ę[2];}else{this.w[0]=Math.Min(this.w[
0],this.Ĳ.Count);this.w[1]=0;this.w[2]=Math.Max(0,Math.Min(this.w[2],this.Ę[2]));}}else{float ŀ=this.w[0]*this.ğ;this.Ę[0
]=(int)(this.ĭ?.Ł??0/ğ);if(this.ĭ!=null){this.ĭ.ł=this.Ĝ;Ń(ŀ);}else P.S("pistonZ not found");if(this.Ĭ!=null){this.Ĭ.ł=
this.Ĝ;this.Ĭ.ń();}else P.S("pistonY not found");if(this.į!=null){this.į.Ņ(this.ě);this.Ğ=this.į.ņ;}else P.S(
"rotorX not found");}}bool Ĺ(){MyIni R=Ň(this.Î);if(R==null){return false;}string ň;if(!Program.ą(R,out ň)){P.S(s+
" ha parametri [Printer] non validi: "+ň);return false;}typePrinter ŉ=R.Get("Printer","type").ToString()=="rotor"?typePrinter.rotor:typePrinter.axis;int Ŋ=R.
Get("Printer","componentStockThreshold").ToInt32(Program.A);float ŋ=R.Get("Printer","rotorVelocityRPM").ToSingle(3f);float?
ō=Ō(R,"pistonWorkingVelocity");float?Ŏ=Ō(R,"pistonHomingVelocity");float ŏ=R.Get("Printer","step").ToSingle(2.5f);if(ŏ<=0
||float.IsNaN(ŏ)||float.IsInfinity(ŏ)){ŏ=2.5f;}float[]Ő=new float[3]{0f,0f,0f};string[]ő=new string[]{"x","y","z"};for(int
u=0;u<ő.Length;u++){float Œ=R.Get("Printer","gap"+ő[u]).ToSingle(-1f);if(Œ>0)Ő[u]=Œ;}int?Ŕ=œ(R,"minXStep");int?ŕ=œ(R,
"maxXStep");int?Ŗ=œ(R,"minYStep");int?ŗ=œ(R,"maxYStep");bool Ř=this.ı!=ŉ||this.ğ!=ŏ||this.ĳ!=Ŕ||this.Ĵ!=ŕ||this.ĵ!=Ŗ||this.Ķ!=ŗ;
for(int u=0;u<this.İ.Length;u++){Ř|=this.İ[u]!=Ő[u];}if(this.Ñ!=Ŋ){this.Ģ.Clear();}if(Ř){this.w=new int[]{0,0,0};}this.ı=ŉ;
this.Ñ=Ŋ;this.ě=ŋ;this.Ĝ=ō??B;this.ĝ=Ŏ??D;this.ğ=ŏ;this.İ=Ő;this.ĳ=Ŕ;this.Ĵ=ŕ;this.ĵ=Ŗ;this.Ķ=ŗ;this.ķ.Clear();string ĸ=R.
Get("Printer","trigger").ToString();IMyTerminalBlock ř=F.GetBlockWithName(ĸ);if(ř==null){this.Ô=Ś(ĸ);}else{this.Ô=new List<
IMyTerminalBlock>();this.Ô.Add(ř);}ĸ="";ř=null;ĸ=R.Get("Printer","antiTrigger").ToString();ř=F.GetBlockWithName(ĸ);if(ř==null){this.Õ=Ś(
ĸ);}else{this.Õ=new List<IMyTerminalBlock>();this.Õ.Add(ř);}return true;}public void î(){this.n=state.goHome;this.w=new
int[]{0,0,0};this.ĺ(false);this.ĩ.ForEach(Ľ=>Ľ.Enabled=false);this.Ġ.Clear();this.ġ.Clear();this.Ģ.Clear();this.Ĥ=TimeSpan.
Zero;this.Č=false;Ļ(this.ĝ);if(this.ı==typePrinter.axis){Vector2 Ŝ=ś();this.ī?.ŝ(Ŝ.X-this.İ[0]);this.Ĭ?.ŝ(Ŝ.Y-this.İ[1]);
this.ĭ?.ŝ(0);}else{this.Ĭ?.Ş();this.į?.ş();}}public void í(){this.n=state.pause;this.Ø();this.ī?.ş();this.Ĭ?.ş();this.ĭ?.ş()
;this.į?.ş();}public bool ï(int Š){if(this.ı!=typePrinter.axis){P.S(
"I comandi nextz e prevz sono disponibili solo per stampanti axis.");return false;}if(this.ĭ==null){this.č();}if(this.ĭ==null){P.S(s+": pistone Z non trovato.");return false;}if(this.Ĳ.
Count==0){ľ();}this.Ę[0]=this.Ĳ.Count;this.Ę[1]=0;int š=Ŀ();this.Ę[2]=š;int Ţ=Math.Max(0,Math.Min(this.w[2],š));this.w[2]=Ţ;
int ţ=Math.Max(0,Math.Min(Ţ+Š,š));if(ţ==Ţ){P.Þ(s+": piano Z già al limite "+Ţ+".","printer");return false;}this.w[0]=1;this
.w[1]=0;this.w[2]=ţ;U.Ù(s+": piano Z "+ţ+"/"+š+".");return true;}public void Ó(){this.Ø();bool Ť=false;for(int u=0;u<3;u
++)U.Ù("step["+u+"]: "+(this.ı==typePrinter.axis?this.Ę[u]-this.w[u]:this.w[u]));int ť=0,Ŧ=0;if(ť>0){U.Ù("advancement:"+(Ŧ
*100/ť)+"%");}if(this.Ħ>0&&this.Î.IsProjecting){int ŧ=0;foreach(var ò in this.Î.RemainingBlocksPerType){if(ò.Value>0){ŧ+=
ò.Value;}}int Ũ=Math.Max(0,this.Ħ-ŧ);int ũ=Math.Min(100,(int)((double)Ũ*100/this.Ħ));U.Ù("printing completed: "+ũ+"%");}
if(this.n==state.error){this.ī?.ş();this.Ĭ?.ş();this.ĭ?.ş();this.į?.ş();this.ĺ(false);if(this.ı==typePrinter.axis&&this.ğ>
0){this.Ę[2]=Ŀ();float Ţ=this.ĭ==null?0f:this.ĭ.Ū;int ū=(int)Math.Floor((Ţ+this.İ[2])/this.ğ);this.w[2]=Math.Max(0,Math.
Min(ū,this.Ę[2]));}}if(this.n==state.goHome){Ļ(this.ĝ);if(this.ı==typePrinter.axis){Vector2 Ŝ=ś();Ť=this.ĭ?.ŝ(0)??true;Ť=Ť
&&(this.Ĭ?.ŝ(Ŝ.Y-this.İ[1])??true);Ť=Ť&&(this.ī?.ŝ(Ŝ.X-this.İ[0])??true);}else{if(this.Ĭ!=null){if(this.Ĭ.Ū==this.Ĭ.Ł)Ť=
this.ĭ?.ŝ(0)??true;}else Ť=this.ĭ?.ŝ(0)??true;}if(Ť)this.n=state.stop;}if(this.n==state.start){if(this.ı==typePrinter.axis){
if(this.Ĳ.Count==0){ľ();}int Ŭ=Math.Max(0,Math.Min(this.w[0]-1,this.Ĳ.Count-1));Vector2 ŭ=this.Ĳ[Ŭ];float Ů=this.w[2]*this
.ğ-this.İ[2];bool ů=this.ī?.ŝ(ŭ.X-this.İ[0])??true;bool Ű=this.Ĭ?.ŝ(ŭ.Y-this.İ[1])??true;bool ű=Ń(Ů);Ť=ů&&Ű&&ű;if(Ť){if(Ŭ
+1<this.Ĳ.Count){this.w[0]=Ŭ+2;}else if(this.w[2]>0){this.w[0]=1;this.w[2]--;}}}else{if(this.ĭ!=null){Ť=Ń(this.w[0]*this.
ğ);if(this.į!=null){Ť=Ť&&(this.Ğ>this.į.ņ);this.Ğ=this.į.ņ;}if(Ť)this.w[0]++;}}}if(this.n==state.waitForWelding){if(this.
ı==typePrinter.axis)this.Ĭ?.ş();this.ī?.ş();this.ĭ?.ş();}}public void Ø(){Color Ų;bool I;switch(this.n){case state.goHome
:Ų=new Color(0,255,0);I=true;break;case state.start:Ų=new Color(255,255,0);I=true;break;case state.waitForWelding:Ų=new
Color(255,165,0);I=true;break;case state.pause:Ų=new Color(0,0,255);I=true;break;case state.error:Ų=new Color(255,0,0);I=
false;break;default:this.Ĩ.ForEach(Ø=>Ø.Enabled=false);return;}this.Ĩ.ForEach(Ø=>{Ø.Color=Ų;Ø.BlinkIntervalSeconds=I&&Ø is
IMyInteriorLight?0.5f:0f;Ø.BlinkLength=I?50f:0f;Ø.BlinkOffset=0f;Ø.Enabled=true;});}void ĺ(bool ų)=>this.ħ.ForEach(ĺ=>ĺ.Enabled=ų);
public void č(){this.ħ.Clear();this.Ĩ.Clear();this.ĩ.Clear();List<IMyTerminalBlock>Ŵ=Program.Ś(s);if(Ŵ==null)return;foreach(
IMyTerminalBlock O in Ŵ){if(O is IMyShipWelder){ħ.Add(O as IMyShipWelder);}if(O is IMyLightingBlock){IMyLightingBlock Ø=O as
IMyLightingBlock;Ĩ.Add(Ø);}if(O is IMySensorBlock){this.ĩ.Add(O as IMySensorBlock);}}ī=Program.Ī.ŵ(s+"_px");Ĭ=Program.Ī.ŵ(s+"_py");ĭ=
Program.Ī.ŵ(s+"_pz");į=Program.Į.ŵ(s+"_rx");}void ļ(){Ġ.Clear();ġ.Clear();Ĥ=TimeSpan.Zero;List<IMyTerminalBlock>ŷ=Program.Ŷ(Î.
CubeGrid.EntityId);for(int Ÿ=0;Ÿ<ŷ.Count;Ÿ++){IMySlimBlock O=Î.CubeGrid.GetCubeBlock(ŷ[Ÿ].Position);if(O==null){continue;}Ġ.Add(
O.Position);if(Ź(O)){ġ.Add(O.Position);}}n=ġ.Count>0?state.waitForWelding:state.start;Č=n==state.waitForWelding;}public
void Ò(Program ź){if(Ż()){î();return;}bool ż=n==state.waitForWelding;bool Ž=false;List<IMyTerminalBlock>ŷ=Ŷ(Î.CubeGrid.
EntityId);HashSet<Vector3I>ž=new HashSet<Vector3I>();Dictionary<Vector3I,IMySlimBlock>ſ=new Dictionary<Vector3I,IMySlimBlock>();
for(int Ÿ=0;Ÿ<ŷ.Count;Ÿ++){IMySlimBlock O=Î.CubeGrid.GetCubeBlock(ŷ[Ÿ].Position);if(O==null){continue;}Vector3I ƀ=O.
Position;ž.Add(ƀ);ſ[ƀ]=O;bool Ɓ=!Ġ.Contains(ƀ);if(Ɓ&&Ź(O)){ġ.Add(ƀ);if(!ż){n=state.waitForWelding;Ž=true;}}}Ġ.Clear();foreach(
Vector3I ƀ in ž){Ġ.Add(ƀ);}if(Ž){Ĥ=TimeSpan.Zero;return;}if(!ż&&n!=state.waitForWelding){return;}if(Č){Č=false;return;}if(ż){Ĥ+=
ź.Runtime.TimeSinceLastRun;if(Ĥ.TotalSeconds<5){return;}}bool Ƃ=true;List<Vector3I>Ũ=new List<Vector3I>();foreach(
Vector3I ƀ in ġ){IMySlimBlock O;if(!ſ.TryGetValue(ƀ,out O)){Ũ.Add(ƀ);continue;}if(Ź(O)){Ƃ=false;}else{Ũ.Add(ƀ);}}for(int Ÿ=0;Ÿ<Ũ
.Count;Ÿ++){ġ.Remove(Ũ[Ÿ]);}if(Ƃ&&ġ.Count==0&&Ģ.Count==0){n=state.start;Ĥ=TimeSpan.Zero;}else if(ż){Ĥ=TimeSpan.Zero;}}
public void Ð(SortedDictionary<string,MyFixedPoint>Ï,Dictionary<MyItemType,MyFixedPoint>Æ,MyFixedPoint ď){if(ď==(MyFixedPoint)
0){Ģ.Clear();return;}HashSet<MyItemType>ƃ=new HashSet<MyItemType>();foreach(KeyValuePair<string,MyFixedPoint>ü in Ï){
MyItemType ý=MyItemType.MakeComponent(ü.Key);ƃ.Add(ý);MyFixedPoint Ƅ;if(!Æ.TryGetValue(ý,out Ƅ)){Ƅ=0;}if(Ƅ<ď){Ģ.Add(ý);}else if(Ƅ>
ď){Ģ.Remove(ý);}}List<MyItemType>ƅ=new List<MyItemType>();foreach(MyItemType ý in Ģ){if(!ƃ.Contains(ý)){ƅ.Add(ý);}}for(
int ø=0;ø<ƅ.Count;ø++){Ģ.Remove(ƅ[ø]);}if(Ģ.Count>0&&n==state.start){n=state.waitForWelding;Ĥ=TimeSpan.Zero;}}public void Ú
(){if(this.Ģ.Count>0){U.Ù(s+": aspettando risorse");foreach(MyItemType ý in Ģ){U.Ù(ý.SubtypeId+"\n");}}}public bool Ë(){
Dictionary<string,int>Ɔ=new Dictionary<string,int>();bool Ì=false;int Ƈ=0;foreach(var ò in Î.RemainingBlocksPerType){string ó=ò.
Key.ToString();Ɔ[ó]=ò.Value;if(ò.Value>0){Ƈ+=ò.Value;}}if(Ħ==0&&Ƈ>0){Ħ=Ƈ;}if(ĥ){foreach(KeyValuePair<string,int>Ɖ in ģ){int
ƈ;if(!Ɔ.TryGetValue(Ɖ.Key,out ƈ)){ƈ=0;}if(ƈ<Ɖ.Value){Ì=true;break;}}}ģ.Clear();foreach(KeyValuePair<string,int>Ɗ in Ɔ){ģ.
Add(Ɗ.Key,Ɗ.Value);}ĥ=true;return Ì;}bool Ż(){if(!Î.IsProjecting){return false;}foreach(var ò in Î.RemainingBlocksPerType){
if(ò.Value>0){return false;}}return true;}bool Ź(IMySlimBlock O){Dictionary<string,int>Ƌ=new Dictionary<string,int>();O.
GetMissingComponents(Ƌ);return Ƌ.Count>0||!O.IsFullIntegrity;}int Ŀ(){if(this.ĭ==null||this.ğ<=0){return 0;}return(int)Math.Floor(this.ĭ.Ł/
this.ğ);}Vector2 ś(){if(this.Ĳ.Count==0){ľ();}return this.Ĳ[0];}void ľ(){this.Ĳ.Clear();List<float>ƍ=ƌ(this.ī?.Ł??0f,this.ĳ,
this.Ĵ,"X");List<float>Ǝ=ƌ(this.Ĭ?.Ł??0f,this.ĵ,this.Ķ,"Y");int Ɛ=Ə(ƍ,(ƍ[0]+ƍ[ƍ.Count-1])/2f);int Ƒ=Ə(Ǝ,(Ǝ[0]+Ǝ[Ǝ.Count-1])/
2f);int ƒ=ƍ.Count*Ǝ.Count;HashSet<int>Ɠ=new HashSet<int>();int Ū=Ɛ;int Ɣ=Ƒ;ƕ(Ū,Ɣ,ƍ,Ǝ,Ɠ);int[]Ɩ=new int[]{1,0,-1,0};int[]Ɨ=
new int[]{0,-1,0,1};int Ƙ=1;while(this.Ĳ.Count<ƒ){for(int Š=0;Š<Ɩ.Length;Š++){for(int ƙ=0;ƙ<Ƙ;ƙ++){Ū+=Ɩ[Š];Ɣ+=Ɨ[Š];ƕ(Ū,Ɣ,ƍ,
Ǝ,Ɠ);if(this.Ĳ.Count==ƒ){return;}}if(Š%2==1){Ƙ++;}}}}void ƕ(int Ū,int Ɣ,List<float>ƍ,List<float>Ǝ,HashSet<int>Ɠ){if(Ū<0||
Ū>=ƍ.Count||Ɣ<0||Ɣ>=Ǝ.Count){return;}int ƚ=Ɣ*ƍ.Count+Ū;if(Ɠ.Add(ƚ)){this.Ĳ.Add(new Vector2(ƍ[Ū],Ǝ[Ɣ]));}}List<float>ƌ(
float ƛ,int?ė,int?Ę,string Ɯ){List<float>Ɲ=new List<float>();ƛ=Math.Max(0f,ƛ);int ƞ=(int)Math.Floor(ƛ/this.ğ);for(int å=0;å<=
ƞ;å++){Ɲ.Add(Math.Min(ƛ,å*this.ğ));}if(Ɲ[Ɲ.Count-1]<ƛ){Ɲ.Add(ƛ);}int Ɵ=Ɲ.Count-1;if((ė.HasValue&&ė.Value>Ɵ||Ę.HasValue&&Ę
.Value>Ɵ)&&this.ķ.Add(Ɯ)){P.Þ(s+": limiti "+Ɯ+" oltre la corsa; uso i passi raggiungibili.","printer");}int Ơ=Math.Max(0,
Math.Min(ė??0,Ɵ));int ơ=Math.Max(0,Math.Min(Ę??Ɵ,Ɵ));List<float>Ƣ=new List<float>();for(int å=Ơ;å<=ơ;å++){Ƣ.Add(Ɲ[å]);}
return Ƣ;}int?œ(MyIni R,string Ē){if(!R.ContainsKey("Printer",Ē)){return null;}return R.Get("Printer",Ē).ToInt32(0);}float?Ō(
MyIni R,string Ē){if(!R.ContainsKey("Printer",Ē)){return null;}return R.Get("Printer",Ē).ToSingle(0f);}void Ļ(float?ƣ){if(!ƣ.
HasValue){return;}if(this.ī!=null)this.ī.ł=ƣ.Value;if(this.Ĭ!=null)this.Ĭ.ł=ƣ.Value;if(this.ĭ!=null)this.ĭ.ł=ƣ.Value;}bool Ń(
float ŭ){if(this.ĭ==null){return true;}float ƥ=Math.Max(this.ĭ.Ƥ,Math.Min(ŭ,this.ĭ.Ł));this.ĺ(ƥ<=this.ĭ.Ū);return this.ĭ.ŝ(ƥ)
;}int Ə(List<float>Ƣ,float ŭ){int Ʀ=0;float Ƨ=Math.Abs(Ƣ[0]-ŭ);for(int ƨ=1;ƨ<Ƣ.Count;ƨ++){float Ʃ=Math.Abs(Ƣ[ƨ]-ŭ);if(Ʃ<Ƨ
){Ʀ=ƨ;Ƨ=Ʃ;}}return Ʀ;}}class Z{public MyItemType È;public MyFixedPoint É;public Z(MyItemType ı,MyFixedPoint û){È=ı;É=û;}
public override string ToString()=>$"{È.SubtypeId} : {É}";}static string[]ƪ=new string[]{"|","/","-","\\","|","/","-","\\"};
static int ƫ=0;const int Ƭ=2;class W{List<ƭ>Ʈ=new List<ƭ>();StringBuilder Ư=new StringBuilder();double ư;public W(string ĸ,
string Ʊ=null){if(string.IsNullOrWhiteSpace(ĸ))throw new ArgumentException("A block-name search string is required.","name");Ʋ
Ƴ=new Ʋ();if(!string.IsNullOrWhiteSpace(Ʊ)){MyIni ƴ=new MyIni();MyIniParseResult ă;if(!ƴ.TryParse(Ʊ,out ă)){string Ď=
"Invalid common LCD configuration: "+ă.ToString();Ƶ(Ď);throw new ArgumentException(Ď,"customData");}string ƶ;if(!Ʒ(ƴ,Ƴ,out ƶ)){Ƶ(
"Invalid common LCD configuration: "+ƶ);throw new ArgumentException(ƶ,"customData");}}List<IMyTerminalBlock>Ƹ=new List<IMyTerminalBlock>();F.GetBlocksOfType
(Ƹ,O=>O.CustomName.IndexOf(ĸ,StringComparison.OrdinalIgnoreCase)>=0);int ƹ=0;for(int Ÿ=0;Ÿ<Ƹ.Count;Ÿ++){IMyTerminalBlock
O=Ƹ[Ÿ];Ʋ ƻ=Ƴ.ƺ();string Ƽ=O.CustomData;if(!string.IsNullOrWhiteSpace(Ƽ)&&Ƽ.IndexOf("[LCD",StringComparison.
OrdinalIgnoreCase)>=0){MyIni ƽ=new MyIni();MyIniParseResult ă;if(!ƽ.TryParse(Ƽ,out ă)){Ƶ("Invalid CustomData on '"+O.CustomName+"': "+ă.
ToString());continue;}string ƶ;if(!Ʒ(ƽ,ƻ,out ƶ)){Ƶ("Invalid LCD configuration on '"+O.CustomName+"': "+ƶ);continue;}}
IMyTextSurfaceProvider ƾ=O as IMyTextSurfaceProvider;if(ƾ!=null){int ƿ=ƾ.SurfaceCount;if(ƿ<=0){Ƶ("Block '"+O.CustomName+
"' does not provide any text surfaces.");continue;}if(ƻ.ǀ.HasValue&&(ƻ.ǀ.Value<0||ƻ.ǀ.Value>=ƿ)){Ƶ("Invalid LCD surface index on '"+O.CustomName+"'.");continue
;}int ǁ=ƻ.ǀ.HasValue?ƻ.ǀ.Value:0;int ǂ=ƻ.ǀ.HasValue?ǁ+1:ƿ;for(int ǃ=ǁ;ǃ<ǂ;ǃ++){IMyTextSurface Ǆ=ƾ.GetSurface(ǃ);if(Ǆ==
null){Ƶ("Block '"+O.CustomName+"' returned a null text surface at index "+ǃ+".");continue;}Ʈ.Add(new ƭ(Ǆ,ƻ.ƺ(),ƹ++));}}else{
IMyTextSurface Ǆ=O as IMyTextSurface;if(Ǆ==null){Ƶ("Block '"+O.CustomName+"' does not provide a text surface.");continue;}if(ƻ.ǀ.
HasValue&&ƻ.ǀ.Value!=0){Ƶ("Invalid LCD surface index on '"+O.CustomName+"'.");continue;}Ʈ.Add(new ƭ(Ǆ,ƻ.ƺ(),ƹ++));}}if(Ʈ.Count==
0)Ƶ("No usable text surfaces matched '"+ĸ+"'.");}public void Ù(string ǅ,bool ǆ=false){if(ǆ){Ư.Clear();Ǉ();}Ư.Append(ǅ??
string.Empty);ǈ();}public void º(){Ư.Clear();ǈ();}public bool Û{get{for(int u=0;u<Ʈ.Count;u++){if(Ʈ[u].ǉ.Ǌ||Ʈ[u].ǉ.ǋ)return
true;}return false;}}public void Ý(double ǌ){if(double.IsNaN(ǌ)||double.IsInfinity(ǌ)||ǌ<0)throw new ArgumentException(
"Elapsed time must be a non-negative finite value.","elapsedSeconds");if(ǌ==0||Ʈ.Count==0)return;bool Ǎ=false;for(int u=0;u<Ʈ.Count;u++){if(Ʈ[u].ǉ.ǋ){Ǎ=true;break;}}if(Ǎ&&
ƪ!=null&&ƪ.Length>0){ư+=ǌ*Ƭ;int ǎ=(int)Math.Floor(ư);if(ǎ>0){ư-=ǎ;ƫ=(ƫ+ǎ%ƪ.Length)%ƪ.Length;}}for(int u=0;u<Ʈ.Count;u++){
if(Ʈ[u].ǉ.Ǌ)Ʈ[u].Ǐ+=ǌ*2.0;}ǈ();}void ǈ(){if(Ʈ.Count==0)return;string[]Ǒ=ǐ(Ư.ToString());List<ƭ>ǒ=new List<ƭ>();for(int u=0
;u<Ʈ.Count;u++){ƭ Ǔ=Ʈ[u];if(string.Equals(Ǔ.ǉ.ǔ,"split",StringComparison.OrdinalIgnoreCase)){ǒ.Add(Ǔ);}else{string[]ǖ=Ǔ.ǉ
.ǋ?Ǖ(Ǒ):Ǒ;Ǘ ǘ=new Ǘ();List<string>ǚ=Ǚ(ǖ,ǘ,Ǔ,int.MaxValue);Ǜ(Ǔ,ǚ,Ǔ.ǉ.Ǌ);}}ǒ.Sort(delegate(ƭ ǜ,ƭ ǝ){int ǟ=ǜ.ǉ.Ǟ.CompareTo(ǝ
.ǉ.Ǟ);return ǟ!=0?ǟ:ǜ.Ǡ.CompareTo(ǝ.Ǡ);});Ǘ ǡ=new Ǘ();for(int u=0;u<ǒ.Count;u++){ƭ Ǔ=ǒ[u];int Ǥ=Ǣ(Ǔ).ǣ;bool ǥ=u==ǒ.Count-
1;bool Ǧ=ǥ&&Ǔ.ǉ.Ǌ;int ǧ=Ǧ?int.MaxValue:Ǥ;bool Ǩ=Ǔ.ǉ.ǋ;if(Ǩ&&!Ǧ)ǧ--;List<string>ǚ=Ǚ(Ǒ,ǡ,Ǔ,ǧ);if(Ǩ)ǚ.Insert(0,ǩ());Ǜ(Ǔ,ǚ,Ǧ)
;}}void Ǜ(ƭ Ǔ,List<string>ǚ,bool Ǫ){ǫ Ǭ=Ǣ(Ǔ);bool ǭ=ǚ.Count>Ǭ.ǣ;if(!Ǫ)Ǔ.Ǐ=0;else if(ǭ)Ǔ.Ǐ%=ǚ.Count;int Ǯ=Ǫ&&ǭ?(int)Math.
Floor(Ǔ.Ǐ):0;List<string>ǯ=new List<string>();for(int u=0;u<Ǭ.ǣ;u++){int ǰ=Ǯ+u;if(Ǫ&&ǭ)ǰ%=ǚ.Count;if(ǰ<ǚ.Count)ǯ.Add(ǚ[ǰ]);}
if(Ǔ.ǉ.Ǳ==1){Ǔ.ǀ.ContentType=ContentType.TEXT_AND_IMAGE;Ǔ.ǀ.WriteText(string.Join("\n",ǯ.ToArray()),false);return;}Ǔ.ǀ.
ContentType=ContentType.SCRIPT;Vector2 ǲ=Ǔ.ǀ.TextureSize;float ǳ=Ǔ.ǀ.TextPadding/100f;float Ǵ=(ǲ.X-Ǔ.ǀ.SurfaceSize.X)/2f+Ǔ.ǀ.
SurfaceSize.X*ǳ;float ǵ=(ǲ.Y-Ǔ.ǀ.SurfaceSize.Y)/2f+Ǔ.ǀ.SurfaceSize.Y*ǳ;float Ƿ=Ǭ.Ƕ;float ǹ=Ǭ.Ǹ;using(var Ǻ=Ǔ.ǀ.DrawFrame()){for(int
u=0;u<ǯ.Count;u++){int Ǽ=u/Ǭ.ǻ;int ǽ=u%Ǭ.ǻ;MySprite Ǿ=MySprite.CreateText(ǯ[u],Ǔ.ǀ.Font,Color.White,Ǔ.ǀ.FontSize,
TextAlignment.LEFT);Ǿ.Position=new Vector2(Ǵ+Ǽ*Ƿ,ǵ+ǽ*ǹ);Ǻ.Add(Ǿ);}}}List<string>Ǚ(string[]Ǒ,Ǘ ǡ,ƭ Ǔ,int ǿ){List<string>Q=new List<
string>();ǫ Ǭ=Ǣ(Ǔ);float Ȁ=Ǭ.Ƕ;while(ǡ.ȁ<Ǒ.Length&&Q.Count<ǿ){string Ȃ=Ǒ[ǡ.ȁ];if(Ȃ.Length==0||ǡ.ȃ>=Ȃ.Length){Q.Add(string.
Empty);ǡ.ȁ++;ǡ.ȃ=0;continue;}int Ȅ;string Ȇ=ȅ(Ȃ,ǡ.ȃ,Ȁ,Ǔ.ǀ,out Ȅ);Q.Add(Ȇ);ǡ.ȃ+=Ȅ;if(ǡ.ȃ>=Ȃ.Length){ǡ.ȁ++;ǡ.ȃ=0;}}return Q;}
string ȅ(string ǅ,int ì,float ȇ,IMyTextSurface Ǆ,out int Ȅ){int ȉ=Ȉ(ǅ,ì,ȇ,Ǆ);if(ȉ<=0)ȉ=1;int Ȋ=ì+ȉ;if(Ȋ<ǅ.Length){int ȋ=-1;for
(int u=Ȋ-1;u>ì;u--){if(char.IsWhiteSpace(ǅ[u])){ȋ=u;break;}}if(ȋ>ì)Ȋ=ȋ;}string Q=ǅ.Substring(ì,Ȋ-ì).TrimEnd();int Ȍ=Ȋ;
while(Ȍ<ǅ.Length&&char.IsWhiteSpace(ǅ[Ȍ]))Ȍ++;Ȅ=Ȍ-ì;return Q;}int Ȉ(string ǅ,int ì,float ȇ,IMyTextSurface Ǆ){int ȍ=0;int Ȏ=ǅ.
Length-ì;while(ȍ<Ȏ){int ȏ=ȍ+(Ȏ-ȍ+1)/2;StringBuilder ĉ=new StringBuilder(ǅ.Substring(ì,ȏ));Vector2 Ȑ=Ǆ.MeasureStringInPixels(ĉ,
Ǆ.Font,Ǆ.FontSize);if(Ȑ.X<=ȇ)ȍ=ȏ;else Ȏ=ȏ-1;}return ȍ;}ǫ Ǣ(ƭ Ǔ){IMyTextSurface Ǆ=Ǔ.ǀ;float ǳ=Ǆ.TextPadding/100f;float ȑ=Ǆ
.SurfaceSize.X*(1f-2f*ǳ);float Ȓ=Ǆ.SurfaceSize.Y*(1f-2f*ǳ);float ȇ=Ǔ.ǉ.Ǳ==2?ȑ/2f:ȑ;Vector2 ȓ=Ǆ.MeasureStringInPixels(new
StringBuilder("Ag"),Ǆ.Font,Ǆ.FontSize);float ǹ=ȓ.Y;if(ȇ<=0||Ȓ<=0||ǹ<=0)throw new InvalidOperationException(
"The LCD surface has no usable text area.");int Ȕ=Math.Max(1,(int)Math.Floor(Ȓ/ǹ));return new ǫ(ȇ,ǹ,Ȕ,Ȕ*Ǔ.ǉ.Ǳ);}string[]ǐ(string ǅ)=>ǅ.Replace("\r\n","\n").
Replace('\r','\n').Split('\n');string[]Ǖ(string[]ǚ){string[]ȕ=new string[ǚ.Length+1];ȕ[0]=ǩ();Array.Copy(ǚ,0,ȕ,1,ǚ.Length);
return ȕ;}string ǩ(){if(ƪ==null||ƪ.Length==0)throw new InvalidOperationException("The LCD blink character sequence is empty.")
;int Ȗ=((ƫ%ƪ.Length)+ƪ.Length)%ƪ.Length;return ƪ[Ȗ];}void Ǉ(){for(int u=0;u<Ʈ.Count;u++)Ʈ[u].Ǐ=0;}static bool Ʒ(MyIni R,Ʋ
ƻ,out string Ď){Ď=null;string ē;if(R.ContainsKey("LCD","mode")){ē=R.Get("LCD","mode").ToString().Trim();if(!string.Equals
(ē,"mirror",StringComparison.OrdinalIgnoreCase)&&!string.Equals(ē,"split",StringComparison.OrdinalIgnoreCase)){Ď=
"mode must be 'mirror' or 'split'.";return false;}ƻ.ǔ=ē;}if(R.ContainsKey("LCD","columns")){int ȗ;ē=R.Get("LCD","columns").ToString().Trim();if(!int.
TryParse(ē,out ȗ)||(ȗ!=1&&ȗ!=2)){Ď="columns must be 1 or 2.";return false;}ƻ.Ǳ=ȗ;}if(R.ContainsKey("LCD","number")){int Ș;ē=R.
Get("LCD","number").ToString().Trim();if(!int.TryParse(ē,out Ș)){Ď="number must be an integer.";return false;}ƻ.Ǟ=Ș;}if(R.
ContainsKey("LCD","surface")){int Ǆ;ē=R.Get("LCD","surface").ToString().Trim();if(!int.TryParse(ē,out Ǆ)||Ǆ<0){Ď=
"surface must be a non-negative zero-based index.";return false;}ƻ.ǀ=Ǆ;}if(R.ContainsKey("LCD","scrolling")){bool Ǫ;ē=R.Get("LCD","scrolling").ToString().Trim();if(!bool.
TryParse(ē,out Ǫ)){Ď="scrolling must be true or false.";return false;}ƻ.Ǌ=Ǫ;}if(R.ContainsKey("LCD","blink")){bool I;ē=R.Get(
"LCD","blink").ToString().Trim();if(!bool.TryParse(ē,out I)){Ď="blink must be true or false.";return false;}ƻ.ǋ=I;}return
true;}static void Ƶ(string ș){if(P!=null)P.S(ș);else if(E!=null)E(ș);else throw new InvalidOperationException(ș);}sealed
class Ʋ{public string ǔ="mirror";public int Ǳ=1,Ǟ=1;public int?ǀ;public bool Ǌ,ǋ;public Ʋ ƺ()=>new Ʋ{ǔ=ǔ,Ǳ=Ǳ,Ǟ=Ǟ,ǀ=ǀ,Ǌ=Ǌ,ǋ=ǋ}
;}sealed class ƭ{public IMyTextSurface ǀ;public Ʋ ǉ;public readonly int Ǡ;public double Ǐ;public ƭ(IMyTextSurface Ǆ,Ʋ ƻ,
int ƹ){ǀ=Ǆ;ǉ=ƻ;Ǡ=ƹ;}}sealed class Ǘ{public int ȁ,ȃ;}sealed class ǫ{public readonly float Ƕ,Ǹ;public readonly int ǻ,ǣ;public
ǫ(float ȇ,float ǹ,int Ȕ,int Ǥ){Ƕ=ȇ;Ǹ=ǹ;ǻ=Ȕ;ǣ=Ǥ;}}}class Ī{List<Ț>ț=new List<Ț>();float Ȝ;public float ł{get{return Ȝ;}set
{Ȝ=value;for(int u=0;u<this.ț.Count;u++){this.ț[u].ł=value;for(int ȝ=0;ȝ<this.ț[u].Ȟ.Count;ȝ++){this.ț[u].Ȟ[ȝ].ł=value;}}
}}public float Ū{get{float ȟ=0;foreach(Ț ł in this.ț)ȟ+=ł.Ū;return ȟ;}}public float Ł=0,Ƥ=0;String ĸ;bool Ƞ=true;static
bool ȡ=false;Ī(String ĸ,float Ȣ=-1,float ȣ=-1,bool Ȥ=false){this.ĸ=ĸ;IMyPistonBase ȥ=(IMyPistonBase)F.GetBlockWithName(ĸ);
List<IMyTerminalBlock>Ȧ;if(ȥ==null){Ȧ=Ś(ĸ);if((Ȧ==null)||(Ȧ.Count==0)){if(!Ȥ){throw new System.InvalidOperationException("'"
+ĸ+"' not found");}else{return;}}foreach(IMyTerminalBlock ȧ in Ȧ){if(!(ȧ is IMyPistonBase))throw new System.
InvalidOperationException("'"+ȧ.CustomName+"' is not a piston");}}else{if(ȥ is IMyPistonBase)Ȧ=new List<IMyTerminalBlock>();else throw new System
.InvalidOperationException("'"+ĸ+"' is not a piston");Ȧ.Add(ȥ);}if(ȣ<0)ȣ=(Ȧ[0]as IMyPistonBase).HighestPosition*Ȧ.Count;
if(Ȣ<0)Ȣ=(Ȧ[0]as IMyPistonBase).LowestPosition;this.Ł=ȣ;this.Ƥ=Ȣ;foreach(IMyTerminalBlock ȧ in Ȧ){float Ȩ=ȣ;if(ȣ>(ȧ as
IMyPistonBase).HighestPosition){Ȩ=(ȧ as IMyPistonBase).HighestPosition;ȣ-=(ȧ as IMyPistonBase).HighestPosition;}MyIni R=Ň(ȧ);bool ȩ=R
!=null&&R.Get("Piston","reverse").ToBoolean(false);Ț Ȫ=new Ț(ȧ as IMyPistonBase,Ȣ,Ȩ,ȩ,R);string ȫ=R==null?"":R.Get(
"Piston","parallel").ToString().Trim();if(!string.IsNullOrEmpty(ȫ)){if(Ī.ȡ)P.Þ("parallel '"+ȫ+"'");IMyPistonBase Ȭ=(
IMyPistonBase)F.GetBlockWithName(ȫ);List<IMyTerminalBlock>ȭ;if(Ȭ==null){ȭ=Ś(ȫ);}else{ȭ=new List<IMyTerminalBlock>();ȭ.Add(Ȭ);}if(ȭ==
null)P.S(ȫ+" not found");else foreach(IMyTerminalBlock Ȯ in ȭ){MyIni ȯ=Ň(Ȯ);bool Ȱ=ȯ!=null&&ȯ.Get("Piston","reverse").
ToBoolean(false);Ȫ.Ȟ.Add(new Ț(Ȯ as IMyPistonBase,Ȣ,Ȩ,Ȱ,ȯ));}}if(Ȫ.ł!=0)this.ł=Ȫ.ł;this.Ƥ+=Ȫ.Ȣ-Ȣ;this.Ł+=Ȫ.ȣ-Ȩ;this.ț.Add(Ȫ);}if(
Ī.ȡ){P.Þ("'"+this.ĸ+"' x='"+this.Ū+"'");P.Þ("limit "+this.Ƥ+"->"+this.Ł);}}public static Ī ŵ(string ĸ,float Ȣ=-1,float ȣ=
-1){Ī ȱ=new Ī(ĸ,Ȣ,ȣ,Ȥ:true);return ȱ.ț.Count==0?null:ȱ;}public void Ş(){if(this.ł<0)this.ł=-this.ł;this.Ņ(this.ł);}public
void ń(){if(this.ł>0)this.ł=-this.ł;this.Ņ(this.ł);}void Ņ(float ł){float Ȳ=ł;int ì=0;int ğ=1;bool Ť=true,ȳ=true;if(ł<0){ì=
this.ț.Count-1;ğ=-1;ȳ=false;}for(int u=ì;((u<this.ț.Count)&&(u>=0));u+=ğ){if(ȳ){if((Ť||!this.Ƞ)&&(this.ț[u].Ū<this.ț[u].ȣ)){
Ť=false;Ȳ=ł;}else Ȳ=0;}else{if((Ť||!this.Ƞ)&&(this.ț[u].Ū>this.ț[u].Ȣ)){Ť=false;Ȳ=ł;}else Ȳ=0;}this.ț[u].Ņ(Ȳ);for(int ȴ=0
;ȴ<this.ț[u].Ȟ.Count;ȴ++)this.ț[u].Ȟ[ȴ].Ņ(Ȳ);}if(Ī.ȡ)P.Þ("Piston "+this.ĸ+" on at V "+ł);}public void ş(){for(int u=0;u<
this.ț.Count;u++){this.ț[u].ş();for(int ȴ=0;ȴ<this.ț[u].Ȟ.Count;ȴ++)this.ț[u].Ȟ[ȴ].ş();}if(Ī.ȡ)P.Þ("Piston "+this.ĸ+" off");
}public bool ŝ(float Ū){if(Ī.ȡ)P.Þ("go at "+Ū+" position");bool Ť=true;for(int u=0;u<this.ț.Count;u++){float ȵ=0;if((Ū<=
this.ț[u].ȣ)&&(Ū>=0)){ȵ=Ū;}else{if(Ū<0)ȵ=0;else ȵ=this.ț[u].ȣ;}Ū-=this.ț[u].ȣ;Ť=Ť&&this.ț[u].ŝ(ȵ);for(int ȴ=0;ȴ<this.ț[u].Ȟ.
Count;ȴ++){bool ȶ=this.ț[u].Ȟ[ȴ].ŝ(ȵ);Ť=Ť&&ȶ;}}return Ť;}}class Ț{IMyPistonBase ț;bool ȩ=false;public float Ū{get{float ȥ=((
float)Math.Round(this.ț.CurrentPosition*10)/10);if(this.ȩ)ȥ=this.ȣ-ȥ;return ȥ;}}public float ł=0;public List<Ț>Ȟ=new List<Ț>(
);public readonly float ȣ,Ȣ;public Ț(IMyPistonBase Ȫ,float Ȣ=-1,float ȣ=-1,bool ȩ=false,MyIni R=null){this.ț=Ȫ;this.ȩ=ȩ;
float ȷ=Ȣ;float ȸ=ȣ;float ȹ=Ȣ;float Ⱥ=ȣ;bool Ȼ=false;bool ȼ=false;if(R!=null&&R.ContainsKey("Piston","min")){string ē=R.Get(
"Piston","min").ToString().Trim();ȹ=R.Get("Piston","min").ToSingle(float.NaN);if(!float.IsNaN(ȹ)&&!float.IsInfinity(ȹ)){Ȼ=true;}
else{P.S("Invalid Piston min on '"+Ȫ.CustomName+"': "+ē);ȹ=ȷ;}}if(R!=null&&R.ContainsKey("Piston","max")){string ē=R.Get(
"Piston","max").ToString().Trim();Ⱥ=R.Get("Piston","max").ToSingle(float.NaN);if(!float.IsNaN(Ⱥ)&&!float.IsInfinity(Ⱥ)){ȼ=true;}
else{P.S("Invalid Piston max on '"+Ȫ.CustomName+"': "+ē);Ⱥ=ȸ;}}if(Ȼ&&(ȹ<Ȫ.LowestPosition||ȹ>Ȫ.HighestPosition)){P.S(
"Piston min is outside the physical limits on '"+Ȫ.CustomName+"'.");ȹ=ȷ;Ȼ=false;}if(ȼ&&Ⱥ<Ȫ.LowestPosition){P.S("Piston max is below the physical minimum on '"+Ȫ.
CustomName+"'.");Ⱥ=ȸ;ȼ=false;}if(ȼ&&Ⱥ>Ȫ.HighestPosition){P.S("Piston max exceeds the physical limit on '"+Ȫ.CustomName+
"' and will be clamped.");}if((Ȼ||ȼ)&&ȹ>Ⱥ){P.S("Piston min is greater than max on '"+Ȫ.CustomName+"'; using inherited limits.");ȹ=ȷ;Ⱥ=ȸ;}Ȣ=ȹ;ȣ=Ⱥ
;if(ȣ<0)ȣ=Ȫ.HighestPosition;if(Ȣ<0)Ȣ=Ȫ.LowestPosition;if(ȣ>Ȫ.HighestPosition)ȣ=Ȫ.HighestPosition;this.ț.MaxLimit=ȣ;this.ț
.MinLimit=Ȣ;this.Ȣ=Ȣ;this.ȣ=ȣ;if(this.ȩ)this.ł=-Ȫ.Velocity;else ł=Ȫ.Velocity;}public void Ņ(float ł){this.ț.Enabled=true;
if(this.ȩ)this.ț.Velocity=-ł;else this.ț.Velocity=ł;this.ł=ł;}public void ş()=>this.ț.Enabled=false;public bool ŝ(float Ū)
{if(Ū<this.Ȣ)Ū=this.Ȣ;if(Ū>this.ȣ)Ū=this.ȣ;if(Ū==this.Ū)this.ț.Enabled=false;else{if(this.ȩ)Ū=this.ȣ-Ū;this.ț.Enabled=
true;this.ț.MoveToPosition(Ū,Math.Abs(this.ł));}return(Ū==this.Ū);}}class Į{String ĸ;List<Ƚ>ț=new List<Ƚ>();public int ņ=>
this.ț[this.Ⱦ].ņ;float Ȝ;float ł{get{return Ȝ;}set{Ȝ=value;for(int u=0;u<this.ț.Count;u++)this.ț[u].ł=value;}}static bool ȿ=
false;int Ⱦ=0;Į(String ĸ,int Ȣ=-361,int ȣ=361,bool Ȥ=false){this.ĸ=ĸ;IMyMotorStator ȥ=(IMyMotorStator)F.GetBlockWithName(ĸ);
if(ȥ==null){List<IMyTerminalBlock>ɀ=Ś(ĸ);if(ɀ==null){if(!Ȥ){throw new System.InvalidOperationException("'"+ĸ+"' not found"
);}else{return;}}for(int u=0;u<ɀ.Count;u++){IMyMotorStator Ɂ=ɀ[u]as IMyMotorStator;MyIni R=Ň(Ɂ);if(R!=null&&R.Get("Rotor"
,"main").ToBoolean(false))this.Ⱦ=u;this.ț.Add(new Ƚ(Ɂ,Ȣ,ȣ,R));}this.ł=this.ț[this.Ⱦ].ł;}else{this.ț.Add(new Ƚ(ȥ,Ȣ,ȣ,Ň(ȥ))
);this.ł=this.ț[0].ł;}if(Į.ȿ){P.Þ("'"+this.ĸ+"' a='"+this.ņ+"'");P.Þ(Ȣ+" -> "+ȣ);}}public static Į ŵ(String ĸ,int Ȣ=-361,
int ȣ=361){Į ɂ=new Į(ĸ,Ȣ,ȣ,Ȥ:true);return ɂ.ț.Count==0?null:ɂ;}public void Ņ(float ł){this.ł=ł;for(int u=0;u<this.ț.Count;u
++){this.ț[u].Ņ(ł);}if(Į.ȿ)P.Þ(this.ĸ+" at V="+ł+"RPM");}public void ş(){for(int u=0;u<this.ț.Count;u++){this.ț[u].ş();}if
(Į.ȿ)P.Þ("'"+this.ĸ+"' off");}}class Ƚ{IMyMotorStator ț;bool ȩ=false;public int ņ{get{int ņ=0;if(this.ȩ)ņ=360-this.Ƀ;else
ņ=this.Ƀ;ņ%=360;return ņ;}}int Ƀ{get{int ņ=(int)Math.Round(this.ț.Angle*180/Math.PI);ņ+=this.Ʉ;while(ņ<0)ņ+=360;while(ņ>=
360){ņ-=360;}return ņ;}}public float ł=0;readonly float ȣ,Ȣ;int Ʉ=0;bool Ʌ=>this.ț.RotorLock;public bool Ɇ=false;public Ƚ(
IMyMotorStator Ɂ,float Ȣ=-361,float ȣ=361,MyIni R=null){this.ț=Ɂ;this.ȩ=R!=null&&R.Get("Rotor","reverse").ToBoolean(false);if(R!=null)
{string ɇ=R.Get("Rotor","shift").ToString().Trim();this.Ɇ=R.Get("Rotor","LockRotorAfterMovement").ToBoolean(false);if(!
string.IsNullOrEmpty(ɇ)&&!int.TryParse(ɇ,out this.Ʉ)){P.S("Invalid Rotor shift on '"+Ɂ.CustomName+"': "+ɇ);}}if(this.ȩ){this.ț
.UpperLimitDeg=-Ȣ;this.ț.LowerLimitDeg=-ȣ;this.Ȣ=-ȣ;this.ȣ=-Ȣ;}else{this.ț.UpperLimitDeg=ȣ;this.ț.LowerLimitDeg=Ȣ;this.Ȣ=
Ȣ;this.ȣ=ȣ;}if(this.ȩ)ł=-Ɂ.TargetVelocityRPM;else ł=Ɂ.TargetVelocityRPM;}public void Ņ(float ł){this.ț.Enabled=true;if(
this.Ʌ)this.ț.RotorLock=false;if(this.ȩ)this.ț.TargetVelocityRPM=-ł;else this.ț.TargetVelocityRPM=ł;this.ł=ł;}public void ş(
){this.ț.Enabled=false;if(this.Ɇ)this.ț.RotorLock=true;}}static MyIni Ň(IMyTerminalBlock O){MyIni R=new MyIni();
MyIniParseResult ă;if(!R.TryParse(O.CustomData,out ă)){P.S("Invalid CustomData on '"+O.CustomName+"': "+ă.ToString());return null;}
return R;}static List<IMyTerminalBlock>Ś(string ĸ){IMyBlockGroup Ɉ=F.GetBlockGroupWithName(ĸ);if(Ɉ==null){P.S("group '"+ĸ+
"' not found!");return null;}List<IMyTerminalBlock>Ƹ=new List<IMyTerminalBlock>();Ɉ.GetBlocks(Ƹ);return Ƹ;}static List<
IMyTerminalBlock>Ŷ(long ċ){List<IMyTerminalBlock>Ƹ=new List<IMyTerminalBlock>();if(ċ!=0)F.GetBlocksOfType(Ƹ,O=>O.CubeGrid.EntityId==ċ);
return Ƹ;}Dictionary<MyItemType,Z>ɉ=new Dictionary<MyItemType,Z>();void À(){c.Clear();ɉ.Clear();List<IMyTerminalBlock>Ƹ=new
List<IMyTerminalBlock>();F.GetBlocks(Ƹ);List<MyInventoryItem>Ɋ=new List<MyInventoryItem>();foreach(var O in Ƹ){int ɋ=O.
InventoryCount;if(ɋ<=0)continue;for(int u=0;u<ɋ;u++){var Ɍ=O.GetInventory(u);if(Ɍ==null)continue;Ɋ.Clear();Ɍ.GetItems(Ɋ);foreach(var ɍ
in Ɋ){if(ɍ.Type.TypeId!="MyObjectBuilder_Component")continue;Z þ=null;if(ɉ.TryGetValue(ɍ.Type,out þ)){þ.É+=ɍ.Amount;}else{
var Ɏ=new Z(ɍ.Type,ɍ.Amount);ɉ.Add(ɍ.Type,Ɏ);c.Add(Ɏ);}}}}}class G{List<J>ș=new List<J>();List<ɏ>ɐ=new List<ɏ>();static
public bool H=false,I=false;static bool ɑ=true,ɒ=false;string[]ɓ=new string[]{"|","/","-","\\","|","/","-","\\"};int ɔ=0;
public G(IEnumerable<IMyTerminalBlock>Ƹ=null){if(Ƹ==null)return;foreach(IMyTerminalBlock O in Ƹ){if(O==null)continue;MyIni R=ɕ
(O);IMyTextSurfaceProvider ƾ=O as IMyTextSurfaceProvider;if(ƾ!=null){int ƿ=ƾ.SurfaceCount;bool ɗ=ƿ>1&&ɖ(R,ƿ,O.CustomName)
;for(int ǃ=0;ǃ<ƿ;ǃ++){string ä="Log."+ǃ;string ə=ɘ(R,ä);bool ɚ=ƿ<=1||(ɗ?!string.IsNullOrEmpty(ə):ǃ==0);if(string.
IsNullOrEmpty(ə)&&(ƿ<=1||(!ɗ&&ǃ==0))){ə=ɘ(R,"Log");}this.ɐ.Add(new ɏ(ƾ.GetSurface(ǃ),ə,ɚ));}}else{IMyTextSurface Ǆ=O as
IMyTextSurface;if(Ǆ!=null){string ə=ɘ(R,"Log.0");if(string.IsNullOrEmpty(ə))ə=ɘ(R,"Log");this.ɐ.Add(new ɏ(Ǆ,ə,true));}else{this.S(
"Block '"+O.CustomName+"' does not provide a text surface.");}}}}public void Þ(){string ɛ="";if(G.I){ɛ=ɓ[ɔ]+"\n";ɔ=(ɔ+1)%ɓ.Length
;}string ɝ=ɛ+ɜ(null);foreach(ɏ Ǔ in this.ɐ)Ǔ.ǀ.WriteText(Ǔ.ɞ?ɛ+ɜ(Ǔ.s):"");if(G.H)E(ɝ);}public void Þ(String ǅ,String Ǔ=
"Debug"){int u;if(G.ɑ||(Ǔ=="Error")){u=this.ș.FindIndex(Ū=>Ū.ĸ==Ǔ);if(u>-1)this.ș[u].ɟ(ǅ);else this.ș.Add(new J(Ǔ,ǅ));}}public
void S(String ǅ)=>this.Þ(ǅ,"Error");MyIni ɕ(IMyTerminalBlock O){string Ʊ=O.CustomData;if(string.IsNullOrWhiteSpace(Ʊ)||Ʊ.
IndexOf("[Log",StringComparison.OrdinalIgnoreCase)<0){return null;}MyIni R=new MyIni();MyIniParseResult ă;if(!R.TryParse(Ʊ,out
ă)){this.S("Invalid CustomData on '"+O.CustomName+"': "+ă.ToString());return null;}return R;}bool ɖ(MyIni R,int ƿ,string
ɠ){if(R==null)return false;List<string>ɡ=new List<string>();R.GetSections(ɡ);bool ɢ=false;foreach(string ä in ɡ){if(!ä.
StartsWith("Log.",StringComparison.OrdinalIgnoreCase))continue;ɢ=true;int ǃ;string ɣ=ä.Substring("Log.".Length);if(!int.TryParse(ɣ
,out ǃ)||ǃ<0||ǃ>=ƿ){this.S("Invalid log surface section ["+ä+"] on '"+ɠ+"'.");}}return ɢ;}string ɘ(MyIni R,string ä){if(R
==null)return null;string ə=R.Get(ä,"display").ToString().Trim();return string.IsNullOrEmpty(ə)?null:ə;}string ɜ(string ə)
{StringBuilder ǅ=new StringBuilder();foreach(J Z in this.ș){if(ə==null||string.Equals(Z.ĸ,ə,StringComparison.
OrdinalIgnoreCase)){ǅ.Append(G.ɒ?Z.ɤ():Z.ToString()).Append("\n");}}return ǅ.ToString();}class ɏ{public IMyTextSurface ǀ;public string s;
public bool ɞ;public ɏ(IMyTextSurface Ǆ,string ĸ,bool ɚ){this.ǀ=Ǆ;this.s=ĸ;this.ɞ=ɚ;}}}class J{public String ĸ;List<String>ș=
new List<string>();static int ɥ=10;bool ɦ=true;public J(string ĸ,String ș){this.ĸ=ĸ;this.ș.Add(ș);}public void ɟ(String ș){
if((this.ș.Count>=J.K)&&this.ɦ)this.ș.RemoveAt(0);this.ș.Add(ș);}public override String ToString(){List<string>Z;if(this.ș
.Count>J.K)Z=this.ș.GetRange(this.ș.Count-J.K,J.K);else Z=this.ș;return this.ĸ+":\n"+String.Join("\n",Z.ToArray())+"\n";}
public string ɤ()=>this.ĸ+":\n"+String.Join("\n",this.ș.ToArray())+"\n";public static int K{get{return ɥ;}set{ɥ=Math.Max(1,
value);}}}
}
static class õ{static string[]ɧ=new string[]{"BulletproofGlass","Computer","Construction","Detector","Display",
"EngineerPlushie","EngineerPlushieSE2","Explosives","Girder","GravityGenerator","InteriorPlate","LargeTube","Medical","MetalGrid","Motor"
,"PowerCell","PrototechCapacitor","PrototechCircuitry","PrototechCoolingUnit","PrototechFrame","PrototechMachinery",
"PrototechPanel","PrototechPropulsionUnit","RadioCommunication","Reactor","SabiroidPlushie","SmallTube","SolarCell","SteelPlate",
"Superconductor","Thrust","ZoneChip"};const string ɨ="00MyObjectBuilder_AirVent/(null):B5.CK.OA.cU;0OAirVentFan:B5.CK.OA.cU;0YFull:B5.CU.OA.c[45];0Wull:B5.CU.OA.c[45];0OSmallAirVent:B5.CA.O2.c3;10Fan:B5.CA.O2.c3;13Full:B5.CF.O2.c5;11ull:B5.CF.O2.c5;0JtightHangarDoor/(null):B2.C[40].OG.a[40].c[350];0ZAirtightHangarDoorWarfare2A:B2.C[40].OG.a[40].c[350];1PB:B2.C[40].OG.a[40].c[350];1PC:B2.C[40].OG.a[40].c[350];0OSlideDoor/LargeBlockSlideDoor:AF.B2.C[40].E1.O4.a4.cK;0Hssembler/BasicAssembler:B[80].C[40].E4.OA.c[80];0QFoodProcessor:AA.BK.C[40].E2.O4.cU;0QLargeAssembler:B[160].C[80].EA.NA.OK.c[140];14Industrial:B[160].C[80].EA.NA.OK.c[140];0VPrototechAssembler:B[200].C[130].EA.N[80].S2.T1.UK.V[240];0GBasicMissionBlock/LargeBasicMission:BK.CU.DK.KK.O4.cK;0YSmallBasicMission:BA.C5.D4.K2.O2.c2;0ItteryBlock/LargeBlockBatteryBlock:BP.CU.P[80].c[80];1FWarfare2:BP.CU.P[80].c[80];1AReskin:BF.CK.P[40].c[40];1GOffset:BF.CK.P[40].c[40];13PrototechBattery:BP.CU.NG.QK.R3.T1.V[60];0TSmallBlockBatteryBlock:B2.C5.PK.cP;1FWarfare2:B2.C5.PK.cP;1AReskin:B2.C5.PK.cP;13PrototechBattery:B2.C5.N4.Q6.R1.T1.V6;13SmallBatteryBlock:B2.C2.P2.c4;0Heacon/LargeBlockBeacon:BA.CU.LK.X[40].c[80];13Reskin:BA.CU.LK.X[40].c[80];0NSmallBlockBeacon:B1.C1.X4.a1.c2;13Reskin:B1.C1.X4.a1.c2;0HroadcastController/LargeBlockBroadcastController:BA.CU.E4.KA.X5;10SmallBlockBroadcastController:B2.C3.E1.K2.X1;0HuttonPanel/ButtonPanelLarge:BK.CK.KA;13Small:B1.C2.K2;0SLargeBlockAccessPanel3:B3.C8.K3;12ConsoleModuleButtons:BA.C[50].E6.K[50];12InsetButtonPanel:BK.CK.EA.KK;12ModularBridgeButtonPanel:AU.B5.C5.I6.cA;0YuttonPanelPedestal:B5.CA.K5;0XSciFiButtonPanel:BK.CK.E5.KA;18Terminal:B4.CA.E4.K5;0SSmallBlockConsoleModuleButtons:B2.C6.K6;0YuttonPanelPedestal:B5.CA.K5;0SVerticalButtonPanelLarge:B5.CA.K5;1BSmall:B5.CA.K5;0GCameraBlock/LargeCameraBlock:B3.c2;13TopMounted:B3.c2;0SSmallCameraBlock:B3.c2;13TopMounted:B3.c2;0IrgoContainer/LargeBlockBulkContainerA:BA.C[160].E2.K[720].N[50].O[40].a[120];1IB:BA.C[160].E2.K[720].N[50].O[40].a[120];1IC:BA.C[160].E2.K[720].N[50].O[40].a[120];15CargoTerminal:B2.C[40].E1.K[40].N4.O4.aK;1IHalf:B2.CU.E1.KU.N2.O4.aA;15InsetBookshelf:CU.KU;15LabCabinet:A2.CU.E1.KK.O4.a8;19ornerDesk:CU.D4.KU;17rgeContainer:B8.C[80].E1.K[360].NO.OK.a[60];1AIndustrialContainer:B8.C[80].E1.K[360].NO.OK.a[60];16ockerRoom:AA.CU.E4.KU;1FCorner:AA.CU.E4.KP;1Bs:B2.CK.E3.KK;15SmallContainer:B2.C[40].E1.K[40].N4.O4.aK;15WeaponRack:CK.KU;0VSmallBlockLargeContainer:B6.CP.E1.K[75].O8;15MediumContainer:B4.CA.E1.KU.O4;16odularContainer:B5.CK.E1.K[50].O6;15SmallContainer:B1.C1.E1.K3.O1;15WeaponRack:C3.K3;0Hockpit/BuggyCockpit:BK.CP.E4.KU.O2;0OCockpitOpen:B[100].CK.E4.KK.O2;0ODBSmallBlockFighterCockpit:A[40].BK.CK.E4.KF.NA.O1.cK;0OFighterCockpitType2:A[40].BK.CK.E4.KA.N5.O1.cK;0OLargeBlockBathroom:C[40].KU.L2.O4.a8;16Open:CU.KU.L2.O4.a8;0YCaptainChair:BK.CK.E1.KK.O1;15Desk:B6.C[50].E4.K[50];0ZlosedSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0Zockpit:B[100].CK.EA.KK.O2;15Industrial:A[80].B[60].CU.EA.NF.O2.aA.cK;15Seat:A[60].B[100].CK.E8.O1.cU;10nsoleModuleInvertedCorner:C[80].K[80];1BScreens:BA.C[50].EC.K[50];10uch:CU.KU;13Corner:CZ.KZ;0YDesk:CU.KU;12Corner:CK.KK;18Inv:C[60].K[60];0YInsetPlantCouch:AK.CU.KU.aA;0YJumpSeat:CK.KK;16L:CK.KK;16R:CK.KK;0YLabDeskSeat:B6.CU.E4.KU;0YModularBridgeCockpit:AU.B[100].CF.E4.KU.O1.cF;0YOpenSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BK.CU.E6.KU.O2;1IB:BK.CU.E2.KU.O2;0YToilet:CF.KA.L1.O2.a2;0OOpenCockpitLarge:B[100].CU.E6.KU.O2;0ZSmall:BF.CK.E2.KK.O1;0OPassengerBench:CK.KK;0XSeatLarge:CK.KK;11Small:CK.KK;16New:CK.KK;16Offset:CK.KK;0ORoverCockpit:BK.CP.E4.KU.O2;0OSmallBlockCapCockpit:AA.BF.CA.E4.O1.cK;0ZlosedSlopedCockpit:AU.BK.CU.E6.O2.cU;0Zockpit:AU.BF.CA.E5.O1.cA;15Industrial:A[60].BK.CK.E6.NA.O2.aA.cA;0YFlushCockpit:A[40].BK.CK.E5.O2.cK;0YJumpSeat:CK.KK;0YOpenSlopedCockpit:AU.BK.CU.E6.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BF.CK.E4.KK.O1;1IB:BF.CK.E2.KK.O1;0PpeederCockpit:BK.CP.E4.KU.O2;12Compact:BK.CP.E4.KU.O2;0Illector/Collector:BA.C[50].E4.O8.aC.c[45];0ZFlat:B5.CF.E2.O5.a5.cF;0ZSmall:B8.CZ.E2.O8.aC.cZ;0IntractBlock/ContractBlock:BA.CK.E4.O6.cU;0Jveyor/ConveyorTubeDuctSmallT:C2.K2.O1.c2;15T:CO.KG.O6.aE.cM;11SmallT:C2.K2.O1;11T:CO.KG.O6.aE;0PLargeBlockConveyor:CU.KK.O6.aK;17PipeIntersection:CK.KI.O6.aG;1BJunction:CU.KK.O6.aK;1BT:CO.KG.O6.aE;0ZStructural_PlatformConveyor:C[60].OA.aK.c[500];0PSmallBlockConveyor:C4.K4.O1;17Converter:C8.K6.O2.a6;0UShipConveyorHub:CK.KF.O2.aF;0OConnector/ConveyorFrameMedium:CC.K5.O2.a5;16Tube:CK.KE.O6.aC;1A3X:C[60].K[42].OI.a[36];1ACurved:CK.KE.O6.aC;1GMedium:CK.K7.O6.aA;1ADuct:CK.KE.O6.aC.cP;1E3X:C[60].K[42].OI.a[36].c[75];1ECurved:CK.KE.O6.aC.cP;1ESmall:C1.K1.O1.c2;1J3X:C3.K3.O3.c6;1JCurved:C1.K1.O1.c2;1AMedium:CK.KA.O6.aA;1ASmall:C1.K1.O1;1F3X:C3.K3.O3;1FCurved:C1.K1.O1;0YLargeBlockConveyorPipeCorner:CK.KE.O6.aC;1KEnd:CK.KE.O6.aC;1N3X:C[60].K[42].OI.a[36];1KFlange:CK.KE.O6.aC;1Q3X:C[60].K[42].OI.a[36];1KSeamless:CK.KE.O6.aC;1S3X:C[60].K[42].OI.a[36];0OSorter/LargeBlockConveyorSorter:BK.C[120].K[50].O2.a[50];1JIndustrial:BK.C[120].K[50].O2.a[50];0VMediumBlockConveyorSorter:B5.CC.K5.O2.a5;0VSmallBlockConveyorSorter:B5.CC.K5.O2.a5;0HryoChamber/LargeBlockBed:AA.CU.KU.a8;15Free:CU.KK.a8;12CryoChamber:AA.BU.CK.E8.K[40].M3.O8;16LabVat:AK.BU.CA.KU.M3.O8;16Room:AA.BU.CK.E8.K[40].M3.O8;12HalfBed:CG.E3.KE.a6;19Offset:CG.E3.KE.a6;12InsetBed:CU.K[60].a8;0SSmallBlockBunkBed:CF.KK.a5;12CryoChamber:A5.BF.CA.E4.KK.M3.O4;0HubeBlock/AirDuct1:CU.KK.L4.cA;0X2:CU.KK.L4.cA;0XCorner:CU.KK.L4.cA;0XGrate:CA.KA;0XRamp:CU.KK.L4.cA;0XT:CU.KF.L4.c8;0XX:CU.KA.L4.c5;0RngledInteriorWallA:CA.KP;18B:CA.KP;0RrmorCenter:c[140];0Worner:c[120];0VInvCorner:c[135];0VSide:c[130];0QBarredWindow:C3.I1;12Crossed:C4.I2;19Face:C4.I2;1DInv:C4.I2;19Side:C4.I2;1Alope:C6.I3;12Face:C3.I1;16Inv:C3.I1;12Side:C3.I1;16Inv:C3.I1;13lope:C4.I2;0RridgeWindow1x1Face:AI.I8.K4.c2;19Inverted:AC.I5.KC.c6;15Slope:AP.I8.KA.c5;0QCatwalk:CG.I4.aK;0XCorner:CO.I4.aW;0XHalf:CA.I2.aA;11CenterRailing:CE.I2.aG;11OuterRailing:CE.I2.aG;11Railing:CI.I2.aM;0XRailingEnd:CS.I4.a[38];14HalfLeft:CS.I4.a[36];18Right:CS.I4.a[36];0XStraight:CO.I4.aW;0XTriangular:CA.I2.aA;17Railing:CI.I2.aI;0XWall:CK.I4.aQ;0RontinuousRailing2x1Left:CA.K7;1ETip:CA.K7;1ARight:CA.K7;1FTip:CA.K7;17Center:C8.K6;18orner:CG.KC;17Diagonal:CC.K9;18ouble:CG.KC;17Gate:C8.K4;17HalfLeft:C8.K4;1BRight:C8.K4;17Round:CE.KA;17Straight:C8.K6;0Srridor:CU.K[100];0YCorner:CU.K[100];0YDoubleWindow:AC.CP.K[65];0YNarrow:CU.K[100];0YRound:CU.K[100];13Corner:CU.K[100];13T:CP.K[70];14ransition:CU.K[100];13X:CK.K[40];0YT:CP.K[70];0YWindow:A6.CU.K[80];14Roof:A6.CU.K[80];0YX:CK.K[40];0QDeadAstronaut:cD.dD;0UBody01:A1.E1.X1;0Z2:A1.E1.X1;0Z3:A1.E1.X1;0Z4:A1.E1.X1;0Z5:A1.E1.X1;0Z6:A1.E1.X1;0QEmbrasure:CK.NA.cU;0RngineerPlushie:F1;15SE2:G1;0RxtendedWindow:AP.IA;14Corner:AA.I4;1AInverted:A[50].IF;1IRailing:A[50].IF;14Diagonal:AZ.IC;1CRailing:AZ.IC;15ome:AP.IA;14End:AP.IA;14Railing:AP.IA;0QFireCover:CA.c4;0ZCorner:CK.c8;0Rreight1:C8.K6;0YSmall:C8.K6;0X2:CG.KC;0YSmall:CG.KC;0X3:CO.KI;0QGratedHalfStairs:CK.K8.a6;16Mirrored:CK.K8.a6;0WStairs:CM.KG.aC;0QHalfArmorBlock:c1;0USlopeArmorBlock:c1;0UWindow:AA.I4.cA;10Corner:AK.I8.cK;16Inv:AK.I8.cK;10Diagonal:AE.I6.cE;10Inv:AA.I4.cA;10Round:AI.I7.cG;0ReavyHalfArmorBlock:N1.c3;0ZSlopeArmorBlock:N1.c2;0QLargeArmor2x1HalfSlopedPanelHeavyLeft:N3.c9;1NRight:N3.c9;1ILightLeft:c3;1NRight:c3;1DTipPanelHeavyLeft:N3.c9;1QRight:N3.c9;1LLightLeft:c3;1QRight:c3;13SlopedPanelHeavy:N6.cI;1ELight:c5;1ETipHeavy:N6.cI;1HLight:c5;19SideBasePanelHeavy:N4.cC;1RInv:N4.cC;1MLight:c5;1RInv:c5;1DTipPanelHeavy:N2.c6;1QInv:N2.c6;1LLight:c3;1QInv:c3;10CenterPanelHeavy:N5.cF;1BLight:c5;10HalfCenterPanelHeavy:N3.c8;1FLight:c3;14PanelHeavy:N3.c8;19Light:c3;14SlopedPanelHeavy:N3.c9;1FLight:c4;10PanelHeavy:N5.cF;15Light:c5;10QuarterPanelHeavy:N2.c5;1CLight:c2;10SlopedPanelHeavy:N7.cL;1BLight:c6;16SidePanelHeavy:N3.c8;1FLight:c3;0VBarredWindow:CU.IK;171x2:C[60].I[40];17Crossed:C[40].IU;1E1x2:C[80].I[60];1EFace:CU.IK;1IInv:CU.IK;1ESide:CK.IK;1IInv:CK.IK;1Flope:C[50].I[40];17Face:CN.IF;1BInv:CN.IF;17Side:CF.IF;1BInv:CF.IF;18lope:C[40].IP;10l:C6.L1.c5;11Stack:C[60].I8.LA.N4.c[50];11Three:CI.L3.cF;0WlockArmorBlock:cP;15Corner:c4;1B2Base:cA;1CTip:c3;1BInv:cL;1BSquare:c7;1HInverted:cJ;15HalfCorner:c6;19SlopeCorner:c2;1KInverted:cN;1EInverted:cM;1EdCorner:cB;1LBase:cB;15InvCorner2Base:cM;1FTip:cG;15RaisedSlopedCorner:cH;16oundCorner:c4;1GInv:cL;1ASlope:cD;15Slope:cD;1A2Base:cJ;1BTip:c6;1ATransition:cA;1KBase:cG;1OMirrored:cG;1KMirrored:cA;1KTip:c5;1NMirrored:c5;1AdCorner:cD;1HBase:cK;1HTip:c5;16quareSlopedCornerBase:cI;1NTip:c6;1QInv:c9;10BarCounter:A6.CA.KG.O1;1ACorner:AA.CE.KO.O2;10CableRun:CK.KK.c5;18Corner:CU.KU.c8;18Long:C[40].K[40].cA;1COffset:C[40].K[40].cA;18Offset:CK.KK.c5;18Style2:CK.KK.c5;1EOffset:CK.KK.c5;11onduitBoxes:CK.aK;1CInv:CK.aK;17Corner:C6.aA;17Down:C2.a1;17Junction:CF.aK;1FCorner:CK.a[40];1FInv:CF.aK;17Straight:CA.aK;17Transition:CA.aU;1HInv:CA.aU;17Up:CK.a[40];13soleModule:C[50].K[50];1DCorner:CU.KU;13veyorCap:CA.KA;18PipeCap:CA.KA;11ylindricalColumn:CA.KP;10DeskChairless:CU.KU;1DCorner:CK.KK;1JInv:C[60].K[60];10FloorCenter:CA.KA.cK;1BMirrored:CA.KA.cK;15Decal:CA.KA.cK;1AMirrored:CA.KA.cK;15Edge:CA.KA.cK;19Mirrored:CA.KA.cK;15Passage:CA.KA.cK;1CMirrored:CA.KA.cK;16lanSign1:C4.K2;1E0:C4.K2;1E1:C4.K2;1E2:C4.K2;1E3:C4.K2;1E4:C4.K2;1E5:C4.K2;1E6:C4.K2;1E7:C4.K2;1E8:C4.K2;1E9:C4.K2;1D2:C4.K2;1E0:C4.K2;1E1:C4.K2;1D3:C4.K2;1D4:C4.K2;1D5:C4.K2;1D6:C4.K2;1D7:C4.K2;1D8:C4.K2;1D9:C4.K2;15Slab:C[80].K[80].c[160];10HeavyArmorCornerSquare:NF.c[40];1MInverted:N[40].c[112];1AHalfCorner:NC.c[40];1ESlopeCorner:N4.cC;1PInverted:N[45].c[139];1JInverted:N[45].c[133];1JdCorner:N5.c[45];1QBase:NF.c[45];1ARaisedSlopedCorner:NU.c[100];1ASlopeTransition:NI.c[60];1PBase:NZ.c[95];1TMirrored:NZ.c[95];1PMirrored:NI.c[60];1PTip:N9.cU;1SMirrored:N9.cU;1FdCorner:NP.c[75];1MBase:N[40].c[127];1MTip:N6.cN;1BquareSlopedCornerBase:NZ.c[105];1STip:N9.cU;1VInv:NI.c[55];10InsetWall:CA.KP;19Corner:CA.KP;1FInverted:CA.KP;19Pillar:CA.KP;19Slope:C7.KJ;12take2x1SlopeBase:CF.cG;1ETip:C5.c6;16Corner:CA.cA;17ube:CK.cK;16Half:CA.cA;1A2:CA.cA;1ACorner:C4.c4;13eriorWall:CA.KP;10LabDesk:CU.D4.KU.O2;13Sink:CU.KU.O2;12rgeCornerVivarium:A[300].C[100].I[100].K[300].a[50];15Vivarium:A[500].C[100].I[100].K[150].a[50];10ModularBridgeCorner:AK.I5.cK;1J2x1BaseL:AA.I4.cA;1RFloorless:AA.I4.cA;1QR:AA.I4.cA;1RFloorless:AA.I4.cA;1JFloorless:AK.I5.cK;1DEmpty:AU.I6.cA;1DFloor:AU.I6.cA;1DHalfSlopedCorner:AK.I5.cG;1TFloorless:AK.I5.cG;1DRaisedSlopedCorner:AK.I5.cO;1VFloorless:AK.I5.cO;1DSideL:AA.I4.c8;1HR:AA.I4.c8;1ElopedCornerBase:AK.I5.cK;1TFloorless:AK.I5.cK;10NarrowViewport:A5.CA.cC;1E_2x1Base:A5.CA.cK;1MInv:A5.CA.cK;1ITip:A5.CA.c6;1LInv:A5.CA.c6;1FDouble:AA.CA.cA;1FHalfSlope:A5.CA.cM;1OInv:A5.CA.cM;1FSlope:A5.CA.cC;1KInv:A5.CA.cC;10PipesCorner:CK.LC.c5;1BInner:CU.LI.cA;1BOuter:CA.L6.c1;15End:CK.LC.c5;15Junction:CU.LE.cA;15Straight1:CK.LC.c5;1D2:CK.LC.cA;10RoundEdge:CA.KP;19B:CA.KP;19C:CA.KP;1Aorner:C7.KK;1FB:C7.KK;1FInv:CA.KP;1IB:CA.KP;19SlopeBase:C7.KK;1ETip:C6.KF;15HalfEdge:C6.KF;1DCorner:C5.KA;1JB:C5.KA;1JInv:C7.KK;1MB:C7.KK;10SciFiWall:CA.KP;11erverRack1:CK.KU;1A3:CK.KU;11mallCornerVivarium:A[60].CK.I[40].K[60].aA;15Vivarium:A[100].CK.I[40].KU.aA;11tatueEngineer:CU.IU.c[60];12ructural_Frame:c[100];1BPlatform:c[500];1JTriangle:c[250];1BSupportBeam3x3:c[50];1M4x4:c[75];1M5x5:c[100];0VCoverWall:CA.c4;14Half:C6.c2;18Mirrored:C6.c2;0VDeadAstronaut:cD.dD;0VGridBeamBlock:cP;18End:cP;18Half:cC;1CSlope:c7;18Junction:cP;18Round:cD;18Slope:cD;1D2x1Base:cJ;1GTip:c7;18TJunction:cP;0VHalfArmorBlock:cC;0ZSlopeArmorBlock:c4;0WeavyBlockArmorBlock:N[50].c[150];1ACorner:NA.cP;1G2Base:NF.c[55];1HTip:N6.cJ;1GInv:N[50].c[125];1AInvCorner2Base:N[45].c[133];1KTip:NP.c[94];1ARoundCorner:N[40].c[125];1LInv:N[50].c[140];1FSlope:N[50].c[130];1ASlope:NP.c[75];1F2Base:N[40].c[112];1GTip:NC.c[40];10HalfArmorBlock:NP.c[75];14SlopeArmorBlock:N6.cJ;0VInteriorPillar:CA.KP.a4;0VRailStraight:C8.L4.cC;0Xmp:CG.K[70];0WoundArmorPanelCornerHeavy:N5.cF;1GLight:c5;1AFaceHeavy:N4.cC;1ELight:c4;1AHeavy:N8.cO;1AInvertedCornerHeavy:N5.cF;1OLight:c5;1ALight:c8;15_Corner:c4;1CInv:cL;16Slope:cD;0VStairs:CU.K[50];11Short:CK.K[40];12olid:CK.K[40];16Half:CA.KK;1ARailing:CK.KU;16Railing:CU.K[50];16SideL:CA.KK;1AR:CA.KK;1BailingL:CK.KU;1HR:CK.KU;0XeelCatwalk:C5.KR.aK;172Sides:C7.KW.aP;17Corner:C7.KW.aP;17Plate:C7.KN.aH;0ZpStairsCenter:CK.K8.a6;16Left:CK.K8.a6;16RailingCenter:CK.KA.aA;1DLeft:CK.KA.aA;1DRight:CK.KA.aA;17ight:CK.K8.a6;0XorageBin1:C5.K5;152:CF.KF;153:C[40].K[40];0Wymbol0:c4;111:c4;112:c4;113:c4;114:c4;115:c4;116:c4;117:c4;118:c4;119:c4;11A:c4;12nd:c4;12postrophe:c4;11B:c4;11C:c4;12olon:c4;11D:c4;12ot:c4;11E:c4;12xclamationMark:c4;11F:c4;11G:c4;11H:c4;12yphen:c4;11I:c4;11J:c4;11K:c4;11L:c4;11M:c4;11N:c4;11O:c4;11P:c4;11Q:c4;12uestionMark:c4;11R:c4;11S:c4;11T:c4;11U:c4;12nderscore:c4;11V:c4;11W:c4;11X:c4;11Y:c4;11Z:c4;0VWarningSign1:C4.K6;170:C4.K4;171:C4.K4;172:C4.K4;173:C4.K4;174:C4.K4;175:C4.K4;176:C4.K2;162:C4.K6;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K6;167:C4.K2;168:C4.K4;169:C4.K4;16Easter10:C4.K4;1D1:C4.K4;1D3:C4.K4;1C2:C4.K6;1C3:C4.K6;1C9:C4.K4;0WindowEdge:CC.KG.a6;11Square:C8.KC.a4;0QMonolith:c[130].d[130];0QPassage2:CK.K[74].a[48];0YFrame:CA.KZ.aP;0YWall:CE.K[50].aW;0XSciFi:CK.K[74].a[48];12Gate:CA.KZ.aP;12Intersection:CA.KZ.aP;12Tjunction:CG.K[55].a[38];12Wall:CE.K[50].aW;13indow:AG.CG.K[60].a[38];10fiCorner:CK.K[74].a[48];0RipeWorkBlockA:CK.KK.LA;13B:CK.KK.LA;0QRailing2x1Left:CA.a7;10Right:CA.a7;0XCenter:C8.a6;0Yorner:CG.aC;0XDiagonal:CC.a9;0Youble:CG.aC;0XHalfLeft:C8.a4;11Right:C8.a4;0XStraight:C8.a6;0QSabiroidPlushie:Z1;0Rhower:A8.CK.KK.aC;0RmallArmor2x1HalfSlopedPanelHeavyLeft:N1.c2;1NRight:N1.c2;1ILightLeft:c1;1NRight:c1;1DTipPanelHeavyLeft:N1.c2;1QRight:N1.c2;1LLightLeft:c1;1QRight:c1;13SlopedPanelHeavy:N1.c3;1ELight:c1;1ETipHeavy:N1.c3;1HLight:c1;19SideBasePanelHeavy:N1.c3;1RInv:N1.c3;1MLight:c1;1RInv:c1;1DTipPanelHeavy:N1.c2;1QInv:N1.c2;1LLight:c1;1QInv:c1;10Center:c5;16PanelHeavy:N1.c3;1BLight:c1;11orner:c5;10HalfCenterPanelHeavy:N1.c2;1FLight:c1;14PanelHeavy:N1.c2;19Light:c1;14SlopedPanelHeavy:N1.c2;1FLight:c1;10InvCorner:c5;10PanelHeavy:N1.c3;15Light:c1;10QuarterPanelHeavy:N1.c2;1CLight:c1;10Side:c5;11lopedPanelHeavy:N1.c3;1BLight:c1;16SidePanelHeavy:N1.c2;1FLight:c1;0VBarrel:C6.L1.c5;0WlockArmorBlock:c1;15Corner:c1;1B2Base:c1;1CTip:c1;1BInv:c1;1BSquare:c1;1HInverted:c1;15HalfCorner:c1;19SlopeCorner:c1;1KInverted:c1;1EInverted:c1;1EdCorner:c1;1LBase:c1;15InvCorner2Base:c1;1FTip:c1;15RaisedSlopedCorner:c1;16oundCorner:c1;1GInv:c1;1ASlope:c1;15Slope:c1;1A2Base:c1;1BTip:c1;1ATransition:c1;1KBase:c1;1OMirrored:c1;1KMirrored:c1;1KTip:c1;1NMirrored:c1;1AdCorner:c1;1HBase:c1;1HTip:c1;16quareSlopedCornerBase:c1;1NTip:c1;1QInv:c1;10ConsoleModule:C6.K6;1DCorner:C3.K3;1DInvertedCorner:C3.K3;13veyorCap:C2.K2;1BMedium:CA.KA;11ylindricalColumn:C3.K5;10ExtendedWindow:A3.I1;1ECorner:A2.I1;1KInverted:A6.I2;1EDiagonal:A4.I1;1Fome:A6.I2;1EEnd:A3.I1;10FloorCenter:C1.K1.c2;1BMirrored:C1.K1.c2;15Slab:C8.K8.cG;10HeavyArmorCornerSquare:N1.c2;1MInverted:N1.c4;1AHalfCorner:N1.c2;1ESlopeCorner:N1.c2;1PInverted:N1.c5;1JInverted:N1.c5;1JdCorner:N1.c3;1QBase:N1.c3;1ARaisedSlopedCorner:N2.c4;1ASlopeTransition:N1.c3;1PBase:N2.c4;1TMirrored:N2.c4;1PMirrored:N1.c3;1PTip:N1.c2;1SMirrored:N1.c2;1FdCorner:N1.c3;1MBase:N1.c5;1MTip:N1.c2;1BquareSlopedCornerBase:N2.c4;1STip:N1.c2;1VInv:N1.c3;10Intake2x1SlopeBase:C2.c2;1ETip:C1.c2;16Corner:C1.c2;17ube:C2.c2;16Half:C1.c2;1A2:C1.c2;1ACorner:C1.c2;10KitchenCoffeeMachine:C6.K4.O1;17Sink:C6.K4.a2;10RoundEdge:C3.K5;19Corner:C2.K4;1FB:C2.K4;1FInv:C3.K5;1IB:C3.K5;19SlopeBase:C2.K4;1ETip:C2.K2;15HalfEdge:C2.K2;1DCorner:C2.K2;1JB:C2.K2;1JInv:C2.K2;1MB:C2.K2;0VGridBeamBlock:c1;18End:c1;18Half:c1;1CSlope:c1;18Junction:c1;18Round:c1;18Slope:c1;1D2x1Base:c1;1GTip:c1;18TJunction:c1;0VHeavyBlockArmorBlock:N2.c5;1ACorner:N1.c2;1G2Base:N1.c3;1HTip:N1.c2;1GInv:N1.c4;1AInvCorner2Base:N1.c5;1KTip:N1.c5;1ARoundCorner:N1.c4;1LInv:N1.c5;1FSlope:N1.c4;1ASlope:N1.c3;1F2Base:N2.c4;1GTip:N1.c2;0VRoundArmorPanelCornerHeavy:N1.c2;1GLight:c1;1AFaceHeavy:N1.c3;1ELight:c1;1AHeavy:N1.c3;1AInvertedCornerHeavy:N1.c3;1OLight:c1;1ALight:c1;0VStorageBin1:C5.K5;0Wymbol0:c1;111:c1;112:c1;113:c1;114:c1;115:c1;116:c1;117:c1;118:c1;119:c1;11A:c1;12nd:c1;12postrophe:c1;11B:c1;11C:c1;12olon:c1;11D:c1;12ot:c1;11E:c1;12xclamationMark:c1;11F:c1;11G:c1;11H:c1;12yphen:c1;11I:c1;11J:c1;11K:c1;11L:c1;11M:c1;11N:c1;11O:c1;11P:c1;11Q:c1;12uestionMark:c1;11R:c1;11S:c1;11T:c1;11U:c1;12nderscore:c1;11V:c1;11W:c1;11X:c1;11Y:c1;11Z:c1;0VWarningSign1:C4.K6;170:C2.K1;171:C2.K1;172:C2.K1;173:C2.K1;174:C2.K1;175:C2.K1;176:C4.K2;162:C4.K2;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K2;167:C4.K2;168:C2.K1;169:C2.K1;16Easter10:C2.K1;1D1:C2.K1;1D3:C2.K1;1C2:C4.K6;1C3:C4.K6;1C9:C2.K1;0Window1x1Face:A2.I1;15lat:A2.I1;18Inv:A2.I1;14Inv:A2.I1;14Side:A2.I1;18Inv:A2.I1;15lope:A2.I1;132Face:A3.I1;15lat:A3.I1;18Inv:A3.I1;14Inv:A3.I1;14SideLeft:A3.I1;1CInv:A3.I1;18Right:A3.I1;1DInv:A3.I1;15lope:A3.I1;112x3Flat:A8.I2;18Inv:A8.I2;113x3Flat:AC.I3;18Inv:AC.I3;11Round:A2.I1;16Corner:A2.I1;1CInv:A2.I1;16Face:A2.I1;1AInv:A2.I1;16Inv:A2.I1;18wardsCorner:A2.I1;1JInv:A2.I1;0Rtereolith:c[130].d[130];0SorageShelf1:C[50].IA.K[50].a[50].c[50];122:IU.NK.OK.PK;123:IA.J2.YA.dA.eA;0QTruss:IK.aA;0VAngled:IK.aA;11Small:I2.a1;0VFloor:CG.IO.aU;10Angled:CG.IO.aU;16Inverted:CG.IO.aU;10Half:CE.IC.aK;10T:CG.IM.aU;10X:CG.IK.aU;0Wrame:IA.a5;0VHalf:IA.a5;0ZSmall:I1.a1;0VPillar:CA.KP.a4;11Corner:CA.KP.a4;11Diagonal:CC.KU.a6;11Offset:CA.KP.a4;11Slanted:CA.KP.a4;12mall:CA.KP.a4;11T:CC.KU.a6;11X:CF.KZ.a8;0VSloped:IA.a5;11Frame:I6.a3;11Small:I1.a1;0Wmall:I2.a1;0QViewport1:A8.CA.cA;0Y2:A8.CA.cA;0QWindow1x1Face:AO.IB;10lat:AP.IA;13Inv:AP.IA;0ZInv:AO.IB;0ZSide:AH.I9;13Inv:AH.I9;10lope:AZ.IC;0Y2Face:A[40].IF;10lat:A[50].IF;13Inv:A[50].IF;0ZInv:A[40].IF;0ZSideLeft:AQ.ID;17Inv:AQ.ID;13Right:AQ.ID;18Inv:AQ.ID;10lope:A[55].IG;0W2x3Flat:A[140].IP;13Inv:A[140].IP;0W3x3Flat:A[196].I[40];13Inv:A[196].I[40];0WRound:A[45].IF;11Corner:AX.ID;17Inv:AX.ID;11Face:AL.I9;15Inv:AL.I9;11Inv:A[45].IF;13wardsCorner:AK.ID;1EInv:AK.ID;0WWall:AA.CA.c8;10Left:A8.CA.cA;10Right:A8.CA.cA;0GDebugSphere1/DebugSphereLarge:BK.cA;0R2/DebugSphereLarge:BK.cA;0R3/DebugSphereLarge:BK.cA;0Icoy/LargeDecoy:BA.CA.L2.X1.cU;0MSmallDecoy:B1.C1.X1.a2.c2;0MTrussPillarDecoy:BA.CA.L2.X1.cU;0IfensiveCombatBlock/LargeDefensiveCombat:BK.CU.DK.KK.O4.cK;11SmallDefensiveCombat:BA.C5.D4.K2.O2.c2;0Hoor/(null):B2.C[40].E1.KA.O2.a4.c8;0LCorridorRoundDoor:B2.C[50].E2.O4.aA.c[45];12Inv:B2.C[50].E2.O4.aA.c[45];0LLargeBlockAngledDoorA:B2.C[40].E1.O4.cU;15B:B2.C[40].E1.O4.cU;0VBrigDoorA:B2.CU.E1.IK.O2.cA;13B:B2.CU.E1.IK.O2.cA;0VCentredDoor:B2.C[40].E1.O4.cU;16Glass:AA.B2.CF.E1.O4.cU;0VEvenWideDoor:B6.C[70].OA.a[60].c[300];0VGate:BA.C[100].OK.a[100].c[800];0VHalfCentredDoor:B2.C[40].E1.O4.cK;1AGlass:AA.B2.CF.E1.O4.cK;0VLabDoor:AK.B2.CK.E2.IA.O2;12Inv:AK.B2.CK.E2.IA.O2;0VNarrowDoor:B2.C[40].E1.O4.aA.cZ;15Half:B2.C[40].E1.O4.aA.cP;0VOffsetDoor:A6.B2.CZ.E1.O4.a4.cP;0VSmallGate:B6.C[70].OA.a[60].c[300];0LSlidingHatchDoor:AA.B2.C[50].E2.O4.aA.c[40];11Half:AA.B2.C[50].E2.O4.aA.cU;0MmallBlockAngledDoorA:B2.C[40].E1.O2.cK;0VCentredDoor:B2.CU.E1.O2.cA;16Glass:AA.B2.CA.E1.O2.cA;0QDoor:B2.CU.E1.K8.O2.a4.c6;0QSideDoor:A4.B2.CQ.E1.KA.O2.c8;0Hrill/LargeBlockDrill:B5.C[40].LC.O5.c[300];11Reskin:B5.C[40].LC.O5.c[300];0WPrototechDrill:BK.C[200].L[120].N[80].S3.T1.UK.V[200];0MSmallBlockDrill:B1.CU.L4.O1.cW;11Reskin:B1.CU.L4.O1.cW;0GEmissiveBlock/LargeNeonTubesBendDown:C1.K3.a3;1CUp:C4.KC.aC;18Circle:C4.KC.aC;19orner:C2.K6.a6;18Straight1:C2.K6.a6;1G2:C2.K6.a6;1GDown:C3.K9.a9;1GEnd1:C2.K6.a6;1J2:C4.KA.a6;18T:C3.K9.a9;18U:C6.KI.aI;0USmallNeonTubesBendDown:C1.K1.a1;1CUp:C1.K1.a1;18Circle:C1.K1.a1;19orner:C1.K1.a1;18Straight1:C1.K1.a1;1G2:C1.K1.a1;1GDown:C1.K1.a1;1GEnd1:C1.K1.a1;18T:C1.K1.a1;18U:C1.K1.a1;0IotionControllerBlock/EmotionControllerLarge:A6.BK.CU.EC.KA;1KSmall:A1.B5.C3.E1.K1;0HventControllerBlock/EventControllerLarge:BA.CU.E4.KA;1GSmall:B2.C3.E1.K2;0HxhaustBlock/LargeExhaustCap:C8.KA.O2;15Pipe:CA.L2.O4.cF;0TSmallExhaustCap:C2.K2.O1;15Pipe:C1.O2.a2.c2;0ItendedPistonBase/LargePistonBase:B5.CU.LA.OA.c[50];1EReskin:B5.CU.LA.OA.c[50];0ZSmallPistonBase:B1.C5.O2.a4.cA;1EReskin:B1.C5.O2.a4.cA;0GFlightMovementBlock/LargeFlightMovement:BK.CU.DK.KK.O4.cK;10SmallFlightMovement:BA.C5.D4.K2.O2.c2;0HunctionalBlock/LargeBlockAlgaeFarm:A[60].BA.CU.aU.cU;1FReskin:A[60].BA.CU.aU.cU;16ConduitDamaged:CA.aK;16FarmPlot:C[40].K[40].aA;16PrototechMicroEmitter:BK.CK.NA.QA.R5.V[50].dK;16SeparationCharge:B1.H4.LA.O2.cA;0WServicesTerminal:B8.CC.D6.E4.O2.X2.cN;0XmallBlockPrototechMicroEmitter:B4.C4.N2.Q4.R2.VK.d4;16SeparationCharge:B1.H1.L1.O1.c2;0GGravityGenerator/(null):B[40].C[60].J6.L4.O6.c[150];0WSphere/(null):B[40].C[60].J6.L4.O6.c[150];0Hyro/LargeBlockGyro:B5.C[40].L4.N[50].O4.c[600];0VPrototechGyro:B5.C[40].LG.N[50].R1.T1.U2.V[300];0LSmallBlockGyro:B3.C5.L1.O2.cP;0VPrototechGyro:B3.CK.L4.N5.R1.T1.U2.V[70];0GHeatVentBlock/LargeHeatVentBlock:CK.LA.O5.cP;0USmallHeatVentBlock:C1.L1.O1.c2;0HydrogenEngine/LargeHydrogenEngine:B4.C[70].LC.OC.P1.aK.c[100];1EReskin:B4.C[70].LC.OC.P1.aK.c[100];10PrototechReactor:B[100].C[200].QA.SU.T1.V[400].Y[1000].d[400];0VSmallHydrogenEngine:B1.CK.L4.O4.P1.a6.cU;1EReskin:B1.CK.L4.O4.P1.a6.c[40];0GInteriorLight/AirDuctLight:CU.KK.L4.cA;0UCorridorLight:CU.K[100];12NarrowStowage:CU.K[100];12RoundLight:CU.K[100];0ULabEquipment2:A[100].C[50].K[40].L4.O4;0WrgeBlockConduitLight:CF.aK;1GInv:CF.aK;14HalfTrofferLight:CA.KA.c5;1KInv:CA.KA.c5;14InsetAquarium:AA.CU.J1.KU.O1.aA;19Kitchen:A6.CU.KU.L8.O6;19Light:CA.KK.cA;19TerrariumDesert:AA.CU.J1.KU.O1.aA;1IForest:AA.CU.J1.KU.O1.aA;19WallLight:CA.KP;14LightRound:C2;19Square:C2;19_1corner:C3;1A2corner:C6;14TrofferLight:CA.KK.cA;0ZInsetPlanter:AU.CU.KU.O2.aA;0ZLightPanel:CA.K5;0UOffsetLight:C2;0UPassageSciFiLight:CK.K[74].a[48];0USmallBlockInsetLight:C2.K1.c1;14LightRound:C2;19Square:C2;19_1corner:C2;1A2corner:C4;14SmallLight:C2;0ZLight:C2;14Panel:C2.K1;0UTrussPillarLight:C8.KC.a2;1ASmall:C2.K1.a1;0OTurret/LargeInteriorTurret:B5.CK.K6.O2.a1.c4;0GJukebox/Jukebox:B4.CA.E4.KF;0OLargeBlockInsetEntertainmentCorner:BA.CK.E8.KU;0OSmallBlockJukeboxReskin:B2.C2.E1.K4;0ImpDrive/LargeJumpDrive:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];14Reskin:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];0VPrototechJumpDrive:B[300].C[180].JU.QU.RK.T1.V[200].d[1400];0QSmallPrototechJumpDrive:BK.CK.J4.Q8.R4.T1.VF.d[100];0GKitchen/LargeBlockKitchen:A4.CU.KK.L6.O6;0GLCDPanelsBlock/LabEquipment:A4.B6.CF.KF.O1;171:A[40].CU.D4.KK.O4;173:AG.C[50].K[60].OC.Y2.d8;0XrgeBlockBillboard:A4.B6.CA.EA.KA;1ERound:A6.BA.CF.EK.KF;15LabDeskMicroscope:A6.B6.CK.D8.E4.KK;0VMedicalStation:B6.CF.E2.KF.M1.O2;0Hadder2/(null):CK.KA.aA;0OLadderShaft:C[40].K[80].a[50];0Vmall:CK.KA.aA;0OTrussLadder:CK.IK.KA.aU;0IndingGear/LargeBlockLandingGear:CK.O6.c[150];1DReskin:CA.O4.c[60];12MagneticPlate:C[60].OK.c[450];12SmallMagneticPlate:C3.O1.cF;0SSmallBlockLandingGear:C5.O1.c2;1DReskin:C3.O1.c2;12MagneticPlate:CF.O3.c6;12SmallMagneticPlate:C1.O1.c2;0IrgeGatlingTurret/(null):BA.C[40].NF.O8.a6.c[40];0ZAutoCannonTurret:BA.C[40].N6.O4.a4.cK;1FType2:BA.C[40].N6.O4.a4.cK;0ZLargeGatlingTurretReskin:BA.C[40].NF.O8.a6.c[40];0ZSmallGatlingTurret:BA.CU.N5.O4.a6.cF;1HReskin:BA.CU.N5.O4.a6.cF;0LMissileTurret/(null):BA.C[50].L6.NF.OG.c[40];0ZLargeBlockMediumCalibreTurret:BK.C[280].LU.NU.OK.c[300];1SType2:BK.C[280].LU.NU.OK.c[300];14CalibreTurret:BK.C[400].L[40].N[50].OU.c[450];1HType2:BK.C[400].L[40].N[50].OU.c[450];14MissileTurretReskin:BA.C[50].L6.NF.OG.c[40];0ZSmallBlockMediumCalibreTurret:BK.C[100].L6.NA.OA.c[50];1SType2:BK.C[100].L6.NA.OA.c[50];14MissileTurret:BA.C[40].L2.N5.O8.cF;1HReskin:BA.C[40].L2.N5.O8.cF;0IserAntenna/LargeBlockLaserAntenna:A4.B[50].C[40].DU.OG.XK.c[50].d[100];1FType2:A4.B[50].C[40].DU.OG.XK.c[50].d[100];0TSmallBlockLaserAntenna:A2.BU.CA.D5.O5.X5.cA.dA;1FType2:A2.BU.CA.D5.O5.X5.cA.dA;0GMedicalRoom/InsetRefillStation:CU.E4.KK.N2.O6;0SLargeMedicalRoom:BA.C[80].EA.K[240].L5.MF.N[60].aK;18Reskin:BA.C[80].EA.K[240].L5.MF.N[60].aK;0XRefillStation:CA.E4.K9.N2.O6;0SSmallRefillStation:CA.E4.K9.N2.O6;0IrgeBlock/LargeShipMergeBlock:B2.CF.L6.O2.cC;0RSmallShipMergeBlock:B1.C5.O1.a2.c4;10SmallMergeBlock:B1.C3.O1.a1.c2;0HotorAdvancedRotor/LargeAdvancedRotor:LA.cU;14HingeHead:CA.L5.cF;0ZMediumHingeHead:C5.L3.c8;0ZSmallAdvancedRotor:L6.cK;1HSmall:a6.cC;14HingeHead:C2.L1.c3;0TStator/LargeAdvancedStator:B5.CK.L5.O5.cU;15Hinge:B5.CK.L5.O5.cU;10MediumHinge:B3.CF.L3.O3.cK;10SmallAdvancedStator:B3.CF.L3.O3.cK;1JSmall:B1.C5.O1.a1.c6;15Hinge:B1.C5.L1.O1.c6;0LRotor/LargeRotor:LA.cU;0RSmallRotor:a6.cC;0LStator/LargeStator:B5.CK.L5.O5.cU;0SSmallStator:B3.CF.O3.a3.cK;0Muspension/OffroadShortSuspension1x1:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I2x2:CA.L6.O6.aC.cF;1LMirrored:CA.L6.O6.aC.cF;1I3x3:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I5x5:CU.LK.OK.aU.c[45];1Lmirrored:CU.LK.OK.aU.c[45];14mallShortSuspension1x1:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N2x2:C5.O1.a2.c5;1QMirrored:C5.O1.a2.c5;1N3x3:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N5x5:CA.O2.a4.cA;1Qmirrored:CA.O2.a4.cA;19uspension1x1:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I2x2:C7.O1.a2.c8;1LMirrored:C7.O1.a2.c8;1I3x3:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I5x5:CC.O2.a4.cG;1Lmirrored:CC.O2.a4.cG;14uspension1x1:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D2x2:CF.L6.O6.aC.cP;1GMirrored:CF.L6.O6.aC.cP;1D3x3:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D5x5:C[40].LK.OK.aU.c[70];1Gmirrored:C[40].LK.OK.aU.c[70];0WShortSuspension1x1:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B2x2:CA.L6.O6.aC.cF;1EMirrored:CA.L6.O6.aC.cF;1B3x3:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B5x5:CU.LK.OK.aU.c[45];1Emirrored:CU.LK.OK.aU.c[45];0XmallShortSuspension1x1:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G2x2:C5.O1.a2.c5;1JMirrored:C5.O1.a2.c5;1G3x3:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G5x5:CA.O2.a4.cA;1Jmirrored:CA.O2.a4.cA;12uspension1x1:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B2x2:C7.O1.a2.c8;1EMirrored:C7.O1.a2.c8;1B3x3:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B5x5:CC.O2.a4.cG;1Emirrored:CC.O2.a4.cG;0Xuspension1x1:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;162x2:CF.L6.O6.aC.cP;19Mirrored:CF.L6.O6.aC.cP;163x3:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;165x5:C[40].LK.OK.aU.c[70];19mirrored:C[40].LK.OK.aU.c[70];0HyProgrammableBlock/LargeProgrammableBlock:B2.C4.E1.L2.O1.cL;1MReskin:B2.C4.E1.L2.O1.cL;10SmallProgrammableBlock:B2.C2.E1.L2.O1.c2;1MReskin:B2.C2.E1.L2.O1.c2;0GOffensiveCombatBlock/LargeOffensiveCombat:BK.CU.DK.KK.O4.cK;11SmallOffensiveCombat:BA.C5.D4.K2.O2.c2;0HreDetector/LargeOreDetector:BP.C[40].DK.O5.c[50];18Reskin:BP.C[40].DK.O5.c[50];0SSmallBlockOreDetector:B1.C2.D1.O1.c3;0XOreDetectorReskin:B1.C2.D1.O1.c3;0HxygenFarm/LargeBlockOxygenFarm:A[60].BA.CU.aU.cU;1BReskin:A[60].BA.CU.aU.cU;0MGenerator/(null):B5.C5.L2.O4.c[120];0WIrrigationSystem:B5.CK.LA.O6.c[100];0WLargeBlockOxygenGeneratorLab:A[40].B5.CK.L4.O4.c[160];16PrototechOxygenGenerator:BK.C[40].LA.NA.RA.T1.UA.V[150];0WOxygenGeneratorSmall:B3.C8.L2.O1.c8;0WSmallBlockOxygenGeneratorLab:A3.B3.C8.L2.O1.c6;0MTank/(null):B8.C[40].L[40].a[60].c[80];0RLargeBlockOxygenTankLab:B8.C[40].L[40].a[60].c[80];0WHydrogenTank:B8.C[40].L[80].a[60].c[280];18Bulk:B8.C[40].L[80].a[60].c[280];18Industrial:B8.C[40].L[80].a[60].c[280];18Small:B8.C[40].L[40].a[60].c[80];1DLab:B8.C[40].L[40].a[60].c[80];0ROxygenTankSmall:B8.CA.L8.aA.cG;0RSmallHydrogenTank:B4.CK.LK.aU.c[40];18Bulk:B4.CK.LK.aU.c[40];18Lab:B4.CK.LK.aU.c[40];18Small:B4.C2.L1.a2.c3;0WOxygenTankSmall:B4.C1.L1.a1.c2;0GParachute/LgParachute:B2.CP.O3.a5.c9;0QSmParachute:B1.C2.O1.a1.c2;0Issage/(null):CK.K[74].a[48];0IthRecorderBlock/LargePathRecorderBlock:BK.CU.DK.KK.O4.cK;0YSmallPathRecorderBlock:BA.C5.D4.K2.O2.c2;0HistonBase/LargePistonBase:B5.CU.LA.OA.c[50];0RSmallPistonBase:B1.C5.O2.a4.cA;0MTop/LargePistonTop:L8.cA;14Reskin:L8.cA;0QSmallPistonTop:L2.c4;14Reskin:L2.c4;0Hlanter/LargeBlockPlanters:A8.CK.KA.a8;0Hrojector/LargeBlockConsole:B8.CU.EA.KK;0VProjector:B2.C4.L2.O1.cL;0QSmallProjector:B2.C2.L2.O1.c2;0GRadioAntenna/LargeBlockCompactRadioAntenna:B8.CK.LK.X[40].aU.c[40];1MReskin:B8.CK.K[80].X[40].aU.c[40];13RadioAntenna:B8.CU.L[40].X[40].a[60].c[80];1FDish:B8.C[40].I[120].X[40].c[80];0TSmallBlockCompactRadioAntennaReskin:B1.C1.K3.X4.a1.c2;13RadioAntenna:B1.C1.X4.a1.c2;0Heactor/LargeBlockLargeGenerator:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];1CWarfare2:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];0YSmallGenerator:BP.C[40].L8.N4.O6.Y[100].c[80];1CWarfare2:BP.C[40].L8.N4.O6.Y[100].c[80];0OSmallBlockLargeGenerator:BP.C9.L3.N9.O5.Y[95].c[60];1CWarfare2:BP.C9.L3.N9.O5.Y[95].c[60];0YSmallGenerator:BA.CA.L1.N2.O1.Y3.c3;1CWarfare2:BA.CA.L1.N2.O1.Y3.c3;0Ifinery/Blast Furnace:BA.CK.OA.c[120];0PLargePrototechRefinery:BK.C[40].LK.NK.S5.T1.UA.V[675];0URefinery:BK.C[40].LK.NK.OG.c[1200];12Industrial:BK.C[40].LK.NK.OG.c[1200];0PSmallPrototechRefinery:BK.CK.LG.NK.S2.T1.U3.V[70];0JlectorLight/LargeBlockFloodlight:A4.CK.IA.KA.c8;1FAngled:A4.CK.IA.KA.c8;1FCornerL:A4.CK.IA.KA.c8;1LR:A4.CK.IA.KA.c8;16rontLight:A4.CF.KK.L2.c8;0VOffsetSpotlight:A1.C2;0VRotatingLightLarge:C3.O1;18Small:C3.O1;0VSmallBlockFloodlight:A2.C1.I4.K1.c1;1FAngled:A2.C1.I4.K1.c1;1LRotated:A2.C1.I4.K1.c1;1FCornerL:A2.C1.I4.K1.c1;1LR:A2.C1.I4.K1.c1;1FDown:A2.C1.I4.K1.c1;16rontLight:A2.C1.K1.L1.c1;0ImoteControl/LargeBlockRemoteControl:BF.CA.KA.O1;0USmallBlockRemoteControl:B1.C1.K2.O1;0GSafeZoneBlock/SafeZoneBlock:B[120].C[180].JA.N[80].c[800].f5;17Reskin:B[120].C[180].JA.N[80].c[800].f5;0Hearchlight/LargeSearchlight:A4.B5.CK.L2.O4.c5;0SSmallSearchlight:A2.B5.C3.L1.O2.c1;0InsorBlock/LargeBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0SSmallBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0HhipConnector/Connector:BK.C[40].O8.aC.c[150];13Medium:B6.CC.O6.a6.cL;13Small:B4.C4.O1.a2.c7;0ULargeBlockInsetConnector:BK.C[40].O8.aC.c[150];1ISmall:BK.C[40].O8.aC.c[150];14Structural_PlatformConnector:BK.C[40].O8.aC.c[500];0USmallBlockInsetConnector:B4.C4.O1.a2.c7;1IMedium:B6.CC.O6.a6.cL;0KGrinder/LargeShipGrinder:B2.CU.L1.O4.cK;18Reskin:B2.CU.L1.O4.cK;0SSmallShipGrinder:B2.CH.O4.a4.cC;18Reskin:B2.CH.O4.a4.cC;0KWelder/LargeShipWelder:B2.CU.L1.O2.cK;16Reskin:B2.CU.L1.O2.cK;0RSmallShipWelder:B2.CH.O2.a6.cC;16Reskin:B2.CH.O2.a6.cC;0HmallGatlingGun/(null):B1.C1.N2.O1.a6.c4;0WSmallBlockAutocannon:B1.C2.N2.O1.a2.c6;1GType2:B1.C2.N2.O1.a2.c6;11GatlingGunWarfare2:B1.C1.N2.O1.a6.c4;0LMissileLauncher/(null):B1.C2.L4.N1.O1.c4;11LargeBlockLargeCalibreGun:B5.CK.LK.NK.c[250];1QType2:B5.CK.LK.NK.c[250];1BTorpedoLauncher:BK.C[100].L[40].N[50].OA.c[300];16FlareLauncher:B4.CA.LA.cK;16InsetFlareLauncher:B4.CA.LA.cK;16MissileLauncher:B4.C8.LP.NU.O6.cZ;11SmallBlockTorpedoLauncher:BA.CK.L5.N5.O2.cU;16FlareLauncher:B1.C1.L3.c2;16InsetFlareLauncher:B1.C1.L3.c2;16MissileLauncherWarfare2:B1.C2.L4.N1.O1.c4;10Reload/LargeRailgun:B[100].C[150].L[60].P[100].c[350].d[150];17SmallBlockMediumCalibreGun:B1.CA.LA.N5.cP;1XType2:B1.CA.LA.N5.cP;1CRailgun:BK.CK.L6.PA.cP.dK;1DocketLauncherReload:B2.CO.K[50].L8.NA.O4.a[50].c8;0HolarPanel/LargeBlockColorableSolarPanel:A4.B4.CE.IC.bW.c4;1KCorner:A2.B4.C7.I6.bG.c2;1QInverted:A2.B4.C7.I6.bG.c2;11SolarPanel:A4.B4.CE.IC.bW.c4;0RSmallBlockColorableSolarPanel:A1.B1.C2.I4.b8.c2;1KCorner:A1.B1.C2.I2.b4.c1;1QInverted:A1.B1.C2.I2.b4.c1;11SolarPanel:A1.B1.C2.I4.b8.c2;0IundBlock/LargeBlockSoundBlock:B3.C6.K4;0RSmallBlockSoundBlock:B3.C6.K4;0HpaceBall/SpaceBallLarge:BK.CU.J3.c[225];0ZSmall:B7.CA.J1.c[70];0HtoreBlock/AtmBlock:BA.CK.E4.O2.cK;0RStoreBlock:BA.CK.E4.O6.cU;0HurvivalKit/SurvivalKit:B5.C2.E1.M3.O4.c6;13Large:B5.C2.E1.M3.O4.cU;18Reskin:B5.C2.E1.M3.O4.cU;13SmallReskin:B5.C2.E1.M3.O4.c6;0GTargetDummyBlock/TargetDummy:B4.E1.O2.aA.cF;0HerminalBlock/ControlPanel:B1.C1.E1.c1;0ULargeBlockAccessPanel1:B5.CF.K5;1F2:CF.K5.aA;1F4:CA.KA;14SciFiTerminal:B2.C4.E4.K2;15erverRack2:CK.KU;0ZControlPanelPedestal:B1.CA.E1.K5;10rate:CO.O4.a8.cK;0ZFreezer:AA.CK.KK.aA;0USmallBlockAccessPanel1:C8.K2.a2;1F2:C2.K1.a1;1F3:C4.K1.a1;1F4:CA.KA;14FirstAidCabinet:C3.K3;14KitchenFridge:A2.C6.K4.O1;1BMicrowave:A2.C6.K4.O1;1BOven:A4.CC.K8.O1;0ZControlPanel:B1.C1.E1.c1;1BPedestal:B1.CA.E1.K5;0IxtPanel/HoloLCDLarge:B8.CA.O1;0XSmall:B8.C5.O1;0QLargeBlockCorner_LCD_1:B3.C5.E1;1B2:B3.C5.E1;1BFlat_1:B3.C5.E1;1G2:B3.C5.E1;0VCurvedLCDPanel:AA.B6.CK.EA.KK;0VDiagonalLCDPanel:A8.B6.CA.EA.KA;0VFullBlockLCDPanel:A6.B6.CK.EA.KK;0VLCDPanel:A6.B6.C6.EA.K1;133x3:A[50].BA.C[50].E[90].KA;135x3:A[90].BF.C[90].E[150].KF;155:A[150].BP.C[150].E[250].KP;13Wide:AC.BC.CC.EK.K2;0VTextPanel:A2.B6.C6.EA.K1;0QSmallBlockConsoleModuleScreens:B2.C6.E2.K6;12rner_LCD_1:B2.C3.E1;1B2:B2.C3.E1;1BFlat_1:B2.C3.E1;1G2:B2.C3.E1;0VCurvedLCDPanel:A1.B4.C4.E3.K4;0VDiagonalLCDPanel:A1.B4.C4.E3.K4;0VFullBlockLCDPanel:A1.B4.C4.E3.K4;0VLCDPanel:A2.B4.C4.E3.K1;13Wide:A2.B8.C8.E6.K1;0VTextPanel:A1.B4.C4.E3.K1;0QTransparentLCDLarge:AA.B6.C8.EA;14Small:A1.B4.C4.E3;0Hhrust/LargeBlockLargeAtmosphericThrust:C[60].L[50].N[40].O[1100].c[230];1JSciFi:C[60].L[50].N[40].O[1100].c[230];12FlatAtmosphericThrust:CP.LK.NF.O[400].c[90];1NDShape:CP.LK.NF.O[400].c[90];1NRound:CP.LK.NF.O[400].c[90];12HydrogenThrust:C[180].L[40].N[250].c[150];1GIndustrial:C[180].L[40].N[250].c[150];1GReskin:C[180].L[40].N[250].c[150];12ModularThruster:C[100].L[40].c[150].e[960];12Thrust:C[100].L[40].c[150].e[960];18SciFi:C[100].L[40].c[150].e[960];0XPrototechThruster:C[325].L[160].N[250].S5.T1.V[500].W[60];0XSmallAtmosphericThrust:C[50].L8.NA.O[110].cZ;1JSciFi:C[50].L8.NA.O[110].cZ;12FlatAtmosphericThrust:CK.L3.N3.OU.cF;1NDShape:CK.L3.N3.OU.cF;1NRound:CK.L3.N3.OU.cF;12HydrogenThrust:C[60].L8.N[40].cP;1GIndustrial:C[60].L8.N[40].cP;1GReskin:C[60].L8.N[40].cP;12ModularThruster:C[60].L8.cP.e[80];12Thrust:C[60].L8.cP.e[80];18SciFi:C[60].L8.cP.e[80];0NSmallBlockLargeAtmosphericThrust:CU.L4.N8.O[90].cK;1JSciFi:CU.L4.N8.O[90].cK;12FlatAtmosphericThrust:CE.L2.N3.OU.c8;1NDShape:CE.L2.N3.OU.c8;1NRound:CE.L2.N3.OU.c8;12HydrogenThrust:CU.LA.NM.cU;1GIndustrial:CU.LA.NM.cU;1GReskin:CU.LA.NM.cU;12ModularThruster:C2.L5.c5.eC;12Thrust:C2.L5.c5.eC;18SciFi:C2.L5.c5.eC;0XPrototechThruster:CC.L1.N5.S1.T1.VA.W3;0XSmallAtmosphericThrust:CM.L1.N1.OI.c3;1JSciFi:CM.L1.N1.OI.c3;12FlatAtmosphericThrust:CB.L1.N1.O6.c2;1NDShape:CB.L1.N1.O6.c2;1NRound:CB.L1.N1.O6.c2;12HydrogenThrust:CF.L2.N4.c7;1GIndustrial:CF.L2.N4.c7;1GReskin:CF.L2.N4.c7;12ModularThruster:C2.L1.c2.e1;12Thrust:C2.L1.c2.e1;18SciFi:C2.L1.c2.e1;0HimerBlock/TimerBlockLarge:B5.CU.K6;11ReskinLarge:B5.CU.K6;17Small:B1.C3.K2;11Small:B1.C3.K2;0HransponderBlock/LargeBlockTransponder:BA.CK.X5.cU;0XSmallBlockTransponder:B2.C2.X1.c3;0HurretControlBlock/LargeTurretControlBlock:BK.CU.DK.E6.KK.O4.cK;0ZSmallTurretControlBlock:BA.CA.D4.E1.K4.O2.c4;0GUpgradeModule/LargeEffectivenessModule:C[50].O4.aF.c[100].dK;10nergyModule:C[40].O4.PK.aK.c[100];0ZProductivityModule:B[60].C[40].O4.aK.c[100];0GVendingMachine/FoodDispenser:BA.CA.EA.KK.O4;0VVendingMachine:BA.CA.E4.KK.O4;0HirtualMass/VirtualMassLarge:BK.CU.J9.c[90].dK;13Small:B2.C2.J1.c3.d2;0GWarhead/LargeExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B2.CC.H6.IO.aC.cK;10Type2:B2.CC.H6.IO.aC.cK;0OSmallExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B1.C1.H2.I1.a2.c4;10Type2:B1.C1.H2.I1.a2.c4;0Hheel/OffroadRealWheel:C[50].LK.c[70];121x1:CU.LA.cU;15mirrored:CU.LA.cU;122x2:C[40].LF.c[50];15Mirrored:C[40].LF.c[50];125x5:C[70].LU.c[130];15mirrored:C[70].LU.c[130];12mirrored:C[50].LK.c[70];0TSmallRealWheel:CF.L3.c8;171x1:C5.L1.c2;1Amirrored:C5.L1.c2;172x2:CF.L3.c8;1AMirrored:CF.L3.c8;175x5:CP.L5.cF;1Amirrored:CP.L5.cF;17mirrored:CF.L3.c8;0YWheel1x1:C5.L1.c2;132x2:CA.L2.c5;133x3:CF.L3.c8;135x5:CP.L5.cF;0TWheel1x1:CU.LA.cU;0Y2x2:C[40].LF.c[50];0Y3x3:C[50].LK.c[70];0Y5x5:C[70].LU.c[130];0MRealWheel:C[50].LK.c[70];0V1x1:CU.LA.cU;0Ymirrored:CU.LA.cU;0V2x2:C[40].LF.c[50];0YMirrored:C[40].LF.c[50];0V5x5:C[70].LU.c[130];0Ymirrored:C[70].LU.c[130];0Vmirrored:C[50].LK.c[70];0MSmallRealWheel:CF.L3.c8;101x1:C5.L1.c2;13mirrored:C5.L1.c2;102x2:CF.L3.c8;13Mirrored:CF.L3.c8;105x5:CP.L5.cF;13mirrored:CP.L5.cF;10mirrored:CF.L3.c8;0RWheel1x1:C5.L1.c2;0W2x2:CA.L2.c5;0W3x3:CF.L3.c8;0W5x5:CP.L5.cF;0MWheel1x1:CU.LA.cU;0R2x2:C[40].LF.c[50];0R3x3:C[50].LK.c[70];0R5x5:C[70].LU.c[130];0HindTurbine/LargeBlockWindTurbine:B2.CK.IO.K[40].O8;1DReskin:B2.CK.IO.K[40].O8;"
;static Dictionary<string,int[]>ɪ=ɩ();public static bool ö(string ɫ,out int[]ô)=>ɪ.TryGetValue(ɫ,out ô);public static
string ù(int ø)=>ɧ[ø];static Dictionary<string,int[]>ɩ(){Dictionary<string,int[]>ɬ=new Dictionary<string,int[]>();string ɭ=
string.Empty;int ǡ=0;while(ǡ<ɨ.Length){int ɯ=ɮ(ɨ[ǡ])*36+ɮ(ɨ[ǡ+1]);ǡ+=2;int ɰ=ɨ.IndexOf(':',ǡ);string ɱ=ɭ.Substring(0,ɯ)+ɨ.
Substring(ǡ,ɰ-ǡ);ǡ=ɰ+1;List<int>ɲ=new List<int>();while(ɨ[ǡ]!=';'){int ø=ɳ(ɨ[ǡ]);ǡ++;int û;if(ɨ[ǡ]=='['){int ɴ=ɨ.IndexOf(']',ǡ);û
=int.Parse(ɨ.Substring(ǡ+1,ɴ-ǡ-1));ǡ=ɴ+1;}else{û=ɮ(ɨ[ǡ]);ǡ++;}ɲ.Add(ø);ɲ.Add(û);if(ɨ[ǡ]=='.'){ǡ++;}}ɬ.Add(ɱ,ɲ.ToArray());
ɭ=ɱ;ǡ++;}return ɬ;}static int ɮ(char ē){if(ē>='0'&&ē<='9'){return ē-'0';}return ē-'A'+10;}static int ɳ(char ē){if(ē>='A'
&&ē<='Z'){return ē-'A';}if(ē>='a'&&ē<='z'){return ē-'a'+26;}if(ē>='0'&&ē<='9'){return ē-'0'+52;}return ē=='-'?62:63;}