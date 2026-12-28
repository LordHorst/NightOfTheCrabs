# Walkthrough: Kapitel 1 bis 4

Die TitleSequence läuft ohne Pause durch. Nach dem Intro erscheint `Press any key to continue`; drücke eine Taste, um mit der Beschreibung des Living Room fortzufahren. Die Spielzeit beginnt am Samstag um 08:00 Uhr. Gegen 09:00 Uhr klingelt das Telefon im Living Room; nimm den Anruf innerhalb von zehn Zügen an. Für die Reise nach Llanbedr muss Cliff Pfeife und Tabak dabeihaben und den Koffer gepackt haben.

Mit `time` oder `clock` kannst du jederzeit Datum und Spielzeit im Format `dd MMM, HH:mm (Day X)` abfragen. Die Abfrage schreitet die Spielzeit nicht fort.

Gib die Befehle in dieser Reihenfolge ein:

1. `take pipe`
2. `up` — vom Living Room ins Bedroom
3. `pack suitcase`
4. `down` — zurück ins Living Room
5. `north` — vom Living Room in die Kitchen
6. `take tobacco`
7. `south` — zurück ins Living Room
8. `answer phone` — nimm Grisedales Anruf an; `use telephone` oder `take telephone` funktionieren ebenfalls.
9. `west` — Reise nach Llanbedr anfragen
10. `yes`
11. `north` — vom Hotel in den Common Room
12. `west` — in den Hallway
13. `up` — in den Attic Room
14. `take binoculars`
15. `down` — zurück in den Hallway
16. `east` — in den Common Room
17. `south` — zum Hotel
18. `south` — zu den Sand Dunes
19. `east` — zum Compound Fence
20. `use binoculars` — Cliff weigert sich zunächst, das Compound näher zu untersuchen.
21. `west` — zurück zu den Sand Dunes
22. `south` — zum South End Beach
23. `east` — zur Tideline
24. `examine claw marks` — Cliff sieht die riesigen Spuren und vermutet einen Zusammenhang mit den unmanned aircrafts, die gelegentlich über dem Strand zu sehen und zu hören sind.
25. `west` — zurück zum South End Beach
26. `north` — zurück zu den Sand Dunes
27. `east` — erneut zum Compound Fence
28. `examine pilotless aircraft` — Cliff erkennt durch das Fernglas das konventionelle Fahrwerk der Flugzeuge und wird verhaftet; dieser eine Befehl genügt.
29. `use cell door` — nach einem Tag in Gewahrsam beginnt das Verhör.
30. `use telephone` — wenn Cliff Grisedales Anruf angenommen hat, erreicht er ihn und wird freigelassen. Andernfalls kann Cliff mit `tell truth` drei Runden lang seine Geschichte bekräftigen; eine Lüge setzt den Fortschritt zurück.
31. Zurück im Hotel stellt Mrs Jones Cliff ihrer Gästin Pat Benson vor. `use Pat` lädt zum Spaziergang ein.
32. `pat follow` — Pat begleitet Cliff.
33. `east` — von der Lounge zum Hotel
34. `south` — zu den Sand Dunes
35. `south` — zum South End Beach
36. `east` — zur Tideline
37. `east` — zur Waterline
38. `walk along the beach` — Cliff und Pat gehen bis zum Einbruch der Nacht am Strand entlang; Kapitel 2 endet.

Mit `ask Mrs Jones about Bartholomew` kannst du im Hotel nach dem alten Strandgutsammler fragen, sofern Mrs Jones gerade dort ist. Sie ist tagsüber in verschiedenen Hotelräumen unterwegs, nachts aber nicht auf der Karte. Mit `sleep` beginnt anschließend Kapitel 3 am nächsten Morgen.

Mit `pat stay` kannst du Pat an ihrem aktuellen Ort warten lassen. `pat follow` nimmt sie wieder mit, sobald sie am selben Ort wie Cliff ist.

## Punkte

Mit `score` kannst du jederzeit den Gesamtpunktestand prüfen. Im Debug-Build werden zusätzlich die Kapitelstände angezeigt. Jedes Ereignis zählt nur einmal; pro Kapitel sind höchstens 25 Punkte möglich. Der vollständige Ablauf oben erreicht 25 Punkte in beiden Kapiteln, wenn du auch die optionalen Aktionen hier ausführst:

**Kapitel 1**

- `take pipe` (3), `take tobacco` (3), `pack suitcase` (2) und Grisedales eingehenden Anruf mit `answer phone` (3)
- In der Kitchen: `take knife` (1), `take cookie` und `eat cookie` (2)
- `take coffee`, danach `drink coffee` (je 1)
- Im Laboratory: `use microscope` (2), `examine specimen tank` (1), `take camera` (2)
- Im Attic Room: `take binoculars` (2)
- Nach `examine claw marks` am Strand am Compound Fence: `examine pilotless aircraft` (2); dieser Befehl löst zugleich die Verhaftung aus

**Kapitel 2**

- Im Verhör: `use telephone` (3); in der Hotel Lounge `use Pat` (2)
- In der Police Station `read notice` (2)
- In den Sand Dunes `examine signpost` (1), mit dem Walking Stick `use walking stick` (1)
- Am South End Beach `use driftwood` (1)
- In der Cave `use Bartholomew` (2) und `examine flotsam` (1)
- An der Tideline `examine claw marks` (3) und `use camera` (3)
- An der Waterline `walk along the beach` (4); zusätzlich gibt es 2 Punkte, wenn Pat bei Cliff ist und die Szene miterlebt.

## Kapitel 3: Erkundung

Nach `sleep` startet Cliff in der Hotel Lounge. Sobald Cliff Grisedale anruft, läuft ein Countdown von drei Tagen.

- `talk pat` oder `tell attack` — Cliff und Pat sprechen über den Angriff; die Dialogvariante richtet sich danach, ob Pat bei der Landung dabei war.
- `use telephone` — Cliff ruft Commander Grisedale an.
- `east` zum Hotel, `north` zum Common Room, dort `examine bookshelf` und anschließend `read book` — das CrabBook lesen.
- Vom Common Room `south` zum Hotel, dann `south` zu den Sand Dunes, `south` zum Strand, `east` zur Tideline und `east` zur Waterline; dort `examine crab tracks`.
- Von der Waterline `north` in die morgendliche Cave und `examine torn sack`.

### Kapitel-3-Punkte

Kapitel 3 kann bis zu 25 Punkte geben. Für alle Punkte führe zusätzlich diese Aktionen aus:

- Nach `sleep`: `talk pat` (3), `use telephone` (4)
- Im Common Room: `examine bookshelf` (2), danach `read book` (4)
- An der Waterline: `examine crab tracks` (4)
- In der morgendlichen Cave: `examine torn sack` (4), `examine flotsam` (3)
- Mit `south` aus der Cave zurück zur Waterline; von dort über Tideline, Strand und Dunes zurück zum Hotel.

Der Kapitelübergang selbst gibt 1 Punkt. Wie zuvor zählt jedes Punkteereignis höchstens einmal.

## Kapitel 4: Die Quelle

Vor Ablauf des Countdowns müssen die drei Beweise vorliegen: CrabBook gelesen, Crab Tracks untersucht und Bartholomews Sack untersucht. `wait 4320` springt drei Tage weiter. Fehlt ein Beweis, endet das Spiel, weil Grisedale keine ausreichenden Belege vorfindet.

Paraquat muss spätestens bei Grisedales Ankunft bekannt sein. Dazu `examine weedkiller` im Laboratory oder später im Village Shop; alternativ `examine shopkeeper` oder `use shopkeeper`. Ohne den Hinweis ist der Gegenangriff nicht verfügbar.

Nach Grisedales Ankunft:

1. Vom Hotel über die Sand Dunes, den Strand und die Tideline zur Waterline gehen.
2. `use diving kit`, dann `down` in die Underwater Cave und `use explosive charge`.
3. Zurück im Hotel Lounge `use commander`.
4. Mit Paraquat-Wissen über Police Station zum Village Shop und `south` zum Quay; dort `use crop-sprayer` für das gute Ende.
5. Ohne Paraquat-Wissen `wait until morning` wählen; die Küste wird überrannt.

Kapitel 4 vergibt bis zu 25 Punkte: Grisedales Ankunft (3), `use diving kit` (1), Sprengladung (8), Grisedales Plan oder Verzweiflung (5) und das jeweilige Ende (8). Der Gesamtstand ist auf 100 Punkte erweitert.
