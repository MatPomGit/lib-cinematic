# Testy

`python -m unittest discover -s tests -v`: walidacja metadanych, pakietu, kontraktu i dokumentacji na GitHub-hosted CI. Testy EditMode: import w projekcie odbiorcy, dodanie `"testables": ["com.matpom.cinematic"]` do Packages/manifest.json, uruchomienie Test Runner. Sprawdzają odtwarzanie stanu jakości i rendererów, odrzucanie brakujących/uszkodzonych klatek oraz fingerprint. Czysty import i rejestracja Recorder na Windows/GPU: NOT_RUN; wynik Linux nie potwierdza nagrań. Procedura w [runbook](runbook.md).

Testy EditMode obejmują również kontrolę kamer i Timeline, brak akceptacji nieprawidłowego ujęcia, ostrzeżenia dla automatycznego odtwarzania cząstek. Weryfikacja rzeczywistych scen podglądu i integracji Recorder pozostaje NOT_RUN.

Bazowy test konsumenta: 5/5 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Log CI Studio](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111).

Regresja Windows: szablon nazwy klatki z tokenem Recorder nie jest przekazywany do funkcji łączenia ścieżek. Test EditMode sprawdza poprawny szablon ze spacjami; rzeczywisty render i receipt pozostają osobnym odbiorem.

Kandydat 0.2.0: pięć nowych przypadków EditMode (trzy ogniskowe, kopia profilu i integralność pochodnej PNG). Faktyczny import nowej zależności URP, testy Unity i odbiór obrazu: NOT_RUN do czasu konsumenckiego przebiegu.
