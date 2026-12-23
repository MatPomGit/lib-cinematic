# Model zagrożeń

Stan: analiza projektowa; testy Unity oczekują odbioru.

- Kolizja nazw i nadpisanie nagrań: jawne identyfikatory ujęć, nowe katalogi attempts, brak automatycznego usuwania.
- Niekompletny lub uszkodzony eksport: dekodowanie obrazu, wymiary, numeracja i SHA-256; nie jest to podpis kryptograficzny ani ochrona przed świadomą podmianą receipt.
- Utrata stanu sceny: wymagane zapisanie scen, zakres jakości i jawne przywrócenie ustawień; zachowanie po awarii procesu wymaga kontroli.
- Nieufne projekty, sceny i skrypty użytkownika mogą wykonywać kod w Unity. Nie używać niezaufanych assetów na stałym runnerze.
- Nagrania lokalne, bez automatycznej publikacji; prawa do scen i assetów są odpowiedzialnością autora projektu.
- Łańcuch dostaw i koszt publikacji: [kontrole](supply-chain.md). Testy i wydanie wymagają oddzielnych dowodów.
