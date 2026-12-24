# Obsługa

1. Utwórz Create > Cinematic > Quality Profiles, wskaż cztery istniejące URP assets.
2. W Tools > Cinematic > Studio wybierz profil; Apply preview zmienia podgląd, Restore przywraca poprzedni stan. Zamknięcie okna, wejście do Play Mode lub przeładowanie skryptów również przywraca stan.
3. Opcjonalnie wybierz Scene Template, utwórz scenę pod nową ścieżką. Zapisz scenę. W obiektach z przygotowanymi wariantami użyj ProxySet; dodaj osobne renderery draft/detail, bez duplikatów. Nie zapisuj sceny ani ustawień podczas aktywnego podglądu; po awarii sprawdź właściwy pipeline i stan rendererów.
4. Utwórz Create > Cinematic > Render Queue, przypisz profile i ujęcia. Każde ujęcie: scena, aktywna kamera MainCamera, jakość, rozdzielczość, FPS, klatki (Photo: 1). Dla Timeline użyj najwyżej jednego PlayableDirector z wyłączonym Play On Awake.
5. Studio > Check queue sprawdza zapisane sceny w odrębnych scenach podglądowych, bez zapisu; błędy blokują kolejkę, ostrzeżenia są w Console. Każde ujęcie musi mieć dokładnie jedną aktywną kamerę z tagiem MainCamera kierowaną do Game View display 0, opcjonalnie jeden aktywny PlayableDirector z przypisanym assetem i bez Play On Awake. Dodatkowe kamery, zbyt krótka Timeline lub automatyczne odtwarzanie cząstek/Animatora przy preroll dają ostrzeżenia. Studio > Render / resume ponawia kontrolę przed wykonaniem. Zapisz wszystkie zmienione sceny; kolejka nie odrzuca cicho niezapisanych zmian. Każde ujęcie otwiera własną scenę i Play Mode; Recorder zapisuje PNG z Game View przy stałym FPS. Preroll (domyślnie 8 klatek) odbywa się przy zatrzymanym Timeline na początku ujęcia; pozostałe autonomiczne skrypty sceny mogą się w tym czasie wykonywać. Nie jest to HDRP accumulation ani gwarancja stabilizacji temporalnej. Nie edytuj projektu podczas eksportu. Stop zatrzymuje kolejkę. Po przerwaniu uruchom ponownie. Poprawne receipt.json i hashe pozwalają pominąć ukończone ujęcie; pozostałe są renderowane od początku do nowego katalogu. Zobacz Open recordings.

Pierwszy odbiór: czysty import pakietu, EditMode, scena z kamerą i trzy klatki 320×180; następnie ponowienie kolejki, kontrolowane uszkodzenie pliku i odtworzenie ujęcia. Stop podczas rejestracji, powrót do zapisanego układu scen i bazowego pipeline/rendererów; Draft wybierz jawnie. Przetestuj zdjęcie oraz docelową rozdzielczość na GPU. Próby Recorder/Windows/GPU: NOT_RUN; bazowe testy EditMode w Linux przeszły (docs/testing.md).

Wycofanie: przypnij wcześniejszy SHA w manifest.json projektu konsumenta; nie usuwa to zapisanych nagrań. Wydanie wymaga osobnego odbioru i zgody.

Podczas renderowania nie edytuj kolejki, profili ani scen. Przed zapieczętowaniem ujęcia ponownie sprawdzany jest odcisk źródeł i ustawień; zmiana przerywa przebieg bez receipt dla takiego ujęcia. Kontrola podglądowa nie izoluje kodu ExecuteAlways; korzystaj wyłącznie z zaufanych scen projektu.

## Optyka
W Studio > Camera optics wybierz perspektywiczną kamerę URP i aktywny globalny Volume tej samej sceny uwzględniony przez maskę kamery. Wybierz Clean, Wide lub Film. Apply lens and create volume copy zapisuje nowy asset i przypisuje go do wybranego Volume; kamera otrzymuje fizyczną optykę. Zapisz scenę. Undo cofa przypisania i optykę, nie usuwa nowego pliku. Dalsza edycja przez Inspector Camera i Volume (DoF, motion blur, grading). Inne aktywne Volume mogą wpływać na wynik.

Po nagraniu użyj opcjonalnego lib-imaging do odrębnej obróbki mastera.
