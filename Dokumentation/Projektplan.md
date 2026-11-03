# Projektplan – Digitalt Lektionsbibliotek för Söndagsskola

## 1. Projektbeskrivning och mål

Projektet går ut på att utveckla ett digitalt lektionsbibliotek för söndagsskolan. Syftet är att göra det enklare för lärare att registrera, organisera, söka efter och ladda ner lektionsmaterial.

Lösningen utvecklas som en webbapplikation med ASP.NET Core MVC, C# och SQL Server. Användarna ska logga in för att komma åt lektionsmaterialet. Applikationen ska ha två användarroller: `Administratör` och `Lärare`.

Projektets huvudsakliga mål är att skapa en fungerande, säker och användarvänlig webbapplikation där:

- Administratörer kan hantera användare och lektioner.
- Lärare kan registrera lektioner och hantera sina egna lektioner.
- Användare kan söka efter lektioner och filtrera dem efter åldersgrupp.
- Lektionsmaterial kan laddas upp och laddas ner i PDF-, PPT- och PPTX-format.
- Filinnehållet lagras i SQL Server tillsammans med lektionsinformationen.

## 2. Projektets omfattning

### 2.1 Funktioner som ingår

Projektet omfattar följande funktioner:

- Inloggning och utloggning med ASP.NET Core Identity.
- Användarrollerna `Administratör` och `Lärare`.
- Administratören kan skapa lärarkonton.
- Registrering av lektioner med titel, beskrivning och åldersgrupp.
- Uppladdning av PDF-, PPT- och PPTX-filer.
- Filvalidering av filformat, filnamn och filstorlek.
- Maximal filstorlek på 100 MB.
- Lagring av filinnehåll i SQL Server via egenskapen `FileContent`.
- Visning av registrerade lektioner i ett lektionsbibliotek.
- Sökning efter lektionstitel.
- Filtrering efter åldersgrupp.
- Möjlighet att kombinera sökning och filtrering.
- Visning av antalet matchande lektioner och meddelande när inga resultat hittas.
- En separat detaljsida för varje lektion.
- Nedladdning av uppladdade filer.
- Radering av lektioner enligt användarens behörighet.
- Responsiv design för olika skärmstorlekar.
- Automatiserade tester och projektdokumentation.

### 2.2 Funktioner som inte ingår

Följande funktioner ingår inte i projektets nuvarande omfattning:

- Publicering av webbapplikationen på internet eller i en molntjänst.
- Flytt av databasen till en molnbaserad databastjänst.
- Integration med externa tjänster.
- Redigering av redan registrerade lektioner.
- Förhandsvisning av PDF- och PowerPoint-filer direkt i webbapplikationen.

Dessa funktioner kan övervägas som framtida vidareutveckling.

## 3. Teknik och verktyg

Följande tekniker och verktyg används i projektet:

| Teknik eller verktyg | Användningsområde |
|---|---|
| C# | Programmeringsspråk |
| .NET 10 | Utvecklingsplattform |
| ASP.NET Core MVC | Struktur och utveckling av webbapplikationen |
| Entity Framework Core | Kommunikation mellan applikationen och databasen |
| SQL Server | Lagring av användare, lektioner och filinnehåll |
| ASP.NET Core Identity | Inloggning och användarhantering |
| xUnit | Automatiserade tester |
| Git och GitHub | Versionshantering och samarbete |
| Visual Studio Code | Utvecklingsmiljö |

## 4. Organisation och ansvar

Projektarbetet genomförs stegvis med utgångspunkt i projektplanen och Gantt-schemat.

Arbetet omfattar:

- Planering av projektets mål och funktioner.
- Utveckling av webbapplikationens funktioner.
- Testning och felsökning.
- Förbättring av design och användarvänlighet.
- Dokumentation av arbetet och projektets resultat.
- Förberedelse inför den muntliga redovisningen.

Git används för att spara ändringar och följa utvecklingshistoriken. Arbetet organiseras med Git-grenar och ändringar förs samman till huvudgrenen när de är granskade.

## 5. Tidsplan och prioritering

Projektet planeras att genomföras under fyra veckor.

| Period | Huvudsakligt arbete |
|---|---|
| Vecka 1, dag 1–4 | Planering, projektuppsättning, databas och grundläggande modeller |
| Vecka 2, dag 5–9 | Inloggning, roller, filvalidering, uppladdning, nedladdning och lektionsbibliotek |
| Vecka 3, dag 10–13 | Design, responsiv layout, behörigheter, säkerhet och kvalitetssäkring |
| Vecka 4, dag 14–16 | Projektrapport, dokumentation och förberedelse inför muntlig redovisning |

### Prioritering

**Prioritet 1 – Grundläggande funktioner**

- Inloggning och behörigheter.
- Registrering av lektioner.
- Säker filuppladdning och filnedladdning.
- Lagring i databasen.
- Sökning och filtrering.
- Radering enligt användarens behörighet.

**Prioritet 2 – Kvalitet och användarvänlighet**

- Responsiv design.
- Tydliga felmeddelanden.
- Förbättrad navigering och sidlayout.
- Testning och felsökning.

**Prioritet 3 – Dokumentation och leverans**

- Projektdagbok.
- Projektplan och Gantt-schema.
- Projektrapport och README.
- Förberedelse inför muntlig redovisning.

## 6. Riskanalys

Följande risker har identifierats under projektplaneringen:

| Risk | Möjlig konsekvens | Förebyggande åtgärd |
|---|---|---|
| Problem med databasanslutningen | Applikationen kan inte spara eller hämta information | Kontrollera anslutningsinställningar och databasens tillgänglighet |
| Felaktiga eller skadliga filer | Osäker eller misslyckad filuppladdning | Validera filformat, filnamn och filstorlek på servern |
| Felaktiga användarbehörigheter | Obehöriga användare kan komma åt funktioner | Använd Identity och kontrollera roller och ägarskap |
| Tekniska problem under utvecklingen | Förseningar i tidsplanen | Prioritera grundläggande funktioner och dokumentera problem |
| Förlust av kodändringar | Förlorat utvecklingsarbete | Använd Git och GitHub regelbundet |
| Otillräcklig testning | Fel kan finnas kvar vid leverans | Genomför automatiserade och manuella tester |

## 7. Testning och kvalitetssäkring

Testning genomförs löpande under utvecklingen för att kontrollera att applikationens funktioner fungerar som avsett.

### 7.1 Automatiserade tester

Ett testprojekt med xUnit har skapats för att testa filvalideringen.

Följande resultat har dokumenterats:

- 10 automatiserade tester genomförda.
- 10 tester godkända.
- 0 tester misslyckade.

Projektet har även byggts med `dotnet build` utan rapporterade byggfel vid den slutliga kontrollen.

### 7.2 Genomförda manuella tester

Följande manuella kontroller har dokumenterats under utvecklingen:

- Inloggning med administratörskonto.
- Skapande av lärarkonto och inloggning med det nya kontot.
- Kontroll av att länken för användarhantering endast visas för administratören.
- Kontroll av att lärare nekas åtkomst till användarhanteringen.
- Registrering av lektioner.
- Uppladdning av PDF-filer och kontroll av att information och filinnehåll sparas i databasen.
- Nedladdning och öppning av PDF- och PPTX-filer.
- Test av uppladdning av PPT- och PPTX-filer.
- Test av otillåtna filtyper, tomma filer och stora filer.
- Sökning och filtrering i lektionsbiblioteket.
- Visning av lektionsdetaljer.
- Kontroll av att en lektion med ett obefintligt ID ger `404 Not Found`.

### 7.3 Återstående kontroller

Följande kontroller ska bekräftas eller kompletteras innan slutleveransen:

- Testa nedladdning och öppning av PPT-filer.
- Kontrollera att en lärare inte kan radera en annan lärares lektion genom att anropa raderingsåtgärden direkt.
- Slutföra granskningen av Git-historiken för att säkerställa att inga lösenord, anslutningsuppgifter eller andra hemligheter har inkluderats.
- Kontrollera att obligatoriska fält och åldersgrupper valideras korrekt.
- Dokumentera eventuella ytterligare manuella tester.

### 7.4 Definition av färdigt arbete

En funktion betraktas som färdig när:

- Funktionen är implementerad och kan användas.
- Indata valideras och fel hanteras på ett tydligt sätt.
- Åtkomsten är begränsad enligt användarens behörighet.
- Relevanta tester har genomförts och resultaten dokumenterats.
- Funktionen fungerar tillsammans med övriga delar av applikationen.

## 8. Säkerhet och behörigheter

Säkerhet är en viktig del av projektet.

Följande lösningar används:

- ASP.NET Core Identity hanterar autentisering och användarkonton.
- Applikationen använder rollerna `Administratör` och `Lärare`.
- Endast administratörer får komma åt användarhanteringen och skapa lärarkonton.
- Både administratörer och lärare kan arbeta med lektionsmaterial enligt sina behörigheter.
- Administratörer får radera alla lektioner.
- Lärare får endast radera lektioner som de själva har skapat.
- Raderingsåtgärden använder POST och `[ValidateAntiForgeryToken]`.
- Filvalidering sker på servern. Kontroller i webbläsaren används endast som ett komplement.
- Känsliga inloggningsuppgifter för utvecklingsmiljön hanteras med User Secrets.
- HTTPS används i den lokala utvecklingskonfigurationen.

## 9. Förväntat resultat och slutleverans

Projektets förväntade resultat är en fungerande webbapplikation där söndagsskolans lärare kan hantera och hitta lektionsmaterial på ett enkelt och strukturerat sätt.

Vid projektets slut ska följande levereras:

- En fungerande ASP.NET Core MVC-applikation.
- Databas med användarhantering och lektionsinformation.
- Funktioner för inloggning, roller och behörigheter.
- Funktioner för registrering, sökning, filtrering, visning, uppladdning, nedladdning och radering av lektioner.
- Automatiserade tester och dokumenterade testresultat.
- Projektdagbok.
- Projektplan.
- Gantt-schema.
- Projektrapport.
- README med information om installation och användning.
- Muntlig redovisning med demonstration av applikationens viktigaste funktioner.

Projektet ska avslutas med en genomgång av dokumentationen, testresultaten och applikationens funktioner.