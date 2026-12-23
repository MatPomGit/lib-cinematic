# Testy

`python -m unittest discover -s tests -v`: walidacja metadanych, pakietu, kontraktu i dokumentacji na GitHub-hosted CI. Testy EditMode: import w projekcie odbiorcy, dodanie `"testables": ["com.matpom.cinematic"]` do Packages/manifest.json, uruchomienie Test Runner. Sprawdzają odtwarzanie stanu jakości i rendererów, odrzucanie brakujących/uszkodzonych klatek oraz fingerprint. Test integracji Recorder, rzeczywiste PNG, czysty import i GPU wymagają Unity Editor 6.7 (NOT_RUN). Procedura w [runbook](runbook.md).

Testy EditMode obejmują również kontrolę kamer i Timeline, brak akceptacji nieprawidłowego ujęcia, ostrzeżenia dla automatycznego odtwarzania cząstek. Weryfikacja rzeczywistych scen podglądu i integracji Recorder pozostaje NOT_RUN.
