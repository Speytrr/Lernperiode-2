# Lernperiode-2
16.10.2026
Labyrinth Spiel

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## Fertiges Projekt
Mein Programm is ein Labyrinth Spiel mit Easy und Hard Optionen, Es gibt Rekord Zeit für beide Optionen und die werden immer gespeichert. Das Charakter kann man mit arrow keys oder mit wasd bewegen. Labyrinth Wände sind mit ASCII gemacht.
<img width="233" height="155" alt="Screenshot 2026-12-18 141321" src="https://github.com/user-attachments/assets/5ebf9f3a-5a76-4d89-b8fe-a7b4125a7c51" />
<img width="712" height="390" alt="Screenshot 2026-12-18 141440" src="https://github.com/user-attachments/assets/c200fa98-f7ed-4204-b534-ddd89be7139e" />
<img width="265" height="121" alt="Screenshot 2026-12-18 141417" src="https://github.com/user-attachments/assets/edf0396e-2dbf-4fcb-bdcd-c017eb5e0f66" />




----------------------------------------------------------------------------------------------------------------------------------------------------------------------------

## 16.10.2026
- [X] Spiel-Charakter erstellen
- [X] Ein Raum für Labyrinth erstellen
  
## 16.10.2026
Ich habe als erstes meine Skills aus einem Number Guesser Spiel getestet. Ich habe es erfolgreich erledigt. Nachher habe ich Ideen für meine Projekt gescuht und für ein Labyrinth Spiel entschieden

## 23.10.2026 (HA)
Ich habe ein Quadratische Platform für Labyrinth erstellt. Nachher habe ich Character x erstellt. Der kann sich mit Arrow Keys bewegen.

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 23.10.2026 (Planung)
- [X] Funktion für Charakter-Bewegungen erstellen
      
<del> [ ] Ein Funktion, die Labyrinthraums ändert entwickeln <del>
- [X] Labyrinth zeichnen
- [X] Labyrinth mit charaktere zeichnen

## 23.10.2026
Heute habe ich den Labyrinths Aussicht verbessert, Character Bewegung verbessert und Labyrinthgrenzen erstellt, damit die Charactere nicht rausgehen kann. Ich habe auch über "Recursion and Backtracking" nachgeschaut, weil ich es für Randomizer brauche

## 23.10.2026 (HA)
Ich habe einen Main Menu erstellt, Bildschirmgrösse von Terminal verändert und Code besser geordnet

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 30.10.2026 (Planung)
- [x] Ich will ein Timer programmieren, der Gesamte Zeit und Rekordzeit zeigt
- [x] Ich will ein Funktion, der Weg für den Labyrinth entscheidet, erstellen
- [ ] Ich will mit dem Funktion Randomizer anfangen, damit Labyrinth immer neu wird
- [X] Ich will ein Hauptmenu fürs Spiel erstellen

## 30.10.2026
  Ich habe zuerst einen Timer mit eine neue Funktion erstellt. Nachher habe ich probiert, eine Funktion zu erstellen, damit Das Programm einen Weg für Labyrinth zeichnet. Es ist nicht ganz fertig aber funktioniert bisschen.
  
## 06.11.2026 (HA)
Ich habe bisschen über Randomized Depth-First Search (DFS) nachgeschaut und selber ausprobiert, ins Spiel zu integrieren aber es ist kompliziert und funktioniert nicht ganz

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 06.11.2026 (Planung)
- [x] Ich will die Aussehen verbessern, weil mit WriteLine sieht man die Cursor. Ich mache so, damit man die Cursor nicht sehen kann
- [ ] Ich will mit dem Funktion Randomizer anfangen, damit Labyrinth immer neu wird
- [X] Ich will gespeicherte Rekordzeit für Timer erstellen, damit man Rekord immer sehen kann, auch wenn man App schliesst.
      
<del> [ ] Ich will mit dem Funktion Randomizer anfangen, damit Labyrinth immer neu wird
- [X] Ich will ein Funktion, der Weg für den Labyrinth entscheidet, weiterentwickeln

## 06.11.2026 
Ich habe Rekord für den Timer erstellt, nachher einen Funktion, der einen Weg mit + Zeichen erstellt. + schafft es nicht bis am Ende und kommt zu Dead ends, dafür muss ich DFS benutzen, ich werde es nächstes mal rechechieren. Aussehen habe ich auch verbessert aber man sieht den cursor immer noch. Zurzeit funktioniert das Programm nicht wichtig weil beide CreatePath und Movement gleichzeitig anfangen, es ist kein grosses Problem, wenn CreatePath fertig ist wurden sie in Reihennach funktionieren. Mit dem Randomizer könnte ich nicht anfangen weil ich noch kein Weg habe

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 13.11.2026 (Planung)
- [ ] CreatePath ohne Dead ends bis am Ende zu bringen
- [ ] Mit CreatePath erstellte Weg als ein echtes Weg nehmen, damit ein echtes Labyrinth entstehen kann
- [X] Rekordzeit wird in einem Textdatei gespeichert und wurde jedes mal angezeigt
- [X] Cursor Problem lösen, wenn es eine Weg gibt, Cursor unsichtbar zu machen, werde ich das machen

## 13.11.2026 
Ich habe StreamWriter und StreamReader für Speicherung des Rekords benutzt. Jetzt wird neue Rekords gespeichert und aufs Hauptmenü angezeigt. Cursor habe ich mit Hide unsichtbar gemacht, jetzt sieht das Spiel schöner aus. CreatePath habe ich weiterentwickelt und verändert aber ich finde es immer noch schwierig, mit dem DFS recht zu kommen. Ich probiere eine neue Weg aus, indem erstellte Path zurück geht, falls es Dead End kommt.
## 20.11.2026 (HA)
CreatePath kann die Dead Ends markieren und zurückgehen. Weg geht nicht mehr ins Markierungen und erstellt eine richtige Weg zu dem Ausgang

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 20.11.2026 (Planung)
- [X] CreatePath ohne Dead ends bis am Ende zu bringen
- [X] Mit CreatePath erstellte Weg als ein echtes Weg nehmen, damit ein echtes Labyrinth entstehen kann
- [X] Funktion CreatePath im Hintergrund arbeitbar machen, damit Funktionen Movement wieder geöffnet werden kann
- [X] Die Labyrinth aussehen verbessern, damit es immer seine Farbe verändert
      
<del>- [ ] Top 3 Rekordzeiten speichern lassen (also nicht nur eine)

## 20.11.2026
Heute habe ich Wegerstellung fürs Labyrinth abgeschlossen. Man kann mit X Charaktere bis am Ende laufen, es gibt sogar falsche Wegs mit Deadends. Rekordzeit wird gespeichert. 3 Rekordzeiten hat kein Sinn für mich gemacht, deswegen habe ich es weggelassen. Das ganze Labyrinthwand # ist auch blau gemalt.
## 27.11.2026 (HA)
Ich habe Loading screen nach meines Wissens erstellt

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 27.11.2026 (Planung)
- [X] Labyrinthgrösse 2 mal vergrössern
- [ ] Falsche Wege verbessern, damit sie wirklich lang weitergehen und nicht nur aus kurze Dead ends entstehen
- [X] Ein Loading Screen für Hauptmenü erstellen
- [ ] Labyrinthsymbole verändern. Spielercharakter ist "X" und die Wände sind "#". Ich will möglichst bessere Symbole oder Charaktere fürs Labyrinth finden.


## 27.11.2026
Ich habe Labyrinth 2 mal vergrössert und alle Angaben, die mit dem Grösse zu tun angepasst. Ich habe bemerkt, dass Rekordzeit nicht richtig funktioniert und probiert zum fixen aber es ist nicht ganz fertig 

## 04.12.2026 (HA)
Ich habe Aussehen von Charaktere verbessert, die Ecken bleiben immer noch als #, das muss ich noch reparieren. Record Time funktioniert auch richtig

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 04.12.2026 (Planung)
- [ ] Falsche Wege verbessern, damit sie wirklich lang weitergehen und nicht nur aus kurze Dead ends entstehen
- [X] Labyrinthsymbole verändern. Spielercharakter ist "X" und die Wände sind "#". Ich will möglichst bessere Symbole oder Charaktere fürs Labyrinth finden.
- [X] Rekord Funktion reparieren, damit nicht jedes mal das neue Zeit gespeichert wird.

## 04.12.2026
Ich habe die erste Puzzle auf Advent of Code gemacht
https://www.codedex.io/ ich habe Grundlagen von JavaScript gelernt
Ich habe Kishan beim Programmieren geholfen

## 11.12.2026 (HA)
Advent of Code Day 2 gemacht

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 11.12.2026 (Planung)
- [X] Falsche Wege verbessern, damit sie wirklich lang weitergehen und nicht nur aus kurze Dead ends entstehen
- [X] Advent of Code Day 2 erledigen
- [X] Aussehen Bugs korrigieren, alle "#"
- [ ] Easy und Hard options wirklich funktionierbar machen

## 11.12.2026
Ich habe Aussehen komplett mit ASCII box-drawing characters geändert und "#" Bugs angepasst. Ich habe auch paar loops in Labyrinth gemacht, durch Löschen des paar "-" und "|" charaktere. Aber falsche Wege muss ich noch weiterentwickeln.
## 18.12.2026 (HA)

----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
## 18.12.2026 (Planung)
- [X] Advent of Code Tag 3 lösen
- [X] Beim labyrinth Ende ein Animation oder Ein Win Bildschirm machen
- [X] Charakter Bewegung für andere Keys erlauben (W,A,S,D)
- [X] Fertiges Prokekt Abschnitt im readme und Reflexion schreiben
- [X] Easy und Hard options wirklich funktionierbar machen
- [X] Falsche Wege verbessern, damit sie wirklich lang weitergehen und nicht nur aus kurze Dead ends entstehen

## 18.12.2026
