# Virtual Mixing Console

[English](#english) · [Italiano](#italiano)

---

## English

A console-based mixing engine written in C#, built to study object-oriented audio architecture for games. It does not output real audio: it processes sample values and prints levels as text.

It models what a sound engineer finds on a real desk (channel strips, insert chains, group buses, master) and connects it to a simulated game, where an in-game explosion ducks the music bus by −6 dB for 2 seconds.

> I'm a sound engineer with 15 years of experience (recording, mixing, sound design) moving into game audio programming. The code identifiers are in Italian, my native language.

### Features

- **Channel strips** with fader (dB, clamped −80…+6), mute, solo and pan
- **Solo-in-place logic**: when any channel is soloed, all non-soloed channels are silenced without touching their mute state
- **Constant-power pan law** (−3 dB at center), computed with sine/cosine
- **Polymorphic insert chain**: an abstract `AudioEffect` base class with `Trim`, `Gate` and `Polarity` effects, processed in series, each one bypassable
- **Group buses** that sum their channels first, then process the sum through their own insert chain and fader
- **Mono and stereo master** sum
- **Event-driven ducking over time**:
  - the game announces an explosion through a C# `event` (Observer pattern), carrying the duck duration;
  - a separate `DuckingController` lowers the bus and stores the end time;
  - a simulated game loop (500 ms tick) advances a clock and updates the controller every tick.
- **Relative ducking**: the duck amount is kept apart from the bus fader, so the fader can move freely during a duck
- **Level output** at every tick

### Signal flow

```mermaid
flowchart LR
    IN[Input sample] --> INS[Channel inserts]
    INS --> FAD[Fader + mute/solo]
    FAD --> PAN[Pan]
    PAN --> OUT{Output}
    OUT -->|Master| MST[Master L/R]
    OUT -->|Bus| SUM[Bus sum]
    SUM --> BINS[Bus inserts]
    BINS --> BFAD[Bus fader + duck]
    BFAD --> MST
```

### Event flow

```mermaid
flowchart LR
    LOOP[Game loop, 500 ms tick] --> SCENE[Scene: explosion at 1.0 s]
    SCENE -->|OnExplosion 2000 ms| CTRL[DuckingController.DuckAvvia]
    CTRL -->|-6 dB| BUS[Music bus]
    LOOP -->|every tick| UPD[DuckingController.Aggiorna]
    UPD -->|time is up: back to 0 dB| BUS
    LOOP -->|every tick| PRINT[Print bus level]
```

### Example output

```
t = 0 -- Music 0
t = 0,5 -- Music 0
t = 1 -- Music -6
t = 1,5 -- Music -6
t = 2 -- Music -6
t = 2,5 -- Music -6
t = 3 -- Music 0
```

### What it demonstrates

| Concept | Where |
|---|---|
| Encapsulation | private channel and bus lists, changed only through mixer methods (`AggiungiCanale`, `ImpostaUscita`, `ImpostaDuck`) |
| Inheritance and polymorphism | `AudioEffect` (abstract) → `Trim`, `Gate`, `Polarity` |
| Interfaces | `IAudioProcessor`, implemented by channels, buses and effects |
| Events (Observer) | `GameEvents.OnExplosion`, `Action<int>` |
| Value vs reference types | `struct SampleStereo` and `LivelloCanale` |
| Single responsibility | the mixer mixes; time is handled by the controller and the game loop |
| Game loop | clock, update and print at every tick |

### How to run

Requires the .NET SDK (written with version 10). From the project folder:

```
dotnet run
```

### Limitations and next steps

- One sample at a time, no audio buffers and no real audio output
- One ducking source per bus (overlapping ducks would need additive ducking)
- Next: the same architecture inside Unity, then with Wwise/FMOD

---

## Italiano

Un motore di mix in console scritto in C#, per studiare l'architettura audio a oggetti nei videogiochi. Non produce audio vero: elabora i valori dei sample e stampa i livelli come testo.

Riproduce quello che un fonico trova su un banco vero (strisce di canale, catene di insert, bus di gruppo, master) e lo collega a un gioco simulato, in cui un'esplosione abbassa il bus della musica di −6 dB per 2 secondi.

> Sono un fonico con 15 anni di esperienza (registrazione, mix, sound design) che sta passando alla programmazione audio per videogiochi. I nomi nel codice sono in italiano.

### Funzioni

- **Strisce di canale** con fader (dB, limitato tra −80 e +6), mute, solo e pan
- **Solo-in-place**: quando un canale è in solo, gli altri vengono silenziati senza toccare il loro mute
- **Pan law a potenza costante** (−3 dB al centro), calcolata con seno e coseno
- **Catena di insert polimorfica**: classe base astratta `AudioEffect` con gli effetti `Trim`, `Gate` e `Polarity`, in serie, ognuno con bypass
- **Bus di gruppo** che prima sommano i canali, poi processano la somma con i propri insert e il proprio fader
- **Master mono e stereo**
- **Ducking nel tempo guidato da eventi**:
  - il gioco annuncia un'esplosione con un `event` di C# (pattern Observer), che porta la durata del ducking;
  - un `DuckingController` separato abbassa il bus e si segna l'istante di fine;
  - un ciclo di gioco simulato (tick da 500 ms) fa avanzare un orologio e aggiorna il controller a ogni tick.
- **Ducking relativo**: la correzione del ducking è separata dal fader del bus, che si può muovere liberamente durante il ducking
- **Stampa dei livelli** a ogni tick

### Percorso del segnale e degli eventi

Vedi gli schemi nella sezione inglese: [Signal flow](#signal-flow) e [Event flow](#event-flow).

### Cosa dimostra

| Concetto | Dove |
|---|---|
| Incapsulamento | liste di canali e bus private, modificabili solo dai metodi del mixer (`AggiungiCanale`, `ImpostaUscita`, `ImpostaDuck`) |
| Ereditarietà e polimorfismo | `AudioEffect` (astratta) → `Trim`, `Gate`, `Polarity` |
| Interfacce | `IAudioProcessor`, implementata da canali, bus ed effetti |
| Eventi (Observer) | `GameEvents.OnExplosion`, `Action<int>` |
| Tipi valore e riferimento | `struct SampleStereo` e `LivelloCanale` |
| Responsabilità singola | il mixer mixa; il tempo lo gestiscono il controller e il ciclo di gioco |
| Ciclo di gioco | orologio, aggiornamento e stampa a ogni tick |

### Come si avvia

Serve il .NET SDK (scritto con la versione 10). Dalla cartella del progetto:

```
dotnet run
```

### Limiti e passi successivi

- Un sample alla volta, senza buffer e senza uscita audio vera
- Una sola sorgente di ducking per bus (per i ducking sovrapposti servirebbe un ducking additivo)
- Prossimo passo: la stessa architettura dentro Unity, poi con Wwise/FMOD
