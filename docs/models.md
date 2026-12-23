# Standard modeli filmowych 3D (1.0)

Zasób służy wyłącznie do przygotowania obrazu i wcześniej opracowanych animacji. Jeden metr odpowiada jednej jednostce Unity; Y to góra, +Z to przód obiektu. Korzeń prefabu ma skalę 1, pozycję 0 i obrót 0. Nie zmieniaj bez weryfikacji skali geometrii źródłowej.

| Klasa | Minimalna zawartość |
| --- | --- |
| S – Static | Geometria, materiały, poprawny punkt osadzenia; np. budynek, dekoracja. |
| A – Articulated | Oddzielne dostępne elementy ruchome z kontrolowanymi pivotami; pozycje wyznaczane artystycznie przez Animator/Timeline. |
| M – Animated | Jak A lub prostsza geometria, z przygotowanymi klipami przemieszczania i ruchu wizualnych części (np. koła); bez konieczności symulacji fizycznej. |
| V – Variant | Dowolna z poprzednich klas z odrębnymi wariantami wyglądu i opcjonalnymi artystycznymi efektami. |

Klasy A i V są deklarowane po kontroli autora; obecność wielu siatek nie dowodzi poprawnych pivotów. Nie każdy obiekt potrzebuje animatora, wariantów ani efektów.

## Kontrakt zasobu

- Źródło: najlepiej FBX albo OBJ oraz oryginalne tekstury; import przez ModelImporter. Zachowaj źródło i licencję. Materiały PBR Metallic/Smoothness w URP Lit; kontroluj normal map, przestrzeń barw i brakujące tekstury. Nie konwertuj nieznanych shaderów w ciemno.
- Prefab: własny neutralny korzeń z zagnieżdżonym modelem; zachowaj hierarchię i nazwy ścieżek wiązań animacji. Dla nowych zasobów stosuj czytelne nazwy, osobne części ruchome i pivoty w miejscach obrotu. Nie przemianowuj istniejących węzłów automatycznie.
- Opcjonalne LODGroup oraz alternatywne renderery ProxySet dla Draft i Film/Photo; przełączenia nie mogą zmieniać wymiarów i położenia. Brak LOD nie dyskwalifikuje pojedynczego ujęcia; oceń koszt w docelowej scenie.
- Ruch w filmie pochodzi z klipów i ręcznie przygotowanej Timeline z pojedynczym reżyserem; bez autonomicznego sterowania, balistyki ani zależności od trafień. Dekoracje V mogą zawierać wariant normalny i zmieniony oraz ręcznie umieszczone w czasie ogólne klipy VFX (światło, dym, pył, cząstki). Oprawa wizualna nie jest modelem zjawisk fizycznych.

## Automatyczna adaptacja

Wprowadź posiadane modele i tekstury do Assets/ModelInbox albo wybierz pliki i foldery Project. Tools > Cinematic > Models > Prepare Inbox lub Prepare Selection. Narzędzie:

1. Identyfikuje importowane modele bez uruchamiania obcych prefabów i bez zmiany importera.
2. Liczy renderery, unikalne siatki, indeksy trójkątów, klipy, grupy LOD i brakujące referencje materiałów. Raportuje bounds (w stanie importu) i współczynnik skali, nie zgaduje jednostek.
3. Tworzy nowy prefab z zachowanym modelem w Assets/CinematicModels/GUID/hash/ oraz intake.json (schema 1). STATIC_CANDIDATE i ANIMATED to sugestie, nie certyfikat zgodności. Model bez rendererów jest odrzucany.
4. Pomija istniejącą zgodną parę prefab/raport. Gdy źródło lub jego zależności zmienią się, powstaje nowy katalog; częściowy wynik nie jest nadpisywany. Ocenę skali, osi, pivotów, licencji, wariantów i materiałów pozostawia autorowi; nie generuje automatycznie rigów.

Tryb nieinteraktywny: Unity Editor -batchmode -quit -projectPath <projekt> -executeMethod MatPom.Cinematic.Editor.ModelIntake.PrepareInbox. Na Windowsie wykorzystaj skrypt studia. Brak rzeczywistego odbioru Unity oznacza NOT_RUN. Nie dodawaj cudzych modeli lub tekstur do publicznego repo bez praw.
