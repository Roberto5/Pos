# Monitoraggio della stampante

## Configurazione

Ogni proiettore da gestire deve avere nei Custom Data:

```ini
[Printer]
name=Stampante1
--optional
step=2.5 or 0.5 
type=axis or rotor
```

Il nome deve essere univoco, non contenere parentesi quadre, `=` o ritorni a capo, e ogni stampante deve usare una griglia distinta. I proiettori senza `name`, con nomi duplicati o sulla stessa griglia vengono ignorati e segnalati sul Programmable Block.

## Comandi

- `start <nome>` avvia il monitoraggio della stampante.
- `pause <nome>` mette in pausa il monitoraggio.
- `stop <nome>` arresta il monitoraggio.

Lo stato è salvato separatamente per nome in `Storage`. Uno stato `start` viene serializzato come `pause`, così il programma non riparte automaticamente dopo un riavvio.

## Rilevamento e attesa

Il programma confronta gli snapshot di `RemainingBlocksPerType` per segnalare l'avanzamento del blueprint. `requestedItems` somma i componenti richiesti da tutte le proiezioni attive configurate. Quando una proiezione attiva non ha più blocchi residui, la stampante passa a `goHome` e rientra in posizione iniziale; al termine del movimento passa a `stop`. Per rilevare un blocco in costruzione confronta invece gli elementi fisici rilevabili sulla griglia del proiettore; se appare un nuovo blocco incompleto, passa a `waitForWelding`. Dopo 5 secondi controlla i blocchi monitorati con `GetMissingComponents()` e `IsFullIntegrity`; ripete l'attesa se uno è ancora incompleto e torna a `start` quando tutti sono completi.

Il Programmable Block non espone un'enumerazione generale di tutti gli `IMySlimBlock` della griglia. La scansione fisica usa perciò i blocchi terminali accessibili al terminal system e può non rilevare blocchi non terminali, per esempio blocchi armor. Il confronto del proiettore segnala i conteggi completati, ma non fornisce la posizione del blocco in costruzione.

Il controllo del movimento di pistoni e saldatrici non è incluso.

## tipi di stampante

### axis

è una stampante contenente pistoni in uno o 3 assi, x y z.
il current step è calcolato :
step = x + y * maxx + z * maxx * maxy
int x = step % maxx;
int y = (step / maxx) % maxy;
int z = step / (maxx * maxy);

### rotor

è una stampante che ha un rotore come asse x e un pistone come asse y che fanno coordinate polari, ed un pistone come asse z
l'asse y è automatizzato con un sensore mentre l'asse z definisce lo step.

# todo
- collaudo auto stop alla fine della stampa
- utilizzo sensore nel tipo axis per evitare collisioni della saldatrice, ed utilizzo stato error
- collaudo printer tipo axis