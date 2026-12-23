# Kontrakty

`MatPom.Cinematic.ProxySet`: jawne tablice Renderer draft/detail. `MatPom.Cinematic.Editor.CinematicProfiles`: cztery referencje RenderPipelineAsset. `QualityScope.Apply(profiles, mode)`: zwraca IDisposable; wymaga poprawnego assetu, zakazuje zagnieżdżania, odtwarza stan przy Dispose. Renderer przypisany do więcej niż jednej grupy powoduje błąd.

`RenderQueue`: profile i tablica RenderShot. Każde ujęcie ma unikalny bezpieczny identyfikator, SceneAsset, tryb, liczbę klatek, FPS (1–120), rozdzielczość (1–8192 px na oś) i preroll 0–120 klatek (domyślnie 8). Zmiany scen, profili i ustawień aktualizują odcisk; kompletność jest sprawdzana przez FrameSequence.Seal/Verify, z klatkami od 0, hashami SHA-256, rozmiarami, FPS i liczbą klatek (receipt.json, schema=1). Weryfikacja nie dowodzi jakości artystycznej ani równoważności GPU.

`QueueRunner.Start(queue)` rozpoczyna kolejkę w Edit Mode; `Stop()` kończy bieżącą próbę, pozostawiając ukończone ujęcia. Status oraz OutputRoot są dostępne do odczytu. Aktualny rejestr API: [config/api.json](../config/api.json).

`QueueValidation.Preflight(queue)` zwraca `Report` z listami errors/warnings, Valid i Log; w Edit Mode czyta zapisane sceny bez zapisu. `CheckConfiguration` sprawdza parametry kolejki, `CheckScene` sprawdza aktywną MainCamera (Game View display 0, bez RenderTexture), jeden opcjonalny PlayableDirector (przypisany asset, wyłączony Play On Awake), wykrywa powtórzone referencje ProxySet i ostrzega o kompozycji/timingu. Nie zastępuje testu GPU. `QueueRunner.Start` przerywa również przy niezapisanej zmienionej scenie oraz zmianach konfiguracji i odcisku źródeł przed zapieczętowaniem wyniku.
