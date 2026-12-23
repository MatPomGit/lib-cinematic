# Kontrakty

`MatPom.Cinematic.ProxySet`: jawne tablice Renderer draft/detail. `MatPom.Cinematic.Editor.CinematicProfiles`: cztery referencje RenderPipelineAsset. `QualityScope.Apply(profiles, mode)`: zwraca IDisposable; wymaga poprawnego assetu, zakazuje zagnieżdżania, odtwarza stan przy Dispose. Renderer przypisany do więcej niż jednej grupy powoduje błąd.

`RenderQueue`: profile i tablica RenderShot. Każde ujęcie ma unikalny bezpieczny identyfikator, SceneAsset, tryb, liczbę klatek, FPS (1–120), rozdzielczość (1–8192 px na oś) i preroll 0–120 klatek (domyślnie 8). Zmiany scen, profili i ustawień aktualizują odcisk; kompletność jest sprawdzana przez FrameSequence.Seal/Verify, z klatkami od 0, hashami SHA-256, rozmiarami, FPS i liczbą klatek (receipt.json, schema=1). Weryfikacja nie dowodzi jakości artystycznej ani równoważności GPU.

`QueueRunner.Start(queue)` rozpoczyna kolejkę w Edit Mode; `Stop()` kończy bieżącą próbę, pozostawiając ukończone ujęcia. Status oraz OutputRoot są dostępne do odczytu. Aktualny rejestr API: [config/api.json](../config/api.json).

ModelIntake.Prepare(sourcePath) zwraca true dla nowego prefabu, false dla istniejącej pary o tym samym identyfikatorze i hash zależności. Nie nadpisuje zasobów. JSON schema 1 opisuje podejrzenie klasy, geometrię, klipy, LOD i materiały; zobacz [standard modeli](models.md).
