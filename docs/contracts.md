# Kontrakty

`MatPom.Cinematic.ProxySet`: jawne tablice Renderer draft/detail. `MatPom.Cinematic.Editor.CinematicProfiles`: cztery referencje RenderPipelineAsset. `QualityScope.Apply(profiles, mode)`: zwraca IDisposable; wymaga poprawnego assetu, zakazuje zagnieżdżania, odtwarza stan przy Dispose. Renderer przypisany do więcej niż jednej grupy powoduje błąd.

`RenderQueue`: profile i tablica RenderShot. Każde ujęcie ma unikalny bezpieczny identyfikator, SceneAsset, tryb, liczbę klatek, FPS (1–120), rozdzielczość (1–8192 px na oś) i preroll 0–120 klatek (domyślnie 8). Zmiany scen, profili i ustawień aktualizują odcisk; kompletność jest sprawdzana przez FrameSequence.Seal/Verify, z klatkami od 0, hashami SHA-256, rozmiarami, FPS i liczbą klatek (receipt.json, schema=1). Weryfikacja nie dowodzi jakości artystycznej ani równoważności GPU.

`QueueRunner.Start(queue)` rozpoczyna kolejkę w Edit Mode; `Stop()` kończy bieżącą próbę, pozostawiając ukończone ujęcia. Status oraz OutputRoot są dostępne do odczytu. Aktualny rejestr API: [config/api.json](../config/api.json).

`QueueValidation.Preflight(queue)` zwraca `Report` z listami errors/warnings, Valid i Log; w Edit Mode czyta zapisane sceny bez zapisu. `CheckConfiguration` sprawdza parametry kolejki, `CheckScene` sprawdza aktywną MainCamera (Game View display 0, bez RenderTexture), jeden opcjonalny PlayableDirector (przypisany asset, wyłączony Play On Awake), wykrywa powtórzone referencje ProxySet i ostrzega o kompozycji/timingu. Nie zastępuje testu GPU. `QueueRunner.Start` przerywa również przy niezapisanej zmienionej scenie oraz zmianach konfiguracji i odcisku źródeł przed zapieczętowaniem wyniku.

`CameraOptics.ApplyLens(camera, look)`: fizyczny sensor 36×24 mm, pionowy gate fit, ogniskowa 50/24/35 mm (Clean/Wide/Film). Nie zmienia transformacji ani odległości odcięcia. `ApplyLook(profile, look)` operuje na profilu należącym do wywołującego; `CreateProfileCopy(source, path, look)` tworzy nowy asset i kopiuje istniejące komponenty. Jawne wartości dystorsji, ziarna, aberracji i winiety są artystyczne, nie kalibracyjne.

`FrameFinishing.ExportGrade(sourceDirectory, saturation, contrast, cancel)` wymaga poprawnego receipt mastera. Nasycenie 0–2, kontrast 0,5–1,5; 1 jest neutralne. Działa na kodowanych RGB SDR, zachowuje alfa, liczbę, rozmiar i FPS. Nie nadpisuje źródła. `VerifyGrade(directory)` sprawdza poprawność klatek i zgodność odcisku z `finish.json`. Metadane zawierają hash receipt źródła; nie zastępują ponownej kontroli mastera. Przerwane wyjście nie ma receipt.
