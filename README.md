# OISISI---projekat

**Ivana Milinkovic RA 221/2023, Andjela Petrovic RA 207/2024**

Desktop aplikacija za upravu sajma knjiga

**Podela posla**

**Student 1 - Ivana Milinkovic**

- #posetilac, #kupovina, #izdavac
- #menu_bar, #status_bar
- #prikaz_posetilaca, #dodavanje_posetioca, #izmena_posetioca, #brisanje_posetioca
- #dodavanje_knjige, #izmena_knjige
- #prikaz_kupljenih_knjiga, #dodavanje_knjige_na_listu_zelja, #ponistavanje_kupovine
- #pretraga_posetilaca, #sortiranje_posetilaca
- #knjige_autora, #dodavanje_knjige_autoru, #uklanjanje_knjige_sa_autora
- #postavljanje_sefa_izdavaca, #autor_posetioci, #posetilac_uslov_knjiga



**Student 2 - Andjela Petrovic**

- #autor, #knjiga, #adresa
- #glavni_prozor, #toolbar
- #prikaz_autora, #dodavanje_autora, #izmena_autora, #brisanje_autora
- #prikaz_knjiga, #brisanje_knjige
- #prikaz_liste_zelja, #upis_kupovine, #uklanjanje_knjige_sa_liste_zelja
- #pretraga_autora, #pretraga_knjiga, #sortiranje_autora, #sortiranje_knjiga
- #dodavanje_autora_na_knjigu, #uklanjanje_autora_sa_knjige
- #posetilac_autori, #izdavac_knjige, #izdavac_autori


**Zajedno**
- #lokalizacija


**Pokretanje**

1. Otvoriti `SajamKnjiga/SajamKnjiga.sln` u Visual Studiju (.NET 9).
2. Kao startni projekat izabrati `SajamKnjiga.WpfClient` (grafička aplikacija) ili `SajamKnjiga.ConsoleClient` (konzolna aplikacija iz KT1).
3. Pokrenuti (F5). Podaci se učitavaju iz foldera `SajamKnjiga/Data` (JSON).


**Struktura projekta**

- `SajamKnjiga.Core` - modeli, DAO (JSON repozitorijumi), interfejsi, pomoćne klase
- `SajamKnjiga.ConsoleClient` - konzolna aplikacija (funkcionalnosti 8.1-8.4)
- `SajamKnjiga.WpfClient` - WPF aplikacija po MVC šablonu: `Controllers`, `Views`, `MainWindow`
- `Data` - JSON fajlovi sa podacima