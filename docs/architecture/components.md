# Komponenty

W pakiecie `Packages/com.matpom.cinematic`:

| Plik | Odpowiedzialność |
|---|---|
| Runtime/ProxySet.cs | Referencje do wariantów rendererów |
| Editor/CinematicProfiles.cs i QualityScope.cs | Wybór assetu i przywracanie stanu |
| Editor/StudioWindow.cs | Podgląd, szablon scen i uruchamianie kolejki |
| Editor/RenderQueue.cs i QueueRunner.cs | Definicje ujęć, sesje Recorder, wznawianie |
| Editor/FrameSequence.cs | Dekodowanie, kompletność i integralność PNG |
| Editor/CameraOptics.cs | Presety fizycznej kamery i kopii Volume URP |
| Editor/FrameFinishing.cs | Obróbka gotowych PNG, receipt i weryfikacja pochodzenia |
| Tests/Editor | Testy EditMode |

Nie dodajemy własnego renderer pipeline, serwera renderowania ani warstw pośrednich. API: [kontrakty](../contracts.md).
