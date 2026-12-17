# Renegade • 17 grudnia 2026

Unity 6000.6.10f1, PC_RPAsset URP 17.6.0 z poziomu jakości, Input System 1.20.1, Cinemachine 6.6.0, glTFast 6.22.0. Unity MCP i Blender Bridge działały. Bez płatnych usług i bez push.

## Stan repozytorium

- Źródło C:/Projects/Renegade na main przy 4419edda8b3198c39a7988c2370e4985897301ec było czyste. Skopiowano 77 skryptów i 15 dokumentów z zachowaniem ścieżek do C:/Projects/RenegadeGame. Oryginał pozostaje osobny.
- Przed kopiowaniem wykonano Backups/PreIntegration-20261217-113803 z Assets, Packages, ProjectSettings i .vsconfig. Porównanie hashy trzech katalogów bez różnic. Git bundle verify potwierdził pełną historię source.bundle. Kopia lokalna na tym samym dysku.
- UWAGA git init -b main powiodło się, dalsze operacje Git zatrzymała kontrola właściciela. Potem PowerShell zwracał helper_unknown_error: setup refresh had errors. Dodano .gitignore. Brak potwierdzonego HEAD i origin w RenegadeGame. Nie tworzyć osobnego pierwszego commita.
- Następna sesja powinna najpierw sprawdzić HEAD, remote i indeks. Przy pustej gałęzi zaimportować main z bundle do refs/remotes/origin/main, ustawić origin https://github.com/Brigger24/Renegade.git i powiązać lokalny main z tym commitem zachowując drzewo robocze. Skontrolować różnice, pliki .meta i ignorowanie Backups. Bez push.
- Odczytano pliki i wykonano analizę zbiorczą, wybrane fragmenty przejrzano szczegółowo. Zobacz docs/DEPENDENCIES.md. Pełny przegląd linia po linii pozostaje otwarty.

## Integracja

Naprawiono niedomkniętą przestrzeń nazw PersonalDao, utratę ułamkowych poziomów w sygnaturach QiRealmVisual, identyfikatory EntityId i wywołanie RestrictionMastery w teście. GameInput pokrywa używane klawisze, mysz i osie. Do zrobienia konfigurowalne akcje, kontroler i rozdzielenie kontekstów F oraz LPM. Korzystamy z wbudowanych Player i Default. Brak wykrytych wymaganych nazw własnych warstw. Maska miecza obejmuje Default. Nie zmieniano manifestu MCP.

Scena Assets/Scenes/Renegade_Prototype.unity działa po otwarciu bezpośrednio w edytorze. Nie zmieniano listy scen kompilacji ani SampleScene. WASD lub strzałki, Shift sprint, spacja skok, lewy Alt unik, LPM atak, PPM parowanie. F koło platformy po lewej, przeciąganie Qi, Esc wyjście, R przy steli po prawej, I podgląd ekwipunku. Kamera Cinemachine śledzi ze stałego kąta. Prototyp uruchamia naukę metody z podręcznika i budowę ochrony z zapasów. Cel treningowy jest statyczny, bestia ma SpiritBeast bez walki AI. Postacie i teren są bryłami zastępczymi. Część dekoracji nie ma kolizji.

ArtSource/Valley.blend to biblioteka obiektów Blendera do użycia przez Append, w tym Jian_Test i ValleyKit. GLB w Assets/Generated/Imported. Materiały proceduralnie ustawione, UV prymitywów bez końcowej kontroli rozkładu. Brak modelu sakwy. Pierwszy efekt medytacji używa Particle System. Pełna lista VFX Graph, animacje i profilowanie czekają.

## Testy

Kompilacja bez błędów. Assets/Scenes/Renegade_Smoke.unity uruchomiona dwukrotnie w Play Mode. Ostrzeżenie o ujemnym Qi jest oczekiwane przy TrySpend(-1). Podczas przeładowań domeny zdarzało się ostrzeżenie WebSocket MCP, połączenie wracało. docs/AUTOMATED_TESTING.md opisuje starszą liczbę testów.

W prototypie wywołano metody przez MCP. Dwie aktywne konstrukcje, 5 z 6 kamieni i 0 z 2 flag po budowie. Tarcza ochroniła 100 HP przy obrażeniach 10. Po trafieniu cel miał 24,0625 HP. Sprawdzić mnożnik przeciw celowi bez CultivationProgression. Analiza rozpoczęta, zagadka nierozwiązana. Po korekcie emisji i ponownym wczytaniu sceny Qi wzrosło 20 → 20,13809, odnotowano 2 cząsteczki. Konsola prototypu bez błędów. Kontrola widocznych referencji komponentów Renegade w scenie nie znalazła pustych pól. Brak pełnego testu fizycznego sterowania i oceny wizualnej.

## Kolejność dalszych prac

1. Dokończyć Git i zweryfikować odtworzenie w czystej kopii. Przetestować ruch, skok, unik, parowanie i interakcje klawiaturą. Sprawdzić blokowanie ataków w menu oraz nakładanie się medytacji i analizy.
2. Ujednolicić rozproszony zapis PlayerPrefs (14 skryptów), dodać testy zapisu i odtworzenia. Ograniczyć wyszukiwanie globalne w MemoryRecorder, CultivationInjury, DivineSenseView i ProtectedCultivationZone po profilowaniu. Sprawdzić powtarzalność zagadek po zmianie EntityId.
3. Dalsza integracja mechanik etapu 3, w tym wspomnień, domen, alchemii, życia NPC i świata. Obecność kodu i testy dymne nie oznaczają grywalności tych systemów. Dokończyć grafikę, efekty i testy przed budową regionu.

## Wynik testów repozytorium

```
PASS Relative cultivation strength
PASS All 40 cultivation states and pairwise power
PASS All realm substage labels and aura ordering
PASS Substage damage multipliers across every realm
PASS Regression through every substage and realm boundary
PASS Lifespan increases at all substages
PASS Concealment of individual substages
PASS Hostile domain clash pressure and collapse
PASS Qi capacity
PASS Qi spending
PASS Cultivation start
PASS Breakthrough threshold
PASS Inventory transfer
PASS Pouch capacity
PASS Domain catalog
PASS Domain activation gate
PASS All cultivation levels and major transition guards
PASS Injury and healing
PASS Combat binding and health
PASS Ambient Qi conservation
PASS Sect membership and mission guards
PASS Restriction rank requirements
PASS Ancient restriction creation
PASS Recipe material conservation
PASS Meditation lifecycle and focus
PASS Meditation interrupted by injury
PASS Alchemy session guards
PASS Technique cost and cooldown
PASS Pill healing and consumption
PASS Pouch theft and recovery
Passed: 30 Failed: 0
```
