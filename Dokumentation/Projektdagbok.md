# Projektdagbok – Söndagsskola: Digitalt Lektionsbibliotek

## Vecka 1 – Dag 1–4: Planering och grundläggande projektuppsättning

## Dag 1: Planering och grundläggande projektuppsättning

### Planerat arbete

- Formulera projektets syfte och mål.
- Identifiera de viktigaste funktionerna och projektets inledande avgränsningar.
- Skapa en preliminär tidsplan.
- Påbörja projektutvecklingen.
- Förbereda databasen och konfigurera anslutningen till SQL Server.

### Genomfört arbete

- Kontrollerade utvecklingsmiljön med .NET 10 och Git.
- Skapade och testade ett ASP.NET Core MVC-projekt.
- Installerade Entity Framework Core-paket för SQL Server.
- Skapade modellen `Lesson` för att representera lektionsmaterial och dess metadata.
- Skapade `ApplicationDbContext` och registrerade databaskontexten i projektet.
- Konfigurerade anslutningen till SQL Server med Windows-autentisering.
- Skapade databasmigrationen `InitialCreate` och tillämpade den.
- Skapade databasen `SondagsskolaDb` och tabellen `Lessons`.
- Sparade ändringarna i Git med commit `cc84427` (`Add lesson model and initial database`).
- Kontrollerade att Git-arbetskatalogen var ren efter committen.

### Problem eller frågor

- Databasen saknades när den första anslutningen testades.
- Problemet löstes genom att kontrollera anslutningsinställningarna och skapa databasen med Entity Framework Core.

### Beslut och ändringar

- Projektet utvecklas med .NET 10 och ASP.NET Core MVC.
- SQL Server används tillsammans med Entity Framework Core.
- Lektionsmaterialet ska stödja PDF-, PPT- och PPTX-filer.
- Git används för versionshantering.
- Filinnehållet lagras i den slutliga lösningen i SQL Server via egenskapen `FileContent`. Den tidigare planeringen om lagring utanför `wwwroot` ersattes av den implementerade lösningen.

### Nästa steg

- Granska valideringen i modellen `Lesson`.
- Säkerställa att åldersgrupperna begränsas till de fyra bestämda alternativen.
- Planera säker filuppladdning och fastställa en maximal filstorlek.
- Planera webbplatsens sidor, inklusive startsidan, lektionsbiblioteket och sidorna för att skapa och visa lektioner.

---

## Dag 2: Validering och planering av gränssnittet

### Planerat arbete

- Granska valideringen i modellen `Lesson`.
- Säkerställa att åldersgrupperna begränsas till de fyra bestämda alternativen.
- Planera webbplatsens struktur och gränssnitt.

### Genomfört arbete

- Granskade modellen `Lesson` och dess valideringsregler.
- Lade till validering som begränsar åldersgruppen till `3-5`, `6-9`, `10-12` eller `13-17`.
- Byggde projektet och kontrollerade att det kompilerade utan fel.
- Startade webbapplikationen och kontrollerade att den fungerade i webbläsaren.
- Dokumenterade beslutet att använda separata sidor för startsidan, lektionsbiblioteket och lektionsdetaljerna.

### Problem eller frågor

- Valideringen behövde säkerställa att endast de fyra godkända åldersgrupperna kunde användas.

### Beslut och ändringar

- Åldersgrupperna ska begränsas till `3-5`, `6-9`, `10-12` och `13-17`.
- Webbplatsen ska ha separata sidor för startsidan, lektionsbiblioteket och lektionsdetaljerna.

### Nästa steg

- Granska obligatoriska fält och metadata för lektionsregistrering.
- Förbereda säker filuppladdning med stöd för PDF-, PPT- och PPTX-filer.
- Fortsätta planeringen av gränssnittet och användarflödena.

---

## Dag 3: Vidareutveckling av projektidén

### Planerat arbete

- Planera hur formuläret för lektionsregistrering ska fungera.
- Identifiera ytterligare funktioner för användbarhet och säkerhet.
- Fortsätta planeringen av webbplatsens struktur och funktioner.

### Genomfört arbete

- Fortsatte planeringen av applikationens funktioner och sidstruktur.
- Identifierade behovet av ett inloggningssystem för att skydda lektionsmaterialet.
- Beslutade att använda ASP.NET Core Identity för inloggning och hantering av användarkonton.
- Bestämde att endast administratören ska kunna skapa nya användarkonton.
- Bestämde att både administratörer och lärare ska kunna registrera lektioner, ladda upp filer, söka efter material och ladda ner filer.
- Planerade att lektionsbiblioteket, lektionsdetaljerna och filnedladdningen endast ska vara tillgängliga för inloggade användare.
- Planerade en startsida med välkomstinformation, en bild, information om antalet registrerade lektioner och en länk till lektionsbiblioteket.
- Planerade lektionsbiblioteket med sökning, filtrering efter åldersgrupp, en lista över lektioner och en funktion för att registrera nya lektioner.
- Planerade separata sidor för inloggning, lektionsregistrering och lektionsdetaljer.

### Problem eller frågor

- Det behövde säkerställas att lektionsmaterialet inte kunde nås av obehöriga användare.
- Behörigheterna för administratörer och lärare behövde definieras tydligt.

### Beslut och ändringar

- Inloggning och behörighetskontroll ska ingå i projektet.
- Applikationen ska använda rollerna `Administratör` och `Lärare`.
- Endast administratörer ska kunna skapa nya användarkonton.
- Både administratörer och lärare ska kunna arbeta med lektionsmaterial enligt sina behörigheter.
- Skyddade sidor och filnedladdning ska kräva inloggning.

### Nästa steg

- Fastställa fälten och metadata som ska ingå i formuläret för lektionsregistrering.
- Planera filvalidering för PDF-, PPT- och PPTX-filer.
- Förbereda implementeringen av inloggning och behörigheter.

---

## Dag 4: Förberedelse inför implementering av kärnfunktioner

### Planerat arbete

- Planera fälten och metadata för lektionsregistrering.
- Bestämma regler för filuppladdning och filvalidering.
- Förbereda implementeringen av inloggning och behörigheter.

### Genomfört arbete

- Gick igenom fälten i modellen `Lesson` och identifierade vilka uppgifter läraren ska ange och vilka uppgifter systemet ska hantera automatiskt.
- Bestämde att PDF-, PPT- och PPTX-filer ska tillåtas med en maximal filstorlek på 100 MB.
- Bestämde att filer med ogiltigt format eller för stor filstorlek ska avvisas med tydliga felmeddelanden.
- Bestämde att en ogiltig uppladdning inte ska leda till att en ofullständig lektionspost sparas.
- Planerade att använda ASP.NET Core Identity för inloggning och hantering av användarkonton.
- Bestämde att endast administratören ska kunna skapa användarkonton, medan både administratörer och lärare ska kunna registrera lektioner, ladda upp filer, söka efter material och ladda ner filer.
- Bestämde att lektionsbiblioteket, lektionsdetaljerna och filnedladdningen ska skyddas mot obehörig åtkomst.
- Tog fram en femdagarsplan för vecka 2 med prioriterade arbetsmoment, förväntade resultat och kontrollpunkter för varje arbetsdag.

### Problem eller frågor

- Filvalideringen behövde hantera både filformat och maximal filstorlek.
- Behörigheterna behövde vara tydligt definierade innan kärnfunktionerna implementerades.

### Beslut och ändringar

- Den maximala filstorleken ändrades från den tidigare planerade gränsen på 50 MB till 100 MB.
- PDF-, PPT- och PPTX-filer ska tillåtas.
- Inloggning och behörighetskontroll ska ingå i projektets obligatoriska funktioner.
- Endast administratören ska kunna skapa nya användarkonton.
- Filinnehållet ska lagras i SQL Server via `FileContent`.

### Nästa steg

- Påbörja implementeringen av kärnfunktionerna enligt projektplanen.
- Prioritera inloggning, behörigheter och lektionsregistrering.
- Förbereda filvalidering och lagring av uppladdade filer i databasen.

---

# Vecka 2 – Dag 5–9: Kärnfunktioner, filhantering och användaradministration

## Dag 5: Implementering av inloggning och användarroller

### Planerat arbete

- Konfigurera autentisering med ASP.NET Core Identity.
- Skapa roller för administratörer och lärare.
- Konfigurera databasen för användarkonton och roller.
- Kontrollera att inloggningen fungerar och att projektet kompilerar utan fel.

### Genomfört arbete

- Installerade och konfigurerade ASP.NET Core Identity i ASP.NET Core MVC-projektet.
- Ändrade `ApplicationDbContext` så att den ärver från `IdentityDbContext` och hanterar Identity-data tillsammans med lektionsmodellen.
- Konfigurerade Identity med lösenordskrav och inställningar för inloggning.
- Skapade rollerna `Administratör` och `Lärare`.
- Implementerade `IdentitySeeder` för att skapa rollerna och ett administratörskonto i den lokala utvecklingsmiljön.
- Konfigurerade lagring av administratörskontots inloggningsuppgifter med User Secrets i stället för direkt i källkoden.
- Skapade och tillämpade migrationen `AddIdentity` för att lägga till Identity-tabellerna i SQL Server.
- Kontrollerade i databasen att administratörskontot och rollen `Administratör` hade skapats.
- Konfigurerade inloggningssidan och kontrollerade att det gick att logga in.
- Stängde av den offentliga registreringsvägen för nya användarkonton.
- Korrigerade ordningen på autentiserings- och behörighetskontrollerna i `Program.cs`.
- Byggde projektet och kontrollerade att det kompilerade utan fel.
- Skapade Git-branchen `feature/file-upload` för det fortsatta utvecklingsarbetet.

### Problem eller frågor

- Identity behövde konfigureras för att hantera både användare och roller.
- Inloggningssidan visade inledningsvis ett problem med layoutens delvy för inloggningslänkar.
- Ordningen på autentiserings- och behörighetskontrollerna behövde korrigeras.

### Beslut och ändringar

- ASP.NET Core Identity används för inloggning och användarhantering.
- Applikationen ska använda rollerna `Administratör` och `Lärare`.
- Administratörskontot skapas automatiskt i utvecklingsmiljön.
- Känsliga inloggningsuppgifter lagras med User Secrets och inte direkt i Git.
- Offentlig registrering av nya användarkonton ska inte vara tillgänglig.
- Filuppladdningen utvecklas på en separat Git-branch.

### Nästa steg

- Implementera formuläret för lektionsregistrering.
- Förbereda säker filuppladdning för PDF-, PPT- och PPTX-filer med en maximal storlek på 100 MB.
- Lagra filinnehållet i SQL Server via egenskapen `FileContent`.
- Fortsätta arbetet med behörighetskontroll för lektionsbiblioteket och filnedladdningen.

---

## Dag 6: Filvalidering och förberedelser för filuppladdning

### Planerat arbete

- Implementera validering av tillåtna filtyper.
- Begränsa filstorleken till högst 100 MB.
- Skriva enhetstester för filvalideringen.
- Förbereda integrationen mellan filvalideringen och uppladdningsfunktionen.

### Genomfört arbete

- Granskade och färdigställde `LessonFileValidator` för validering av PDF-, PPT- och PPTX-filer.
- Implementerade kontroller av filnamn, filändelse, tomma filer och maximal filstorlek.
- Lade till grundläggande signaturkontroller för PDF- och PPT-filer.
- Lade till en grundläggande strukturkontroll för PPTX-filer.
- Skapade ett testprojekt med xUnit.
- Skrev 10 enhetstester för filvalideringen.
- Genomförde tester som resulterade i 10 godkända tester och inga rapporterade fel.
- Sparade filvalideringen och testerna i Git.
- Registrerade `LessonFileValidator` som en tjänst i `Program.cs`.
- Skapade ett första utkast till `LessonsController` för att förbereda uppladdning och lagring av lektionsfiler i SQL Server.
- Byggde projektet och kontrollerade att det kompilerade utan fel.

### Problem eller frågor

- Modellen `Lesson` innehåller obligatoriska egenskaper som fylls i av servern efter filvalideringen. Detta behövde hanteras så att modellvalideringen inte avvisar en giltig uppladdning.
- Filstorleken behövde kontrolleras innan filinnehållet kopieras till minnet.
- Hela uppladdningsflödet hade ännu inte testats.

### Beslut och ändringar

- PDF-, PPT- och PPTX-filer ska tillåtas.
- Den maximala filstorleken är 100 MB.
- Filinnehållet ska lagras i SQL Server via egenskapen `FileContent`.
- Filvalidering och enhetstester implementeras innan uppladdningsgränssnittet färdigställs.

### Nästa steg

- Granska och korrigera `LessonsController`.
- Säkerställa att modellvalideringen fungerar tillsammans med servergenererade egenskaper.
- Kontrollera filstorleken innan filen läses in i minnet.
- Köra bygget och enhetstesterna igen.
- Testa uppladdning och lagring i databasen.
- Börja skapa formuläret för lektionsregistrering och filuppladdning.

---

## Dag 7: Uppladdningsformulär, lektionsbibliotek och filnedladdning

### Planerat arbete

- Skapa ett formulär för registrering av lektioner och uppladdning av filer.
- Integrera filvalideringen med uppladdningsfunktionen.
- Spara lektionsinformation och filinnehåll i SQL Server.
- Testa funktionerna och kontrollera att projektet fungerar korrekt.

### Genomfört arbete

- Skapade formuläret `Views/Lessons/Create.cshtml` för registrering av lektioner och uppladdning av PDF-, PPT- och PPTX-filer.
- Integrerade `LessonFileValidator` med uppladdningsfunktionen i `LessonsController`.
- Implementerade hantering av filnamn, filändelse, innehållstyp och filstorlek.
- Implementerade lagring av filinnehåll i SQL Server via egenskapen `FileContent`.
- Testade uppladdning av en PDF-fil och verifierade att både lektionsinformationen och filinnehållet sparades i databasen.
- Skapade sidan `Views/Lessons/Index.cshtml` för att visa registrerade lektioner i en tabell.
- Implementerade `Index`-metoden i `LessonsController` för att hämta lektioner från databasen.
- Implementerade nedladdningsfunktionen i `LessonsController`.
- Testade nedladdning och öppning av både PDF- och PPTX-filer.

### Problem eller frågor

- Uppladdning och nedladdning av PPT-filer hade ännu inte testats.
- Avvisning av otillåtna filtyper och kontroll av maximal filstorlek på 100 MB behövde verifieras ytterligare.

### Beslut och ändringar

- PDF-, PPT- och PPTX-filer ska tillåtas.
- Den maximala filstorleken är 100 MB.
- Filinnehållet lagras i SQL Server via `FileContent`.
- Sidorna för uppladdning, visning och nedladdning skyddas med `[Authorize]`.
- Lektionsbiblioteket visar titel, beskrivning, åldersgrupp, lärarnamn, filnamn och datum.

### Nästa steg

- Implementera sökning efter lektionstitel.
- Implementera filtrering efter åldersgrupp.
- Testa sökning och filtrering med flera registrerade lektioner.
- Testa uppladdning och nedladdning av PPT-filer.
- Verifiera avvisning av otillåtna filtyper och maximal filstorlek.
- Fortsätta testa och förbättra funktionerna i lektionsbiblioteket.
- Granska och spara dagens ändringar i Git.

---

## Dag 8: Sökning, filtrering, användarhantering och lektionsdetaljer

### Planerat arbete

- Implementera sökning efter lektionstitel.
- Implementera filtrering efter åldersgrupp.
- Testa sökning och filtrering med flera registrerade lektioner.
- Testa filuppladdning och filnedladdning.
- Verifiera filvalidering och maximal filstorlek.
- Fortsätta utveckla användarhantering och lektionsdetaljer.

### Genomfört arbete

#### 1. Sökning och filtrering i lektionsbiblioteket

- Implementerade sökning efter lektioner baserat på titel.
- Implementerade filtrering efter åldersgrupp.
- Gjorde det möjligt att kombinera sökning och filtrering.
- Lade till visning av antalet lektioner som matchar kriterierna.
- Lade till ett meddelande när inga lektioner matchar sökningen.
- Lade till knappen `Rensa` för att återställa sökningen och filtreringen.

#### 2. Användarhantering och behörigheter

- Skapade `Models/CreateTeacherViewModel.cs` för att hantera e-postadress och lösenord vid skapande av lärarkonton.
- Skapade `Controllers/UserManagementController.cs` för att administrera lärarkonton.
- Begränsade åtkomsten till användarhanteringen med `[Authorize(Roles = "Administratör")]`.
- Skapade vyerna `Views/UserManagement/Index.cshtml` och `Views/UserManagement/Create.cshtml`.
- Testade att administratören kunde skapa ett lärarkonto och att kontot kunde användas för att logga in.
- Verifierade att länken `Hantera lärare` visas för administratören men inte för läraren.
- Testade att en lärare nekas åtkomst till `/UserManagement` vid direkt navigering.
- Lade till en fungerande utloggningslänk i navigeringen.
- Korrigerade inloggningslänken så att den leder till `/Identity/Account/Login`.
- Lade till länken `Lägg till lektion` för inloggade användare med rollen `Administratör` eller `Lärare`.

#### 3. Lektionsdetaljer och filnedladdning

- Implementerade åtgärden `Details` i `LessonsController` för att visa information om en enskild lektion.
- Skapade `Views/Lessons/Details.cshtml` med titel, beskrivning, åldersgrupp, lärarnamn, datum, filnamn och filstorlek.
- Lade till länkar från lektionstitlarna i lektionsbiblioteket till respektive detaljsida.
- Testade att detaljsidan visas korrekt.
- Testade att filnedladdningen fungerar och att filen behåller sitt ursprungliga filnamn.
- Verifierade att en lektion med ett obefintligt ID ger svaret `404 Not Found`.

### Problem eller frågor

- Inloggningslänken ledde initialt till `/Account/Login` och gav `404 Not Found`. Problemet löstes genom att länka till `/Identity/Account/Login`.
- En slutlig granskning av ändrade filer och Git-historik för att kontrollera att inga lösenord, anslutningsuppgifter eller andra hemligheter inkluderats återstod.
- Ytterligare manuella tester av autentisering och behörigheter behövde genomföras.
- En slutlig kontroll med `dotnet build` och `dotnet test` efter senare ändringar återstod vid denna tidpunkt.

### Beslut och ändringar

- Endast användare med rollen `Administratör` får komma åt användarhanteringen.
- Administratören ansvarar för att skapa lärarkonton.
- Nya lärarkonton tilldelas rollen `Lärare` via ASP.NET Core Identity.
- Både administratörer och lärare kan använda lektionsbiblioteket och lägga till lektioner.
- Lektionsbiblioteket stöder sökning efter titel, filtrering efter åldersgrupp och kombination av båda funktionerna.
- Användaren kan se antalet matchande lektioner, få information när inga resultat hittas och återställa filtreringen med knappen `Rensa`.
- Varje lektion har en separat detaljsida med information och möjlighet att ladda ner filen.

### Nästa steg

- Granska ändrade filer och Git-historik med avseende på eventuella hemligheter.
- Testa sökning och filtrering med flera lektioner, inklusive kombinerade kriterier och tomma resultat.
- Testa uppladdning och nedladdning av PPT-filer.
- Verifiera filvalidering för tillåtna och otillåtna filtyper, tomma filer och maximal filstorlek.
- Kontrollera obligatoriska fält och validering av åldersgrupper.
- Genomföra ytterligare tester av inloggning och behörigheter.
- Köra `dotnet build` och `dotnet test` efter de senaste ändringarna.
- Granska Git-historiken och projektets dokumentation.

---

## Dag 9: Filvalidering och tester

### Planerat arbete

- Förbättra valideringen av uppladdade filer.
- Testa filtyper och maximal filstorlek.
- Köra tester och spara ändringarna i Git.

### Genomfört arbete

- Förbättrade filvalideringen i `LessonsController.cs`.
- Säkerställde att endast PDF-, PPT- och PPTX-filer accepteras.
- Lade till tydliga felmeddelanden för tomma filer och otillåtna filtyper.
- Lade till en kontroll i `Views/Lessons/Create.cshtml` som avvisar filer större än 100 MB innan formuläret skickas.
- Testade uppladdning av PDF- och TXT-filer, tomma filer, stora filer samt giltiga PPT- och PPTX-filer.
- Verifierade att Git-arbetskatalogen var ren.

### Problem eller frågor

- Klientkontrollen av filstorlek kompletterar serverns filvalidering, men kan inte ersätta den eftersom kontroller i webbläsaren kan kringgås.
- Filvalideringens säkerhet behöver bedömas tillsammans med serverkontrollerna och testresultaten.

### Beslut och ändringar

- Endast PDF-, PPT- och PPTX-filer ska accepteras.
- Den maximala filstorleken är 100 MB.
- Tomma filer och otillåtna filtyper ska avvisas med tydliga felmeddelanden.
- Filvalideringen ska ske på servern. Klientkontroller används som ett komplement för att förbättra användarupplevelsen.

### Nästa steg

- Fortsätta förbättra webbplatsens visuella design och responsivitet.
- Kontrollera att klientbaserad och serverbaserad filvalidering fungerar tillsammans.
- Fortsätta enligt planeringen för vecka 3.

---

# Vecka 3 – Dag 10–13: Design, säkerhet och kvalitetssäkring

## Dag 10: Webbplatsens design och startsida

### Planerat arbete

- Förbättra webbapplikationens visuella design och skapa en enhetlig stil.
- Anpassa färger, knappar, rubriker och andra gränssnittselement.
- Förbättra startsidan och anpassa layouten för olika skärmstorlekar.

### Genomfört arbete

- Uppdaterade webbplatsens design med färgerna mörkblått, turkos och vitt.
- Förbättrade navigeringsmenyn, sidfoten och lektionsbibliotekets kortlayout.
- Behöll funktionerna för sökning och filtrering av lektioner.
- Påbörjade omdesignen av startsidan med en ny välkomsttext, en knapp till lektionsbiblioteket, informationskort och en plats för logotypen.
- Anpassade layouten för att fungera på mindre skärmar.
- Laddade upp projektet till GitHub.

### Nästa steg

- Förbättra designen på lektionssidans detaljvy.
- Fortsätta enligt veckans designplan.
- Genomföra en slutlig kontroll innan återstående designändringar checkas in och pushas till GitHub.

---

## Dag 11: Förbättrad design och responsiv layout

### Planerat arbete

- Fortsätta förbättra webbplatsens visuella utformning.
- Anpassa sidorna för mobil, surfplatta och dator.
- Förbättra inloggningssidan och webbplatsens gemensamma layout.
- Kontrollera att befintliga funktioner fungerar efter designändringarna.

### Genomfört arbete

- Förbättrade utformningen av `Views/Home/Index.cshtml` och `Views/Lessons/Index.cshtml`.
- Arbetade vidare med designen för vyerna för att skapa och visa lektionsdetaljer.
- Förbättrade utformningen av vyerna för användarhantering.
- Uppdaterade den gemensamma layouten i `Views/Shared/_Layout.cshtml` och stilmallen `wwwroot/css/site.css`.
- Lade till webbplatsens logotyp.
- Arbetade med inloggningssidan och dess utformning.
- Kontrollerade att projektet kunde byggas och att befintliga automatiserade tester fungerade.

### Problem eller frågor

- Designen behövde granskas ytterligare för att säkerställa en enhetlig utformning på samtliga sidor.
- Det behövdes fortsatt kontroll av att layoutändringarna inte påverkade befintlig funktionalitet.

### Nästa steg

- Fortsätta förbättra sidornas utformning och responsivitet.
- Kontrollera att navigering, inloggning och lektionshantering fungerar efter designändringarna.
- Fortsätta med säkerhetsförbättringar och kvalitetssäkring.

---

## Dag 12: Radering av lektioner och HTTPS

### Planerat arbete

- Implementera säker radering av lektioner.
- Begränsa vilka lektioner olika användarroller får radera.
- Säkerställa att webbapplikationen använder HTTPS vid lokal utveckling.
- Testa funktionerna och kontrollera projektets status.

### Genomfört arbete

- Implementerade funktionalitet för att radera lektioner.
- Lade till egenskapen `TeacherId` för att koppla en lektion till användaren som skapade den.
- Säkerställde att användarens ID sparas när en ny lektion skapas.
- Begränsade administratörernas och lärarnas rättigheter vid radering:
  - Administratörer kan radera alla lektioner.
  - Lärare kan endast radera sina egna lektioner.
- Säkerställde att radering sker via en POST-förfrågan med `[ValidateAntiForgeryToken]`.
- Anpassade detaljsidan så att raderingsknappen endast visas för användare som har behörighet att radera den aktuella lektionen.
- Uppdaterade databasschemat för att stödja kopplingen mellan lektioner och skapande användare.
- Uppdaterade `Properties/launchSettings.json` så att utvecklingsprofilen använder HTTPS.
- Kontrollerade att utvecklingscertifikatet för HTTPS var betrott.

### Problem eller frågor

- Behörigheterna vid radering behöver kontrolleras med både administratörs- och lärarkonton.
- Det behöver säkerställas att lärare inte kan radera andra lärares lektioner genom att anropa åtgärden direkt.
- En slutlig granskning av Git-historiken med avseende på eventuella hemligheter behöver genomföras.

### Beslut och ändringar

- Administratörer får radera alla lektioner.
- Lärare får endast radera lektioner som de själva har skapat.
- Raderingsåtgärden skyddas med POST och validering av antiförfalskningstoken.
- HTTPS används i den lokala utvecklingskonfigurationen.

### Nästa steg

- Genomföra eller dokumentera tester av radering med både administratörs- och lärarkonton.
- Kontrollera att lärare inte kan radera andra lärares lektioner.
- Granska Git-historiken och säkerställa att inga hemligheter har inkluderats.
- Fortsätta med den slutliga säkerhetsgranskningen och kvalitetssäkringen.

---

## Dag 13: Gick igenom avsnittet Projektgenomförande och uppdaterade innehållet för att bättre återspegla den faktiska utvecklingen och de funktioner som har implementerats.

### Planerat arbete

- Gå igenom dokumentet `Projektgenomförande` i sin helhet.
- Förbättra dokumentets struktur, rubriker, språk och formatering.
- Kontrollera att beskrivningarna överensstämmer med den funktionalitet som faktiskt har implementerats.
- Jämföra dokumentationen med projektdagboken, Gantt-schemat och tillgängliga testresultat.
- Identifiera eventuella motsägelser, saknade uppgifter och kvarstående arbetsmoment.
- Förbereda dokumentationen inför sammanställningen av projektrapporten.

### Genomfört arbete

- Granskade och uppdaterade projektplanen för att säkerställa att den överensstämmer med projektets mål, omfattning och genomförda arbete.
- Gick igenom och uppdaterade Gantt-schemat så att aktiviteterna och tidsplanen stämmer bättre överens med projektets olika faser.
- Granskade och uppdaterade projektdagboken för att skapa en tydlig och sammanhängande beskrivning av arbetet under projektets olika dagar.
- Gick igenom dokumentet Projektgenomförande och uppdaterade innehållet för att bättre återspegla den faktiska utvecklingen och de funktioner som har implementerats.
- Kontrollerade att dokumentationen är konsekvent och att projektplanen, Gantt-schemat, projektdagboken och Projektgenomförande stämmer överens med varandra.
- Förbättrade dokumentens struktur, rubriker, formuleringar och formatering för att skapa en enhetlig och professionell dokumentation.
- Identifierade kvarstående uppgifter och kontroller som behöver hanteras inför den slutliga projektrapporten och leveransen.

### Problem eller frågor

- Det behöver säkerställas att dokumentationen skiljer mellan implementerade funktioner, genomförda tester och planerade förbättringar.
- Eventuella kvarstående kontroller behöver dokumenteras tydligt innan slutleveransen.

### Beslut och ändringar

- Dokumentationen ska överensstämma med projektets faktiska funktionalitet.
- Genomförda tester ska beskrivas separat från planerade eller återstående tester.
- Dokumentationen ska ha en enhetlig struktur och konsekvent terminologi.


# Vecka 4 – Dag 14–16: Projektrapport och muntlig redovisning

## Dag 14: Förberedelse och strukturering av projektrapporten

### Planerat arbete

- Gå igenom kraven och instruktionerna för projektrapporten.
- Sammanställa information från projektplanen, Gantt-schemat och projektdagboken.
- Strukturera projektrapportens olika avsnitt.
- Arbeta med följande delar av rapporten:
  - Bakgrund och problemformulering.
  - Mål och avgränsningar.
  - Vald lösning.
  - Genomförande.
  - Tekniska val och motiveringar.
- Säkerställa att beskrivningarna är tydliga och överensstämmer med projektets syfte och faktiska utveckling.

### Genomfört arbete

- Gick igenom instruktionerna och kraven för projektrapporten.
- Sammanställde relevant information från projektplanen, Gantt-schemat och projektdagboken.
- Påbörjade struktureringen av projektrapporten utifrån de olika krav som ingår i uppgiften.
- Arbetade med bakgrund och problemformulering och beskrev behovet av ett digitalt lektionsbibliotek.
- Formulerade projektets mål och avgränsningar samt beskrev vilka funktioner applikationen ska innehålla.
- Arbetade med avsnittet Vald lösning och beskrev hur lektionsbiblioteket är tänkt att fungera.
- Påbörjade beskrivningen av projektets genomförande och hur utvecklingsarbetet har organiserats.
- Arbetade med tekniska val och motiveringar och beskrev varför de valda teknikerna och verktygen används i projektet.

### Problem eller frågor

- De tekniska valen behöver motiveras tydligt utifrån projektets behov och funktioner.

### Beslut och ändringar

- Rapporten ska baseras på projektets faktiska genomförande och dokumentation.
- Varje tekniskt val ska förklaras med en tydlig motivering.

---

## Dag 15: Fortsatt arbete med projektrapporten

### Planerat arbete

- Fortsätta skriva och utveckla projektrapportens återstående avsnitt.
- Arbeta med följande delar av rapporten:
  - Testning och resultat.
  - Eventuella säkerhetsaspekter.
  - Användning av AI.
  - Problem och utmaningar.
  - Reflektion och möjliga vidareutvecklingar.
- Sammanställa information om genomförda tester och projektets resultat.
- Beskriva säkerhetslösningar och hur AI har använts under utvecklingsarbetet.
- Identifiera problem som uppstod under projektet och hur de hanterades.
- Reflektera över projektets resultat och möjliga förbättringar i framtiden.
- Gå igenom rapportens struktur, språk och formatering.

### Genomfört arbete

- Fortsatte arbetet med projektrapportens olika avsnitt.
- Arbetade med avsnittet Testning och resultat med fokus på att sammanställa genomförda tester och deras resultat.
- Påbörjade beskrivningen av säkerhetsaspekter, bland annat autentisering, användarroller och behörighetskontroll.
- Arbetade med att beskriva hur AI har använts som stöd under projektets planering, utveckling och dokumentation.
- Identifierade problem och utmaningar som uppstod under utvecklingsarbetet och sammanställde hur dessa hanterades.
- Påbörjade reflektionen över projektets resultat, arbetsprocessen och möjliga vidareutvecklingar.
- Gick igenom rapportens olika delar för att skapa en tydlig struktur och enhetliga formuleringar.

### Problem eller frågor

- Den slutliga reflektionen behöver ta hänsyn till projektets färdiga resultat och eventuella kvarstående begränsningar.

---

## Dag 16: Förberedelse inför muntlig redovisning

### Planerat arbete

- Gå igenom instruktionerna och kraven för den muntliga redovisningen.
- Planera presentationens innehåll och struktur.
- Välja ut de viktigaste delarna av projektet som ska presenteras.
- Förbereda en tydlig beskrivning av projektets bakgrund, mål, lösning och funktioner.
- Planera hur applikationen ska demonstreras under presentationen.

### Genomfört arbete

- Gick igenom kraven för den muntliga redovisningen.
- Påbörjade planeringen av presentationens innehåll och upplägg.
- Identifierade de viktigaste delarna av projektet som ska tas upp under presentationen.
- Planerade att presentera projektets bakgrund, syfte, tekniska lösning och huvudsakliga funktioner.
- Började planera en demonstration av lektionsbiblioteket med fokus på inloggning, användarbehörigheter, registrering av lektioner, filuppladdning, sökning, filtrering och filnedladdning.
- Strukturerade presentationen så att den följer projektets utveckling och visar hur den färdiga lösningen möter det ursprungliga behovet.

### Problem eller frågor

- Presentationens längd och hur mycket tid som ska läggas på demonstrationen behöver anpassas efter redovisningens instruktioner.
- Det behöver säkerställas att alla funktioner som ska demonstreras fungerar korrekt vid presentationstillfället.

### Beslut och ändringar

- Den muntliga redovisningen ska fokusera på projektets syfte, genomförande, tekniska lösning och resultat.
- En demonstration av webbapplikationens viktigaste funktioner ska ingå i presentationen.


# Sammanfattning av projektstyrning och uppföljning

Projektet planerades och genomfördes under fyra veckor med stöd av en projektplan, ett Gantt-schema och en projektdagbok. Dessa dokument användes för att strukturera arbetet, följa upp aktiviteter och dokumentera projektets utveckling.

### Planering och prioritering

I början av projektet fastställdes projektets mål, omfattning och huvudsakliga funktioner. Arbetet delades upp i olika aktiviteter som planerades i Gantt-schemat.

Prioriteringen låg först på att skapa projektets grund och få databasen att fungera. Därefter fokuserade arbetet på de viktigaste funktionerna, såsom inloggning, användarroller, filuppladdning, lektionsbibliotek, sökning och filtrering.

När kärnfunktionerna var på plats flyttades fokus till design, responsiv layout, behörigheter och säkerhet. Under den sista veckan prioriterades dokumentation och förberedelser inför den muntliga redovisningen.

### Uppföljning och anpassning av planen

Under projektets gång följdes arbetet upp genom projektdagboken. Där dokumenterades planerade aktiviteter, genomfört arbete, problem, beslut och nästa steg.

Planeringen behövde ibland anpassas när tekniska problem uppstod eller när nya behov upptäcktes. Exempelvis utvecklades filvalideringen vidare för att hantera tillåtna filformat och maximal filstorlek. Arbetet med användarroller och behörigheter utökades också för att säkerställa att administratörer och lärare har olika rättigheter.

När de viktigaste funktionerna var implementerade kunde mer tid läggas på webbplatsens design och dokumentation.

### Projektstyrning och viktiga beslut

Under projektet fattades flera beslut som påverkade utvecklingens inriktning:

- Filformaten PDF, PPT och PPTX valdes, med en maximal filstorlek på 100 MB.
- Filinnehållet lagras i SQL Server tillsammans med lektionsinformationen.
- ASP.NET Core Identity används för inloggning och hantering av användarroller.
- Administratörer får hantera alla lektioner, medan lärare endast får radera sina egna lektioner.
- Filvalidering och automatiserade tester infördes för att förbättra kvaliteten.
- Webbplatsens design förbättrades för att skapa en enhetlig och responsiv användarupplevelse.

### Dokumentation och kvalitetssäkring

Git och GitHub användes för versionshantering och för att spara projektets källkod och utvecklingshistorik.

Testning genomfördes löpande under utvecklingen. Bland annat skapades tio automatiserade tester med xUnit för filvalideringen, och projektet byggdes vid flera tillfällen för att kontrollera att koden fungerade.

Projektplanen, Gantt-schemat och projektdagboken granskades och uppdaterades för att bättre överensstämma med det faktiska arbetet.

### Sammanfattande reflektion

Projektet utvecklades stegvis från en idé till en fungerande webbapplikation. Arbetet följde den övergripande planeringen, men vissa aktiviteter behövde anpassas efter tekniska utmaningar och nya behov.

Genom regelbunden uppföljning, prioritering och dokumentation blev det lättare att se vad som var genomfört och vad som återstod. Projektet visade också betydelsen av att ha en flexibel planering och att kunna ändra prioriteringar när situationen kräver det.

Sammantaget har projektplanen, Gantt-schemat och projektdagboken fungerat som viktiga verktyg för att planera, styra och följa upp projektet under de fyra veckorna.