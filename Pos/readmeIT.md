# Monitoraggio della stampante

## Configurazione

### custom data proiettore

Ogni proiettore da gestire deve avere nei Custom Data:

```ini
[Printer]
name=printer1
;optional
step=2.5 ;2.5 per i blocchi grandi, 0.5 per quelli piccoli
type=axis ; axis o rotor
; limiti XY opzionali per axis, espressi in passi
minXStep=2
maxXStep=12
minYStep=1
maxYStep=8
componentStockThreshold=10 ;soglia di componenti sotto la quale la stampante si ferma in attesa, 0 disabilita
; velocità dei pistoni e rotori
rotorVelocityRPM=3
pistonWorkingVelocity=0.5
pistonHomingVelocity=1
```

### gruppi necessari

| Campo | Nome gruppo |
| --- | --- |
| `pistonX` | `<nome>_px` |
| `pistonY` | `<nome>_py` |
| `pistonZ` | `<nome>_pz` |
| `rotorX` | `<nome>_rx` |

un ulteriore gruppo chiamato `<nome>` può contenere le saldatrici, i sensori e le luci.

### custom data pistoni

```ini
[Piston]
min=0
max=10
reverse=true ;inverte il funzionamento del pistone, utile se devi montarlo alla rovescia
parallel=<nome> ; il nome di un pistone parallelo. il pistone parallelo si comporterà in maniera identica a questo pistone.
```

### colore luci

| Stato | Significato | luci |
| --- | --- | --- |
| `stop` | Stampante ferma; in modalità `axis`, X/Y sono al centro dell'area di scansione e Z a zero. | Niente |
| `goHome` | Movimento verso la posizione iniziale. | lampeggianti verdi |
| `start` | Stato operativo: controllo della posizione e monitoraggio della costruzione. | lampeggianti gialle |
| `pause` | Movimento degli attuatori fermato da `pause()`. | lampeggianti blu |
| `error` | Il comando `collision` ferma pistoni, rotore e saldatrici; in modalità `axis` salva il piano Z corrente per la ripresa. | rosse fisse |
| `waitForWelding` | Attesa del completamento dei blocchi incompleti rilevati sulla griglia. | lampeggianti gialle |

### name
Il nome deve essere univoco, non contenere parentesi quadre, `=` o ritorni a capo, e ogni stampante deve usare una griglia distinta. I proiettori senza `name`, con nomi duplicati o sulla stessa griglia vengono ignorati e segnalati sul Programmable Block.

### type

#### axis

semplice stampante a 3 assi. posizione di home con i pistoni dell'asse Z a 0, mentre la saldatura inizia alla posizione massima. si possono montare i pistoni al contrario usando l'opzione reverse

 

#### rotor

la stampante di tipo rotore è formata da un rotore al centro X , un pistone radiale Y ed un pistone Z.
il pistone y è comandato da un sensore che quando rileva un blocco espande il pistone, mentre quando non rileva il blocco lo ritrae.
lo script controlla il pistone Z, aspetta un giro del rotore e poi aumenta il passo.
questo tipo funziona solo con le griglie piccole.

### limiti proiezione
I limiti `minXStep`, `maxXStep`, `minYStep` e `maxYStep` sono facoltativi e
valgono solo per stampanti `axis`. Sono conteggi di incrementi `step` dal
pistone completamente rientrato (passo `0`); se non specificati, la scansione
usa l'intera corsa. I valori sono limitati alla corsa raggiungibile.

### componentStockThreshold
lo script controlla il carico e se uno o più componenti essenziali per la costruzione sono sotto la soglia `componentStockThreshold` la stampante si ferma. Con valore `0` la stampante si ferma solo se un blocco terminale non è completo. 

## Comandi

- `start <nome>` avvia il monitoraggio della stampante.
- `pause <nome>` mette in pausa il monitoraggio.
- `stop <nome>` arresta il monitoraggio e riporta la stampante alla posizione home.
- `nextz <nome>` seleziona il piano Z successivo di una stampante `axis`.
- `prevz <nome>` seleziona il piano Z precedente di una stampante `axis`.
- `collision <nome>` avvisa lo script che c'è una collisione tra saldatrice e nave. utilizzare il comando in un sensore



# todo
- collaudo sensore anti collisione
- collaudo printer tipo axis
- migliore supporto lcd da parte di log
- progress bar