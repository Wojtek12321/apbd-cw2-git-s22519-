WYPOZYCZALNIAAPP

Instrukcja uruchomienia

1. Skompilowanie projektu w Visual Studio
2. Uruchomienie projektu komendą dotnet run

Decyzje projektowe

1. Podział na klasy abstrakcyjne: Uzytkownik i Sprzet oraz klasy dziedziczące po klasach abstrakcyjnych: Student, Pracownik oraz Laptop, Klawiatura, Myszka. Układ ten jest czytelny oraz łatwo rozszerzalny o nowe typy użytkowników i sprzętu.
2. Zarządzanie dostępnoscią jest realizowane poprzez enum StatusDostepnosci dotyczący sprzętu oraz StatusWypozyczenia dotyczący wypożyczeń. Stosowane do kontroli aktywnych wypożyczeń i dostępności sprzętu.
3. Kary za zwrot sprzętu po terminie naliczane są w klasie Wypozyczenie, nieskomplikowana formuła umożliwia prostą zmianę zasad naliczania wysokości opłaty. Obecna formuła nakłada karę 15 złotych za każdy dzień opóźnienia.
4. Metoda Wypozycz w klasie SerwisSprzet sprawdza dostępność sprzętu przed akceptacją wypożyczenia, pilnuje także czy osoba wypożyczająca sprzęt nie przekroczyła swojego limitu wypożyczeń.
5. System generuje raport dotyczący liczby sprzętu,wypożyczeń ,zwrotów oraz sumę nałożonych kar.

Kohezja - utrzymana w Modelach, klasy mają swoje pojednyńcze role, np. Wypozyczenie zarządza tylko procesem dotyczącym wypożyczenia.
Coupling - utrzymany pomiędzy serwisem a klasami z Modeli, które nie posiadaja informacji o sposobie funkcjonowania serwisu.
odpowiedzialność klas - wszystkie klasy spełniają konkretne zadania,  np. Klasa Uzytkownik odpowiada za przechowanie danych użytkownika bez logiki wypożyczeń czy informacji o dostępności sprzętu. 

podział na warstwy modeli i serwisów służy oddzieleniu danych od logiki biznesowej,
Modele odpowiadają za reprezentację danych a Serwisy za zarządzanie systemem. 
Podział ten umożliwia prostą segregację klas i dalsze rozwijanie projektu.
Wybrałem taki podział ze względu na łatwośc jego implementacji i ogólny porządek tego gdzie jaka funkcjonalność się znajduje

