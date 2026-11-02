# Digitalt Lektionsbibliotek – Söndagsskola

## Projektbeskrivning

Digitalt Lektionsbibliotek är en webbapplikation för att samla, organisera och hantera undervisningsmaterial för söndagsskolan.

Syftet med projektet är att göra det enklare för administratörer och lärare att spara, hitta och använda undervisningsmaterial på ett strukturerat sätt.

Applikationen är utvecklad med ASP.NET Core MVC, C#, Entity Framework Core och SQL Server.

## Funktioner

Applikationen innehåller följande funktioner:

- Inloggning och utloggning med ASP.NET Core Identity.
- Rollbaserad behörighet för administratörer och lärare.
- Administratörer kan skapa lärarkonton.
- Administratörer och lärare kan registrera lektioner.
- Uppladdning och nedladdning av PDF-, PPT- och PPTX-filer.
- Maximal filstorlek på 100 MB.
- Lagring av lektionsinformation och filinnehåll i SQL Server.
- Lektionsbibliotek med sökning efter titel.
- Filtrering efter åldersgrupp.
- Möjlighet att kombinera sökning och filtrering.
- Detaljsida för varje lektion.
- Behörighetsstyrd borttagning av lektioner.

## Tekniker

Projektet använder följande tekniker:

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core 10.0.2
- SQL Server
- ASP.NET Core Identity
- xUnit
- Git och GitHub
- Visual Studio Code

## Projektstruktur

Projektets viktigaste mappar och filer:

| Mapp eller fil | Beskrivning |
|---|---|
| `Controllers/` | Hantering av webbapplikationens funktioner |
| `Data/` | Databaskontext och datahantering |
| `Migrations/` | Entity Framework Core-migreringar |
| `Models/` | Modeller och ViewModels |
| `Services/` | Tjänster och filvalidering |
| `Views/` | Webbapplikationens vyer |
| `wwwroot/` | CSS, JavaScript och statiska filer |
| `Properties/` | Bland annat lokala startinställningar |
| `Sondagsskola.Tests/` | Automatiserade tester |
| `Program.cs` | Applikationens konfiguration och start |
| `Sondagsskola.csproj` | Projektfil |

## Krav för att köra projektet

Installera följande program innan du börjar:

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. [Visual Studio Code](https://code.visualstudio.com/)
3. [SQL Server Database Engine](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
4. [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/install/install)

**Viktigt:** SQL Server Database Engine behövs för att köra databasen. SSMS används för att hantera och administrera databasen och ersätter inte själva databasmotorn.

## Installation och konfiguration

Följ stegen nedan för att hämta och starta projektet på en ny dator.

### 1. Hämta projektet från GitHub

Öppna en terminal och kör:

```bash
git clone https://github.com/Larsa12345/lektionsbibliotek-Sondagsskola.git
```

Öppna den klonade projektmappen i Visual Studio Code.

**Viktigt:** Kommandona i följande steg ska köras från projektets huvudmapp, där filen `Sondagsskola.csproj` finns.

### 2. Konfigurera SQL Server

Starta SQL Server Database Engine och kontrollera att SQL Server-instansen fungerar.

Öppna SQL Server Management Studio och anslut till din lokala SQL Server-instans.

Projektet använder följande databasnamn:

`SondagsskolaDb`

Databasen skapas eller uppdateras med Entity Framework Core i ett senare steg.

### 3. Konfigurera databasanslutningen med User Secrets

Projektet använder anslutningsnamnet `DefaultConnection`.

Ange din egen SQL Server-instans med följande kommando:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=DIN_SQL_SERVER;Database=SondagsskolaDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

Ersätt `DIN_SQL_SERVER` med namnet på din SQL Server-instans.

Exempel på möjliga servernamn:

- `localhost`
- `.\SQLEXPRESS`
- Namnet på din egen SQL Server-instans.

Använd den anslutningsmetod som passar din SQL Server-installation. Om du använder Windows-autentisering behöver den aktuella Windows-användaren ha rätt behörighet till databasen.

User Secrets används för lokal utveckling så att anslutningsuppgifter inte behöver sparas direkt i projektets källkod.

### 4. Konfigurera administratörskontot

Projektet skapar automatiskt rollerna `Administratör` och `Lärare` samt ett administratörskonto när applikationen startas i utvecklingsmiljön (`Development`).

Administratörens uppgifter hämtas från User Secrets.

Ange en egen e-postadress:

```bash
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
```

Ange ett eget lösenord:

```bash
dotnet user-secrets set "SeedAdmin:Password" "DIN_EGEN_LÖSENORD"
```

Lösenordet måste uppfylla följande krav:

- Minst 8 tecken.
- Minst en siffra.
- Minst en stor bokstav.
- Minst en liten bokstav.

**Observera:**

- Använd en egen e-postadress och ett eget lösenord.
- Lägg inte in riktiga lösenord i GitHub eller i projektets källkod.
- Administratörskontot skapas automatiskt om det inte redan finns.
- Om kontot redan finns ändras inte lösenordet automatiskt.
- Automatisk skapande av roller och administratörskonto sker endast i utvecklingsmiljön.

### 5. Installera Entity Framework Core CLI

Projektet använder Entity Framework Core 10.0.2.

Om verktyget `dotnet-ef` inte redan är installerat kan du installera det med:

```bash
dotnet tool install --global dotnet-ef --version 10.0.2
```

Om verktyget redan är installerat med en annan version kan du uppdatera det:

```bash
dotnet tool update --global dotnet-ef --version 10.0.2
```

### 6. Återställ paket och bygg projektet

Kör följande kommandon:

```bash
dotnet restore
dotnet build
```

Det första kommandot återställer projektets NuGet-paket. Det andra bygger applikationen och kontrollerar att projektet kompileras.

### 7. Skapa eller uppdatera databasen

Kör:

```bash
dotnet ef database update
```

Entity Framework Core använder migreringarna i mappen `Migrations` för att skapa eller uppdatera databasschemat i SQL Server.

Kontrollera att databasen `SondagsskolaDb` har skapats i SQL Server.

### 8. Starta webbapplikationen

Starta applikationen med HTTPS-profilen:

```bash
dotnet run --launch-profile https
```

Projektets HTTPS-profil använder följande lokala adress:

https://localhost:7102

Öppna adressen i en webbläsare.

Vid den första starten i utvecklingsmiljön skapas rollerna och administratörskontot automatiskt, förutsatt att databasen och User Secrets är korrekt konfigurerade.

Om webbläsaren visar en varning om HTTPS-certifikatet kan du behöva lita på det lokala utvecklingscertifikatet:

```bash
dotnet dev-certs https --trust
```

## Inloggning och användarhantering

### Administratör

Logga in med den e-postadress och det lösenord som konfigurerades i User Secrets.

Administratören kan bland annat:

- Hantera lärarkonton.
- Skapa nya lärarkonton.
- Registrera lektioner.
- Hantera lektioner.

### Lärare

Lärarkonton skapas av administratören.

När administratören har skapat ett lärarkonto kan läraren logga in med de uppgifter som administratören har angett.

Lärare kan registrera lektioner och hantera sina egna lektioner enligt applikationens behörighetsregler.

Offentlig användarregistrering är avstängd.

## Köra automatiserade tester

Projektet innehåller automatiserade tester med xUnit.

För att köra testerna använder du följande kommando från projektets huvudmapp:

```bash
dotnet test .\Sondagsskola.Tests\Sondagsskola.Tests.csproj
```

Testerna kontrollerar bland annat filvalidering.

## Säkerhet

Applikationen använder ASP.NET Core Identity för autentisering och rollbaserad behörighet.

Följande säkerhetsfunktioner har implementerats:

- Rollbaserad åtkomst för administratörer och lärare.
- Administratörer har särskild behörighet att hantera lärarkonton.
- Lärare kan endast ta bort sina egna lektioner.
- Administratörer kan ta bort alla lektioner.
- Uppladdade filer kontrolleras med avseende på filtyp och filstorlek.
- Formulär som ändrar data skyddas med anti-forgery-validering.
- Lokala anslutningsuppgifter hanteras med User Secrets.
- Applikationen använder HTTPS vid lokal utveckling.

## Användning av AI

AI-verktyg har använts som stöd under projektarbetet.

ChatGPT användes bland annat för:

- Projektplanering och tidsplanering.
- Dokumentation och projektdagbok.
- Problemlösning och teknisk förståelse.
- Granskning av tekniska förslag.

Den lokala AI-assistenten Ornith användes som stöd vid programmering, kodförståelse och förslag på implementationer.

AI-genererade förslag granskades innan de användes i projektet.

## Framtida utveckling

Möjliga förbättringar och vidareutveckling av applikationen:

- Förbättra funktionen för återställning av lösenord.
- Publicera applikationen på en molnplattform så att flera användare kan komma åt systemet från olika platser.
- Flytta databasen till en molnbaserad databaslösning.
- Utveckla fler sök- och filtreringsmöjligheter.
- Förbättra tillgängligheten och användarupplevelsen.
- Utöka de automatiserade testerna.

