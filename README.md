# MatPom Cinematic

Biblioteka UPM 0.1.0 (rozwojowa) dla projektów filmowych Unity 6.7. Autor: Mateusz Pomianek. Jeden pakiet, bez kopiowania kodu do projektów odbiorców.

- Cztery profile jakości: Draft, LookDev, Film, Photo. Tymczasowe przełączanie istniejących assetów potoku i powrót do poprzedniego stanu.
- Sceny z szablonów Unity oraz opcjonalne zestawy alternatywnych rendererów.
- Ujęcia jako kolejka obrazów PNG przy stałej liczbie klatek na sekundę. Recorder 5.1.8, opcjonalny preroll. Sprawdzenie liczby klatek, wymiarów i SHA-256; wznawianie na poziomie ujęcia.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Testy](docs/testing.md) · [Roadmapa](ROADMAP.md).

## Walidacja

```bash
python scripts/validate_repository.py --phase scaffold
python scripts/roadmap_progress.py
python -m unittest discover -s tests -v
```

Pakiet w `Packages/com.matpom.cinematic`. Wymagany test importu, kompilacji, EditMode oraz eksportu na GPU w Unity 6.7. Nie opublikowano wydania ani witryny. [Architektura](ARCHITECTURE.md) i [polityka wydań](docs/releases.md).

[Standard modeli 3D i automatyczna adaptacja](docs/models.md): klasy S/A/M/V, wsadowe przygotowanie prefabów i raportów bez nadpisywania źródeł.
