\# System zarządzania zasobami firmy



Prosta aplikacja rozproszona w języku C# (architektura klient–serwer), która symuluje

zarządzanie zasobami w firmie: laptopami, projektorami, samochodami służbowymi itp.



\## Architektura





ResourceClient (konsola)  --HTTP/JSON-->  ResourceServer (ASP.NET Core)  -->  baza SQLite (zasoby.db)





&#x20;\*\*ResourceServer\*\* – serwer (back-end). Udostępnia REST API i zapisuje dane w bazie SQLite

&#x20; (Entity Framework Core).

&#x20;\*\*ResourceClient\*\* – klient (front-end). Aplikacja konsolowa z menu, która wysyła żądania HTTP do serwera.



Aplikacja jest rozproszona, bo serwer i klient to dwa osobne programy komunikujące się przez sieć.

Z jednego serwera może korzystać wielu klientów jednocześnie.



\## Funkcje



&#x20;wyświetlanie listy zasobów,

&#x20;dodawanie zasobu,

&#x20;wydawanie zasobu pracownikowi (tylko wolnego),

&#x20;zwrot zasobu,

&#x20;usuwanie zasobu (tylko niewydanego).



\## API



| Metoda | Adres | Opis |

|---|---|---|

| GET | `/zasoby` | Lista zasobów |

| POST | `/zasoby` | Dodanie zasobu, body: `{"nazwa":"Laptop"}` |

| PUT | `/zasoby/{id}/wydaj?pracownik=Jan` | Wydanie zasobu pracownikowi |

| PUT | `/zasoby/{id}/zwroc` | Zwrot zasobu |

| DELETE | `/zasoby/{id}` | Usunięcie zasobu |



\## Uruchomienie



Wymagany .NET SDK 8 lub nowszy.



Okno 1 – serwer:



cd ResourceServer

dotnet run





Okno 2 – klient:



cd ResourceClient

dotnet run





Baza danych `zasoby.db` tworzy się automatycznie przy pierwszym uruchomieniu serwera.



\## Praca z Git



&#x20;`main` – stabilna wersja projektu,

&#x20;`feature/server` – serwer i baza danych Danylo Tymoshenko,

&#x20;`feature/client` – klient konsolowy Zheltenko Arsenii,

&#x20;`docs/readme` – dokumentacja Arsenii Zheltenko.



Każda zmiana trafiała do `main` przez Pull Request po code review drugiej osoby.

Wersja końcowa jest oznaczona tagiem `v1.0.0`. Historia zmian: \[CHANGELOG.md](CHANGELOG.md).



\## Autorzy



\- Danylo Tymoshenko– serwer, baza danych

\- Arsenii Zheltenko – klient, dokumentacja

