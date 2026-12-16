# FishRank – Sistem za rangiranje učesnika ribolovačkih takmičenja

Desktop aplikacija razvijena u okviru predmeta **Informatički seminar C** na Prirodno-matematičkom fakultetu u Novom Sadu.  
Aplikacija je namenjena organizatorima ribolovačkih takmičenja za vođenje evidencije o pojedinačnom takmičenju, učesnicima i ostvarenom ulovu, uz automatski obračun poena i formiranje rang-liste.

## Autor
- **Miki Borota** (PMF Novi Sad)

## Korišćene tehnologije
- **C#** i **.NET 10.0** – razvoj poslovne logike aplikacije
- **WPF (Windows Presentation Foundation)** i **XAML** – izrada grafičkog korisničkog interfejsa
- **CommunityToolkit.Mvvm** (`ObservableObject`, `RelayCommand`) i **`ObservableCollection`** – realizacija MVVM arhitekture i automatsko osvežavanje prikaza podataka
- **Entity Framework Core** i **SQLite** – lokalno skladištenje podataka o takmičenju, takmičarima i rezultatima (`fishrank.db`)
- **LINQ** – pretraga, filtriranje i sortiranje takmičara

## Osnovne funkcionalnosti
1. **Upravljanje takmičenjem:** Kreiranje novog takmičenja i unos/izmena osnovnih podataka (naziv, datum, lokacija i disciplina).
2. **Evidencija takmičara:** Dodavanje novih takmičara, izmena postojećih podataka i brisanje takmičara uz potvrdu.
3. **Pretraga u realnom vremenu:** Filtriranje takmičara prema imenu i prezimenu pomoću LINQ upita, uz očuvanje stvarnog plasmana na rang-listi.
4. **Upravljanje rezultatima ulova:** Unos, izmena i brisanje ukupne težine ulova izražene u gramima.
5. **Automatsko bodovanje i rangiranje:** Obračun poena po pravilu **1 gram = 1 poen** i automatsko opadajuće sortiranje rang-liste pri svakoj promeni.
6. **Vizuelno isticanje pobednika:** Posebno označavanje prva tri mesta na rang-listi (zlatna, srebrna i bronzana boja).

## Struktura projekta (MVVM arhitektura)
- `Models/`
  - `Takmicenje.cs` – entitet takmičenja (naziv, datum, lokacija, disciplina i kolekcija učesnika).
  - `Takmicar.cs` – entitet takmičara (ime, prezime, težina ulova u gramima, izvedeni poeni i trenutni plasman).
- `Data/`
  - `AppDbContext.cs` – konfiguracija Entity Framework Core konteksta i povezivanje sa SQLite bazom (`fishrank.db`).
  - `AppDbContextFactory.cs` – pomoćna fabrika konteksta za design-time alate.
- `ViewModels/`
  - `MainViewModel.cs` – kompletna poslovna logika, CRUD operacije nad bazom, LINQ pretraga i računanje plasmana.
- `MainWindow.xaml` – glavni prozor aplikacije sa formama za unos i tabelom (`DataGrid`) za prikaz rang-liste.
- `App.xaml.cs` – inicijalizacija aplikacije i automatsko kreiranje SQLite baze podataka pri prvom pokretanju (`EnsureCreated()`).

## Pokretanje aplikacije
1. Klonirati repozitorijum:
   ```bash
   git clone https://github.com/borotaam/FishRank.git