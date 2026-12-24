# ROADMAP

Plan pierwszego stabilnego wydania, 2026-12-24. Stan źródła: UPM 0.2.0, Unity 6000.7.1f1. Właściciel profili, podglądu, Timeline i kolejki Recorder. Studio dostarcza sceny, kamery i assety URP.

Potwierdzono 5/5 testów EditMode w konsumenckim CI Studio na Linux/llvmpipe; wskazany pin 25986ea ma identyczne drzewo jak sprawdzony main. Odbiór Windows/GPU nie jest potwierdzony. Nie oznacza to wydania.

Kryteria realizuj w kolejności; zadania w Issues, wydania w Milestones. Oznacz [x] wyłącznie po potwierdzeniu i podaj dowód. Postęp: `python scripts/roadmap_progress.py` mierzy udział spełnionych kryteriów, nie nakład ani jakość. [Wspólny plan Studio](https://github.com/MatPomGit/unity-studio/blob/main/ROADMAP.md). Bez duplikowania API ani zbędnych zależności.

## M0 Koncepcja

- [x] M0.1 Cel, odbiorca i granice pakietu opisane w README i architekturze. | evidence: https://github.com/MatPomGit/lib-cinematic/commit/d948cbcb1626ca56e0abed8978e9227a6fe1f99a
- [ ] M0.2 Zatwierdź kryterium MVP: 24 klatki 1920 × 1080 przy 24 FPS w neutralnym ujęciu i zdjęcie; kompletna sekwencja, przywrócony bazowy pipeline, renderery i układ scen.

## M1 Architektura

- [x] M1.1 Bramki statyczne scaffold, budżety dokumentacji i regresje Pythona ukończone na bazowym SHA. | evidence: https://github.com/MatPomGit/lib-cinematic/actions/runs/51491542147
- [ ] M1.2 Jeden kontrakt RenderQueue/RenderShot/QualityScope/FrameSequence; brak drugiego silnika renderowania.

## M2 MVP

- [ ] M2.1 Uruchom preflight kolejki, krótki neutralny klip oraz zdjęcie w Windows/Unity 6000.7.1f1. Sprawdź liczbę, rozmiar i SHA-256 klatek.
- [ ] M2.2 Przerwij kolejkę co najmniej dwóch ujęć po zapieczętowaniu pierwszego i przed ukończeniem drugiego. Receipt/hash/mtime pierwszego bez zmian; drugie nagrywa się od początku w nowym katalogu. Zmienione źródło lub uszkodzony receipt wykluczają reuse.

## M3 Implementacja

- [x] M3.1 Bazowy zestaw 5 testów Unity EditMode przechodzi w konsumenckim CI na Linux/llvmpipe. | evidence: https://github.com/MatPomGit/unity-studio/actions/runs/51492852111
- [ ] M3.2 Jeden panel kolejki należy do lib-cinematic; Studio go udostępnia. Edytuj id, scenę, frames/FPS (od t=0), rozdzielczość i profil; MainCamera i opcjonalny PlayableDirector pochodzą ze sceny, wyjście `renders` jest odczytywalne. Nowe pola tylko po uzasadnionej potrzebie.
- [ ] M3.3 Sprawdź Draft/LookDev/Film/Photo, jawne proxy oraz powrót do zapisanego układu scen i bazowego pipeline/rendererów także po błędzie. Ponowne aktywowanie nakładki Draft jest odrębną jawną akcją; nie zakładaj automatycznego odtworzenia.

- [ ] M3.4 Zweryfikuj nowe presety optyki i korektę SDR na dokładnym pinie w Studio; źródłowy profil oraz master PNG pozostają nietknięte, odbiór na neutralnym ujęciu.

## M4 Walidacja

- [ ] M4.1 Na Andromedzie przygotuj neutralne ujęcie o rzeczywistej długości ≥10 s; zapisz 240 klatek 3840 × 2160 przy 24 FPS oraz zdjęcie 4K. Offline, bez wymogu realtime; nie wydłużaj krótkiego klipu przez hold.
- [ ] M4.2 Zapisz czas/klatkę, dysk, VRAM, profil i środowisko. Zweryfikuj brak brakujących klatek, przerwanie, wznowienie i kontrolę wizualną.
- [ ] M4.3 Sprawdź zależności przechodnie, licencje, prawa do dystrybucji i pochodzenie zasobów; lokalne prawo użycia przed importem. Zachowaj dane prywatne lokalnie.

## M5 Użyteczność

- [ ] M5.1 Z czystego projektu Studio wykonaj preflight, render i odczyt raportu bez zmiany kodu; dokumentuj zakres obsługiwanych ustawień.
- [ ] M5.2 Zachowaj PNG jako materiał główny; opcjonalny lokalny MP4 z istniejącego kodera i zweryfikowanej sekwencji.

## M6 Stabilizacja

- [ ] M6.1 Czysta instalacja kandydata na dokładnym pinie w Studio; pełne adekwatne regresje, publiczne API, SemVer, migracja i kompatybilność od aktualnego pinu. Bez zmian historycznych snapshotów.
- [ ] M6.2 Zamknij rzeczywiste regresje, przeprowadź niezależny review exact HEAD, audyt przechodnich zależności/licencji i przygotuj hash identyfikowalnego artefaktu przed wydaniem.

## M7 Wydanie stabilne

- [ ] M7.1 Po osobnej autoryzacji stabilny artefakt jest faktycznie dostępny z identyfikatorem i zweryfikowaną sumą kontrolną.
- [ ] M7.2 Czysta instalacja pakietu i odbiór docelowej sceny Studio po przypięciu nowej wersji przechodzą.

## Kierunek po MVP

Po MVP oceń jakość antyaliasingu, cieni, oświetlenia i temporalnej stabilności na identycznych kadrach. EXR, dodatkowe próbkowanie lub ray/path tracing dopiero po osobnym prototypie z potwierdzonym wsparciem URP i mierzalnym zyskiem; żadne nie blokuje v1.0.

Opcjonalne `lib-imaging` tylko po rzeczywistej potrzebie niezależnego modułu inferencji: jeden lokalny model ONNX do odszumiania lub skalowania obrazu, w pełni offline po renderze. Zachowaj master, hash modelu, licencję, kształt/zakres/układ tensorów i parametry w metadanych. Porównaj identyczne kadry z natywnym renderem, czas, VRAM, zachowanie detali i migotanie między klatkami. Dopiero po odbiorze dodaj opcjonalne Sentis; nie obciążaj Draft i nie generuj dodatkowych danych w scenie.

Publikacja tylko po odbiorze M6, prawach do dystrybucji i zgodzie właściciela.
