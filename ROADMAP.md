# ROADMAP

Plan pierwszego stabilnego wydania, 2026-12-24. Stan źródła: UPM 0.1.0, Unity 6000.7.1f1. Właściciel profili, podglądu, Timeline i kolejki Recorder. Studio dostarcza sceny, kamery i assety URP.

Potwierdzono 5/5 testów EditMode w konsumenckim CI Studio na Linux/llvmpipe; wskazany pin 25986ea ma identyczne drzewo jak sprawdzony main. Odbiór Windows/GPU nie jest potwierdzony. Nie oznacza to wydania.

Kryteria realizuj w kolejności; zadania w Issues, wydania w Milestones. Oznacz [x] wyłącznie po potwierdzeniu i podaj dowód. Postęp: `python scripts/roadmap_progress.py`. [Wspólny plan Studio](https://github.com/MatPomGit/unity-studio/blob/main/ROADMAP.md). Bez duplikowania API ani zbędnych zależności.

## M0 Koncepcja

- [x] M0.1 Cel, odbiorca i granice pakietu opisane w README i architekturze. | evidence: https://github.com/MatPomGit/lib-cinematic/commit/d948cbcb1626ca56e0abed8978e9227a6fe1f99a
- [ ] M0.2 Kryterium MVP: zapisane ujęcie 1920 × 1080, 24 klatki przy 24 FPS, kompletna sekwencja i powrót do podglądu.

## M1 Architektura

- [x] M1.1 Bramki statyczne scaffold, budżety dokumentacji i regresje Pythona ukończone na bazowym SHA. | evidence: https://github.com/MatPomGit/lib-cinematic/actions/runs/51491542147
- [ ] M1.2 Jeden kontrakt RenderQueue/RenderShot/QualityScope/FrameSequence; brak drugiego silnika renderowania.

## M2 MVP

- [ ] M2.1 Uruchom preflight kolejki, krótki neutralny klip oraz zdjęcie w Windows/Unity 6000.7.1f1. Sprawdź liczbę, rozmiar i SHA-256 klatek.
- [ ] M2.2 Przerwij ujęcie i ponów tylko niedokończone. Zmień źródło lub profil: kolejka ma odmówić użycia starego wyniku.

## M3 Implementacja

- [x] M3.1 Bazowy zestaw 5 testów Unity EditMode przechodzi w konsumenckim CI na Linux/llvmpipe. | evidence: https://github.com/MatPomGit/unity-studio/actions/runs/51492852111
- [ ] M3.2 Uprość jeden panel ujęć: nazwa, kamera, Timeline, zakres, FPS, rozdzielczość, profil i lokalne wyjście; bez nowego systemu animacji.
- [ ] M3.3 Sprawdź Draft/LookDev/Film/Photo, jawne proxy i odtwarzanie stanu także po błędzie; dodaj regresje przypadków negatywnych.

## M4 Walidacja

- [ ] M4.1 Na Andromedzie zapisz 240 klatek 3840 × 2160 przy 24 FPS oraz zdjęcie 3840 × 2160, bez wymogu renderowania w czasie rzeczywistym.
- [ ] M4.2 Zapisz czas/klatkę, dysk, VRAM, profil i środowisko. Zweryfikuj brak brakujących klatek, przerwanie, wznowienie i kontrolę wizualną.
- [ ] M4.3 Sprawdź zależności, licencje i pochodzenie zasobów. Zachowaj dane prywatne lokalnie.

## M5 Użyteczność

- [ ] M5.1 Z czystego projektu Studio wykonaj preflight, render i odczyt raportu bez zmiany kodu; dokumentuj zakres obsługiwanych ustawień.
- [ ] M5.2 Zachowaj PNG jako materiał główny; opcjonalny lokalny MP4 z istniejącego kodera i zweryfikowanej sekwencji.

## M6 Stabilizacja

- [ ] M6.1 Sprawdź stabilność publicznego API, SemVer, migrację danych i kompatybilność przypiętego konsumenta; bez zmian historycznych snapshotów.
- [ ] M6.2 Zamknij rzeczywiste regresje, przeprowadź niezależny review i potwierdź dokładny HEAD.

## M7 Wydanie stabilne

- [ ] M7.1 Po osobnej autoryzacji przygotuj wersję stabilną z identyfikowalnym artefaktem i sumą kontrolną.
- [ ] M7.2 Czysta instalacja pakietu i odbiór docelowej sceny Studio po przypięciu nowej wersji przechodzą.

## Kierunek po MVP

Po MVP oceń jakość antyaliasingu, cieni, oświetlenia i temporalnej stabilności na identycznych kadrach. EXR, dodatkowe próbkowanie lub ray/path tracing dopiero po osobnym prototypie z potwierdzonym wsparciem URP i mierzalnym zyskiem; żadne nie blokuje v1.0.

Publikacja tylko po odbiorze M6, prawach do dystrybucji i zgodzie właściciela.
