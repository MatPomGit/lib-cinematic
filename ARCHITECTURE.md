# Architektura

Pakiet Unity Package Manager (`Packages/com.matpom.cinematic`) jest jedynym właścicielem kodu. Projekty odbiorców definiują własne assety render pipeline, sceny, animacje i modele.

- Runtime: wyłącznie pasywny komponent ProxySet z referencjami do rendererów.
- Editor: profile, odwracalny zakres jakości, okno Studio, tworzenie scen przez SceneTemplateService, kolejka Recorder i weryfikacja PNG.
- Testy EditMode w pakiecie oraz niezależne testy kontraktu repozytorium.

Przepływ: queue asset → scena → Play Mode → profil i alternatywne renderery → Recorder → obrazy w renders → receipt JSON. Kolejne uruchomienie pomija ujęcia tylko po weryfikacji kompletu. Próby zachowywane w odrębnych katalogach; brak modyfikacji transformacji źródeł.

[Komponenty](docs/architecture/components.md), [przepływ](docs/architecture/data-flow.md), [dystrybucja](docs/architecture/distribution.md), [kontrakty](docs/contracts.md). Status: implementacja rozwojowa; bazowy import i EditMode w Linux potwierdzone; Recorder/Windows/GPU i wydanie niezweryfikowane.

Import i standard modeli 3D są utrzymywane w [lib-assets](https://github.com/MatPomGit/lib-assets). Pakiet cinematic nie zależy od importera; oba pakiety łączy projekt odbiorcy.

Optyka należy do `CameraOptics` (kamera i jawnie wybrany Volume URP). Obróbka po nagraniu jest własnością [lib-imaging](https://github.com/MatPomGit/lib-imaging), które korzysta z publicznego `FrameSequence.ReadVerified/Verify/Seal`. `lib-vfx` odpowiada za efekty w przestrzeni sceny. Cinematic nie zależy od Imaging ani Sentis.
