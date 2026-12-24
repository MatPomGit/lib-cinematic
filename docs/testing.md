# Testy

`python -m unittest discover -s tests -v`: walidacja metadanych, pakietu, kontraktu i dokumentacji na GitHub-hosted CI. Testy EditMode: import w projekcie odbiorcy, dodanie `"testables": ["com.matpom.cinematic"]` do Packages/manifest.json, uruchomienie Test Runner. Sprawdzają odtwarzanie stanu jakości i rendererów, odrzucanie brakujących/uszkodzonych klatek oraz fingerprint. Czysty import i rejestracja Recorder na Windows/GPU: NOT_RUN; wynik Linux nie potwierdza nagrań. Procedura w [runbook](runbook.md).

Testy EditMode obejmują również kontrolę kamer i Timeline, brak akceptacji nieprawidłowego ujęcia, ostrzeżenia dla automatycznego odtwarzania cząstek. Weryfikacja rzeczywistych scen podglądu i integracji Recorder pozostaje NOT_RUN.

Bazowy test konsumenta: 5/5 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe). Docelowy Windows/GPU i odbiór wydania: NOT_RUN. [Log CI Studio](https://github.com/MatPomGit/unity-studio/actions/runs/51492852111).

Regresja Windows: szablon nazwy klatki z tokenem Recorder nie jest przekazywany do funkcji łączenia ścieżek. Test EditMode sprawdza poprawny szablon ze spacjami; rzeczywisty render i receipt pozostają osobnym odbiorem.

Kandydat 0.2.0: Cinematic 10/10 EditMode PASS na Unity 6000.7.1f1 (Linux/llvmpipe), pin `a0185ec`; [log konsumenta](https://github.com/MatPomGit/unity-studio/actions/runs/51660017546). Nowy test ReadVerified obejmuje dwie różne klatki i uszkodzony receipt; wymaga odbioru na aktualnym pinie. Odbiór Windows/GPU pozostaje NOT_RUN.
