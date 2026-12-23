# Architektura

Pakiet Unity Package Manager (`Packages/com.matpom.cinematic`) jest jedynym właścicielem kodu. Projekty odbiorców definiują własne assety render pipeline, sceny, animacje i modele.

- Runtime: wyłącznie pasywny komponent ProxySet z referencjami do rendererów.
- Editor: profile, odwracalny zakres jakości, okno Studio, tworzenie scen przez SceneTemplateService, kolejka Recorder i weryfikacja PNG.
- Testy EditMode w pakiecie oraz niezależne testy kontraktu repozytorium.

Przepływ: queue asset → scena → Play Mode → profil i alternatywne renderery → Recorder → obrazy w renders → receipt JSON. Kolejne uruchomienie pomija ujęcia tylko po weryfikacji kompletu. Próby zachowywane w odrębnych katalogach; brak modyfikacji transformacji źródeł.

[Komponenty](docs/architecture/components.md), [przepływ](docs/architecture/data-flow.md), [dystrybucja](docs/architecture/distribution.md), [kontrakty](docs/contracts.md). Status: implementacja rozwojowa; rzeczywisty import, wynik renderowania i wydanie niezweryfikowane.

ModelIntake (Editor): ModelImporter → raport geometrii i zasobów → zagnieżdżony prefab → intake.json. Nie generuje rigów ani nie zmienia źródeł. [Standard](docs/models.md).
