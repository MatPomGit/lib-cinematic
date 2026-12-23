# Testy

`python -m unittest discover -s tests -v`: walidacja metadanych, pakietu, kontraktu i dokumentacji na GitHub-hosted CI. Testy EditMode: import w projekcie odbiorcy, dodanie `"testables": ["com.matpom.cinematic"]` do Packages/manifest.json, uruchomienie Test Runner. Sprawdzają odtwarzanie stanu jakości i rendererów, odrzucanie brakujących/uszkodzonych klatek oraz fingerprint. Test integracji Recorder, rzeczywiste PNG, czysty import i GPU wymagają Unity Editor 6.7 (NOT_RUN). Procedura w [runbook](runbook.md).

ModelIntake: testy EditMode obejmują klasy, niepoprawne źródło oraz import syntetycznego trójkąta OBJ, kontrolę integralności i powtórzenie adaptacji. Te testy oraz import rzeczywistych materiałów nie zostały uruchomione bez Unity.
