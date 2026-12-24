# MatPom Cinematic

Biblioteka UPM 0.2.0 (rozwojowa) dla projektów filmowych Unity 6.7. Autor: Mateusz Pomianek. Jeden pakiet, bez kopiowania kodu do projektów odbiorców.

- Cztery profile jakości: Draft, LookDev, Film, Photo. Tymczasowe przełączanie istniejących assetów potoku i powrót do poprzedniego stanu.
- Optyka filmowa: Clean, Wide, Film; fizyczna kamera, dystorsja, ziarno, aberracja i winieta. Kopia profilu URP bez zmiany oryginału.
- Obróbka gotowego SDR PNG: kontrast i nasycenie w oddzielnej sekwencji z integralnością źródła.
- Sceny z szablonów Unity oraz opcjonalne zestawy alternatywnych rendererów.
- Kontrola zapisanych scen, kamer, Timeline i czasu przed renderem; zatrzymanie przy zmianach źródeł w trakcie kolejki.
- Ujęcia jako kolejka obrazów PNG przy stałej liczbie klatek na sekundę. Recorder 5.1.8, opcjonalny preroll. Sprawdzenie liczby klatek, wymiarów i SHA-256; wznawianie na poziomie ujęcia.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Testy](docs/testing.md) · [Roadmapa](ROADMAP.md).

## Walidacja

```bash
python scripts/validate_repository.py --phase scaffold
python scripts/roadmap_progress.py
python -m unittest discover -s tests -v
```

Pakiet w `Packages/com.matpom.cinematic`. Bazowy test konsumenta: 5/5 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Dowód](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111). Nie opublikowano wydania ani witryny. [Architektura](ARCHITECTURE.md) i [polityka wydań](docs/releases.md).

Modele i ich automatyczna adaptacja należą do osobnej biblioteki [lib-assets](https://github.com/MatPomGit/lib-assets); tutaj pozostają narzędzia renderowania i obsługi scen.

Efekty sceny pozostają w [lib-vfx](https://github.com/MatPomGit/lib-vfx). Oddzielna opcjonalna obróbka neuronowa przez Sentis jest kierunkiem rozwoju, nie aktualną funkcją. Nowe moduły 0.2.0 czekają na konsumenckie Unity EditMode i odbiór obrazu.
