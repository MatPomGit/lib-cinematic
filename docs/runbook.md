# Obsługa

1. Utwórz Create > Cinematic > Quality Profiles, wskaż cztery istniejące URP assets.
2. W Tools > Cinematic > Studio wybierz profil; Apply preview zmienia podgląd, Restore przywraca poprzedni stan. Zamknięcie okna, wejście do Play Mode lub przeładowanie skryptów również przywraca stan.
3. Opcjonalnie wybierz Scene Template, utwórz scenę pod nową ścieżką. Zapisz scenę. W obiektach z przygotowanymi wariantami użyj ProxySet; dodaj osobne renderery draft/detail, bez duplikatów. Nie zapisuj sceny ani ustawień podczas aktywnego podglądu; po awarii sprawdź właściwy pipeline i stan rendererów.
4. Utwórz Create > Cinematic > Render Queue, przypisz profile i ujęcia. Każde ujęcie: scena, aktywna kamera MainCamera, jakość, rozdzielczość, FPS, klatki (Photo: 1). Dla Timeline użyj najwyżej jednego PlayableDirector z wyłączonym Play On Awake.
5. Studio > Render / resume. Każde ujęcie otwiera własną scenę i Play Mode; Recorder zapisuje PNG z Game View przy stałym FPS. Preroll (domyślnie 8 klatek) odbywa się przy zatrzymanym Timeline na początku ujęcia; pozostałe autonomiczne skrypty sceny mogą się w tym czasie wykonywać. Nie jest to HDRP accumulation ani gwarancja stabilizacji temporalnej. Nie edytuj projektu podczas eksportu. Stop zatrzymuje kolejkę. Po przerwaniu uruchom ponownie. Poprawne receipt.json i hashe pozwalają pominąć ukończone ujęcie; pozostałe są renderowane od początku do nowego katalogu. Zobacz Open recordings.

Pierwszy odbiór: czysty import pakietu, EditMode, scena z kamerą i trzy klatki 320×180; następnie ponowienie kolejki, kontrolowane uszkodzenie pliku i odtworzenie ujęcia. Stop podczas rejestracji, powrót do sceny i profilu. Przetestuj zdjęcie oraz docelową rozdzielczość na GPU. Brak wykonania tych testów: NOT_RUN.

Wycofanie: przypnij wcześniejszy SHA w manifest.json projektu konsumenta; nie usuwa to zapisanych nagrań. Wydanie wymaga osobnego odbioru i zgody.

Import modeli: umieść je w Assets/ModelInbox lub wybierz pliki/foldery. Tools > Cinematic > Models > Prepare Inbox/Selection tworzy prefaby i raporty. [Standard modeli](models.md) opisuje dalszy odbiór.
