# Monitoraggio della stampante

## Configurazione

Ogni proiettore da gestire deve avere nei Custom Data:

```ini
[Printer]
name=Stampante1
step=2.5
type=axis
; limiti XY opzionali per axis, espressi in passi da posizione rientrata
minXStep=2
maxXStep=12
minYStep=1
maxYStep=8
componentStockThreshold=10
; opzionali: rotor in RPM, pistoni in m/s
rotorVelocityRPM=3
pistonWorkingVelocity=0.5
pistonHomingVelocity=1
```

Il nome deve essere univoco, non contenere parentesi quadre, `=` o ritorni a capo, e ogni stampante deve usare una griglia distinta. I proiettori senza `name`, con nomi duplicati o sulla stessa griglia vengono ignorati e segnalati sul Programmable Block.

I limiti `minXStep`, `maxXStep`, `minYStep` e `maxYStep` sono facoltativi e
valgono solo per stampanti `axis`. Sono conteggi di incrementi `step` dal
pistone completamente rientrato (passo `0`); se non specificati, la scansione
usa l'intera corsa. I valori sono limitati alla corsa raggiungibile. Questi
limiti vanno misurati e impostati manualmente: il Programmable Block non può
leggere dal proiettore le dimensioni X/Y del blueprint.
I parametri della sezione `[Printer]` vengono riletti a ogni comando
`start <nome>`: dopo aver modificato i Custom Data basta riavviare la stampante,
senza ricompilare lo script. Se cambia un parametro di movimento, la scansione
riparte dall'inizio con i nuovi valori.
`componentStockThreshold` è per stampante (default `10` componenti; `0`
disabilita solo l'attesa per le scorte). `rotorVelocityRPM` è in RPM (default
`3`); `pistonWorkingVelocity` e `pistonHomingVelocity` sono in m/s e vengono
applicate a tutti i pistoni della stampante. Se omesse, la velocità è `0.5` m/s
in lavoro e `1` m/s in homing, sia in modalità `axis` che `rotor`. Valori di
velocità non finiti o non positivi e soglie negative/non intere vengono
segnalati come errori di configurazione.

## Comandi

- `start <nome>` avvia il monitoraggio della stampante.
- `pause <nome>` mette in pausa il monitoraggio.
- `stop <nome>` arresta il monitoraggio.
- `nextz <nome>` seleziona il piano Z successivo di una stampante `axis`.
- `prevz <nome>` seleziona il piano Z precedente di una stampante `axis`.

I comandi Z spostano il piano di uno `step`, ripartono dal centro XY e restano
entro i limiti del pistone Z.

Lo stato è salvato separatamente per nome in `Storage`. Uno stato `start` viene serializzato come `pause`, così il programma non riparte automaticamente dopo un riavvio.

## Rilevamento e attesa

Il programma confronta gli snapshot di `RemainingBlocksPerType` per segnalare l'avanzamento del blueprint. `requestedItems` somma i componenti richiesti da tutte le proiezioni attive configurate. Quando una proiezione attiva non ha più blocchi residui, la stampante passa a `goHome`: in modalità `axis` X e Y rientrano al centro dell'area di scansione e Z a zero; al termine passa a `stop`. Per rilevare un blocco in costruzione confronta invece gli elementi fisici rilevabili sulla griglia del proiettore; se appare un nuovo blocco incompleto, passa a `waitForWelding`. Dopo 5 secondi controlla i blocchi monitorati con `GetMissingComponents()` e `IsFullIntegrity`; ripete l'attesa se uno è ancora incompleto e torna a `start` quando tutti sono completi.

Il Programmable Block non espone un'enumerazione generale di tutti gli `IMySlimBlock` della griglia. La scansione fisica usa perciò i blocchi terminali accessibili al terminal system e può non rilevare blocchi non terminali, per esempio blocchi armor. Il confronto del proiettore segnala i conteggi completati, ma non fornisce la posizione del blocco in costruzione.

Il controllo del movimento di pistoni e saldatrici non è incluso.

## tipi di stampante

### axis

è una stampante contenente pistoni in uno o 3 assi, x y z.
quando lo stato è stop i pistoni devo essere a 0
quando lo stato si avvia per la prima volta si spostano i pistoni alla massima lunghezza.
prima si ritira i pistoni x,


### rotor

è una stampante che ha un rotore come asse x e un pistone come asse y che fanno coordinate polari, ed un pistone come asse z
l'asse y è automatizzato con un sensore mentre l'asse z definisce lo step.

# todo
- collaudo sensore anti collisione
- collaudo printer tipo axis
- migliore supporto lcd da parte di log
- progress bar