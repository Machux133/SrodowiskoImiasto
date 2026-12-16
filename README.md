# SrodowiskoImiasto

Aplikacja .NET MAUI „środowisko i miasto”: pobiera dane z publicznego API i wyjaśnia je mieszkańcowi (Hackathon, L9 + L10).

**Zespół:** Mateusz Machowski (`MM`, Machux133, 179734) · Hieronim Fiedorowicz (`HF`, Rndom8, 180064) · Stanisław Lebda (`SL`, stalebd, 177925)

**Commity:** po każdym kroku, z inicjałami autora na początku, np. `[MM] Rekord pod odpowiedź`.

## Założenia

- **API:** Open-Meteo, powietrze (Kraków) – PM10, PM2.5, europejski indeks AQI, UV
  `https://air-quality-api.open-meteo.com/v1/air-quality?latitude=50.06&longitude=19.94&current=pm10,pm2_5,european_aqi,uv_index&timezone=Europe/Warsaw`
- **Dla kogo:** mieszkaniec Krakowa, który chce wiedzieć, czy dziś może bezpiecznie wyjść na spacer lub wietrzyć mieszkanie.
- **Strony (min. 2):** (1) dane z API, (2) „co to znaczy” – próg, rada, źródło progu (obowiązkowa).
- **Ocena (10 pkt):** dane z API 4 · obsługa błędów 2 · pokaz 2 · wkład każdej osoby 2 (commity z inicjałami + pytanie o swój fragment).
- Szablon MAUI (przykładowe Projects/Tasks/Dashboard) został usunięty w A0; `Data/`, `Models/` i `PageModels/` powstaną od nowa w kolejnych zadaniach (`global using` dla `PageModels` już dodany).
- Stos: .NET 9, `CommunityToolkit.Mvvm` (już w projekcie), `HttpClient.GetFromJsonAsync<T>`.

> Podział osób poniżej jest propozycją – zadania w obrębie jednej części są niezależne, więc można je swobodnie zamieniać.

---

## Część A – dane na ekranie i obsługa błędów (spotkanie 9)

| # | Zadanie | Kto | Gotowe, gdy | Commit |
|---|---------|-----|-------------|--------|
| ✅ A0 | ~~**Porządki w szablonie.** Usunąć przykładowe strony/modele/dane (Projects, Tasks, Tags, Categories, `SeedDataService`, repozytoria SQLite) lub zostawić tylko to, co potrzebne. Zostawić `AppShell`, `MauiProgram`, `Services/ModalErrorHandler`. W Shellu zostawić dwie pozycje: „Powietrze” i „Co to znaczy”.~~ Zrobione (bez buildu, brak .NET 9 SDK na maszynie, do sprawdzenia w Riderze). | MM | Aplikacja się buduje i startuje z pustą `MainPage` i drugą pustą stroną | `[MM] Czyszczenie szablonu` |
| A1 | **Odpowiedź w przeglądarce.** Otworzyć adres API, włączyć „pretty print”, wybrać 2–4 pola do pokazania (np. `pm10`, `pm2_5`, `european_aqi`, `uv_index`) i wpisać je na karcie pracy (nazwa w JSON → typ). Sprawdzić `current_units` dla jednostek. | HF | Lista pól i typów zapisana na karcie | – |
| A2 | **Rekordy pod JSON** w `Models/`: `OdpowiedzPowietrze` + zagnieżdżony `PowietrzeTeraz`, pola z `[property: JsonPropertyName("...")]`, pola mogące być `null` jako `double?`/`int?`. Nazwy kopiować z przeglądarki. | HF | Rekordy się kompilują, nazwy pól zgodne z odpowiedzią | `[HF] Rekordy pod odpowiedź` |
| A3 | **`PowietrzeSerwis`** w `Services/`: `HttpClient` z `BaseAddress` i `Timeout = 10 s`, metoda `Task<OdpowiedzPowietrze?> PobierzAsync()` przez `GetFromJsonAsync`. | HF | Serwis zwraca obiekt dla Krakowa (sprawdzone breakpointem lub logiem) | `[HF] Serwis powietrza` |
| ✅ A4 | ~~**Rejestracja w DI** w `MauiProgram.cs`: serwis jako `AddSingleton`, ViewModel i strona jak w istniejącym kodzie (`AddSingleton`/`AddTransient`).~~ Zrobione: rejestracja `PowietrzeSerwis`, `PowietrzeViewModel` i `MainPage` w DI; klasy są na razie pustymi szkieletami do wypełnienia w A3/A5 (bez buildu). | MM | Strona dostaje ViewModel z serwisem przez konstruktor | `[MM] Rejestracja serwisu i ViewModelu` |
| ✅ A5 | **`PowietrzeViewModel`** w `PageModels/`: `[ObservableProperty]` na wartości (`Pm10`, `Pm25`, `Aqi`, `Uv`) i `IsBusy` (z `[NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]`), `[RelayCommand(CanExecute = nameof(MoznaPobrac))] Odswiez()` z `try/finally` ustawiającym `IsBusy`. `MoznaPobrac()` zwraca `!IsBusy`. | SL | Komenda wypełnia pola ViewModelu danymi z serwisu | `[SL] ViewModel powietrza` |
| ✅ A6 | **Strona z danymi** (`MainPage`): etykiety z wiązaniami do pól ViewModelu (z jednostkami), przycisk „Odśwież” z `Command`, `ActivityIndicator` z `IsRunning="{Binding IsBusy}"`. Pobranie raz w `OnAppearing`, potem przyciskiem. | SL | Na ekranie widać żywe wartości dla Krakowa, kółko kręci się podczas pobierania | `[SL] Strona z danymi` |
| ✅ A7 | **Brak internetu:** przed pobraniem `Connectivity.Current.NetworkAccess != NetworkAccess.Internet` → komunikat „Brak internetu” i `return`. | SL | Przy wyłączonej sieci pojawia się komunikat, aplikacja nie pada | `[SL] Obsługa braku internetu` |
| ✅ A8 | **Błędy HTTP i timeout:** w `Odswiez()` dodać `catch (HttpRequestException)` (błąd serwera / brak połączenia) i `catch (TaskCanceledException)` (timeout). Komunikaty po ludzku (użyć `ModalErrorHandler` lub `DisplayAlert`/`Label` z błędem). | SL | Każdy z trzech scenariuszy (offline, zły adres, timeout) daje czytelny komunikat; `IsBusy` zawsze wraca na `false` | `[SL] Obsługa błędów HTTP i timeoutu` |
| A9 | **Test ręczny + zrzuty** na karcie: „dane z API na ekranie” oraz „komunikat przy braku sieci/błędzie” (Win+Shift+S lub przycisk aparatu w emulatorze). Sprawdzić, że `.Result`/`.Wait()` nigdzie nie występuje i okno nie zamarza. | wszyscy | Zrzuty wklejone na kartę | – |
| A10 | **Commit i kopia:** commit ze wszystkimi zmianami; zip projektu **bez `bin` i `obj`, z `.git`** do zadania „Hackathon: kopia” w Teams. | MM | Zip wgrany do Teams | `[MM] Koniec części A` |

### Zależności

`A0` → `A4` · `A1` → `A2` → `A3` → `A5` → `A6` → `A7`/`A8` → `A9` → `A10`
`A1`–`A3` (HF) i `A0` (MM) można robić równolegle; `A5` zaczyna się po `A2`/`A3` (lub na atrapie danych).

### Gdy nie działa

- Pola `null`/`0` → nazwa w `JsonPropertyName` inna niż w odpowiedzi (podkreślenie, spacja, wielkość liter) – skopiować z przeglądarki.
- `JsonException` → typ się nie zgadza (liczba w cudzysłowie to `string`; `null` w polu `int` → `int?`).
- Okno zamarza → gdzieś `.Result`/`.Wait()` zamiast `await`.
- Na emulatorze brak sieci → Cold Boot w Android Device Manager.
- `double.Parse("50.06")` rzuca wyjątek → `CultureInfo.InvariantCulture`.

---

## Część A' – strona „co to znaczy” (do spotkania 10, obowiązkowa)

| # | Zadanie | Kto | Gotowe, gdy | Commit |
|---|---------|-----|-------------|--------|
| B0 | **Ustalić progi i ich źródło.** Dla każdej pokazywanej wartości: próg + rada + skąd próg. Np. PM10 > 50 µg/m³ (norma dobowa) → „ogranicz spacery i nie wietrz”; PM2.5 (norma dobowa 25 µg/m³ wg WHO/UE), europejski AQI (skala 0–100+), UV (skala WHO). Wpisać na kartę („Plan na za tydzień”). | HF | Tabela: wartość / próg / rada / źródło | – |
| B1 | **Model progów** (`Models/Prog.cs` lub statyczna klasa `Progi`): wartość graniczna, poziom (dobry / umiarkowany / zły), tekst rady, źródło. Progi w jednym miejscu, nie w XAML-u. | HF | Klasa zwraca poziom i radę dla podanej wartości | `[HF] Progi i rady` |
| B2 | **`CoToZnaczyViewModel`**: bierze ostatnie dane (wspólny serwis/singleton ze stanem lub parametr nawigacji), porównuje z progami, wystawia tekst oceny i rady. | SL | ViewModel zwraca poprawną radę dla kilku wartości testowych | `[SL] ViewModel „co to znaczy”` |
| B3 | **Strona „Co to znaczy”** (XAML): wartość, próg, wynik porównania, rada, informacja skąd próg. Rejestracja strony i ViewModelu w DI, pozycja w Shellu. | MM | Strona pokazuje radę zależną od aktualnych danych | `[MM] Strona „co to znaczy”` |
| B4 | **Stan „brak danych”** na stronie „co to znaczy” (offline / jeszcze nie pobrano): komunikat zamiast pustej strony lub wyjątku. | MM | Strona działa bez danych | `[MM] Brak danych na stronie „co to znaczy”` |
| B5 | **Dokończenie obsługi błędów** (priorytet przed pokazem): przejrzeć wszystkie ścieżki błędów z A7/A8, upewnić się, że komunikaty są po ludzku i że niedostępne API nie psuje obu stron. | SL | Wyłączona sieć → komunikat na obu stronach | `[SL] Szlify obsługi błędów` |

---

## Część B – poziom wyżej (opcjonalnie, w dowolnej kolejności, każde z osobnym commitem)

Każde zadanie ma pytanie, na które autor musi umieć odpowiedzieć przy pokazie.

| # | Zadanie | Pytanie kontrolne |
|---|---------|-------------------|
| P1 | **Kolor według progu** – zielony / żółty / czerwony (właściwość z kolorem w ViewModelu albo konwerter), korzystając z `Progi` z B1. | Gdzie trzymacie progi i dlaczego tam? |
| P2 | **Najbliższe miejsce** – `Geolocation` (L8) → współrzędne do Open-Meteo albo najbliższa stacja GIOŚ. | Co pokaże aplikacja, gdy użytkownik odmówi lokalizacji? |
| P3 | **Ostatni wynik bez sieci** – zapisać ostatnią odpowiedź (`Preferences` lub SQLite) i pokazać z datą, gdy nie ma internetu. | Skąd użytkownik wie, że dane nie są aktualne? |
| P4 | **Pociągnij, aby odświeżyć** – `RefreshView` z własnym `IsRefreshing` i komendą wołającą to samo pobieranie. | Dlaczego `RefreshView` nie dostaje po prostu `IsBusy` i komendy „Odśwież”? |
| P5 | **Prognoza na godziny** – `&hourly=temperature_2m` z Open-Meteo w `CollectionView`. | Jak połączyć dwie osobne listy z odpowiedzi (czasy i wartości) w jeden wiersz? |

Sugerowana kolejność, jeśli starczy czasu: P1 (najprostsze, wzmacnia stronę „co to znaczy”) → P4 → P3 → P5 → P2.

---

## Pokaz i oddanie (spotkanie 10)

| # | Zadanie | Kto |
|---|---------|-----|
| D1 | **Scenariusz pokazu (5 min):** dla kogo i po co → dane na żywo → strona „co to znaczy” → wyłączona sieć i komunikat → kto co zrobił. | wszyscy |
| D2 | **Próba pokazu** z czasomierzem, wcześniej uruchomione i sprawdzone emulator/urządzenie, działający internet. | wszyscy |
| D3 | **Każdy przygotowuje się na pytania o swój fragment** (prowadzący pyta konkretne osoby): rekordy/serwis (HF), ViewModel/błędy (SL), strony/DI/progi w UI (MM) – wraz z pytaniami z części B, jeśli były robione. | każdy |
| D4 | **Oddanie:** końcowy commit i zip (bez `bin`/`obj`, z `.git`) do zadania w Teams. Sprawdzić `git log` – każda osoba ma commity ze swoimi inicjałami. | MM |

## Checklista oceny

- [ ] Dane z API widoczne na ekranie (min. 2–4 pola) – 2 pkt
- [ ] Strona „co to znaczy”: próg, rada, źródło progu – 2 pkt
- [ ] Obsługa błędów: brak internetu, błąd HTTP, timeout – 2 pkt
- [ ] Pokaz 5 min – 2 pkt
- [ ] Wkład każdej osoby: commity z inicjałami + odpowiedź na pytanie – 2 pkt
