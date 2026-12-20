# 📚 Sajam knjiga

Desktop aplikacija za upravu sajma knjiga, namenjena referentu sajma za vođenje evidencije o posetiocima, autorima, knjigama, kupovinama i izdavačima.

Projekat iz predmeta **Osnove informacionih sistema i softverskog inženjerstva (OISISI)**, školska 2025/2026.

| | |
|---|---|
| **Studenti** | Ivana Milinković, RA 221/2023 · Anđela Petrović, RA 207/2024 |
| **Tehnologije** | C# · .NET 9 · WPF · MVC · JSON |
| **Razvojno okruženje** | Visual Studio 2022 |

---

## 🚀 Pokretanje

1. Klonirati repozitorijum:
   ```
   git clone https://github.com/ivanamilinkovic/OISISI---projekat.git
   ```
2. Otvoriti `SajamKnjiga/SajamKnjiga.sln` u Visual Studiju.
3. Kao startni projekat izabrati:
   - `SajamKnjiga.WpfClient` – grafička aplikacija
   - `SajamKnjiga.ConsoleClient` – konzolna aplikacija
4. Pokrenuti sa **F5**. Podaci se automatski učitavaju iz foldera `SajamKnjiga/Data`.

---

## 🗂️ Struktura projekta

```
SajamKnjiga/
├── SajamKnjiga.Core/            # zajednički deo
│   ├── Models/                  # Posetilac, Autor, Knjiga, Kupovina, Izdavac, Adresa
│   ├── DAO/                     # JSON repozitorijumi (učitavanje i čuvanje)
│   ├── Interfaces/              # IEntity, IRepository<T>
│   └── Utils/                   # putanje do podataka
├── SajamKnjiga.ConsoleClient/   # konzolna aplikacija (KT1)
├── SajamKnjiga.WpfClient/       # grafička aplikacija (KT2)
│   ├── Controllers/             # kontroleri (MVC)
│   ├── Views/                   # dijalozi za dodavanje i izmenu
│   └── MainWindow.xaml          # glavni prozor
└── Data/                        # podaci u JSON formatu
```

---

## ✅ Stanje projekta

| Kontrolna tačka | Funkcionalnosti | Stanje |
|---|---|---|
| **KT1** | Model podataka, serijalizacija, 8.1–8.4 (konzola) | ✅ Završeno |
| **KT2** | 8.5–8.11: glavni prozor, meni, toolbar, statusna traka, prikaz, dodavanje i izmena | ✅ Završeno |
| **Finalni projekat** | 8.12–8.32 | 🔄 U izradi |

---

## 👥 Podela posla

### Student 1 – Ivana Milinković

- `#posetilac` `#kupovina` `#izdavac`
- `#menu_bar` `#status_bar`
- `#prikaz_posetilaca` `#dodavanje_posetioca` `#izmena_posetioca` `#brisanje_posetioca`
- `#dodavanje_knjige` `#izmena_knjige`
- `#prikaz_kupljenih_knjiga` `#dodavanje_knjige_na_listu_zelja` `#ponistavanje_kupovine`
- `#pretraga_posetilaca` `#sortiranje_posetilaca`
- `#knjige_autora` `#dodavanje_knjige_autoru` `#uklanjanje_knjige_sa_autora`
- `#postavljanje_sefa_izdavaca` `#autor_posetioci` `#posetilac_uslov_knjiga`

### Student 2 – Anđela Petrović

- `#autor` `#knjiga` `#adresa`
- `#glavni_prozor` `#toolbar`
- `#prikaz_autora` `#dodavanje_autora` `#izmena_autora` `#brisanje_autora`
- `#prikaz_knjiga` `#brisanje_knjige`
- `#prikaz_liste_zelja` `#upis_kupovine` `#uklanjanje_knjige_sa_liste_zelja`
- `#pretraga_autora` `#pretraga_knjiga` `#sortiranje_autora` `#sortiranje_knjiga`
- `#dodavanje_autora_na_knjigu` `#uklanjanje_autora_sa_knjige`
- `#posetilac_autori` `#izdavac_knjige` `#izdavac_autori`

### Zajedno

- `#lokalizacija`