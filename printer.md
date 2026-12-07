# Classe `PrinterMonitor`

`PrinterMonitor` controlla una stampante 3D costruita in *Space Engineers*.
È associata a un `IMyProjector` e coordina il movimento degli attuatori,
saldatrici, luci e sensori della stampante identificata dal nome.

La classe è annidata in `Program` ed è usata insieme alle classi `Piston`,
`Rotor`, agli enum `state` e `typePrinter` e al rilevamento dei proiettori
implementato in `Program`.

## Configurazione

Il proiettore deve contenere nei Custom Data una sezione INI valida:

```ini
[Printer]
name=Stampante1
step=2.5
type=axis
minXStep=2
maxXStep=12
minYStep=1
maxYStep=8
componentStockThreshold=10
; solo per type=rotor
rotorVelocityRPM=3
; opzionali, condivisi da tutti i pistoni
pistonWorkingVelocity=0.5
pistonHomingVelocity=1
```

| Chiave | Tipo | Predefinito | Descrizione |
| --- | --- | --- | --- |
| `name` | Testo | Nessuno | Nome univoco della stampante. È valido solo se non vuoto e non contiene `[`, `]`, `=`, CR o LF. |
| `step` | Float | `2.5` | Spostamento fra una posizione di costruzione e la successiva, in metri. |
| `type` | Testo | `axis` | Modalità `axis` oppure `rotor`. |
| `minXStep`, `maxXStep` | Intero non negativo | `0`, corsa completa | Primo e ultimo passo X inclusi nella scansione axis. |
| `minYStep`, `maxYStep` | Intero non negativo | `0`, corsa completa | Primo e ultimo passo Y inclusi nella scansione axis. |
| `componentStockThreshold` | Intero non negativo | `10` | Quantità minima di ciascun componente; `0` disabilita l'attesa per scorte basse. |
| `rotorVelocityRPM` | Float positivo | `3` RPM | Velocità di rotazione, usata in modalità `rotor`. |
| `pistonWorkingVelocity` | Float positivo | `0.5` m/s | Velocità di lavoro condivisa dai pistoni X/Y/Z. |
| `pistonHomingVelocity` | Float positivo | `1` m/s | Velocità condivisa dai pistoni durante `goHome`. |

Se `step` è mancante o minore o uguale a zero, il costruttore usa `2.5`.
Qualsiasi valore diverso da `rotor` viene interpretato come modalità `axis`.

I parametri di velocità possono essere omessi: in tal caso i pistoni usano
`0.5` m/s in lavoro e `1` m/s durante l'homing, in entrambe le modalità.
I valori presenti devono essere numeri finiti maggiori di zero; una
configurazione non valida viene segnalata e rifiutata. La soglia scorte `0`
svuota le carenze memorizzate e disabilita solo l'attesa per le scorte: non
disabilita l'attesa per blocchi incompleti. Anche una soglia non intera o
negativa viene rifiutata.

I limiti XY sono opzionali e si applicano solo a `axis`. Ogni valore indica
un numero di incrementi `step` a partire dal pistone completamente rientrato
(passo `0`); i target risultanti sono limitati alla corsa fisica del pistone.
Se manca un limite minimo, vale `0`; se manca un limite massimo, viene usata
l'intera corsa, incluso il punto terminale anche quando non è un multiplo esatto
di `step`. Se un limite minimo supera quello massimo, oppure un valore non è
un intero non negativo, la configurazione del proiettore viene rifiutata e
segnalata. I limiti sopra la corsa disponibile vengono limitati ai passi
raggiungibili. Le correzioni `gapx` e `gapy` continuano ad applicarsi ai target.

Il Programmable Block non può ricavare le dimensioni o le coordinate X/Y dei
blocchi proiettati: questi limiti vanno misurati e configurati manualmente
rispetto alla corsa dei pistoni, non sono una lettura automatica del blueprint.

Tutti i parametri `[Printer]` vengono ricaricati quando viene creato il monitor
e a ogni comando `start`. Se cambia un parametro di movimento, la scansione
riparte dall'inizio con i nuovi valori.

Il nome deve essere univoco fra i proiettori configurati e ogni stampante deve
usare una griglia distinta. Questi controlli sono effettuati dal programma
prima della creazione o riutilizzo del monitor.

## Gruppi e nomi dei blocchi

`findPrinterObj()` cerca tutti i blocchi terminali il cui gruppo ha il nome
espresso da `Name`. Nei blocchi trovati, separa:

- `IMyShipWelder` nella lista `welders`;
- `IMyLightingBlock` nella lista `lights`;
- `IMySensorBlock` nella lista `sensors`.

Gli attuatori sono cercati con le convenzioni seguenti:

| Campo | Nome cercato |
| --- | --- |
| `pistonX` | `<nome>_px` |
| `pistonY` | `<nome>_py` |
| `pistonZ` | `<nome>_pz` |
| `rotorX` | `<nome>_rx` |

Quando vengono trovate luci, vengono configurate con colore azzurro
`(0, 180, 255)`. Le luci interne ricevono lampeggio con intervallo di un secondo;
le altre luci hanno lampeggio disabilitato tramite intervallo zero.

I sensori vengono attivati all'avvio e disattivati da `stop()`.

## Costruzione

```csharp
PrinterMonitor printer = new PrinterMonitor("Stampante1", projector);
```

Il costruttore riceve il nome e il proiettore e carica la configurazione
iniziale dai Custom Data. La velocità predefinita degli attuatori è `0.5`.

### Metodo `start()`

Avvia o riprende la stampante:

1. rilegge i parametri `[Printer]` dai Custom Data del proiettore (`step`,
   `type`, gap e limiti XY);
2. imposta lo stato a `state.start`;
3. cerca nuovamente blocchi e attuatori;
4. inizializza il monitoraggio dei blocchi presenti;
5. abilita saldatrici e luci;
6. abilita i sensori;
7. inizializza o riprende `currentStep`.

In modalità `axis`, al primo avvio porta Z al piano più alto raggiungibile con
incrementi di `step` e avvia la scansione XY dal centro. In modalità `rotor`,
porta Z alla posizione corrispondente allo step corrente, ritrae Y, avvia il
rotore X e segnala l'errore se Z, Y o rotorX non sono stati trovati.
Durante un movimento crescente del pistone Z le saldatrici vengono disabilitate
e riabilitate quando Z raggiunge il target; durante un movimento decrescente
restano abilitate.

Il valore `currentStep` già assegnato o ripristinato viene preservato da
`start()` se i parametri di movimento non sono cambiati. Se cambia `step`,
`type`, un gap o un limite XY, il cursore viene azzerato per non riprendere da
una posizione calcolata con la configurazione precedente. Le modifiche ai
Custom Data hanno effetto al successivo comando `start`, senza ricompilare lo
script.

### Metodo `pause()`

Imposta `state.pause` e ferma i pistoni X, Y, Z e il rotore X. Non modifica
direttamente il valore `currentStep`, quindi una successiva ripresa può continuare
dalla posizione memorizzata.

### Metodo `stop()`

Imposta `state.goHome`, azzera `currentStep`, disabilita saldatrici e sensori,
cancella gli snapshot dei blocchi e ferma il monitoraggio dell'attesa.

In modalità `axis` riporta X e Y al centro dell'area di scansione configurata
e Z a zero. In modalità `rotor` estende Y e arresta il rotore X.

## Stati

`PrinterMonitor.State` usa l'enum `state` definito in `Program`:

| Stato | Significato | luci |
| --- | --- | --- |
| `stop` | Stampante ferma; in modalità `axis`, X/Y sono al centro dell'area di scansione e Z a zero. | Niente |
| `goHome` | Movimento verso la posizione iniziale. | lampeggianti verdi |
| `start` | Stato operativo: controllo della posizione e monitoraggio della costruzione. | lampeggianti gialle |
| `pause` | Movimento degli attuatori fermato da `pause()`. | lampeggianti blu |
| `error` | Il comando `collision` ferma pistoni, rotore e saldatrici; in modalità `axis` salva il piano Z corrente per la ripresa. | rosse fisse |
| `waitForWelding` | Attesa del completamento dei blocchi incompleti rilevati sulla griglia. | lampeggianti gialle |

## Controllo del movimento

`control()` deve essere chiamato periodicamente dal ciclo `Main`.

### Modalità `axis`

Quando lo stato è `start`, il piano XY viene percorso con una spirale quadrata
discreta, in senso orario, a partire dal centro dei limiti configurati (o dal
centro della corsa completa se i limiti non sono specificati). Le coordinate
di ciascun asse avanzano di `step`; la corsa completa include anche il limite
massimo quando non è un multiplo esatto dello step. La sequenza della spirale è
+X, -Y, -X, +Y, con lati progressivamente più lunghi, e copre ogni posizione
dell'area selezionata una volta.

```text
currentStep[0] = indice della posizione nella spirale XY (base 1)
currentStep[1] = riservato
currentStep[2] = indice del piano Z, da 0 al massimo raggiungibile
```

Una volta raggiunta ogni posizione, il cursore avanza alla successiva. Dopo
l'ultimo punto XY, Z scende di uno `step` e la scansione riparte dal centro;
questa sequenza prosegue fino al piano Z zero. Sul piano zero la stampante
rimane all'ultimo punto della spirale. Lo stato `stop` riporta X e Y al centro
dell'area di scansione e Z a zero prima di passare a `stop`.

I comandi `nextz <nome>` e `prevz <nome>` selezionano rispettivamente il piano
successivo o precedente di uno `step` e azzerano il cursore XY, così la scansione
riparte dal centro del piano selezionato. I comandi sono disponibili solo in
modalità `axis`; agli estremi il piano resta limitato all'intervallo
`0..MaxLimitZ` (arrotondato allo step raggiungibile). Se la stampante è in
`start`, il nuovo target viene applicato dal ciclo di controllo; negli altri
stati resta selezionato per la successiva ripresa.

Quando lo stato è `goHome`, il metodo porta X e Y al centro dell'area di
scansione configurata e Z a zero. Dopo il completamento dei tre movimenti lo
stato passa a `stop`.

Mentre lo stato è `waitForWelding`, ferma Y, X e Z; in modalità `axis` Y viene
fermato esplicitamente e X/Z vengono arrestati con la gestione comune.

### Modalità `rotor`

Quando lo stato è `start`, `control()` richiede al pistone Z di raggiungere
`currentStep * step`. Quando Z raggiunge il target, `currentStep` viene
incrementato.

Durante `goHome`, Y deve raggiungere `MaxLimit` e solo successivamente Z viene
portato a zero. 

L'asse Y è indicato come automatico tramite sensore nella configurazione
generale della stampante. Il codice di `PrinterMonitor` non legge direttamente
il sensore: esso deve essere integrato altrove o nel comportamento dei relativi
blocchi.

## Rilevamento della costruzione

`beginPrinter()` analizza i blocchi terminali della griglia del proiettore.
Confronta la posizione fisica di ciascun blocco con il proiettore e costruisce
tre raccolte:

- `KnownBlocks`: posizioni già rilevate;
- `IncompleteBlocks`: posizioni con componenti mancanti o integrità incompleta;
- una base iniziale per decidere se entrare in `waitForWelding`.

Se esiste già almeno un blocco incompleto, lo stato iniziale è
`waitForWelding`. In caso contrario è `start`.

`updateConstructionState(program)` viene chiamato nel ciclo principale per
stati `start` o `waitForWelding`. Il metodo:

1. ricostruisce le posizioni presenti sulla griglia;
2. individua nuovi blocchi incompleti;
3. passa immediatamente a `waitForWelding` quando uno appare;
4. non ricontrolla subito la prima attesa, se richiesto da
   `SkipWaitElapsedOnce`;
5. accumula `WaitElapsed`;
6. attende almeno cinque secondi prima di verificare i blocchi incompleti;
7. usa `GetMissingComponents()` e `IsFullIntegrity` per stabilire se sono
   completati;
8. rimuove i blocchi completati e torna a `start` quando l'elenco è vuoto e
   non ci sono componenti necessari sotto soglia.

Se un blocco ancora incompleto resta nella lista, `WaitElapsed` viene azzerato
e la verifica viene ripetuta dopo un nuovo periodo di attesa.

### Limiti del rilevamento

Il programma non può enumerare direttamente tutti gli `IMySlimBlock` della
griglia dal Programmable Block. Perciò usa i blocchi terminali accessibili
attraverso `GridTerminalSystem`.

Questa scansione può non rilevare blocchi non terminali, come alcuni blocchi
armor. Inoltre la rilevazione in `beginPrinter()` e
`updateConstructionState()` verifica solo le posizioni presenti nella griglia
del proiettore. Blocchi che non diventano mai terminali potrebbero non essere
monitorati correttamente.

### Attesa per scorte basse

Per coprire i blocchi non terminali, il programma confronta i componenti
richiesti dai blocchi residui di ciascun proiettore con le quantità presenti
negli inventari accessibili tramite `GridTerminalSystem`. Il calcolo dei
componenti richiesti usa le ricette note in `BlueprintRecipes`; i blocchi con
ricetta non disponibile non contribuiscono a questo controllo.

La quantità viene aggregata per tipo di componente tra gli inventari. Se un
componente richiesto scende sotto
`Program.PrinterComponentStockThreshold` (predefinito `10`), la stampante entra
in `waitForWelding`: il movimento si ferma, ma le saldatrici restano abilitate.
La quantità viene aggiornata insieme alla scansione cargo, ogni cinque secondi.

Ogni tipo di componente che scende sotto soglia viene ricordato come carenza;
la stampante riprende quando tutti i tipi entrati in carenza superano la
soglia. Se una quantità è esattamente uguale alla soglia, mantiene la
condizione precedente: un componente già in carenza continua a bloccare la
stampante, mentre un componente che non era sceso sotto soglia non attiva
l'attesa. La ripresa richiede inoltre che sia risolta l'eventuale attesa per
blocchi incompleti rilevati fisicamente.

## Conteggio del blueprint

`updateRemainingBlockSnapshot()` crea uno snapshot di
`Projector.RemainingBlocksPerType`.

Restituisce `true` quando un tipo di blocco presente nello snapshot precedente
ha un conteggio inferiore nello snapshot corrente. Il ciclo principale usa
questo risultato per aggiungere un indicatore di avanzamento allo stato
visualizzato.

Le informazioni vengono conservate in:

- `RemainingBlockCounts`: ultimi conteggi per tipo;
- `HasRemainingSnapshot`: indica se è disponibile uno snapshot precedente.

Questa verifica segnala che il blueprint è avanzato, ma non identifica né
la posizione né il tipo del singolo blocco appena completato.

## Luci e saldatura

`light(bool state)` abilita o disabilita tutte le luci raccolte in `lights`.

`welder(bool state)` abilita o disabilita tutte le saldatrici raccolte in
`welders`.

All'avvio entrambe le funzioni sono invocate con `true`. Lo stop delle
saldatrici avviene con `stop()`; in pausa le saldatrici non vengono
disabilitate dal metodo attuale.

## Proprietà

| Proprietà | Tipo | Descrizione |
| --- | --- | --- |
| `Name` | `string` | Nome univoco della stampante. |
| `Projector` | `IMyProjector` | Proiettore associato alla stampante. |
| `State` | `state` | Stato operativo corrente. |
| `Velocity` | `float` | Velocità usata dalle operazioni di movimento. Predefinita a `0.5`. |
| `KnownBlocks` | `HashSet<Vector3I>` | Posizioni dei blocchi rilevati nell'ultimo controllo. |
| `IncompleteBlocks` | `HashSet<Vector3I>` | Posizioni monitorate come incomplete. |
| `RemainingBlockCounts` | `Dictionary<string, int>` | Ultimo snapshot dei conteggi residui del blueprint. |
| `WaitElapsed` | `TimeSpan` | Tempo accumulato nello stato `waitForWelding`. |
| `HasRemainingSnapshot` | `bool` | Indica se esiste già uno snapshot dei conteggi residui. |
| `SkipWaitElapsedOnce` | `bool` | Salta il primo accumulo di attesa dopo il passaggio a `waitForWelding`. |
| `currentStep` | `int[]` | In modalità `axis`, indice 0 = cursore spirale XY (base 1), indice 1 riservato, indice 2 = piano Z; in modalità `rotor`, indice 0 = passo Z. |
| `welders` | `List<IMyShipWelder>` | Saldatrici controllate dalla stampante. |
| `lights` | `List<IMyLightingBlock>` | Luci controllate dalla stampante. |
| `sensors` | `List<IMySensorBlock>` | Sensori associati alla stampante. |
| `pistonX`, `pistonY`, `pistonZ` | `Piston` | Attuatori degli assi X, Y e Z. |
| `rotorX` | `Rotor` | Attuatore dell'asse X in modalità `rotor`. |
| `type` | `typePrinter` | Modalità `axis` o `rotor`. |

## Persistenza dello stato

Il programma esterno salva per ogni stampante una sezione:

```ini
[Printer:<nome>]
StateOfPrinter=<stato>
Step0=<cursore XY axis o passo Z rotor>
Step1=<riservato>
Step2=<piano Z axis>
```

Lo stato `start` viene salvato come `pause`, evitando il riavvio automatico
della stampante dopo il reload dello script. Stato e passi vengono caricati
quando il monitor della stampante viene creato. `stop`, `pause`, `goHome`,
`waitForWelding` e gli altri stati vengono ripristinati secondo il valore
salvato se viene riconosciuto dall'enum; i passi non presenti o non validi
vengono inizializzati a zero. Alla creazione il monitor ritrova anche i blocchi
controllati, così le luci vengono aggiornate in base allo stato ripristinato.

## Avvertenze operative

- I comandi devono usare il nome esatto configurato nel proiettore; il
  confronto dei nomi è case-insensitive.
- Le modalità `axis` e `rotor` richiedono i gruppi e i nomi di blocchi
  descritti sopra.
- Modalità `axis` presume che `pistonX` e `pistonY` siano disponibili per
  calcolare il passo. Modalità `rotor` presume che `pistonZ` sia disponibile
  nel controllo operativo.