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
m.ï(-1);break;}}string q(string ß)=>"Printer:"+ß;void À(){c.Clear();List<IMyTerminalBlock>ð=new List<IMyTerminalBlock>();
F.GetBlocks(ð);for(int ñ=0;ñ<ð.Count;ñ++){IMyTerminalBlock O=ð[ñ];int ò=O.InventoryCount;for(int ó=0;ó<ò;ó++){List<
MyInventoryItem>ô=new List<MyInventoryItem>();O.GetInventory(ó).GetItems(ô);for(int õ=0;õ<ô.Count;õ++){MyInventoryItem ö=ô[õ];if(ö.Type
.TypeId!="MyObjectBuilder_Component"){continue;}Z ø=null;for(int ù=0;ù<c.Count;ù++){if(c[ù].È.Equals(ö.Type)){ø=c[ù];
break;}}if(ø==null){c.Add(new Z(ö.Type,ö.Amount));}else{ø.É+=ö.Amount;}}}}}class ú{public string s;public IMyProjector Î;}
SortedDictionary<string,MyFixedPoint>Í(IMyProjector û){if(!û.IsProjecting){return new SortedDictionary<string,MyFixedPoint>();}
SortedDictionary<string,MyFixedPoint>Ï=new SortedDictionary<string,MyFixedPoint>();foreach(var ü in û.RemainingBlocksPerType){if(ü.Value
<=0){continue;}string ý=ü.Key.ToString();int[]þ;if(!ÿ.Ā(ý,out þ)){e.Add(ý);continue;}for(int ā=0;ā<þ.Length;ā+=2){string ă
=ÿ.Ă(þ[ā]);MyFixedPoint Ą=(MyFixedPoint)þ[ā+1]*ü.Value;if(Ï.ContainsKey(ă)){Ï[ă]+=Ą;}else{Ï.Add(ă,Ą);}}}foreach(
KeyValuePair<string,MyFixedPoint>ą in Ï){MyItemType Ć=MyItemType.MakeComponent(ą.Key);Z ć=null;for(int Ç=0;Ç<d.Count;Ç++){if(d[Ç].È.
Equals(Ć)){ć=d[Ç];break;}}if(ć==null){d.Add(new Z(Ć,ą.Value));}else{ć.É+=ą.Value;}}f=e.Count>0;return Ï;}List<h>Â(List<string>
Á){List<IMyProjector>Ĉ=new List<IMyProjector>();F.GetBlocksOfType(Ĉ);List<ú>ĉ=new List<ú>();for(int Ċ=0;Ċ<Ĉ.Count;Ċ++){
IMyProjector û=Ĉ[Ċ];if(string.IsNullOrWhiteSpace(û.CustomData)||û.CustomData.IndexOf("[Printer]",StringComparison.OrdinalIgnoreCase)
<0){continue;}MyIni ċ=new MyIni();MyIniParseResult Č;if(!ċ.TryParse(û.CustomData,out Č)){Á.Add(û.CustomName+
" ha Custom Data INI non valido: "+Č.ToString());continue;}string ß=ċ.Get("Printer","name").ToString().Trim();if(string.IsNullOrEmpty(ß)){Á.Add(û.
CustomName+" non ha un valore [Printer] name.");continue;}if(ß.IndexOfAny(new char[]{'[',']','=','\r','\n'})>=0){Á.Add(û.
CustomName+" ha un name non valido: "+ß);continue;}string č;if(!Ď(ċ,out č)){Á.Add(û.CustomName+
" ha parametri [Printer] non validi: "+č);continue;}ĉ.Add(new ú{s=ß,Î=û});}Dictionary<string,int>ď=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase
);Dictionary<long,int>Đ=new Dictionary<long,int>();for(int đ=0;đ<ĉ.Count;đ++){ú Ē=ĉ[đ];int ē;ď.TryGetValue(Ē.s,out ē);ď[Ē
.s]=ē+1;long Ĕ=Ē.Î.CubeGrid.EntityId;Đ.TryGetValue(Ĕ,out ē);Đ[Ĕ]=ē+1;}List<h>Ã=new List<h>();for(int đ=0;đ<ĉ.Count;đ++){ú
Ē=ĉ[đ];if(ď[Ē.s]>1){Á.Add("nome stampante duplicato '"+Ē.s+"'.");continue;}if(Đ[Ē.Î.CubeGrid.EntityId]>1){Á.Add(
"più proiettori configurati condividono la stessa griglia ("+Ē.s+").");continue;}h m;if(!k.TryGetValue(Ē.s,out m)){m=new h(Ē.s,Ē.Î);m.n=ã(Ē.s,ĉ.Count);è(Ē.s,m.w);m.ĕ=m.n==state.
waitForWelding;m.Ė();k.Add(Ē.s,m);}m.Î=Ē.Î;Ã.Add(m);}return Ã;}static bool Ď(MyIni R,out string ė){ė=null;if(R.ContainsKey("Printer",
"componentStockThreshold")){int Ę;if(!int.TryParse(R.Get("Printer","componentStockThreshold").ToString(),out Ę)||Ę<0){ė=
"componentStockThreshold deve essere un intero non negativo.";return false;}}string[]ę=new string[]{"rotorVelocityRPM","pistonWorkingVelocity","pistonHomingVelocity"};for(int Ě=0;Ě<
ę.Length;Ě++){string ě=ę[Ě];if(!R.ContainsKey("Printer",ě)){continue;}float Ĝ=R.Get("Printer",ě).ToSingle(float.NaN);if(
float.IsNaN(Ĝ)||float.IsInfinity(Ĝ)||Ĝ<=0){ė=ě+" deve essere un numero finito maggiore di zero.";return false;}}if(R.Get(
"Printer","type").ToString()!="rotor"){string[]ĝ=new string[]{"minXStep","minYStep"};string[]Ğ=new string[]{"maxXStep","maxYStep"
};for(int ğ=0;ğ<ĝ.Length;ğ++){int Ġ=0;int ġ=0;bool Ģ=R.ContainsKey("Printer",ĝ[ğ]);bool ģ=R.ContainsKey("Printer",Ğ[ğ]);
if(Ģ&&(!int.TryParse(R.Get("Printer",ĝ[ğ]).ToString(),out Ġ)||Ġ<0)){ė=ĝ[ğ]+" deve essere un intero non negativo.";return
false;}if(ģ&&(!int.TryParse(R.Get("Printer",Ğ[ğ]).ToString(),out ġ)||ġ<0)){ė=Ğ[ğ]+" deve essere un intero non negativo.";
return false;}if(Ģ&&ģ&&Ġ>ġ){ė=ĝ[ğ]+" non può superare "+Ğ[ğ]+".";return false;}}}return true;}class h{public string s;public
IMyProjector Î;public state n;float Ĥ=Program.C;public int Ñ=Program.A;float ĥ=Program.B,Ħ=Program.D,ħ=0,Ĩ=0;HashSet<Vector3I>ĩ=new
HashSet<Vector3I>(),Ī=new HashSet<Vector3I>();HashSet<MyItemType>ī=new HashSet<MyItemType>();Dictionary<string,int>Ĭ=new
Dictionary<string,int>();TimeSpan ĭ;bool Į;public bool ĕ;public int[]w=new int[]{0,0,0};int į=0;int[]ġ=new int[]{0,0,0};List<
IMyShipWelder>İ=new List<IMyShipWelder>();List<IMyLightingBlock>ı=new List<IMyLightingBlock>();List<IMySensorBlock>Ĳ=new List<
IMySensorBlock>();ĳ Ĵ,ĵ,Ķ;ķ ĸ;float[]Ĺ=new float[3]{0f,0f,0f};typePrinter ĺ=typePrinter.axis;List<Vector2>Ļ=new List<Vector2>();int?ļ,
Ľ,ľ,Ŀ;public List<IMyTerminalBlock>Ô=null,Õ=null;HashSet<string>ŀ=new HashSet<string>();public h(string Ł,IMyProjector û)
{this.s=Ł;this.Î=û;ł();}public void ì(){if(!ł()){this.n=state.error;this.Ń(false);return;}this.n=state.start;this.Ė();ń(
this.ĥ);this.Ņ();this.Ń(true);this.Ø();this.Ĳ.ForEach(ņ=>ņ.Enabled=true);if(this.ĺ==typePrinter.axis){Ň();this.ġ[0]=this.Ļ.
Count;this.ġ[1]=0;this.ġ[2]=ň();if(this.w[0]<=0){this.w[0]=1;this.w[1]=0;this.w[2]=this.ġ[2];}else{this.w[0]=Math.Min(this.w[
0],this.Ļ.Count);this.w[1]=0;this.w[2]=Math.Max(0,Math.Min(this.w[2],this.ġ[2]));}}else{float ŉ=this.w[0]*this.Ĩ;this.ġ[0
]=(int)(this.Ķ?.Ŋ??0/Ĩ);if(this.Ķ!=null){this.Ķ.ŋ=this.ĥ;Ō(ŉ);}else P.S("pistonZ not found");if(this.ĵ!=null){this.ĵ.ŋ=
this.ĥ;this.ĵ.ō();}else P.S("pistonY not found");if(this.ĸ!=null){this.ĸ.Ŏ(this.Ĥ);this.ħ=this.ĸ.ŏ;}else P.S(
"rotorX not found");}}bool ł(){MyIni R=Ő(this.Î);if(R==null){return false;}string ő;if(!Program.Ď(R,out ő)){P.S(s+
" ha parametri [Printer] non validi: "+ő);return false;}typePrinter Œ=R.Get("Printer","type").ToString()=="rotor"?typePrinter.rotor:typePrinter.axis;int œ=R.
Get("Printer","componentStockThreshold").ToInt32(Program.A);float Ŕ=R.Get("Printer","rotorVelocityRPM").ToSingle(3f);float?
Ŗ=ŕ(R,"pistonWorkingVelocity");float?ŗ=ŕ(R,"pistonHomingVelocity");float Ř=R.Get("Printer","step").ToSingle(2.5f);if(Ř<=0
||float.IsNaN(Ř)||float.IsInfinity(Ř)){Ř=2.5f;}float[]ř=new float[3]{0f,0f,0f};string[]Ś=new string[]{"x","y","z"};for(int
u=0;u<Ś.Length;u++){float ś=R.Get("Printer","gap"+Ś[u]).ToSingle(-1f);if(ś>0)ř[u]=ś;}int?ŝ=Ŝ(R,"minXStep");int?Ş=Ŝ(R,
"maxXStep");int?ş=Ŝ(R,"minYStep");int?Š=Ŝ(R,"maxYStep");bool š=this.ĺ!=Œ||this.Ĩ!=Ř||this.ļ!=ŝ||this.Ľ!=Ş||this.ľ!=ş||this.Ŀ!=Š;
for(int u=0;u<this.Ĺ.Length;u++){š|=this.Ĺ[u]!=ř[u];}if(this.Ñ!=œ){this.ī.Clear();}if(š){this.w=new int[]{0,0,0};}this.ĺ=Œ;
this.Ñ=œ;this.Ĥ=Ŕ;this.ĥ=Ŗ??B;this.Ħ=ŗ??D;this.Ĩ=Ř;this.Ĺ=ř;this.ļ=ŝ;this.Ľ=Ş;this.ľ=ş;this.Ŀ=Š;this.ŀ.Clear();string Ł=R.
Get("Printer","trigger").ToString();IMyTerminalBlock Ţ=F.GetBlockWithName(Ł);if(Ţ==null){this.Ô=ţ(Ł);}else{this.Ô=new List<
IMyTerminalBlock>();this.Ô.Add(Ţ);}Ł="";Ţ=null;Ł=R.Get("Printer","antiTrigger").ToString();Ţ=F.GetBlockWithName(Ł);if(Ţ==null){this.Õ=ţ(
Ł);}else{this.Õ=new List<IMyTerminalBlock>();this.Õ.Add(Ţ);}return true;}public void î(){this.n=state.goHome;this.w=new
int[]{0,0,0};this.Ń(false);this.Ĳ.ForEach(ņ=>ņ.Enabled=false);this.ĩ.Clear();this.Ī.Clear();this.ī.Clear();this.ĭ=TimeSpan.
Zero;this.ĕ=false;ń(this.Ħ);if(this.ĺ==typePrinter.axis){Vector2 ť=Ť();this.Ĵ?.Ŧ(ť.X-this.Ĺ[0]);this.ĵ?.Ŧ(ť.Y-this.Ĺ[1]);
this.Ķ?.Ŧ(0);}else{this.ĵ?.ŧ();this.ĸ?.Ũ();}}public void í(){this.n=state.pause;this.Ø();this.Ĵ?.Ũ();this.ĵ?.Ũ();this.Ķ?.Ũ()
;this.ĸ?.Ũ();}public bool ï(int ũ){if(this.ĺ!=typePrinter.axis){P.S(
"I comandi nextz e prevz sono disponibili solo per stampanti axis.");return false;}if(this.Ķ==null){this.Ė();}if(this.Ķ==null){P.S(s+": pistone Z non trovato.");return false;}if(this.Ļ.
Count==0){Ň();}this.ġ[0]=this.Ļ.Count;this.ġ[1]=0;int Ū=ň();this.ġ[2]=Ū;int ū=Math.Max(0,Math.Min(this.w[2],Ū));this.w[2]=ū;
int Ŭ=Math.Max(0,Math.Min(ū+ũ,Ū));if(Ŭ==ū){P.Þ(s+": piano Z già al limite "+ū+".","printer");return false;}this.w[0]=1;this
.w[1]=0;this.w[2]=Ŭ;U.Ù(s+": piano Z "+Ŭ+"/"+Ū+".");return true;}public void Ó(){this.Ø();bool ŭ=false;for(int u=0;u<3;u
++)U.Ù("step["+u+"]: "+(this.ĺ==typePrinter.axis?this.ġ[u]-this.w[u]:this.w[u]));int Ů=0,ů=0;if(Ů>0){U.Ù("advancement:"+(ů
*100/Ů)+"%");}if(this.į>0&&this.Î.IsProjecting){int Ű=0;foreach(var ü in this.Î.RemainingBlocksPerType){if(ü.Value>0){Ű+=
ü.Value;}}int ű=Math.Max(0,this.į-Ű);int Ų=Math.Min(100,(int)((double)ű*100/this.į));U.Ù("printing completed: "+Ų+"%");}
if(this.n==state.error){this.Ĵ?.Ũ();this.ĵ?.Ũ();this.Ķ?.Ũ();this.ĸ?.Ũ();this.Ń(false);if(this.ĺ==typePrinter.axis&&this.Ĩ>
0){this.ġ[2]=ň();float ū=this.Ķ==null?0f:this.Ķ.ų;int Ŵ=(int)Math.Floor((ū+this.Ĺ[2])/this.Ĩ);this.w[2]=Math.Max(0,Math.
Min(Ŵ,this.ġ[2]));}}if(this.n==state.goHome){ń(this.Ħ);if(this.ĺ==typePrinter.axis){Vector2 ť=Ť();ŭ=this.Ķ?.Ŧ(0)??true;ŭ=ŭ
&&(this.ĵ?.Ŧ(ť.Y-this.Ĺ[1])??true);ŭ=ŭ&&(this.Ĵ?.Ŧ(ť.X-this.Ĺ[0])??true);}else{if(this.ĵ!=null){if(this.ĵ.ų==this.ĵ.Ŋ)ŭ=
this.Ķ?.Ŧ(0)??true;}else ŭ=this.Ķ?.Ŧ(0)??true;}if(ŭ)this.n=state.stop;}if(this.n==state.start){if(this.ĺ==typePrinter.axis){
if(this.Ļ.Count==0){Ň();}int ŵ=Math.Max(0,Math.Min(this.w[0]-1,this.Ļ.Count-1));Vector2 Ŷ=this.Ļ[ŵ];float ŷ=this.w[2]*this
.Ĩ-this.Ĺ[2];bool Ÿ=this.Ĵ?.Ŧ(Ŷ.X-this.Ĺ[0])??true;bool Ź=this.ĵ?.Ŧ(Ŷ.Y-this.Ĺ[1])??true;bool ź=Ō(ŷ);ŭ=Ÿ&&Ź&&ź;if(ŭ){if(ŵ
+1<this.Ļ.Count){this.w[0]=ŵ+2;}else if(this.w[2]>0){this.w[0]=1;this.w[2]--;}}}else{if(this.Ķ!=null){ŭ=Ō(this.w[0]*this.
Ĩ);if(this.ĸ!=null){ŭ=ŭ&&(this.ħ>this.ĸ.ŏ);this.ħ=this.ĸ.ŏ;}if(ŭ)this.w[0]++;}}}if(this.n==state.waitForWelding){if(this.
ĺ==typePrinter.axis)this.ĵ?.Ũ();this.Ĵ?.Ũ();this.Ķ?.Ũ();}}public void Ø(){Color Ż;bool I;switch(this.n){case state.goHome
:Ż=new Color(0,255,0);I=true;break;case state.start:Ż=new Color(255,255,0);I=true;break;case state.waitForWelding:Ż=new
Color(255,165,0);I=true;break;case state.pause:Ż=new Color(0,0,255);I=true;break;case state.error:Ż=new Color(255,0,0);I=
false;break;default:this.ı.ForEach(Ø=>Ø.Enabled=false);return;}this.ı.ForEach(Ø=>{Ø.Color=Ż;Ø.BlinkIntervalSeconds=I&&Ø is
IMyInteriorLight?0.5f:0f;Ø.BlinkLength=I?50f:0f;Ø.BlinkOffset=0f;Ø.Enabled=true;});}void Ń(bool ż)=>this.İ.ForEach(Ń=>Ń.Enabled=ż);
public void Ė(){this.İ.Clear();this.ı.Clear();this.Ĳ.Clear();List<IMyTerminalBlock>Ž=Program.ţ(s);if(Ž==null)return;foreach(
IMyTerminalBlock O in Ž){if(O is IMyShipWelder){İ.Add(O as IMyShipWelder);}if(O is IMyLightingBlock){IMyLightingBlock Ø=O as
IMyLightingBlock;ı.Add(Ø);}if(O is IMySensorBlock){this.Ĳ.Add(O as IMySensorBlock);}}Ĵ=Program.ĳ.ž(s+"_px");ĵ=Program.ĳ.ž(s+"_py");Ķ=
Program.ĳ.ž(s+"_pz");ĸ=Program.ķ.ž(s+"_rx");}void Ņ(){ĩ.Clear();Ī.Clear();ĭ=TimeSpan.Zero;List<IMyTerminalBlock>ƀ=Program.ſ(Î.
CubeGrid.EntityId);for(int ñ=0;ñ<ƀ.Count;ñ++){IMySlimBlock O=Î.CubeGrid.GetCubeBlock(ƀ[ñ].Position);if(O==null){continue;}ĩ.Add(
O.Position);if(Ɓ(O)){Ī.Add(O.Position);}}n=Ī.Count>0?state.waitForWelding:state.start;ĕ=n==state.waitForWelding;}public
void Ò(Program Ƃ){if(ƃ()){î();return;}bool Ƅ=n==state.waitForWelding;bool ƅ=false;List<IMyTerminalBlock>ƀ=ſ(Î.CubeGrid.
EntityId);HashSet<Vector3I>Ɔ=new HashSet<Vector3I>();Dictionary<Vector3I,IMySlimBlock>Ƈ=new Dictionary<Vector3I,IMySlimBlock>();
for(int ñ=0;ñ<ƀ.Count;ñ++){IMySlimBlock O=Î.CubeGrid.GetCubeBlock(ƀ[ñ].Position);if(O==null){continue;}Vector3I ƈ=O.
Position;Ɔ.Add(ƈ);Ƈ[ƈ]=O;bool Ɖ=!ĩ.Contains(ƈ);if(Ɖ&&Ɓ(O)){Ī.Add(ƈ);if(!Ƅ){n=state.waitForWelding;ƅ=true;}}}ĩ.Clear();foreach(
Vector3I ƈ in Ɔ){ĩ.Add(ƈ);}if(ƅ){ĭ=TimeSpan.Zero;return;}if(!Ƅ&&n!=state.waitForWelding){return;}if(ĕ){ĕ=false;return;}if(Ƅ){ĭ+=
Ƃ.Runtime.TimeSinceLastRun;if(ĭ.TotalSeconds<5){return;}}bool Ɗ=true;List<Vector3I>ű=new List<Vector3I>();foreach(
Vector3I ƈ in Ī){IMySlimBlock O;if(!Ƈ.TryGetValue(ƈ,out O)){ű.Add(ƈ);continue;}if(Ɓ(O)){Ɗ=false;}else{ű.Add(ƈ);}}for(int ñ=0;ñ<ű
.Count;ñ++){Ī.Remove(ű[ñ]);}if(Ɗ&&Ī.Count==0&&ī.Count==0){n=state.start;ĭ=TimeSpan.Zero;}else if(Ƅ){ĭ=TimeSpan.Zero;}}
public void Ð(SortedDictionary<string,MyFixedPoint>Ï,Dictionary<MyItemType,MyFixedPoint>Æ,MyFixedPoint Ę){if(Ę==(MyFixedPoint)
0){ī.Clear();return;}HashSet<MyItemType>Ƌ=new HashSet<MyItemType>();foreach(KeyValuePair<string,MyFixedPoint>ą in Ï){
MyItemType Ć=MyItemType.MakeComponent(ą.Key);Ƌ.Add(Ć);MyFixedPoint ƌ;if(!Æ.TryGetValue(Ć,out ƌ)){ƌ=0;}if(ƌ<Ę){ī.Add(Ć);}else if(ƌ>
Ę){ī.Remove(Ć);}}List<MyItemType>ƍ=new List<MyItemType>();foreach(MyItemType Ć in ī){if(!Ƌ.Contains(Ć)){ƍ.Add(Ć);}}for(
int ā=0;ā<ƍ.Count;ā++){ī.Remove(ƍ[ā]);}if(ī.Count>0&&n==state.start){n=state.waitForWelding;ĭ=TimeSpan.Zero;}}public void Ú
(){if(this.ī.Count>0){U.Ù(s+": aspettando risorse");foreach(MyItemType Ć in ī){U.Ù(Ć.SubtypeId+"\n");}}}public bool Ë(){
Dictionary<string,int>Ǝ=new Dictionary<string,int>();bool Ì=false;int Ə=0;foreach(var ü in Î.RemainingBlocksPerType){string ý=ü.
Key.ToString();Ǝ[ý]=ü.Value;if(ü.Value>0){Ə+=ü.Value;}}if(į==0&&Ə>0){į=Ə;}if(Į){foreach(KeyValuePair<string,int>Ƒ in Ĭ){int
Ɛ;if(!Ǝ.TryGetValue(Ƒ.Key,out Ɛ)){Ɛ=0;}if(Ɛ<Ƒ.Value){Ì=true;break;}}}Ĭ.Clear();foreach(KeyValuePair<string,int>ƒ in Ǝ){Ĭ.
Add(ƒ.Key,ƒ.Value);}Į=true;return Ì;}bool ƃ(){if(!Î.IsProjecting){return false;}foreach(var ü in Î.RemainingBlocksPerType){
if(ü.Value>0){return false;}}return true;}bool Ɓ(IMySlimBlock O){Dictionary<string,int>Ɠ=new Dictionary<string,int>();O.
GetMissingComponents(Ɠ);return Ɠ.Count>0||!O.IsFullIntegrity;}int ň(){if(this.Ķ==null||this.Ĩ<=0){return 0;}return(int)Math.Floor(this.Ķ.Ŋ/
this.Ĩ);}Vector2 Ť(){if(this.Ļ.Count==0){Ň();}return this.Ļ[0];}void Ň(){this.Ļ.Clear();List<float>ƕ=Ɣ(this.Ĵ?.Ŋ??0f,this.ļ,
this.Ľ,"X");List<float>Ɩ=Ɣ(this.ĵ?.Ŋ??0f,this.ľ,this.Ŀ,"Y");int Ƙ=Ɨ(ƕ,(ƕ[0]+ƕ[ƕ.Count-1])/2f);int ƙ=Ɨ(Ɩ,(Ɩ[0]+Ɩ[Ɩ.Count-1])/
2f);int ƚ=ƕ.Count*Ɩ.Count;HashSet<int>ƛ=new HashSet<int>();int ų=Ƙ;int Ɯ=ƙ;Ɲ(ų,Ɯ,ƕ,Ɩ,ƛ);int[]ƞ=new int[]{1,0,-1,0};int[]Ɵ=
new int[]{0,-1,0,1};int Ơ=1;while(this.Ļ.Count<ƚ){for(int ũ=0;ũ<ƞ.Length;ũ++){for(int ơ=0;ơ<Ơ;ơ++){ų+=ƞ[ũ];Ɯ+=Ɵ[ũ];Ɲ(ų,Ɯ,ƕ,
Ɩ,ƛ);if(this.Ļ.Count==ƚ){return;}}if(ũ%2==1){Ơ++;}}}}void Ɲ(int ų,int Ɯ,List<float>ƕ,List<float>Ɩ,HashSet<int>ƛ){if(ų<0||
ų>=ƕ.Count||Ɯ<0||Ɯ>=Ɩ.Count){return;}int Ƣ=Ɯ*ƕ.Count+ų;if(ƛ.Add(Ƣ)){this.Ļ.Add(new Vector2(ƕ[ų],Ɩ[Ɯ]));}}List<float>Ɣ(
float ƣ,int?Ġ,int?ġ,string Ƥ){List<float>ƥ=new List<float>();ƣ=Math.Max(0f,ƣ);int Ʀ=(int)Math.Floor(ƣ/this.Ĩ);for(int å=0;å<=
Ʀ;å++){ƥ.Add(Math.Min(ƣ,å*this.Ĩ));}if(ƥ[ƥ.Count-1]<ƣ){ƥ.Add(ƣ);}int Ƨ=ƥ.Count-1;if((Ġ.HasValue&&Ġ.Value>Ƨ||ġ.HasValue&&ġ
.Value>Ƨ)&&this.ŀ.Add(Ƥ)){P.Þ(s+": limiti "+Ƥ+" oltre la corsa; uso i passi raggiungibili.","printer");}int ƨ=Math.Max(0,
Math.Min(Ġ??0,Ƨ));int Ʃ=Math.Max(0,Math.Min(ġ??Ƨ,Ƨ));List<float>ƪ=new List<float>();for(int å=ƨ;å<=Ʃ;å++){ƪ.Add(ƥ[å]);}
return ƪ;}int?Ŝ(MyIni R,string ě){if(!R.ContainsKey("Printer",ě)){return null;}return R.Get("Printer",ě).ToInt32(0);}float?ŕ(
MyIni R,string ě){if(!R.ContainsKey("Printer",ě)){return null;}return R.Get("Printer",ě).ToSingle(0f);}void ń(float?ƫ){if(!ƫ.
HasValue){return;}if(this.Ĵ!=null)this.Ĵ.ŋ=ƫ.Value;if(this.ĵ!=null)this.ĵ.ŋ=ƫ.Value;if(this.Ķ!=null)this.Ķ.ŋ=ƫ.Value;}bool Ō(
float Ŷ){if(this.Ķ==null){return true;}float ƭ=Math.Max(this.Ķ.Ƭ,Math.Min(Ŷ,this.Ķ.Ŋ));this.Ń(ƭ<=this.Ķ.ų);return this.Ķ.Ŧ(ƭ)
;}int Ɨ(List<float>ƪ,float Ŷ){int Ʈ=0;float Ư=Math.Abs(ƪ[0]-Ŷ);for(int ư=1;ư<ƪ.Count;ư++){float Ʊ=Math.Abs(ƪ[ư]-Ŷ);if(Ʊ<Ư
){Ʈ=ư;Ư=Ʊ;}}return Ʈ;}}class Z{public MyItemType È;public MyFixedPoint É;public Z(MyItemType ĺ,MyFixedPoint Ą){È=ĺ;É=Ą;}
public override string ToString()=>$"{È.SubtypeId} : {É}";}static string[]Ʋ=new string[]{"|","/","-","\\","|","/","-","\\"};
static int Ƴ=0;const int ƴ=2;class W{List<Ƶ>ƶ=new List<Ƶ>();StringBuilder Ʒ=new StringBuilder();double Ƹ;public W(string Ł,
string ƹ=null){if(string.IsNullOrWhiteSpace(Ł))throw new ArgumentException("A block-name search string is required.","name");ƺ
ƻ=new ƺ();if(!string.IsNullOrWhiteSpace(ƹ)){MyIni Ƽ=new MyIni();MyIniParseResult Č;if(!Ƽ.TryParse(ƹ,out Č)){string ė=
"Invalid common LCD configuration: "+Č.ToString();ƽ(ė);throw new ArgumentException(ė,"customData");}string ƾ;if(!ƿ(Ƽ,ƻ,out ƾ)){ƽ(
"Invalid common LCD configuration: "+ƾ);throw new ArgumentException(ƾ,"customData");}}List<IMyTerminalBlock>ð=new List<IMyTerminalBlock>();F.GetBlocksOfType
(ð,O=>O.CustomName.IndexOf(Ł,StringComparison.OrdinalIgnoreCase)>=0);int ǀ=0;for(int ñ=0;ñ<ð.Count;ñ++){IMyTerminalBlock
O=ð[ñ];ƺ ǂ=ƻ.ǁ();string ǃ=O.CustomData;if(!string.IsNullOrWhiteSpace(ǃ)&&ǃ.IndexOf("[LCD",StringComparison.
OrdinalIgnoreCase)>=0){MyIni Ǆ=new MyIni();MyIniParseResult Č;if(!Ǆ.TryParse(ǃ,out Č)){ƽ("Invalid CustomData on '"+O.CustomName+"': "+Č.
ToString());continue;}string ƾ;if(!ƿ(Ǆ,ǂ,out ƾ)){ƽ("Invalid LCD configuration on '"+O.CustomName+"': "+ƾ);continue;}}
IMyTextSurfaceProvider ǅ=O as IMyTextSurfaceProvider;if(ǅ!=null){int ǆ=ǅ.SurfaceCount;if(ǆ<=0){ƽ("Block '"+O.CustomName+
"' does not provide any text surfaces.");continue;}if(ǂ.Ǉ.HasValue&&(ǂ.Ǉ.Value<0||ǂ.Ǉ.Value>=ǆ)){ƽ("Invalid LCD surface index on '"+O.CustomName+"'.");continue
;}int ǈ=ǂ.Ǉ.HasValue?ǂ.Ǉ.Value:0;int ǉ=ǂ.Ǉ.HasValue?ǈ+1:ǆ;for(int Ǌ=ǈ;Ǌ<ǉ;Ǌ++){IMyTextSurface ǋ=ǅ.GetSurface(Ǌ);if(ǋ==
null){ƽ("Block '"+O.CustomName+"' returned a null text surface at index "+Ǌ+".");continue;}ƶ.Add(new Ƶ(ǋ,ǂ.ǁ(),ǀ++));}}else{
IMyTextSurface ǋ=O as IMyTextSurface;if(ǋ==null){ƽ("Block '"+O.CustomName+"' does not provide a text surface.");continue;}if(ǂ.Ǉ.
HasValue&&ǂ.Ǉ.Value!=0){ƽ("Invalid LCD surface index on '"+O.CustomName+"'.");continue;}ƶ.Add(new Ƶ(ǋ,ǂ.ǁ(),ǀ++));}}if(ƶ.Count==
0)ƽ("No usable text surfaces matched '"+Ł+"'.");}public void Ù(string ǌ,bool Ǎ=false){if(Ǎ){Ʒ.Clear();ǎ();}Ʒ.Append(ǌ??
string.Empty);Ǐ();}public void º(){Ʒ.Clear();Ǐ();}public bool Û{get{for(int u=0;u<ƶ.Count;u++){if(ƶ[u].ǐ.Ǒ||ƶ[u].ǐ.ǒ)return
true;}return false;}}public void Ý(double Ǔ){if(double.IsNaN(Ǔ)||double.IsInfinity(Ǔ)||Ǔ<0)throw new ArgumentException(
"Elapsed time must be a non-negative finite value.","elapsedSeconds");if(Ǔ==0||ƶ.Count==0)return;bool ǔ=false;for(int u=0;u<ƶ.Count;u++){if(ƶ[u].ǐ.ǒ){ǔ=true;break;}}if(ǔ&&
Ʋ!=null&&Ʋ.Length>0){Ƹ+=Ǔ*ƴ;int Ǖ=(int)Math.Floor(Ƹ);if(Ǖ>0){Ƹ-=Ǖ;Ƴ=(Ƴ+Ǖ%Ʋ.Length)%Ʋ.Length;}}for(int u=0;u<ƶ.Count;u++){
if(ƶ[u].ǐ.Ǒ)ƶ[u].ǖ+=Ǔ*2.0;}Ǐ();}void Ǐ(){if(ƶ.Count==0)return;string[]ǘ=Ǘ(Ʒ.ToString());List<Ƶ>Ǚ=new List<Ƶ>();for(int u=0
;u<ƶ.Count;u++){Ƶ ǚ=ƶ[u];if(string.Equals(ǚ.ǐ.Ǜ,"split",StringComparison.OrdinalIgnoreCase)){Ǚ.Add(ǚ);}else{string[]ǝ=ǚ.ǐ
.ǒ?ǜ(ǘ):ǘ;Ǟ ǟ=new Ǟ();List<string>ǡ=Ǡ(ǝ,ǟ,ǚ,int.MaxValue);Ǣ(ǚ,ǡ,ǚ.ǐ.Ǒ);}}Ǚ.Sort(delegate(Ƶ ǣ,Ƶ Ǥ){int Ǧ=ǣ.ǐ.ǥ.CompareTo(Ǥ
.ǐ.ǥ);return Ǧ!=0?Ǧ:ǣ.ǧ.CompareTo(Ǥ.ǧ);});Ǟ Ǩ=new Ǟ();for(int u=0;u<Ǚ.Count;u++){Ƶ ǚ=Ǚ[u];int ǫ=ǩ(ǚ).Ǫ;bool Ǭ=u==Ǚ.Count-
1;bool ǭ=Ǭ&&ǚ.ǐ.Ǒ;int Ǯ=ǭ?int.MaxValue:ǫ;bool ǯ=ǚ.ǐ.ǒ;if(ǯ&&!ǭ)Ǯ--;List<string>ǡ=Ǡ(ǘ,Ǩ,ǚ,Ǯ);if(ǯ)ǡ.Insert(0,ǰ());Ǣ(ǚ,ǡ,ǭ)
;}}void Ǣ(Ƶ ǚ,List<string>ǡ,bool Ǳ){ǲ ǳ=ǩ(ǚ);bool Ǵ=ǡ.Count>ǳ.Ǫ;if(!Ǳ)ǚ.ǖ=0;else if(Ǵ)ǚ.ǖ%=ǡ.Count;int ǵ=Ǳ&&Ǵ?(int)Math.
Floor(ǚ.ǖ):0;List<string>Ƕ=new List<string>();for(int u=0;u<ǳ.Ǫ;u++){int Ƿ=ǵ+u;if(Ǳ&&Ǵ)Ƿ%=ǡ.Count;if(Ƿ<ǡ.Count)Ƕ.Add(ǡ[Ƿ]);}
if(ǚ.ǐ.Ǹ==1){ǚ.Ǉ.ContentType=ContentType.TEXT_AND_IMAGE;ǚ.Ǉ.WriteText(string.Join("\n",Ƕ.ToArray()),false);return;}ǚ.Ǉ.
ContentType=ContentType.SCRIPT;Vector2 ǹ=ǚ.Ǉ.TextureSize;float Ǻ=ǚ.Ǉ.TextPadding/100f;float ǻ=(ǹ.X-ǚ.Ǉ.SurfaceSize.X)/2f+ǚ.Ǉ.
SurfaceSize.X*Ǻ;float Ǽ=(ǹ.Y-ǚ.Ǉ.SurfaceSize.Y)/2f+ǚ.Ǉ.SurfaceSize.Y*Ǻ;float Ǿ=ǳ.ǽ;float Ȁ=ǳ.ǿ;using(var ȁ=ǚ.Ǉ.DrawFrame()){for(int
u=0;u<Ƕ.Count;u++){int ȃ=u/ǳ.Ȃ;int Ȅ=u%ǳ.Ȃ;MySprite ȅ=MySprite.CreateText(Ƕ[u],ǚ.Ǉ.Font,Color.White,ǚ.Ǉ.FontSize,
TextAlignment.LEFT);ȅ.Position=new Vector2(ǻ+ȃ*Ǿ,Ǽ+Ȅ*Ȁ);ȁ.Add(ȅ);}}}List<string>Ǡ(string[]ǘ,Ǟ Ǩ,Ƶ ǚ,int Ȇ){List<string>Q=new List<
string>();ǲ ǳ=ǩ(ǚ);float ȇ=ǳ.ǽ;while(Ǩ.Ȉ<ǘ.Length&&Q.Count<Ȇ){string ȉ=ǘ[Ǩ.Ȉ];if(ȉ.Length==0||Ǩ.Ȋ>=ȉ.Length){Q.Add(string.
Empty);Ǩ.Ȉ++;Ǩ.Ȋ=0;continue;}int ȋ;string ȍ=Ȍ(ȉ,Ǩ.Ȋ,ȇ,ǚ.Ǉ,out ȋ);Q.Add(ȍ);Ǩ.Ȋ+=ȋ;if(Ǩ.Ȋ>=ȉ.Length){Ǩ.Ȉ++;Ǩ.Ȋ=0;}}return Q;}
string Ȍ(string ǌ,int ì,float Ȏ,IMyTextSurface ǋ,out int ȋ){int Ȑ=ȏ(ǌ,ì,Ȏ,ǋ);if(Ȑ<=0)Ȑ=1;int ȑ=ì+Ȑ;if(ȑ<ǌ.Length){int Ȓ=-1;for
(int u=ȑ-1;u>ì;u--){if(char.IsWhiteSpace(ǌ[u])){Ȓ=u;break;}}if(Ȓ>ì)ȑ=Ȓ;}string Q=ǌ.Substring(ì,ȑ-ì).TrimEnd();int ȓ=ȑ;
while(ȓ<ǌ.Length&&char.IsWhiteSpace(ǌ[ȓ]))ȓ++;ȋ=ȓ-ì;return Q;}int ȏ(string ǌ,int ì,float Ȏ,IMyTextSurface ǋ){int Ȕ=0;int ȕ=ǌ.
Length-ì;while(Ȕ<ȕ){int Ȗ=Ȕ+(ȕ-Ȕ+1)/2;StringBuilder Ē=new StringBuilder(ǌ.Substring(ì,Ȗ));Vector2 ȗ=ǋ.MeasureStringInPixels(Ē,
ǋ.Font,ǋ.FontSize);if(ȗ.X<=Ȏ)Ȕ=Ȗ;else ȕ=Ȗ-1;}return Ȕ;}ǲ ǩ(Ƶ ǚ){IMyTextSurface ǋ=ǚ.Ǉ;float Ǻ=ǋ.TextPadding/100f;float Ș=ǋ
.SurfaceSize.X*(1f-2f*Ǻ);float ș=ǋ.SurfaceSize.Y*(1f-2f*Ǻ);float Ȏ=ǚ.ǐ.Ǹ==2?Ș/2f:Ș;Vector2 Ț=ǋ.MeasureStringInPixels(new
StringBuilder("Ag"),ǋ.Font,ǋ.FontSize);float Ȁ=Ț.Y;if(Ȏ<=0||ș<=0||Ȁ<=0)throw new InvalidOperationException(
"The LCD surface has no usable text area.");int ț=Math.Max(1,(int)Math.Floor(ș/Ȁ));return new ǲ(Ȏ,Ȁ,ț,ț*ǚ.ǐ.Ǹ);}string[]Ǘ(string ǌ)=>ǌ.Replace("\r\n","\n").
Replace('\r','\n').Split('\n');string[]ǜ(string[]ǡ){string[]Ȝ=new string[ǡ.Length+1];Ȝ[0]=ǰ();Array.Copy(ǡ,0,Ȝ,1,ǡ.Length);
return Ȝ;}string ǰ(){if(Ʋ==null||Ʋ.Length==0)throw new InvalidOperationException("The LCD blink character sequence is empty.")
;int ȝ=((Ƴ%Ʋ.Length)+Ʋ.Length)%Ʋ.Length;return Ʋ[ȝ];}void ǎ(){for(int u=0;u<ƶ.Count;u++)ƶ[u].ǖ=0;}static bool ƿ(MyIni R,ƺ
ǂ,out string ė){ė=null;string Ĝ;if(R.ContainsKey("LCD","mode")){Ĝ=R.Get("LCD","mode").ToString().Trim();if(!string.Equals
(Ĝ,"mirror",StringComparison.OrdinalIgnoreCase)&&!string.Equals(Ĝ,"split",StringComparison.OrdinalIgnoreCase)){ė=
"mode must be 'mirror' or 'split'.";return false;}ǂ.Ǜ=Ĝ;}if(R.ContainsKey("LCD","columns")){int Ȟ;Ĝ=R.Get("LCD","columns").ToString().Trim();if(!int.
TryParse(Ĝ,out Ȟ)||(Ȟ!=1&&Ȟ!=2)){ė="columns must be 1 or 2.";return false;}ǂ.Ǹ=Ȟ;}if(R.ContainsKey("LCD","number")){int ȟ;Ĝ=R.
Get("LCD","number").ToString().Trim();if(!int.TryParse(Ĝ,out ȟ)){ė="number must be an integer.";return false;}ǂ.ǥ=ȟ;}if(R.
ContainsKey("LCD","surface")){int ǋ;Ĝ=R.Get("LCD","surface").ToString().Trim();if(!int.TryParse(Ĝ,out ǋ)||ǋ<0){ė=
"surface must be a non-negative zero-based index.";return false;}ǂ.Ǉ=ǋ;}if(R.ContainsKey("LCD","scrolling")){bool Ǳ;Ĝ=R.Get("LCD","scrolling").ToString().Trim();if(!bool.
TryParse(Ĝ,out Ǳ)){ė="scrolling must be true or false.";return false;}ǂ.Ǒ=Ǳ;}if(R.ContainsKey("LCD","blink")){bool I;Ĝ=R.Get(
"LCD","blink").ToString().Trim();if(!bool.TryParse(Ĝ,out I)){ė="blink must be true or false.";return false;}ǂ.ǒ=I;}return
true;}static void ƽ(string Ƞ){if(P!=null)P.S(Ƞ);else if(E!=null)E(Ƞ);else throw new InvalidOperationException(Ƞ);}sealed
class ƺ{public string Ǜ="mirror";public int Ǹ=1,ǥ=1;public int?Ǉ;public bool Ǒ,ǒ;public ƺ ǁ()=>new ƺ{Ǜ=Ǜ,Ǹ=Ǹ,ǥ=ǥ,Ǉ=Ǉ,Ǒ=Ǒ,ǒ=ǒ}
;}sealed class Ƶ{public IMyTextSurface Ǉ;public ƺ ǐ;public readonly int ǧ;public double ǖ;public Ƶ(IMyTextSurface ǋ,ƺ ǂ,
int ǀ){Ǉ=ǋ;ǐ=ǂ;ǧ=ǀ;}}sealed class Ǟ{public int Ȉ,Ȋ;}sealed class ǲ{public readonly float ǽ,ǿ;public readonly int Ȃ,Ǫ;public
ǲ(float Ȏ,float Ȁ,int ț,int ǫ){ǽ=Ȏ;ǿ=Ȁ;Ȃ=ț;Ǫ=ǫ;}}}class ĳ{List<ȡ>Ȣ=new List<ȡ>();float ȣ;public float ŋ{get{return ȣ;}set
{ȣ=value;for(int u=0;u<this.Ȣ.Count;u++){this.Ȣ[u].ŋ=value;for(int Ȥ=0;Ȥ<this.Ȣ[u].ȥ.Count;Ȥ++){this.Ȣ[u].ȥ[Ȥ].ŋ=value;}}
}}public float ų{get{float Ȧ=0;foreach(ȡ ŋ in this.Ȣ)Ȧ+=ŋ.ų;return Ȧ;}}public float Ŋ=0,Ƭ=0;String Ł;bool ȧ=true;static
bool Ȩ=false;ĳ(String Ł,float ȩ=-1,float Ȫ=-1,bool ȫ=false){this.Ł=Ł;IMyPistonBase Ȭ=(IMyPistonBase)F.GetBlockWithName(Ł);
List<IMyTerminalBlock>ȭ;if(Ȭ==null){ȭ=ţ(Ł);if((ȭ==null)||(ȭ.Count==0)){if(!ȫ){throw new System.InvalidOperationException("'"
+Ł+"' not found");}else{return;}}foreach(IMyTerminalBlock Ȯ in ȭ){if(!(Ȯ is IMyPistonBase))throw new System.
InvalidOperationException("'"+Ȯ.CustomName+"' is not a piston");}}else{if(Ȭ is IMyPistonBase)ȭ=new List<IMyTerminalBlock>();else throw new System
.InvalidOperationException("'"+Ł+"' is not a piston");ȭ.Add(Ȭ);}if(Ȫ<0)Ȫ=(ȭ[0]as IMyPistonBase).HighestPosition*ȭ.Count;
if(ȩ<0)ȩ=(ȭ[0]as IMyPistonBase).LowestPosition;this.Ŋ=Ȫ;this.Ƭ=ȩ;foreach(IMyTerminalBlock Ȯ in ȭ){float ȯ=Ȫ;if(Ȫ>(Ȯ as
IMyPistonBase).HighestPosition){ȯ=(Ȯ as IMyPistonBase).HighestPosition;Ȫ-=(Ȯ as IMyPistonBase).HighestPosition;}MyIni R=Ő(Ȯ);bool Ȱ=R
!=null&&R.Get("Piston","reverse").ToBoolean(false);ȡ ȱ=new ȡ(Ȯ as IMyPistonBase,ȩ,ȯ,Ȱ,R);string Ȳ=R==null?"":R.Get(
"Piston","parallel").ToString().Trim();if(!string.IsNullOrEmpty(Ȳ)){if(ĳ.Ȩ)P.Þ("parallel '"+Ȳ+"'");IMyPistonBase ȳ=(
IMyPistonBase)F.GetBlockWithName(Ȳ);List<IMyTerminalBlock>ȴ;if(ȳ==null){ȴ=ţ(Ȳ);}else{ȴ=new List<IMyTerminalBlock>();ȴ.Add(ȳ);}if(ȴ==
null)P.S(Ȳ+" not found");else foreach(IMyTerminalBlock ȵ in ȴ){MyIni ȶ=Ő(ȵ);bool ȷ=ȶ!=null&&ȶ.Get("Piston","reverse").
ToBoolean(false);ȱ.ȥ.Add(new ȡ(ȵ as IMyPistonBase,ȩ,ȯ,ȷ,ȶ));}}if(ȱ.ŋ!=0)this.ŋ=ȱ.ŋ;this.Ƭ+=ȱ.ȩ-ȩ;this.Ŋ+=ȱ.Ȫ-ȯ;this.Ȣ.Add(ȱ);}if(
ĳ.Ȩ){P.Þ("'"+this.Ł+"' x='"+this.ų+"'");P.Þ("limit "+this.Ƭ+"->"+this.Ŋ);}}public static ĳ ž(string Ł,float ȩ=-1,float Ȫ=
-1){ĳ ȸ=new ĳ(Ł,ȩ,Ȫ,ȫ:true);return ȸ.Ȣ.Count==0?null:ȸ;}public void ŧ(){if(this.ŋ<0)this.ŋ=-this.ŋ;this.Ŏ(this.ŋ);}public
void ō(){if(this.ŋ>0)this.ŋ=-this.ŋ;this.Ŏ(this.ŋ);}void Ŏ(float ŋ){float ȹ=ŋ;int ì=0;int Ĩ=1;bool ŭ=true,Ⱥ=true;if(ŋ<0){ì=
this.Ȣ.Count-1;Ĩ=-1;Ⱥ=false;}for(int u=ì;((u<this.Ȣ.Count)&&(u>=0));u+=Ĩ){if(Ⱥ){if((ŭ||!this.ȧ)&&(this.Ȣ[u].ų<this.Ȣ[u].Ȫ)){
ŭ=false;ȹ=ŋ;}else ȹ=0;}else{if((ŭ||!this.ȧ)&&(this.Ȣ[u].ų>this.Ȣ[u].ȩ)){ŭ=false;ȹ=ŋ;}else ȹ=0;}this.Ȣ[u].Ŏ(ȹ);for(int Ȼ=0
;Ȼ<this.Ȣ[u].ȥ.Count;Ȼ++)this.Ȣ[u].ȥ[Ȼ].Ŏ(ȹ);}if(ĳ.Ȩ)P.Þ("Piston "+this.Ł+" on at V "+ŋ);}public void Ũ(){for(int u=0;u<
this.Ȣ.Count;u++){this.Ȣ[u].Ũ();for(int Ȼ=0;Ȼ<this.Ȣ[u].ȥ.Count;Ȼ++)this.Ȣ[u].ȥ[Ȼ].Ũ();}if(ĳ.Ȩ)P.Þ("Piston "+this.Ł+" off");
}public bool Ŧ(float ų){if(ĳ.Ȩ)P.Þ("go at "+ų+" position");bool ŭ=true;for(int u=0;u<this.Ȣ.Count;u++){float ȼ=0;if((ų<=
this.Ȣ[u].Ȫ)&&(ų>=0)){ȼ=ų;}else{if(ų<0)ȼ=0;else ȼ=this.Ȣ[u].Ȫ;}ų-=this.Ȣ[u].Ȫ;ŭ=ŭ&&this.Ȣ[u].Ŧ(ȼ);for(int Ȼ=0;Ȼ<this.Ȣ[u].ȥ.
Count;Ȼ++){bool Ƚ=this.Ȣ[u].ȥ[Ȼ].Ŧ(ȼ);ŭ=ŭ&&Ƚ;}}return ŭ;}}class ȡ{IMyPistonBase Ȣ;bool Ȱ=false;public float ų{get{float Ȭ=((
float)Math.Round(this.Ȣ.CurrentPosition*10)/10);if(this.Ȱ)Ȭ=this.Ȫ-Ȭ;return Ȭ;}}public float ŋ=0;public List<ȡ>ȥ=new List<ȡ>(
);public readonly float Ȫ,ȩ;public ȡ(IMyPistonBase ȱ,float ȩ=-1,float Ȫ=-1,bool Ȱ=false,MyIni R=null){this.Ȣ=ȱ;this.Ȱ=Ȱ;
float Ⱦ=ȩ;float ȿ=Ȫ;float ɀ=ȩ;float Ɂ=Ȫ;bool ɂ=false;bool Ƀ=false;if(R!=null&&R.ContainsKey("Piston","min")){string Ĝ=R.Get(
"Piston","min").ToString().Trim();ɀ=R.Get("Piston","min").ToSingle(float.NaN);if(!float.IsNaN(ɀ)&&!float.IsInfinity(ɀ)){ɂ=true;}
else{P.S("Invalid Piston min on '"+ȱ.CustomName+"': "+Ĝ);ɀ=Ⱦ;}}if(R!=null&&R.ContainsKey("Piston","max")){string Ĝ=R.Get(
"Piston","max").ToString().Trim();Ɂ=R.Get("Piston","max").ToSingle(float.NaN);if(!float.IsNaN(Ɂ)&&!float.IsInfinity(Ɂ)){Ƀ=true;}
else{P.S("Invalid Piston max on '"+ȱ.CustomName+"': "+Ĝ);Ɂ=ȿ;}}if(ɂ&&(ɀ<ȱ.LowestPosition||ɀ>ȱ.HighestPosition)){P.S(
"Piston min is outside the physical limits on '"+ȱ.CustomName+"'.");ɀ=Ⱦ;ɂ=false;}if(Ƀ&&Ɂ<ȱ.LowestPosition){P.S("Piston max is below the physical minimum on '"+ȱ.
CustomName+"'.");Ɂ=ȿ;Ƀ=false;}if(Ƀ&&Ɂ>ȱ.HighestPosition){P.S("Piston max exceeds the physical limit on '"+ȱ.CustomName+
"' and will be clamped.");}if((ɂ||Ƀ)&&ɀ>Ɂ){P.S("Piston min is greater than max on '"+ȱ.CustomName+"'; using inherited limits.");ɀ=Ⱦ;Ɂ=ȿ;}ȩ=ɀ;Ȫ=Ɂ
;if(Ȫ<0)Ȫ=ȱ.HighestPosition;if(ȩ<0)ȩ=ȱ.LowestPosition;if(Ȫ>ȱ.HighestPosition)Ȫ=ȱ.HighestPosition;this.Ȣ.MaxLimit=Ȫ;this.Ȣ
.MinLimit=ȩ;this.ȩ=ȩ;this.Ȫ=Ȫ;if(this.Ȱ)this.ŋ=-ȱ.Velocity;else ŋ=ȱ.Velocity;}public void Ŏ(float ŋ){this.Ȣ.Enabled=true;
if(this.Ȱ)this.Ȣ.Velocity=-ŋ;else this.Ȣ.Velocity=ŋ;this.ŋ=ŋ;}public void Ũ()=>this.Ȣ.Enabled=false;public bool Ŧ(float ų)
{if(ų<this.ȩ)ų=this.ȩ;if(ų>this.Ȫ)ų=this.Ȫ;if(ų==this.ų)this.Ȣ.Enabled=false;else{if(this.Ȱ)ų=this.Ȫ-ų;this.Ȣ.Enabled=
true;this.Ȣ.MoveToPosition(ų,Math.Abs(this.ŋ));}return(ų==this.ų);}}class ķ{String Ł;List<Ʉ>Ȣ=new List<Ʉ>();public int ŏ=>
this.Ȣ[this.Ʌ].ŏ;float ȣ;float ŋ{get{return ȣ;}set{ȣ=value;for(int u=0;u<this.Ȣ.Count;u++)this.Ȣ[u].ŋ=value;}}static bool Ɇ=
false;int Ʌ=0;ķ(String Ł,int ȩ=-361,int Ȫ=361,bool ȫ=false){this.Ł=Ł;IMyMotorStator Ȭ=(IMyMotorStator)F.GetBlockWithName(Ł);
if(Ȭ==null){List<IMyTerminalBlock>ɇ=ţ(Ł);if(ɇ==null){if(!ȫ){throw new System.InvalidOperationException("'"+Ł+"' not found"
);}else{return;}}for(int u=0;u<ɇ.Count;u++){IMyMotorStator Ɉ=ɇ[u]as IMyMotorStator;MyIni R=Ő(Ɉ);if(R!=null&&R.Get("Rotor"
,"main").ToBoolean(false))this.Ʌ=u;this.Ȣ.Add(new Ʉ(Ɉ,ȩ,Ȫ,R));}this.ŋ=this.Ȣ[this.Ʌ].ŋ;}else{this.Ȣ.Add(new Ʉ(Ȭ,ȩ,Ȫ,Ő(Ȭ))
);this.ŋ=this.Ȣ[0].ŋ;}if(ķ.Ɇ){P.Þ("'"+this.Ł+"' a='"+this.ŏ+"'");P.Þ(ȩ+" -> "+Ȫ);}}public static ķ ž(String Ł,int ȩ=-361,
int Ȫ=361){ķ ɉ=new ķ(Ł,ȩ,Ȫ,ȫ:true);return ɉ.Ȣ.Count==0?null:ɉ;}public void Ŏ(float ŋ){this.ŋ=ŋ;for(int u=0;u<this.Ȣ.Count;u
++){this.Ȣ[u].Ŏ(ŋ);}if(ķ.Ɇ)P.Þ(this.Ł+" at V="+ŋ+"RPM");}public void Ũ(){for(int u=0;u<this.Ȣ.Count;u++){this.Ȣ[u].Ũ();}if
(ķ.Ɇ)P.Þ("'"+this.Ł+"' off");}}class Ʉ{IMyMotorStator Ȣ;bool Ȱ=false;public int ŏ{get{int ŏ=0;if(this.Ȱ)ŏ=360-this.Ɋ;else
ŏ=this.Ɋ;ŏ%=360;return ŏ;}}int Ɋ{get{int ŏ=(int)Math.Round(this.Ȣ.Angle*180/Math.PI);ŏ+=this.ɋ;while(ŏ<0)ŏ+=360;while(ŏ>=
360){ŏ-=360;}return ŏ;}}public float ŋ=0;readonly float Ȫ,ȩ;int ɋ=0;bool Ɍ=>this.Ȣ.RotorLock;public bool ɍ=false;public Ʉ(
IMyMotorStator Ɉ,float ȩ=-361,float Ȫ=361,MyIni R=null){this.Ȣ=Ɉ;this.Ȱ=R!=null&&R.Get("Rotor","reverse").ToBoolean(false);if(R!=null)
{string Ɏ=R.Get("Rotor","shift").ToString().Trim();this.ɍ=R.Get("Rotor","LockRotorAfterMovement").ToBoolean(false);if(!
string.IsNullOrEmpty(Ɏ)&&!int.TryParse(Ɏ,out this.ɋ)){P.S("Invalid Rotor shift on '"+Ɉ.CustomName+"': "+Ɏ);}}if(this.Ȱ){this.Ȣ
.UpperLimitDeg=-ȩ;this.Ȣ.LowerLimitDeg=-Ȫ;this.ȩ=-Ȫ;this.Ȫ=-ȩ;}else{this.Ȣ.UpperLimitDeg=Ȫ;this.Ȣ.LowerLimitDeg=ȩ;this.ȩ=
ȩ;this.Ȫ=Ȫ;}if(this.Ȱ)ŋ=-Ɉ.TargetVelocityRPM;else ŋ=Ɉ.TargetVelocityRPM;}public void Ŏ(float ŋ){this.Ȣ.Enabled=true;if(
this.Ɍ)this.Ȣ.RotorLock=false;if(this.Ȱ)this.Ȣ.TargetVelocityRPM=-ŋ;else this.Ȣ.TargetVelocityRPM=ŋ;this.ŋ=ŋ;}public void Ũ(
){this.Ȣ.Enabled=false;if(this.ɍ)this.Ȣ.RotorLock=true;}}static MyIni Ő(IMyTerminalBlock O){MyIni R=new MyIni();
MyIniParseResult Č;if(!R.TryParse(O.CustomData,out Č)){P.S("Invalid CustomData on '"+O.CustomName+"': "+Č.ToString());return null;}
return R;}static List<IMyTerminalBlock>ţ(string Ł){IMyBlockGroup ɏ=F.GetBlockGroupWithName(Ł);if(ɏ==null){P.S("group '"+Ł+
"' not found!");return null;}List<IMyTerminalBlock>ð=new List<IMyTerminalBlock>();ɏ.GetBlocks(ð);return ð;}static List<
IMyTerminalBlock>ſ(long Ĕ){List<IMyTerminalBlock>ð=new List<IMyTerminalBlock>();if(Ĕ!=0)F.GetBlocksOfType(ð,O=>O.CubeGrid.EntityId==Ĕ);
return ð;}class G{List<J>Ƞ=new List<J>();List<ɐ>ɑ=new List<ɐ>();static public bool H=false,I=false;static bool ɒ=true,ɓ=false;
string[]ɔ=new string[]{"|","/","-","\\","|","/","-","\\"};int ɕ=0;public G(IEnumerable<IMyTerminalBlock>ð=null){if(ð==null)
return;foreach(IMyTerminalBlock O in ð){if(O==null)continue;MyIni R=ɖ(O);IMyTextSurfaceProvider ǅ=O as IMyTextSurfaceProvider;
if(ǅ!=null){int ǆ=ǅ.SurfaceCount;bool ɘ=ǆ>1&&ɗ(R,ǆ,O.CustomName);for(int Ǌ=0;Ǌ<ǆ;Ǌ++){string ä="Log."+Ǌ;string ɚ=ə(R,ä);
bool ɛ=ǆ<=1||(ɘ?!string.IsNullOrEmpty(ɚ):Ǌ==0);if(string.IsNullOrEmpty(ɚ)&&(ǆ<=1||(!ɘ&&Ǌ==0))){ɚ=ə(R,"Log");}this.ɑ.Add(new
ɐ(ǅ.GetSurface(Ǌ),ɚ,ɛ));}}else{IMyTextSurface ǋ=O as IMyTextSurface;if(ǋ!=null){string ɚ=ə(R,"Log.0");if(string.
IsNullOrEmpty(ɚ))ɚ=ə(R,"Log");this.ɑ.Add(new ɐ(ǋ,ɚ,true));}else{this.S("Block '"+O.CustomName+"' does not provide a text surface.");}
}}}public void Þ(){string ɜ="";if(G.I){ɜ=ɔ[ɕ]+"\n";ɕ=(ɕ+1)%ɔ.Length;}string ɞ=ɜ+ɝ(null);foreach(ɐ ǚ in this.ɑ)ǚ.Ǉ.
WriteText(ǚ.ɟ?ɜ+ɝ(ǚ.s):"");if(G.H)E(ɞ);}public void Þ(String ǌ,String ǚ="Debug"){int u;if(G.ɒ||(ǚ=="Error")){u=this.Ƞ.FindIndex(ų
=>ų.Ł==ǚ);if(u>-1)this.Ƞ[u].ɠ(ǌ);else this.Ƞ.Add(new J(ǚ,ǌ));}}public void S(String ǌ)=>this.Þ(ǌ,"Error");MyIni ɖ(
IMyTerminalBlock O){string ƹ=O.CustomData;if(string.IsNullOrWhiteSpace(ƹ)||ƹ.IndexOf("[Log",StringComparison.OrdinalIgnoreCase)<0){
return null;}MyIni R=new MyIni();MyIniParseResult Č;if(!R.TryParse(ƹ,out Č)){this.S("Invalid CustomData on '"+O.CustomName+
"': "+Č.ToString());return null;}return R;}bool ɗ(MyIni R,int ǆ,string ɡ){if(R==null)return false;List<string>ɢ=new List<
string>();R.GetSections(ɢ);bool ɣ=false;foreach(string ä in ɢ){if(!ä.StartsWith("Log.",StringComparison.OrdinalIgnoreCase))
continue;ɣ=true;int Ǌ;string ɤ=ä.Substring("Log.".Length);if(!int.TryParse(ɤ,out Ǌ)||Ǌ<0||Ǌ>=ǆ){this.S(
"Invalid log surface section ["+ä+"] on '"+ɡ+"'.");}}return ɣ;}string ə(MyIni R,string ä){if(R==null)return null;string ɚ=R.Get(ä,"display").ToString()
.Trim();return string.IsNullOrEmpty(ɚ)?null:ɚ;}string ɝ(string ɚ){StringBuilder ǌ=new StringBuilder();foreach(J Z in this
.Ƞ){if(ɚ==null||string.Equals(Z.Ł,ɚ,StringComparison.OrdinalIgnoreCase)){ǌ.Append(G.ɓ?Z.ɥ():Z.ToString()).Append("\n");}}
return ǌ.ToString();}class ɐ{public IMyTextSurface Ǉ;public string s;public bool ɟ;public ɐ(IMyTextSurface ǋ,string Ł,bool ɛ){
this.Ǉ=ǋ;this.s=Ł;this.ɟ=ɛ;}}}class J{public String Ł;List<String>Ƞ=new List<string>();static int ɦ=10;bool ɧ=true;public J(
string Ł,String Ƞ){this.Ł=Ł;this.Ƞ.Add(Ƞ);}public void ɠ(String Ƞ){if((this.Ƞ.Count>=J.K)&&this.ɧ)this.Ƞ.RemoveAt(0);this.Ƞ.
Add(Ƞ);}public override String ToString(){List<string>Z;if(this.Ƞ.Count>J.K)Z=this.Ƞ.GetRange(this.Ƞ.Count-J.K,J.K);else Z=
this.Ƞ;return this.Ł+":\n"+String.Join("\n",Z.ToArray())+"\n";}public string ɥ()=>this.Ł+":\n"+String.Join("\n",this.Ƞ.
ToArray())+"\n";public static int K{get{return ɦ;}set{ɦ=Math.Max(1,value);}}}
}
static class ÿ{static string[]ɨ=new string[]{"BulletproofGlass","Computer","Construction","Detector","Display",
"EngineerPlushie","EngineerPlushieSE2","Explosives","Girder","GravityGenerator","InteriorPlate","LargeTube","Medical","MetalGrid","Motor"
,"PowerCell","PrototechCapacitor","PrototechCircuitry","PrototechCoolingUnit","PrototechFrame","PrototechMachinery",
"PrototechPanel","PrototechPropulsionUnit","RadioCommunication","Reactor","SabiroidPlushie","SmallTube","SolarCell","SteelPlate",
"Superconductor","Thrust","ZoneChip"};const string ɩ="00MyObjectBuilder_AirVent/(null):B5.CK.OA.cU;0OAirVentFan:B5.CK.OA.cU;0YFull:B5.CU.OA.c[45];0Wull:B5.CU.OA.c[45];0OSmallAirVent:B5.CA.O2.c3;10Fan:B5.CA.O2.c3;13Full:B5.CF.O2.c5;11ull:B5.CF.O2.c5;0JtightHangarDoor/(null):B2.C[40].OG.a[40].c[350];0ZAirtightHangarDoorWarfare2A:B2.C[40].OG.a[40].c[350];1PB:B2.C[40].OG.a[40].c[350];1PC:B2.C[40].OG.a[40].c[350];0OSlideDoor/LargeBlockSlideDoor:AF.B2.C[40].E1.O4.a4.cK;0Hssembler/BasicAssembler:B[80].C[40].E4.OA.c[80];0QFoodProcessor:AA.BK.C[40].E2.O4.cU;0QLargeAssembler:B[160].C[80].EA.NA.OK.c[140];14Industrial:B[160].C[80].EA.NA.OK.c[140];0VPrototechAssembler:B[200].C[130].EA.N[80].S2.T1.UK.V[240];0GBasicMissionBlock/LargeBasicMission:BK.CU.DK.KK.O4.cK;0YSmallBasicMission:BA.C5.D4.K2.O2.c2;0ItteryBlock/LargeBlockBatteryBlock:BP.CU.P[80].c[80];1FWarfare2:BP.CU.P[80].c[80];1AReskin:BF.CK.P[40].c[40];1GOffset:BF.CK.P[40].c[40];13PrototechBattery:BP.CU.NG.QK.R3.T1.V[60];0TSmallBlockBatteryBlock:B2.C5.PK.cP;1FWarfare2:B2.C5.PK.cP;1AReskin:B2.C5.PK.cP;13PrototechBattery:B2.C5.N4.Q6.R1.T1.V6;13SmallBatteryBlock:B2.C2.P2.c4;0Heacon/LargeBlockBeacon:BA.CU.LK.X[40].c[80];13Reskin:BA.CU.LK.X[40].c[80];0NSmallBlockBeacon:B1.C1.X4.a1.c2;13Reskin:B1.C1.X4.a1.c2;0HroadcastController/LargeBlockBroadcastController:BA.CU.E4.KA.X5;10SmallBlockBroadcastController:B2.C3.E1.K2.X1;0HuttonPanel/ButtonPanelLarge:BK.CK.KA;13Small:B1.C2.K2;0SLargeBlockAccessPanel3:B3.C8.K3;12ConsoleModuleButtons:BA.C[50].E6.K[50];12InsetButtonPanel:BK.CK.EA.KK;12ModularBridgeButtonPanel:AU.B5.C5.I6.cA;0YuttonPanelPedestal:B5.CA.K5;0XSciFiButtonPanel:BK.CK.E5.KA;18Terminal:B4.CA.E4.K5;0SSmallBlockConsoleModuleButtons:B2.C6.K6;0YuttonPanelPedestal:B5.CA.K5;0SVerticalButtonPanelLarge:B5.CA.K5;1BSmall:B5.CA.K5;0GCameraBlock/LargeCameraBlock:B3.c2;13TopMounted:B3.c2;0SSmallCameraBlock:B3.c2;13TopMounted:B3.c2;0IrgoContainer/LargeBlockBulkContainerA:BA.C[160].E2.K[720].N[50].O[40].a[120];1IB:BA.C[160].E2.K[720].N[50].O[40].a[120];1IC:BA.C[160].E2.K[720].N[50].O[40].a[120];15CargoTerminal:B2.C[40].E1.K[40].N4.O4.aK;1IHalf:B2.CU.E1.KU.N2.O4.aA;15InsetBookshelf:CU.KU;15LabCabinet:A2.CU.E1.KK.O4.a8;19ornerDesk:CU.D4.KU;17rgeContainer:B8.C[80].E1.K[360].NO.OK.a[60];1AIndustrialContainer:B8.C[80].E1.K[360].NO.OK.a[60];16ockerRoom:AA.CU.E4.KU;1FCorner:AA.CU.E4.KP;1Bs:B2.CK.E3.KK;15SmallContainer:B2.C[40].E1.K[40].N4.O4.aK;15WeaponRack:CK.KU;0VSmallBlockLargeContainer:B6.CP.E1.K[75].O8;15MediumContainer:B4.CA.E1.KU.O4;16odularContainer:B5.CK.E1.K[50].O6;15SmallContainer:B1.C1.E1.K3.O1;15WeaponRack:C3.K3;0Hockpit/BuggyCockpit:BK.CP.E4.KU.O2;0OCockpitOpen:B[100].CK.E4.KK.O2;0ODBSmallBlockFighterCockpit:A[40].BK.CK.E4.KF.NA.O1.cK;0OFighterCockpitType2:A[40].BK.CK.E4.KA.N5.O1.cK;0OLargeBlockBathroom:C[40].KU.L2.O4.a8;16Open:CU.KU.L2.O4.a8;0YCaptainChair:BK.CK.E1.KK.O1;15Desk:B6.C[50].E4.K[50];0ZlosedSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0Zockpit:B[100].CK.EA.KK.O2;15Industrial:A[80].B[60].CU.EA.NF.O2.aA.cK;15Seat:A[60].B[100].CK.E8.O1.cU;10nsoleModuleInvertedCorner:C[80].K[80];1BScreens:BA.C[50].EC.K[50];10uch:CU.KU;13Corner:CZ.KZ;0YDesk:CU.KU;12Corner:CK.KK;18Inv:C[60].K[60];0YInsetPlantCouch:AK.CU.KU.aA;0YJumpSeat:CK.KK;16L:CK.KK;16R:CK.KK;0YLabDeskSeat:B6.CU.E4.KU;0YModularBridgeCockpit:AU.B[100].CF.E4.KU.O1.cF;0YOpenSlopedCockpit:A[50].B[100].C[40].EA.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BK.CU.E6.KU.O2;1IB:BK.CU.E2.KU.O2;0YToilet:CF.KA.L1.O2.a2;0OOpenCockpitLarge:B[100].CU.E6.KU.O2;0ZSmall:BF.CK.E2.KK.O1;0OPassengerBench:CK.KK;0XSeatLarge:CK.KK;11Small:CK.KK;16New:CK.KK;16Offset:CK.KK;0ORoverCockpit:BK.CP.E4.KU.O2;0OSmallBlockCapCockpit:AA.BF.CA.E4.O1.cK;0ZlosedSlopedCockpit:AU.BK.CU.E6.O2.cU;0Zockpit:AU.BF.CA.E5.O1.cA;15Industrial:A[60].BK.CK.E6.NA.O2.aA.cA;0YFlushCockpit:A[40].BK.CK.E5.O2.cK;0YJumpSeat:CK.KK;0YOpenSlopedCockpit:AU.BK.CU.E6.O2.cU;0YStandingCockpit:BK.CK.E2.KK.O1;0ZuspendedControlSeat:BF.CK.E4.KK.O1;1IB:BF.CK.E2.KK.O1;0PpeederCockpit:BK.CP.E4.KU.O2;12Compact:BK.CP.E4.KU.O2;0Illector/Collector:BA.C[50].E4.O8.aC.c[45];0ZFlat:B5.CF.E2.O5.a5.cF;0ZSmall:B8.CZ.E2.O8.aC.cZ;0IntractBlock/ContractBlock:BA.CK.E4.O6.cU;0Jveyor/ConveyorTubeDuctSmallT:C2.K2.O1.c2;15T:CO.KG.O6.aE.cM;11SmallT:C2.K2.O1;11T:CO.KG.O6.aE;0PLargeBlockConveyor:CU.KK.O6.aK;17PipeIntersection:CK.KI.O6.aG;1BJunction:CU.KK.O6.aK;1BT:CO.KG.O6.aE;0ZStructural_PlatformConveyor:C[60].OA.aK.c[500];0PSmallBlockConveyor:C4.K4.O1;17Converter:C8.K6.O2.a6;0UShipConveyorHub:CK.KF.O2.aF;0OConnector/ConveyorFrameMedium:CC.K5.O2.a5;16Tube:CK.KE.O6.aC;1A3X:C[60].K[42].OI.a[36];1ACurved:CK.KE.O6.aC;1GMedium:CK.K7.O6.aA;1ADuct:CK.KE.O6.aC.cP;1E3X:C[60].K[42].OI.a[36].c[75];1ECurved:CK.KE.O6.aC.cP;1ESmall:C1.K1.O1.c2;1J3X:C3.K3.O3.c6;1JCurved:C1.K1.O1.c2;1AMedium:CK.KA.O6.aA;1ASmall:C1.K1.O1;1F3X:C3.K3.O3;1FCurved:C1.K1.O1;0YLargeBlockConveyorPipeCorner:CK.KE.O6.aC;1KEnd:CK.KE.O6.aC;1N3X:C[60].K[42].OI.a[36];1KFlange:CK.KE.O6.aC;1Q3X:C[60].K[42].OI.a[36];1KSeamless:CK.KE.O6.aC;1S3X:C[60].K[42].OI.a[36];0OSorter/LargeBlockConveyorSorter:BK.C[120].K[50].O2.a[50];1JIndustrial:BK.C[120].K[50].O2.a[50];0VMediumBlockConveyorSorter:B5.CC.K5.O2.a5;0VSmallBlockConveyorSorter:B5.CC.K5.O2.a5;0HryoChamber/LargeBlockBed:AA.CU.KU.a8;15Free:CU.KK.a8;12CryoChamber:AA.BU.CK.E8.K[40].M3.O8;16LabVat:AK.BU.CA.KU.M3.O8;16Room:AA.BU.CK.E8.K[40].M3.O8;12HalfBed:CG.E3.KE.a6;19Offset:CG.E3.KE.a6;12InsetBed:CU.K[60].a8;0SSmallBlockBunkBed:CF.KK.a5;12CryoChamber:A5.BF.CA.E4.KK.M3.O4;0HubeBlock/AirDuct1:CU.KK.L4.cA;0X2:CU.KK.L4.cA;0XCorner:CU.KK.L4.cA;0XGrate:CA.KA;0XRamp:CU.KK.L4.cA;0XT:CU.KF.L4.c8;0XX:CU.KA.L4.c5;0RngledInteriorWallA:CA.KP;18B:CA.KP;0RrmorCenter:c[140];0Worner:c[120];0VInvCorner:c[135];0VSide:c[130];0QBarredWindow:C3.I1;12Crossed:C4.I2;19Face:C4.I2;1DInv:C4.I2;19Side:C4.I2;1Alope:C6.I3;12Face:C3.I1;16Inv:C3.I1;12Side:C3.I1;16Inv:C3.I1;13lope:C4.I2;0RridgeWindow1x1Face:AI.I8.K4.c2;19Inverted:AC.I5.KC.c6;15Slope:AP.I8.KA.c5;0QCatwalk:CG.I4.aK;0XCorner:CO.I4.aW;0XHalf:CA.I2.aA;11CenterRailing:CE.I2.aG;11OuterRailing:CE.I2.aG;11Railing:CI.I2.aM;0XRailingEnd:CS.I4.a[38];14HalfLeft:CS.I4.a[36];18Right:CS.I4.a[36];0XStraight:CO.I4.aW;0XTriangular:CA.I2.aA;17Railing:CI.I2.aI;0XWall:CK.I4.aQ;0RontinuousRailing2x1Left:CA.K7;1ETip:CA.K7;1ARight:CA.K7;1FTip:CA.K7;17Center:C8.K6;18orner:CG.KC;17Diagonal:CC.K9;18ouble:CG.KC;17Gate:C8.K4;17HalfLeft:C8.K4;1BRight:C8.K4;17Round:CE.KA;17Straight:C8.K6;0Srridor:CU.K[100];0YCorner:CU.K[100];0YDoubleWindow:AC.CP.K[65];0YNarrow:CU.K[100];0YRound:CU.K[100];13Corner:CU.K[100];13T:CP.K[70];14ransition:CU.K[100];13X:CK.K[40];0YT:CP.K[70];0YWindow:A6.CU.K[80];14Roof:A6.CU.K[80];0YX:CK.K[40];0QDeadAstronaut:cD.dD;0UBody01:A1.E1.X1;0Z2:A1.E1.X1;0Z3:A1.E1.X1;0Z4:A1.E1.X1;0Z5:A1.E1.X1;0Z6:A1.E1.X1;0QEmbrasure:CK.NA.cU;0RngineerPlushie:F1;15SE2:G1;0RxtendedWindow:AP.IA;14Corner:AA.I4;1AInverted:A[50].IF;1IRailing:A[50].IF;14Diagonal:AZ.IC;1CRailing:AZ.IC;15ome:AP.IA;14End:AP.IA;14Railing:AP.IA;0QFireCover:CA.c4;0ZCorner:CK.c8;0Rreight1:C8.K6;0YSmall:C8.K6;0X2:CG.KC;0YSmall:CG.KC;0X3:CO.KI;0QGratedHalfStairs:CK.K8.a6;16Mirrored:CK.K8.a6;0WStairs:CM.KG.aC;0QHalfArmorBlock:c1;0USlopeArmorBlock:c1;0UWindow:AA.I4.cA;10Corner:AK.I8.cK;16Inv:AK.I8.cK;10Diagonal:AE.I6.cE;10Inv:AA.I4.cA;10Round:AI.I7.cG;0ReavyHalfArmorBlock:N1.c3;0ZSlopeArmorBlock:N1.c2;0QLargeArmor2x1HalfSlopedPanelHeavyLeft:N3.c9;1NRight:N3.c9;1ILightLeft:c3;1NRight:c3;1DTipPanelHeavyLeft:N3.c9;1QRight:N3.c9;1LLightLeft:c3;1QRight:c3;13SlopedPanelHeavy:N6.cI;1ELight:c5;1ETipHeavy:N6.cI;1HLight:c5;19SideBasePanelHeavy:N4.cC;1RInv:N4.cC;1MLight:c5;1RInv:c5;1DTipPanelHeavy:N2.c6;1QInv:N2.c6;1LLight:c3;1QInv:c3;10CenterPanelHeavy:N5.cF;1BLight:c5;10HalfCenterPanelHeavy:N3.c8;1FLight:c3;14PanelHeavy:N3.c8;19Light:c3;14SlopedPanelHeavy:N3.c9;1FLight:c4;10PanelHeavy:N5.cF;15Light:c5;10QuarterPanelHeavy:N2.c5;1CLight:c2;10SlopedPanelHeavy:N7.cL;1BLight:c6;16SidePanelHeavy:N3.c8;1FLight:c3;0VBarredWindow:CU.IK;171x2:C[60].I[40];17Crossed:C[40].IU;1E1x2:C[80].I[60];1EFace:CU.IK;1IInv:CU.IK;1ESide:CK.IK;1IInv:CK.IK;1Flope:C[50].I[40];17Face:CN.IF;1BInv:CN.IF;17Side:CF.IF;1BInv:CF.IF;18lope:C[40].IP;10l:C6.L1.c5;11Stack:C[60].I8.LA.N4.c[50];11Three:CI.L3.cF;0WlockArmorBlock:cP;15Corner:c4;1B2Base:cA;1CTip:c3;1BInv:cL;1BSquare:c7;1HInverted:cJ;15HalfCorner:c6;19SlopeCorner:c2;1KInverted:cN;1EInverted:cM;1EdCorner:cB;1LBase:cB;15InvCorner2Base:cM;1FTip:cG;15RaisedSlopedCorner:cH;16oundCorner:c4;1GInv:cL;1ASlope:cD;15Slope:cD;1A2Base:cJ;1BTip:c6;1ATransition:cA;1KBase:cG;1OMirrored:cG;1KMirrored:cA;1KTip:c5;1NMirrored:c5;1AdCorner:cD;1HBase:cK;1HTip:c5;16quareSlopedCornerBase:cI;1NTip:c6;1QInv:c9;10BarCounter:A6.CA.KG.O1;1ACorner:AA.CE.KO.O2;10CableRun:CK.KK.c5;18Corner:CU.KU.c8;18Long:C[40].K[40].cA;1COffset:C[40].K[40].cA;18Offset:CK.KK.c5;18Style2:CK.KK.c5;1EOffset:CK.KK.c5;11onduitBoxes:CK.aK;1CInv:CK.aK;17Corner:C6.aA;17Down:C2.a1;17Junction:CF.aK;1FCorner:CK.a[40];1FInv:CF.aK;17Straight:CA.aK;17Transition:CA.aU;1HInv:CA.aU;17Up:CK.a[40];13soleModule:C[50].K[50];1DCorner:CU.KU;13veyorCap:CA.KA;18PipeCap:CA.KA;11ylindricalColumn:CA.KP;10DeskChairless:CU.KU;1DCorner:CK.KK;1JInv:C[60].K[60];10FloorCenter:CA.KA.cK;1BMirrored:CA.KA.cK;15Decal:CA.KA.cK;1AMirrored:CA.KA.cK;15Edge:CA.KA.cK;19Mirrored:CA.KA.cK;15Passage:CA.KA.cK;1CMirrored:CA.KA.cK;16lanSign1:C4.K2;1E0:C4.K2;1E1:C4.K2;1E2:C4.K2;1E3:C4.K2;1E4:C4.K2;1E5:C4.K2;1E6:C4.K2;1E7:C4.K2;1E8:C4.K2;1E9:C4.K2;1D2:C4.K2;1E0:C4.K2;1E1:C4.K2;1D3:C4.K2;1D4:C4.K2;1D5:C4.K2;1D6:C4.K2;1D7:C4.K2;1D8:C4.K2;1D9:C4.K2;15Slab:C[80].K[80].c[160];10HeavyArmorCornerSquare:NF.c[40];1MInverted:N[40].c[112];1AHalfCorner:NC.c[40];1ESlopeCorner:N4.cC;1PInverted:N[45].c[139];1JInverted:N[45].c[133];1JdCorner:N5.c[45];1QBase:NF.c[45];1ARaisedSlopedCorner:NU.c[100];1ASlopeTransition:NI.c[60];1PBase:NZ.c[95];1TMirrored:NZ.c[95];1PMirrored:NI.c[60];1PTip:N9.cU;1SMirrored:N9.cU;1FdCorner:NP.c[75];1MBase:N[40].c[127];1MTip:N6.cN;1BquareSlopedCornerBase:NZ.c[105];1STip:N9.cU;1VInv:NI.c[55];10InsetWall:CA.KP;19Corner:CA.KP;1FInverted:CA.KP;19Pillar:CA.KP;19Slope:C7.KJ;12take2x1SlopeBase:CF.cG;1ETip:C5.c6;16Corner:CA.cA;17ube:CK.cK;16Half:CA.cA;1A2:CA.cA;1ACorner:C4.c4;13eriorWall:CA.KP;10LabDesk:CU.D4.KU.O2;13Sink:CU.KU.O2;12rgeCornerVivarium:A[300].C[100].I[100].K[300].a[50];15Vivarium:A[500].C[100].I[100].K[150].a[50];10ModularBridgeCorner:AK.I5.cK;1J2x1BaseL:AA.I4.cA;1RFloorless:AA.I4.cA;1QR:AA.I4.cA;1RFloorless:AA.I4.cA;1JFloorless:AK.I5.cK;1DEmpty:AU.I6.cA;1DFloor:AU.I6.cA;1DHalfSlopedCorner:AK.I5.cG;1TFloorless:AK.I5.cG;1DRaisedSlopedCorner:AK.I5.cO;1VFloorless:AK.I5.cO;1DSideL:AA.I4.c8;1HR:AA.I4.c8;1ElopedCornerBase:AK.I5.cK;1TFloorless:AK.I5.cK;10NarrowViewport:A5.CA.cC;1E_2x1Base:A5.CA.cK;1MInv:A5.CA.cK;1ITip:A5.CA.c6;1LInv:A5.CA.c6;1FDouble:AA.CA.cA;1FHalfSlope:A5.CA.cM;1OInv:A5.CA.cM;1FSlope:A5.CA.cC;1KInv:A5.CA.cC;10PipesCorner:CK.LC.c5;1BInner:CU.LI.cA;1BOuter:CA.L6.c1;15End:CK.LC.c5;15Junction:CU.LE.cA;15Straight1:CK.LC.c5;1D2:CK.LC.cA;10RoundEdge:CA.KP;19B:CA.KP;19C:CA.KP;1Aorner:C7.KK;1FB:C7.KK;1FInv:CA.KP;1IB:CA.KP;19SlopeBase:C7.KK;1ETip:C6.KF;15HalfEdge:C6.KF;1DCorner:C5.KA;1JB:C5.KA;1JInv:C7.KK;1MB:C7.KK;10SciFiWall:CA.KP;11erverRack1:CK.KU;1A3:CK.KU;11mallCornerVivarium:A[60].CK.I[40].K[60].aA;15Vivarium:A[100].CK.I[40].KU.aA;11tatueEngineer:CU.IU.c[60];12ructural_Frame:c[100];1BPlatform:c[500];1JTriangle:c[250];1BSupportBeam3x3:c[50];1M4x4:c[75];1M5x5:c[100];0VCoverWall:CA.c4;14Half:C6.c2;18Mirrored:C6.c2;0VDeadAstronaut:cD.dD;0VGridBeamBlock:cP;18End:cP;18Half:cC;1CSlope:c7;18Junction:cP;18Round:cD;18Slope:cD;1D2x1Base:cJ;1GTip:c7;18TJunction:cP;0VHalfArmorBlock:cC;0ZSlopeArmorBlock:c4;0WeavyBlockArmorBlock:N[50].c[150];1ACorner:NA.cP;1G2Base:NF.c[55];1HTip:N6.cJ;1GInv:N[50].c[125];1AInvCorner2Base:N[45].c[133];1KTip:NP.c[94];1ARoundCorner:N[40].c[125];1LInv:N[50].c[140];1FSlope:N[50].c[130];1ASlope:NP.c[75];1F2Base:N[40].c[112];1GTip:NC.c[40];10HalfArmorBlock:NP.c[75];14SlopeArmorBlock:N6.cJ;0VInteriorPillar:CA.KP.a4;0VRailStraight:C8.L4.cC;0Xmp:CG.K[70];0WoundArmorPanelCornerHeavy:N5.cF;1GLight:c5;1AFaceHeavy:N4.cC;1ELight:c4;1AHeavy:N8.cO;1AInvertedCornerHeavy:N5.cF;1OLight:c5;1ALight:c8;15_Corner:c4;1CInv:cL;16Slope:cD;0VStairs:CU.K[50];11Short:CK.K[40];12olid:CK.K[40];16Half:CA.KK;1ARailing:CK.KU;16Railing:CU.K[50];16SideL:CA.KK;1AR:CA.KK;1BailingL:CK.KU;1HR:CK.KU;0XeelCatwalk:C5.KR.aK;172Sides:C7.KW.aP;17Corner:C7.KW.aP;17Plate:C7.KN.aH;0ZpStairsCenter:CK.K8.a6;16Left:CK.K8.a6;16RailingCenter:CK.KA.aA;1DLeft:CK.KA.aA;1DRight:CK.KA.aA;17ight:CK.K8.a6;0XorageBin1:C5.K5;152:CF.KF;153:C[40].K[40];0Wymbol0:c4;111:c4;112:c4;113:c4;114:c4;115:c4;116:c4;117:c4;118:c4;119:c4;11A:c4;12nd:c4;12postrophe:c4;11B:c4;11C:c4;12olon:c4;11D:c4;12ot:c4;11E:c4;12xclamationMark:c4;11F:c4;11G:c4;11H:c4;12yphen:c4;11I:c4;11J:c4;11K:c4;11L:c4;11M:c4;11N:c4;11O:c4;11P:c4;11Q:c4;12uestionMark:c4;11R:c4;11S:c4;11T:c4;11U:c4;12nderscore:c4;11V:c4;11W:c4;11X:c4;11Y:c4;11Z:c4;0VWarningSign1:C4.K6;170:C4.K4;171:C4.K4;172:C4.K4;173:C4.K4;174:C4.K4;175:C4.K4;176:C4.K2;162:C4.K6;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K6;167:C4.K2;168:C4.K4;169:C4.K4;16Easter10:C4.K4;1D1:C4.K4;1D3:C4.K4;1C2:C4.K6;1C3:C4.K6;1C9:C4.K4;0WindowEdge:CC.KG.a6;11Square:C8.KC.a4;0QMonolith:c[130].d[130];0QPassage2:CK.K[74].a[48];0YFrame:CA.KZ.aP;0YWall:CE.K[50].aW;0XSciFi:CK.K[74].a[48];12Gate:CA.KZ.aP;12Intersection:CA.KZ.aP;12Tjunction:CG.K[55].a[38];12Wall:CE.K[50].aW;13indow:AG.CG.K[60].a[38];10fiCorner:CK.K[74].a[48];0RipeWorkBlockA:CK.KK.LA;13B:CK.KK.LA;0QRailing2x1Left:CA.a7;10Right:CA.a7;0XCenter:C8.a6;0Yorner:CG.aC;0XDiagonal:CC.a9;0Youble:CG.aC;0XHalfLeft:C8.a4;11Right:C8.a4;0XStraight:C8.a6;0QSabiroidPlushie:Z1;0Rhower:A8.CK.KK.aC;0RmallArmor2x1HalfSlopedPanelHeavyLeft:N1.c2;1NRight:N1.c2;1ILightLeft:c1;1NRight:c1;1DTipPanelHeavyLeft:N1.c2;1QRight:N1.c2;1LLightLeft:c1;1QRight:c1;13SlopedPanelHeavy:N1.c3;1ELight:c1;1ETipHeavy:N1.c3;1HLight:c1;19SideBasePanelHeavy:N1.c3;1RInv:N1.c3;1MLight:c1;1RInv:c1;1DTipPanelHeavy:N1.c2;1QInv:N1.c2;1LLight:c1;1QInv:c1;10Center:c5;16PanelHeavy:N1.c3;1BLight:c1;11orner:c5;10HalfCenterPanelHeavy:N1.c2;1FLight:c1;14PanelHeavy:N1.c2;19Light:c1;14SlopedPanelHeavy:N1.c2;1FLight:c1;10InvCorner:c5;10PanelHeavy:N1.c3;15Light:c1;10QuarterPanelHeavy:N1.c2;1CLight:c1;10Side:c5;11lopedPanelHeavy:N1.c3;1BLight:c1;16SidePanelHeavy:N1.c2;1FLight:c1;0VBarrel:C6.L1.c5;0WlockArmorBlock:c1;15Corner:c1;1B2Base:c1;1CTip:c1;1BInv:c1;1BSquare:c1;1HInverted:c1;15HalfCorner:c1;19SlopeCorner:c1;1KInverted:c1;1EInverted:c1;1EdCorner:c1;1LBase:c1;15InvCorner2Base:c1;1FTip:c1;15RaisedSlopedCorner:c1;16oundCorner:c1;1GInv:c1;1ASlope:c1;15Slope:c1;1A2Base:c1;1BTip:c1;1ATransition:c1;1KBase:c1;1OMirrored:c1;1KMirrored:c1;1KTip:c1;1NMirrored:c1;1AdCorner:c1;1HBase:c1;1HTip:c1;16quareSlopedCornerBase:c1;1NTip:c1;1QInv:c1;10ConsoleModule:C6.K6;1DCorner:C3.K3;1DInvertedCorner:C3.K3;13veyorCap:C2.K2;1BMedium:CA.KA;11ylindricalColumn:C3.K5;10ExtendedWindow:A3.I1;1ECorner:A2.I1;1KInverted:A6.I2;1EDiagonal:A4.I1;1Fome:A6.I2;1EEnd:A3.I1;10FloorCenter:C1.K1.c2;1BMirrored:C1.K1.c2;15Slab:C8.K8.cG;10HeavyArmorCornerSquare:N1.c2;1MInverted:N1.c4;1AHalfCorner:N1.c2;1ESlopeCorner:N1.c2;1PInverted:N1.c5;1JInverted:N1.c5;1JdCorner:N1.c3;1QBase:N1.c3;1ARaisedSlopedCorner:N2.c4;1ASlopeTransition:N1.c3;1PBase:N2.c4;1TMirrored:N2.c4;1PMirrored:N1.c3;1PTip:N1.c2;1SMirrored:N1.c2;1FdCorner:N1.c3;1MBase:N1.c5;1MTip:N1.c2;1BquareSlopedCornerBase:N2.c4;1STip:N1.c2;1VInv:N1.c3;10Intake2x1SlopeBase:C2.c2;1ETip:C1.c2;16Corner:C1.c2;17ube:C2.c2;16Half:C1.c2;1A2:C1.c2;1ACorner:C1.c2;10KitchenCoffeeMachine:C6.K4.O1;17Sink:C6.K4.a2;10RoundEdge:C3.K5;19Corner:C2.K4;1FB:C2.K4;1FInv:C3.K5;1IB:C3.K5;19SlopeBase:C2.K4;1ETip:C2.K2;15HalfEdge:C2.K2;1DCorner:C2.K2;1JB:C2.K2;1JInv:C2.K2;1MB:C2.K2;0VGridBeamBlock:c1;18End:c1;18Half:c1;1CSlope:c1;18Junction:c1;18Round:c1;18Slope:c1;1D2x1Base:c1;1GTip:c1;18TJunction:c1;0VHeavyBlockArmorBlock:N2.c5;1ACorner:N1.c2;1G2Base:N1.c3;1HTip:N1.c2;1GInv:N1.c4;1AInvCorner2Base:N1.c5;1KTip:N1.c5;1ARoundCorner:N1.c4;1LInv:N1.c5;1FSlope:N1.c4;1ASlope:N1.c3;1F2Base:N2.c4;1GTip:N1.c2;0VRoundArmorPanelCornerHeavy:N1.c2;1GLight:c1;1AFaceHeavy:N1.c3;1ELight:c1;1AHeavy:N1.c3;1AInvertedCornerHeavy:N1.c3;1OLight:c1;1ALight:c1;0VStorageBin1:C5.K5;0Wymbol0:c1;111:c1;112:c1;113:c1;114:c1;115:c1;116:c1;117:c1;118:c1;119:c1;11A:c1;12nd:c1;12postrophe:c1;11B:c1;11C:c1;12olon:c1;11D:c1;12ot:c1;11E:c1;12xclamationMark:c1;11F:c1;11G:c1;11H:c1;12yphen:c1;11I:c1;11J:c1;11K:c1;11L:c1;11M:c1;11N:c1;11O:c1;11P:c1;11Q:c1;12uestionMark:c1;11R:c1;11S:c1;11T:c1;11U:c1;12nderscore:c1;11V:c1;11W:c1;11X:c1;11Y:c1;11Z:c1;0VWarningSign1:C4.K6;170:C2.K1;171:C2.K1;172:C2.K1;173:C2.K1;174:C2.K1;175:C2.K1;176:C4.K2;162:C4.K2;163:C4.K6;164:C4.K2;165:C4.K6;166:C4.K2;167:C4.K2;168:C2.K1;169:C2.K1;16Easter10:C2.K1;1D1:C2.K1;1D3:C2.K1;1C2:C4.K6;1C3:C4.K6;1C9:C2.K1;0Window1x1Face:A2.I1;15lat:A2.I1;18Inv:A2.I1;14Inv:A2.I1;14Side:A2.I1;18Inv:A2.I1;15lope:A2.I1;132Face:A3.I1;15lat:A3.I1;18Inv:A3.I1;14Inv:A3.I1;14SideLeft:A3.I1;1CInv:A3.I1;18Right:A3.I1;1DInv:A3.I1;15lope:A3.I1;112x3Flat:A8.I2;18Inv:A8.I2;113x3Flat:AC.I3;18Inv:AC.I3;11Round:A2.I1;16Corner:A2.I1;1CInv:A2.I1;16Face:A2.I1;1AInv:A2.I1;16Inv:A2.I1;18wardsCorner:A2.I1;1JInv:A2.I1;0Rtereolith:c[130].d[130];0SorageShelf1:C[50].IA.K[50].a[50].c[50];122:IU.NK.OK.PK;123:IA.J2.YA.dA.eA;0QTruss:IK.aA;0VAngled:IK.aA;11Small:I2.a1;0VFloor:CG.IO.aU;10Angled:CG.IO.aU;16Inverted:CG.IO.aU;10Half:CE.IC.aK;10T:CG.IM.aU;10X:CG.IK.aU;0Wrame:IA.a5;0VHalf:IA.a5;0ZSmall:I1.a1;0VPillar:CA.KP.a4;11Corner:CA.KP.a4;11Diagonal:CC.KU.a6;11Offset:CA.KP.a4;11Slanted:CA.KP.a4;12mall:CA.KP.a4;11T:CC.KU.a6;11X:CF.KZ.a8;0VSloped:IA.a5;11Frame:I6.a3;11Small:I1.a1;0Wmall:I2.a1;0QViewport1:A8.CA.cA;0Y2:A8.CA.cA;0QWindow1x1Face:AO.IB;10lat:AP.IA;13Inv:AP.IA;0ZInv:AO.IB;0ZSide:AH.I9;13Inv:AH.I9;10lope:AZ.IC;0Y2Face:A[40].IF;10lat:A[50].IF;13Inv:A[50].IF;0ZInv:A[40].IF;0ZSideLeft:AQ.ID;17Inv:AQ.ID;13Right:AQ.ID;18Inv:AQ.ID;10lope:A[55].IG;0W2x3Flat:A[140].IP;13Inv:A[140].IP;0W3x3Flat:A[196].I[40];13Inv:A[196].I[40];0WRound:A[45].IF;11Corner:AX.ID;17Inv:AX.ID;11Face:AL.I9;15Inv:AL.I9;11Inv:A[45].IF;13wardsCorner:AK.ID;1EInv:AK.ID;0WWall:AA.CA.c8;10Left:A8.CA.cA;10Right:A8.CA.cA;0GDebugSphere1/DebugSphereLarge:BK.cA;0R2/DebugSphereLarge:BK.cA;0R3/DebugSphereLarge:BK.cA;0Icoy/LargeDecoy:BA.CA.L2.X1.cU;0MSmallDecoy:B1.C1.X1.a2.c2;0MTrussPillarDecoy:BA.CA.L2.X1.cU;0IfensiveCombatBlock/LargeDefensiveCombat:BK.CU.DK.KK.O4.cK;11SmallDefensiveCombat:BA.C5.D4.K2.O2.c2;0Hoor/(null):B2.C[40].E1.KA.O2.a4.c8;0LCorridorRoundDoor:B2.C[50].E2.O4.aA.c[45];12Inv:B2.C[50].E2.O4.aA.c[45];0LLargeBlockAngledDoorA:B2.C[40].E1.O4.cU;15B:B2.C[40].E1.O4.cU;0VBrigDoorA:B2.CU.E1.IK.O2.cA;13B:B2.CU.E1.IK.O2.cA;0VCentredDoor:B2.C[40].E1.O4.cU;16Glass:AA.B2.CF.E1.O4.cU;0VEvenWideDoor:B6.C[70].OA.a[60].c[300];0VGate:BA.C[100].OK.a[100].c[800];0VHalfCentredDoor:B2.C[40].E1.O4.cK;1AGlass:AA.B2.CF.E1.O4.cK;0VLabDoor:AK.B2.CK.E2.IA.O2;12Inv:AK.B2.CK.E2.IA.O2;0VNarrowDoor:B2.C[40].E1.O4.aA.cZ;15Half:B2.C[40].E1.O4.aA.cP;0VOffsetDoor:A6.B2.CZ.E1.O4.a4.cP;0VSmallGate:B6.C[70].OA.a[60].c[300];0LSlidingHatchDoor:AA.B2.C[50].E2.O4.aA.c[40];11Half:AA.B2.C[50].E2.O4.aA.cU;0MmallBlockAngledDoorA:B2.C[40].E1.O2.cK;0VCentredDoor:B2.CU.E1.O2.cA;16Glass:AA.B2.CA.E1.O2.cA;0QDoor:B2.CU.E1.K8.O2.a4.c6;0QSideDoor:A4.B2.CQ.E1.KA.O2.c8;0Hrill/LargeBlockDrill:B5.C[40].LC.O5.c[300];11Reskin:B5.C[40].LC.O5.c[300];0WPrototechDrill:BK.C[200].L[120].N[80].S3.T1.UK.V[200];0MSmallBlockDrill:B1.CU.L4.O1.cW;11Reskin:B1.CU.L4.O1.cW;0GEmissiveBlock/LargeNeonTubesBendDown:C1.K3.a3;1CUp:C4.KC.aC;18Circle:C4.KC.aC;19orner:C2.K6.a6;18Straight1:C2.K6.a6;1G2:C2.K6.a6;1GDown:C3.K9.a9;1GEnd1:C2.K6.a6;1J2:C4.KA.a6;18T:C3.K9.a9;18U:C6.KI.aI;0USmallNeonTubesBendDown:C1.K1.a1;1CUp:C1.K1.a1;18Circle:C1.K1.a1;19orner:C1.K1.a1;18Straight1:C1.K1.a1;1G2:C1.K1.a1;1GDown:C1.K1.a1;1GEnd1:C1.K1.a1;18T:C1.K1.a1;18U:C1.K1.a1;0IotionControllerBlock/EmotionControllerLarge:A6.BK.CU.EC.KA;1KSmall:A1.B5.C3.E1.K1;0HventControllerBlock/EventControllerLarge:BA.CU.E4.KA;1GSmall:B2.C3.E1.K2;0HxhaustBlock/LargeExhaustCap:C8.KA.O2;15Pipe:CA.L2.O4.cF;0TSmallExhaustCap:C2.K2.O1;15Pipe:C1.O2.a2.c2;0ItendedPistonBase/LargePistonBase:B5.CU.LA.OA.c[50];1EReskin:B5.CU.LA.OA.c[50];0ZSmallPistonBase:B1.C5.O2.a4.cA;1EReskin:B1.C5.O2.a4.cA;0GFlightMovementBlock/LargeFlightMovement:BK.CU.DK.KK.O4.cK;10SmallFlightMovement:BA.C5.D4.K2.O2.c2;0HunctionalBlock/LargeBlockAlgaeFarm:A[60].BA.CU.aU.cU;1FReskin:A[60].BA.CU.aU.cU;16ConduitDamaged:CA.aK;16FarmPlot:C[40].K[40].aA;16PrototechMicroEmitter:BK.CK.NA.QA.R5.V[50].dK;16SeparationCharge:B1.H4.LA.O2.cA;0WServicesTerminal:B8.CC.D6.E4.O2.X2.cN;0XmallBlockPrototechMicroEmitter:B4.C4.N2.Q4.R2.VK.d4;16SeparationCharge:B1.H1.L1.O1.c2;0GGravityGenerator/(null):B[40].C[60].J6.L4.O6.c[150];0WSphere/(null):B[40].C[60].J6.L4.O6.c[150];0Hyro/LargeBlockGyro:B5.C[40].L4.N[50].O4.c[600];0VPrototechGyro:B5.C[40].LG.N[50].R1.T1.U2.V[300];0LSmallBlockGyro:B3.C5.L1.O2.cP;0VPrototechGyro:B3.CK.L4.N5.R1.T1.U2.V[70];0GHeatVentBlock/LargeHeatVentBlock:CK.LA.O5.cP;0USmallHeatVentBlock:C1.L1.O1.c2;0HydrogenEngine/LargeHydrogenEngine:B4.C[70].LC.OC.P1.aK.c[100];1EReskin:B4.C[70].LC.OC.P1.aK.c[100];10PrototechReactor:B[100].C[200].QA.SU.T1.V[400].Y[1000].d[400];0VSmallHydrogenEngine:B1.CK.L4.O4.P1.a6.cU;1EReskin:B1.CK.L4.O4.P1.a6.c[40];0GInteriorLight/AirDuctLight:CU.KK.L4.cA;0UCorridorLight:CU.K[100];12NarrowStowage:CU.K[100];12RoundLight:CU.K[100];0ULabEquipment2:A[100].C[50].K[40].L4.O4;0WrgeBlockConduitLight:CF.aK;1GInv:CF.aK;14HalfTrofferLight:CA.KA.c5;1KInv:CA.KA.c5;14InsetAquarium:AA.CU.J1.KU.O1.aA;19Kitchen:A6.CU.KU.L8.O6;19Light:CA.KK.cA;19TerrariumDesert:AA.CU.J1.KU.O1.aA;1IForest:AA.CU.J1.KU.O1.aA;19WallLight:CA.KP;14LightRound:C2;19Square:C2;19_1corner:C3;1A2corner:C6;14TrofferLight:CA.KK.cA;0ZInsetPlanter:AU.CU.KU.O2.aA;0ZLightPanel:CA.K5;0UOffsetLight:C2;0UPassageSciFiLight:CK.K[74].a[48];0USmallBlockInsetLight:C2.K1.c1;14LightRound:C2;19Square:C2;19_1corner:C2;1A2corner:C4;14SmallLight:C2;0ZLight:C2;14Panel:C2.K1;0UTrussPillarLight:C8.KC.a2;1ASmall:C2.K1.a1;0OTurret/LargeInteriorTurret:B5.CK.K6.O2.a1.c4;0GJukebox/Jukebox:B4.CA.E4.KF;0OLargeBlockInsetEntertainmentCorner:BA.CK.E8.KU;0OSmallBlockJukeboxReskin:B2.C2.E1.K4;0ImpDrive/LargeJumpDrive:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];14Reskin:B[300].C[40].DK.JK.N[50].P[120].c[60].d[1000];0VPrototechJumpDrive:B[300].C[180].JU.QU.RK.T1.V[200].d[1400];0QSmallPrototechJumpDrive:BK.CK.J4.Q8.R4.T1.VF.d[100];0GKitchen/LargeBlockKitchen:A4.CU.KK.L6.O6;0GLCDPanelsBlock/LabEquipment:A4.B6.CF.KF.O1;171:A[40].CU.D4.KK.O4;173:AG.C[50].K[60].OC.Y2.d8;0XrgeBlockBillboard:A4.B6.CA.EA.KA;1ERound:A6.BA.CF.EK.KF;15LabDeskMicroscope:A6.B6.CK.D8.E4.KK;0VMedicalStation:B6.CF.E2.KF.M1.O2;0Hadder2/(null):CK.KA.aA;0OLadderShaft:C[40].K[80].a[50];0Vmall:CK.KA.aA;0OTrussLadder:CK.IK.KA.aU;0IndingGear/LargeBlockLandingGear:CK.O6.c[150];1DReskin:CA.O4.c[60];12MagneticPlate:C[60].OK.c[450];12SmallMagneticPlate:C3.O1.cF;0SSmallBlockLandingGear:C5.O1.c2;1DReskin:C3.O1.c2;12MagneticPlate:CF.O3.c6;12SmallMagneticPlate:C1.O1.c2;0IrgeGatlingTurret/(null):BA.C[40].NF.O8.a6.c[40];0ZAutoCannonTurret:BA.C[40].N6.O4.a4.cK;1FType2:BA.C[40].N6.O4.a4.cK;0ZLargeGatlingTurretReskin:BA.C[40].NF.O8.a6.c[40];0ZSmallGatlingTurret:BA.CU.N5.O4.a6.cF;1HReskin:BA.CU.N5.O4.a6.cF;0LMissileTurret/(null):BA.C[50].L6.NF.OG.c[40];0ZLargeBlockMediumCalibreTurret:BK.C[280].LU.NU.OK.c[300];1SType2:BK.C[280].LU.NU.OK.c[300];14CalibreTurret:BK.C[400].L[40].N[50].OU.c[450];1HType2:BK.C[400].L[40].N[50].OU.c[450];14MissileTurretReskin:BA.C[50].L6.NF.OG.c[40];0ZSmallBlockMediumCalibreTurret:BK.C[100].L6.NA.OA.c[50];1SType2:BK.C[100].L6.NA.OA.c[50];14MissileTurret:BA.C[40].L2.N5.O8.cF;1HReskin:BA.C[40].L2.N5.O8.cF;0IserAntenna/LargeBlockLaserAntenna:A4.B[50].C[40].DU.OG.XK.c[50].d[100];1FType2:A4.B[50].C[40].DU.OG.XK.c[50].d[100];0TSmallBlockLaserAntenna:A2.BU.CA.D5.O5.X5.cA.dA;1FType2:A2.BU.CA.D5.O5.X5.cA.dA;0GMedicalRoom/InsetRefillStation:CU.E4.KK.N2.O6;0SLargeMedicalRoom:BA.C[80].EA.K[240].L5.MF.N[60].aK;18Reskin:BA.C[80].EA.K[240].L5.MF.N[60].aK;0XRefillStation:CA.E4.K9.N2.O6;0SSmallRefillStation:CA.E4.K9.N2.O6;0IrgeBlock/LargeShipMergeBlock:B2.CF.L6.O2.cC;0RSmallShipMergeBlock:B1.C5.O1.a2.c4;10SmallMergeBlock:B1.C3.O1.a1.c2;0HotorAdvancedRotor/LargeAdvancedRotor:LA.cU;14HingeHead:CA.L5.cF;0ZMediumHingeHead:C5.L3.c8;0ZSmallAdvancedRotor:L6.cK;1HSmall:a6.cC;14HingeHead:C2.L1.c3;0TStator/LargeAdvancedStator:B5.CK.L5.O5.cU;15Hinge:B5.CK.L5.O5.cU;10MediumHinge:B3.CF.L3.O3.cK;10SmallAdvancedStator:B3.CF.L3.O3.cK;1JSmall:B1.C5.O1.a1.c6;15Hinge:B1.C5.L1.O1.c6;0LRotor/LargeRotor:LA.cU;0RSmallRotor:a6.cC;0LStator/LargeStator:B5.CK.L5.O5.cU;0SSmallStator:B3.CF.O3.a3.cK;0Muspension/OffroadShortSuspension1x1:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I2x2:CA.L6.O6.aC.cF;1LMirrored:CA.L6.O6.aC.cF;1I3x3:CA.L6.O6.aC.cF;1Lmirrored:CA.L6.O6.aC.cF;1I5x5:CU.LK.OK.aU.c[45];1Lmirrored:CU.LK.OK.aU.c[45];14mallShortSuspension1x1:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N2x2:C5.O1.a2.c5;1QMirrored:C5.O1.a2.c5;1N3x3:C5.O1.a2.c5;1Qmirrored:C5.O1.a2.c5;1N5x5:CA.O2.a4.cA;1Qmirrored:CA.O2.a4.cA;19uspension1x1:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I2x2:C7.O1.a2.c8;1LMirrored:C7.O1.a2.c8;1I3x3:C7.O1.a2.c8;1Lmirrored:C7.O1.a2.c8;1I5x5:CC.O2.a4.cG;1Lmirrored:CC.O2.a4.cG;14uspension1x1:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D2x2:CF.L6.O6.aC.cP;1GMirrored:CF.L6.O6.aC.cP;1D3x3:CF.L6.O6.aC.cP;1Gmirrored:CF.L6.O6.aC.cP;1D5x5:C[40].LK.OK.aU.c[70];1Gmirrored:C[40].LK.OK.aU.c[70];0WShortSuspension1x1:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B2x2:CA.L6.O6.aC.cF;1EMirrored:CA.L6.O6.aC.cF;1B3x3:CA.L6.O6.aC.cF;1Emirrored:CA.L6.O6.aC.cF;1B5x5:CU.LK.OK.aU.c[45];1Emirrored:CU.LK.OK.aU.c[45];0XmallShortSuspension1x1:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G2x2:C5.O1.a2.c5;1JMirrored:C5.O1.a2.c5;1G3x3:C5.O1.a2.c5;1Jmirrored:C5.O1.a2.c5;1G5x5:CA.O2.a4.cA;1Jmirrored:CA.O2.a4.cA;12uspension1x1:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B2x2:C7.O1.a2.c8;1EMirrored:C7.O1.a2.c8;1B3x3:C7.O1.a2.c8;1Emirrored:C7.O1.a2.c8;1B5x5:CC.O2.a4.cG;1Emirrored:CC.O2.a4.cG;0Xuspension1x1:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;162x2:CF.L6.O6.aC.cP;19Mirrored:CF.L6.O6.aC.cP;163x3:CF.L6.O6.aC.cP;19mirrored:CF.L6.O6.aC.cP;165x5:C[40].LK.OK.aU.c[70];19mirrored:C[40].LK.OK.aU.c[70];0HyProgrammableBlock/LargeProgrammableBlock:B2.C4.E1.L2.O1.cL;1MReskin:B2.C4.E1.L2.O1.cL;10SmallProgrammableBlock:B2.C2.E1.L2.O1.c2;1MReskin:B2.C2.E1.L2.O1.c2;0GOffensiveCombatBlock/LargeOffensiveCombat:BK.CU.DK.KK.O4.cK;11SmallOffensiveCombat:BA.C5.D4.K2.O2.c2;0HreDetector/LargeOreDetector:BP.C[40].DK.O5.c[50];18Reskin:BP.C[40].DK.O5.c[50];0SSmallBlockOreDetector:B1.C2.D1.O1.c3;0XOreDetectorReskin:B1.C2.D1.O1.c3;0HxygenFarm/LargeBlockOxygenFarm:A[60].BA.CU.aU.cU;1BReskin:A[60].BA.CU.aU.cU;0MGenerator/(null):B5.C5.L2.O4.c[120];0WIrrigationSystem:B5.CK.LA.O6.c[100];0WLargeBlockOxygenGeneratorLab:A[40].B5.CK.L4.O4.c[160];16PrototechOxygenGenerator:BK.C[40].LA.NA.RA.T1.UA.V[150];0WOxygenGeneratorSmall:B3.C8.L2.O1.c8;0WSmallBlockOxygenGeneratorLab:A3.B3.C8.L2.O1.c6;0MTank/(null):B8.C[40].L[40].a[60].c[80];0RLargeBlockOxygenTankLab:B8.C[40].L[40].a[60].c[80];0WHydrogenTank:B8.C[40].L[80].a[60].c[280];18Bulk:B8.C[40].L[80].a[60].c[280];18Industrial:B8.C[40].L[80].a[60].c[280];18Small:B8.C[40].L[40].a[60].c[80];1DLab:B8.C[40].L[40].a[60].c[80];0ROxygenTankSmall:B8.CA.L8.aA.cG;0RSmallHydrogenTank:B4.CK.LK.aU.c[40];18Bulk:B4.CK.LK.aU.c[40];18Lab:B4.CK.LK.aU.c[40];18Small:B4.C2.L1.a2.c3;0WOxygenTankSmall:B4.C1.L1.a1.c2;0GParachute/LgParachute:B2.CP.O3.a5.c9;0QSmParachute:B1.C2.O1.a1.c2;0Issage/(null):CK.K[74].a[48];0IthRecorderBlock/LargePathRecorderBlock:BK.CU.DK.KK.O4.cK;0YSmallPathRecorderBlock:BA.C5.D4.K2.O2.c2;0HistonBase/LargePistonBase:B5.CU.LA.OA.c[50];0RSmallPistonBase:B1.C5.O2.a4.cA;0MTop/LargePistonTop:L8.cA;14Reskin:L8.cA;0QSmallPistonTop:L2.c4;14Reskin:L2.c4;0Hlanter/LargeBlockPlanters:A8.CK.KA.a8;0Hrojector/LargeBlockConsole:B8.CU.EA.KK;0VProjector:B2.C4.L2.O1.cL;0QSmallProjector:B2.C2.L2.O1.c2;0GRadioAntenna/LargeBlockCompactRadioAntenna:B8.CK.LK.X[40].aU.c[40];1MReskin:B8.CK.K[80].X[40].aU.c[40];13RadioAntenna:B8.CU.L[40].X[40].a[60].c[80];1FDish:B8.C[40].I[120].X[40].c[80];0TSmallBlockCompactRadioAntennaReskin:B1.C1.K3.X4.a1.c2;13RadioAntenna:B1.C1.X4.a1.c2;0Heactor/LargeBlockLargeGenerator:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];1CWarfare2:B[75].C[70].L[40].N[40].OK.Y[2000].c[1000].d[100];0YSmallGenerator:BP.C[40].L8.N4.O6.Y[100].c[80];1CWarfare2:BP.C[40].L8.N4.O6.Y[100].c[80];0OSmallBlockLargeGenerator:BP.C9.L3.N9.O5.Y[95].c[60];1CWarfare2:BP.C9.L3.N9.O5.Y[95].c[60];0YSmallGenerator:BA.CA.L1.N2.O1.Y3.c3;1CWarfare2:BA.CA.L1.N2.O1.Y3.c3;0Ifinery/Blast Furnace:BA.CK.OA.c[120];0PLargePrototechRefinery:BK.C[40].LK.NK.S5.T1.UA.V[675];0URefinery:BK.C[40].LK.NK.OG.c[1200];12Industrial:BK.C[40].LK.NK.OG.c[1200];0PSmallPrototechRefinery:BK.CK.LG.NK.S2.T1.U3.V[70];0JlectorLight/LargeBlockFloodlight:A4.CK.IA.KA.c8;1FAngled:A4.CK.IA.KA.c8;1FCornerL:A4.CK.IA.KA.c8;1LR:A4.CK.IA.KA.c8;16rontLight:A4.CF.KK.L2.c8;0VOffsetSpotlight:A1.C2;0VRotatingLightLarge:C3.O1;18Small:C3.O1;0VSmallBlockFloodlight:A2.C1.I4.K1.c1;1FAngled:A2.C1.I4.K1.c1;1LRotated:A2.C1.I4.K1.c1;1FCornerL:A2.C1.I4.K1.c1;1LR:A2.C1.I4.K1.c1;1FDown:A2.C1.I4.K1.c1;16rontLight:A2.C1.K1.L1.c1;0ImoteControl/LargeBlockRemoteControl:BF.CA.KA.O1;0USmallBlockRemoteControl:B1.C1.K2.O1;0GSafeZoneBlock/SafeZoneBlock:B[120].C[180].JA.N[80].c[800].f5;17Reskin:B[120].C[180].JA.N[80].c[800].f5;0Hearchlight/LargeSearchlight:A4.B5.CK.L2.O4.c5;0SSmallSearchlight:A2.B5.C3.L1.O2.c1;0InsorBlock/LargeBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0SSmallBlockSensor:B6.C5.D6.K5.X1.c2;18Reskin:B6.C5.D6.K5.X1.c2;0HhipConnector/Connector:BK.C[40].O8.aC.c[150];13Medium:B6.CC.O6.a6.cL;13Small:B4.C4.O1.a2.c7;0ULargeBlockInsetConnector:BK.C[40].O8.aC.c[150];1ISmall:BK.C[40].O8.aC.c[150];14Structural_PlatformConnector:BK.C[40].O8.aC.c[500];0USmallBlockInsetConnector:B4.C4.O1.a2.c7;1IMedium:B6.CC.O6.a6.cL;0KGrinder/LargeShipGrinder:B2.CU.L1.O4.cK;18Reskin:B2.CU.L1.O4.cK;0SSmallShipGrinder:B2.CH.O4.a4.cC;18Reskin:B2.CH.O4.a4.cC;0KWelder/LargeShipWelder:B2.CU.L1.O2.cK;16Reskin:B2.CU.L1.O2.cK;0RSmallShipWelder:B2.CH.O2.a6.cC;16Reskin:B2.CH.O2.a6.cC;0HmallGatlingGun/(null):B1.C1.N2.O1.a6.c4;0WSmallBlockAutocannon:B1.C2.N2.O1.a2.c6;1GType2:B1.C2.N2.O1.a2.c6;11GatlingGunWarfare2:B1.C1.N2.O1.a6.c4;0LMissileLauncher/(null):B1.C2.L4.N1.O1.c4;11LargeBlockLargeCalibreGun:B5.CK.LK.NK.c[250];1QType2:B5.CK.LK.NK.c[250];1BTorpedoLauncher:BK.C[100].L[40].N[50].OA.c[300];16FlareLauncher:B4.CA.LA.cK;16InsetFlareLauncher:B4.CA.LA.cK;16MissileLauncher:B4.C8.LP.NU.O6.cZ;11SmallBlockTorpedoLauncher:BA.CK.L5.N5.O2.cU;16FlareLauncher:B1.C1.L3.c2;16InsetFlareLauncher:B1.C1.L3.c2;16MissileLauncherWarfare2:B1.C2.L4.N1.O1.c4;10Reload/LargeRailgun:B[100].C[150].L[60].P[100].c[350].d[150];17SmallBlockMediumCalibreGun:B1.CA.LA.N5.cP;1XType2:B1.CA.LA.N5.cP;1CRailgun:BK.CK.L6.PA.cP.dK;1DocketLauncherReload:B2.CO.K[50].L8.NA.O4.a[50].c8;0HolarPanel/LargeBlockColorableSolarPanel:A4.B4.CE.IC.bW.c4;1KCorner:A2.B4.C7.I6.bG.c2;1QInverted:A2.B4.C7.I6.bG.c2;11SolarPanel:A4.B4.CE.IC.bW.c4;0RSmallBlockColorableSolarPanel:A1.B1.C2.I4.b8.c2;1KCorner:A1.B1.C2.I2.b4.c1;1QInverted:A1.B1.C2.I2.b4.c1;11SolarPanel:A1.B1.C2.I4.b8.c2;0IundBlock/LargeBlockSoundBlock:B3.C6.K4;0RSmallBlockSoundBlock:B3.C6.K4;0HpaceBall/SpaceBallLarge:BK.CU.J3.c[225];0ZSmall:B7.CA.J1.c[70];0HtoreBlock/AtmBlock:BA.CK.E4.O2.cK;0RStoreBlock:BA.CK.E4.O6.cU;0HurvivalKit/SurvivalKit:B5.C2.E1.M3.O4.c6;13Large:B5.C2.E1.M3.O4.cU;18Reskin:B5.C2.E1.M3.O4.cU;13SmallReskin:B5.C2.E1.M3.O4.c6;0GTargetDummyBlock/TargetDummy:B4.E1.O2.aA.cF;0HerminalBlock/ControlPanel:B1.C1.E1.c1;0ULargeBlockAccessPanel1:B5.CF.K5;1F2:CF.K5.aA;1F4:CA.KA;14SciFiTerminal:B2.C4.E4.K2;15erverRack2:CK.KU;0ZControlPanelPedestal:B1.CA.E1.K5;10rate:CO.O4.a8.cK;0ZFreezer:AA.CK.KK.aA;0USmallBlockAccessPanel1:C8.K2.a2;1F2:C2.K1.a1;1F3:C4.K1.a1;1F4:CA.KA;14FirstAidCabinet:C3.K3;14KitchenFridge:A2.C6.K4.O1;1BMicrowave:A2.C6.K4.O1;1BOven:A4.CC.K8.O1;0ZControlPanel:B1.C1.E1.c1;1BPedestal:B1.CA.E1.K5;0IxtPanel/HoloLCDLarge:B8.CA.O1;0XSmall:B8.C5.O1;0QLargeBlockCorner_LCD_1:B3.C5.E1;1B2:B3.C5.E1;1BFlat_1:B3.C5.E1;1G2:B3.C5.E1;0VCurvedLCDPanel:AA.B6.CK.EA.KK;0VDiagonalLCDPanel:A8.B6.CA.EA.KA;0VFullBlockLCDPanel:A6.B6.CK.EA.KK;0VLCDPanel:A6.B6.C6.EA.K1;133x3:A[50].BA.C[50].E[90].KA;135x3:A[90].BF.C[90].E[150].KF;155:A[150].BP.C[150].E[250].KP;13Wide:AC.BC.CC.EK.K2;0VTextPanel:A2.B6.C6.EA.K1;0QSmallBlockConsoleModuleScreens:B2.C6.E2.K6;12rner_LCD_1:B2.C3.E1;1B2:B2.C3.E1;1BFlat_1:B2.C3.E1;1G2:B2.C3.E1;0VCurvedLCDPanel:A1.B4.C4.E3.K4;0VDiagonalLCDPanel:A1.B4.C4.E3.K4;0VFullBlockLCDPanel:A1.B4.C4.E3.K4;0VLCDPanel:A2.B4.C4.E3.K1;13Wide:A2.B8.C8.E6.K1;0VTextPanel:A1.B4.C4.E3.K1;0QTransparentLCDLarge:AA.B6.C8.EA;14Small:A1.B4.C4.E3;0Hhrust/LargeBlockLargeAtmosphericThrust:C[60].L[50].N[40].O[1100].c[230];1JSciFi:C[60].L[50].N[40].O[1100].c[230];12FlatAtmosphericThrust:CP.LK.NF.O[400].c[90];1NDShape:CP.LK.NF.O[400].c[90];1NRound:CP.LK.NF.O[400].c[90];12HydrogenThrust:C[180].L[40].N[250].c[150];1GIndustrial:C[180].L[40].N[250].c[150];1GReskin:C[180].L[40].N[250].c[150];12ModularThruster:C[100].L[40].c[150].e[960];12Thrust:C[100].L[40].c[150].e[960];18SciFi:C[100].L[40].c[150].e[960];0XPrototechThruster:C[325].L[160].N[250].S5.T1.V[500].W[60];0XSmallAtmosphericThrust:C[50].L8.NA.O[110].cZ;1JSciFi:C[50].L8.NA.O[110].cZ;12FlatAtmosphericThrust:CK.L3.N3.OU.cF;1NDShape:CK.L3.N3.OU.cF;1NRound:CK.L3.N3.OU.cF;12HydrogenThrust:C[60].L8.N[40].cP;1GIndustrial:C[60].L8.N[40].cP;1GReskin:C[60].L8.N[40].cP;12ModularThruster:C[60].L8.cP.e[80];12Thrust:C[60].L8.cP.e[80];18SciFi:C[60].L8.cP.e[80];0NSmallBlockLargeAtmosphericThrust:CU.L4.N8.O[90].cK;1JSciFi:CU.L4.N8.O[90].cK;12FlatAtmosphericThrust:CE.L2.N3.OU.c8;1NDShape:CE.L2.N3.OU.c8;1NRound:CE.L2.N3.OU.c8;12HydrogenThrust:CU.LA.NM.cU;1GIndustrial:CU.LA.NM.cU;1GReskin:CU.LA.NM.cU;12ModularThruster:C2.L5.c5.eC;12Thrust:C2.L5.c5.eC;18SciFi:C2.L5.c5.eC;0XPrototechThruster:CC.L1.N5.S1.T1.VA.W3;0XSmallAtmosphericThrust:CM.L1.N1.OI.c3;1JSciFi:CM.L1.N1.OI.c3;12FlatAtmosphericThrust:CB.L1.N1.O6.c2;1NDShape:CB.L1.N1.O6.c2;1NRound:CB.L1.N1.O6.c2;12HydrogenThrust:CF.L2.N4.c7;1GIndustrial:CF.L2.N4.c7;1GReskin:CF.L2.N4.c7;12ModularThruster:C2.L1.c2.e1;12Thrust:C2.L1.c2.e1;18SciFi:C2.L1.c2.e1;0HimerBlock/TimerBlockLarge:B5.CU.K6;11ReskinLarge:B5.CU.K6;17Small:B1.C3.K2;11Small:B1.C3.K2;0HransponderBlock/LargeBlockTransponder:BA.CK.X5.cU;0XSmallBlockTransponder:B2.C2.X1.c3;0HurretControlBlock/LargeTurretControlBlock:BK.CU.DK.E6.KK.O4.cK;0ZSmallTurretControlBlock:BA.CA.D4.E1.K4.O2.c4;0GUpgradeModule/LargeEffectivenessModule:C[50].O4.aF.c[100].dK;10nergyModule:C[40].O4.PK.aK.c[100];0ZProductivityModule:B[60].C[40].O4.aK.c[100];0GVendingMachine/FoodDispenser:BA.CA.EA.KK.O4;0VVendingMachine:BA.CA.E4.KK.O4;0HirtualMass/VirtualMassLarge:BK.CU.J9.c[90].dK;13Small:B2.C2.J1.c3.d2;0GWarhead/LargeExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B2.CC.H6.IO.aC.cK;10Type2:B2.CC.H6.IO.aC.cK;0OSmallExplosiveBarrel:B1.C6.H2.L1.a2.c5;0TWarhead:B1.C1.H2.I1.a2.c4;10Type2:B1.C1.H2.I1.a2.c4;0Hheel/OffroadRealWheel:C[50].LK.c[70];121x1:CU.LA.cU;15mirrored:CU.LA.cU;122x2:C[40].LF.c[50];15Mirrored:C[40].LF.c[50];125x5:C[70].LU.c[130];15mirrored:C[70].LU.c[130];12mirrored:C[50].LK.c[70];0TSmallRealWheel:CF.L3.c8;171x1:C5.L1.c2;1Amirrored:C5.L1.c2;172x2:CF.L3.c8;1AMirrored:CF.L3.c8;175x5:CP.L5.cF;1Amirrored:CP.L5.cF;17mirrored:CF.L3.c8;0YWheel1x1:C5.L1.c2;132x2:CA.L2.c5;133x3:CF.L3.c8;135x5:CP.L5.cF;0TWheel1x1:CU.LA.cU;0Y2x2:C[40].LF.c[50];0Y3x3:C[50].LK.c[70];0Y5x5:C[70].LU.c[130];0MRealWheel:C[50].LK.c[70];0V1x1:CU.LA.cU;0Ymirrored:CU.LA.cU;0V2x2:C[40].LF.c[50];0YMirrored:C[40].LF.c[50];0V5x5:C[70].LU.c[130];0Ymirrored:C[70].LU.c[130];0Vmirrored:C[50].LK.c[70];0MSmallRealWheel:CF.L3.c8;101x1:C5.L1.c2;13mirrored:C5.L1.c2;102x2:CF.L3.c8;13Mirrored:CF.L3.c8;105x5:CP.L5.cF;13mirrored:CP.L5.cF;10mirrored:CF.L3.c8;0RWheel1x1:C5.L1.c2;0W2x2:CA.L2.c5;0W3x3:CF.L3.c8;0W5x5:CP.L5.cF;0MWheel1x1:CU.LA.cU;0R2x2:C[40].LF.c[50];0R3x3:C[50].LK.c[70];0R5x5:C[70].LU.c[130];0HindTurbine/LargeBlockWindTurbine:B2.CK.IO.K[40].O8;1DReskin:B2.CK.IO.K[40].O8;"
;static Dictionary<string,int[]>ɫ=ɪ();public static bool Ā(string ɬ,out int[]þ)=>ɫ.TryGetValue(ɬ,out þ);public static
string Ă(int ā)=>ɨ[ā];static Dictionary<string,int[]>ɪ(){Dictionary<string,int[]>ɭ=new Dictionary<string,int[]>();string ɮ=
string.Empty;int Ǩ=0;while(Ǩ<ɩ.Length){int ɰ=ɯ(ɩ[Ǩ])*36+ɯ(ɩ[Ǩ+1]);Ǩ+=2;int ɱ=ɩ.IndexOf(':',Ǩ);string ɲ=ɮ.Substring(0,ɰ)+ɩ.
Substring(Ǩ,ɱ-Ǩ);Ǩ=ɱ+1;List<int>ɳ=new List<int>();while(ɩ[Ǩ]!=';'){int ā=ɴ(ɩ[Ǩ]);Ǩ++;int Ą;if(ɩ[Ǩ]=='['){int ɵ=ɩ.IndexOf(']',Ǩ);Ą
=int.Parse(ɩ.Substring(Ǩ+1,ɵ-Ǩ-1));Ǩ=ɵ+1;}else{Ą=ɯ(ɩ[Ǩ]);Ǩ++;}ɳ.Add(ā);ɳ.Add(Ą);if(ɩ[Ǩ]=='.'){Ǩ++;}}ɭ.Add(ɲ,ɳ.ToArray());
ɮ=ɲ;Ǩ++;}return ɭ;}static int ɯ(char Ĝ){if(Ĝ>='0'&&Ĝ<='9'){return Ĝ-'0';}return Ĝ-'A'+10;}static int ɴ(char Ĝ){if(Ĝ>='A'
&&Ĝ<='Z'){return Ĝ-'A';}if(Ĝ>='a'&&Ĝ<='z'){return Ĝ-'a'+26;}if(Ĝ>='0'&&Ĝ<='9'){return Ĝ-'0'+52;}return Ĝ=='-'?62:63;}