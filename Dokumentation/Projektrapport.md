# Projektrapport – Söndagsskola: Digitalt Lektionsbibliotek
## 1. Bakgrund och problemformulering
Inom söndagsskolans verksamhet används olika typer av lektionsmaterial för att planera och genomföra undervisning för barn och ungdomar i olika åldersgrupper. Materialet består bland annat av presentationer och dokument som används i undervisningen.
Tidigare använde vi OneDrive för att lagra och organisera våra lektionsfiler. Även om det fungerade som en gemensam lagringsplats upplevde vi att det ibland kunde vara svårt att hitta rätt material när vi behövde använda det igen efter en längre tid. Det var inte alltid enkelt att få en tydlig överblick över vilka lektioner som fanns tillgängliga eller att snabbt hitta en viss lektion utifrån dess innehåll eller åldersgrupp.
Detta skapade ett behov av en mer strukturerad och lättillgänglig lösning för att hantera söndagsskolans lektionsmaterial. Vi ville därför utveckla ett digitalt lektionsbibliotek där lektionerna kan registreras med information som titel, beskrivning och åldersgrupp. På så sätt blir det enklare att söka efter, organisera och hitta rätt lektionsmaterial när det behövs.
Projektets syfte är att utveckla en webbapplikation som samlar söndagsskolans lektionsmaterial på ett och samma ställe och gör det enklare för administratörer och lärare att hantera och återanvända befintliga lektioner.
## 2. Mål och avgränsningar
2.1 Mål
Målet med projektet är att utveckla en webbapplikation som fungerar som ett digitalt lektionsbibliotek för söndagsskolan.
Applikationen ska ge administratörer och lärare möjlighet att:
•	Logga in med personliga användarkonton.
•	Registrera nya lektioner med titel, beskrivning och åldersgrupp.
•	Ladda upp lektionsmaterial i PDF-, PPT- och PPTX-format.
•	Söka efter lektioner baserat på titel.
•	Filtrera lektioner efter åldersgrupp.
•	Visa information om en enskild lektion.
•	Ladda ner tillhörande lektionsmaterial.
Administratören ska dessutom kunna skapa lärarkonton och hantera användarbehörigheter.
2.2 Avgränsningar
Projektet avgränsas till utvecklingen av ett webbaserat lektionsbibliotek med funktioner för användarhantering och hantering av lektionsmaterial.
Följande avgränsningar gäller:
•	Applikationen använder två användarroller: Administratör och Lärare.
•	Endast administratören får skapa nya användarkonton.
•	Lärare får hantera sina egna lektioner enligt tilldelade behörigheter.
•	Tillåtna filformat är PDF, PPT och PPTX.
•	Den maximala filstorleken är 100 MB.
•	Filinnehållet lagras i SQL Server.
•	Projektet omfattar inte utveckling av en separat mobilapplikation.
## 3. Vald lösning
Den valda lösningen är en webbaserad applikation utvecklad med ASP.NET Core MVC. Applikationen fungerar som ett digitalt bibliotek där lektionsmaterial registreras och organiseras i en gemensam databas.
Användarna loggar in med sina personliga konton och får tillgång till funktioner utifrån sina roller. Administratören ansvarar för att skapa lärarkonton och har behörighet att administrera lektionsmaterialet. Lärare kan registrera och hantera lektioner enligt sina tilldelade behörigheter.
Lektionsbiblioteket innehåller funktioner för sökning efter titel och filtrering efter åldersgrupp. Varje lektion har en egen detaljsida med information om lektionen och möjlighet att ladda ner den tillhörande filen.
Lösningen använder SQL Server för att lagra både lektionsinformation och uppladdade filers innehåll. På så sätt samlas informationen på ett och samma ställe.
## 4. Tekniska val och motiveringar
ASP.NET Core MVC och .NET 10
ASP.NET Core MVC valdes som ramverk eftersom det ger en tydlig uppdelning mellan modeller, vyer och controllers. Denna struktur gör det enklare att organisera koden, utveckla olika funktioner separat och underhålla projektet när applikationen växer.
Ramverket passar också bra för den typ av webbaserad applikation som projektet kräver, med formulär, användarhantering och databasanslutning.
.NET 10 används som utvecklingsplattform för att bygga och köra applikationen.
C#
C# valdes eftersom det är det huvudsakliga programmeringsspråket för ASP.NET Core och har bra stöd för objektorienterad programmering. Det gör det möjligt att strukturera projektets logik i separata klasser och hantera exempelvis lektioner, användare, behörigheter och filuppladdningar på ett tydligt sätt.
SQL Server
SQL Server valdes eftersom applikationen behöver en gemensam och strukturerad plats för att lagra lektionsinformation och användardata. Databasen gör det möjligt att söka, filtrera och hämta lektioner.
En annan anledning till valet är att även filinnehållet kan lagras i databasen. Det innebär att lektionsinformationen och de tillhörande filerna hanteras samlat, i stället för att behöva lagra filerna separat i en extern lagringsplats.
Entity Framework Core
Entity Framework Core valdes för att förenkla kommunikationen mellan applikationen och SQL Server. Med hjälp av Entity Framework Core kan databasen hanteras genom C#-klasser och objekt i stället för att varje databasoperation behöver skrivas som SQL-kod.
Det gör koden lättare att läsa och underhålla. Databasmigreringar används dessutom för att skapa och uppdatera databasens struktur när projektets modeller förändras.
ASP.NET Core Identity
ASP.NET Core Identity valdes för att hantera inloggning, användarkonton och behörigheter. Eftersom applikationen innehåller olika användarroller behöver åtkomsten till funktionerna kunna begränsas på ett säkert och strukturerat sätt.
Identity tillhandahåller färdiga funktioner för bland annat lösenordshantering och autentisering. Genom rollhantering kan applikationen skilja mellan administratörer och lärare. Det gör det möjligt att exempelvis begränsa skapandet av lärarkonton till administratören och styra vilka lektioner olika användare får administrera.
xUnit
xUnit valdes som ramverk för automatiserade enhetstester eftersom projektet behöver kontrollera att viktiga funktioner fungerar som förväntat. Det används bland annat för att testa filvalideringen, så att tillåtna filformat accepteras och ogiltiga filer avvisas.
Automatiserade tester gör det enklare att upptäcka fel när koden ändras och ger bättre kontroll över att befintlig funktionalitet fortsätter att fungera.
Git och GitHub
Git valdes för versionshantering eftersom projektet utvecklas stegvis och innehåller flera funktioner som behöver kunna följas över tid. Med Git kan ändringar sparas i separata commits, och olika utvecklingsgrenar kan användas för att arbeta med nya funktioner utan att direkt påverka huvudgrenen.
GitHub används som fjärrlagring för projektets källkod. Det ger en säkerhetskopia av projektet och gör det möjligt att följa utvecklingshistoriken och hantera ändringar mellan olika grenar.
## 5. Genomförande
Projektet genomfördes stegvis under fyra veckor. Arbetet planerades med hjälp av en projektplan och ett Gantt-schema. Projektdagboken användes för att dokumentera planerat arbete, genomförda aktiviteter, problem och viktiga beslut.
Vecka 1 – Planering och grundläggande projektuppsättning
Under den första veckan formulerades projektets syfte och mål. Utvecklingsmiljön förbereddes och ett ASP.NET Core MVC-projekt skapades med .NET 10 och C#.
Modellen Lesson skapades för att representera lektionerna och deras information. SQL Server konfigurerades som databas och Entity Framework Core användes för att skapa databasen och hantera databasstrukturen.
Under planeringen fastställdes även vilka filformat som skulle tillåtas, vilka åldersgrupper som skulle användas och vilka funktioner som skulle ingå i applikationen.
Vecka 2 – Implementering av kärnfunktioner
Under den andra veckan implementerades applikationens huvudsakliga funktioner.
ASP.NET Core Identity konfigurerades för inloggning och användarhantering. Roller för administratörer och lärare skapades, och möjligheten till offentlig användarregistrering stängdes av.
Därefter utvecklades funktioner för att registrera lektioner och ladda upp filer. En separat tjänst, LessonFileValidator, skapades för att kontrollera filernas namn, filändelse, innehåll och storlek.
Filinnehållet lagras i SQL Server genom egenskapen FileContent. Funktioner för att visa lektioner i ett bibliotek och ladda ner tillhörande filer implementerades också.
Sökning efter lektionstitel och filtrering efter åldersgrupp utvecklades för att göra det enklare att hitta rätt material.
Vecka 3 – Design, behörigheter och kvalitetssäkring
Under den tredje veckan förbättrades webbplatsens visuella utformning. Färger, navigering, sidfot, kortlayout och startsida anpassades för att skapa ett enhetligt utseende. Layouten anpassades även för mindre skärmar.
Användarhanteringen utvecklades vidare så att administratören kan skapa lärarkonton. En separat detaljsida skapades för varje lektion.
Funktioner för att radera lektioner implementerades med olika behörigheter för administratörer och lärare. Administratörer kan radera alla lektioner, medan lärare endast kan radera lektioner som de själva har skapat.
Raderingsfunktionen skyddades med POST och [ValidateAntiForgeryToken]. HTTPS konfigurerades för den lokala utvecklingsmiljön.
Vecka 4 – Dokumentation och redovisningsförberedelser
Under den fjärde veckan sammanställdes projektdokumentationen och förberedelser inför den muntliga redovisningen genomfördes.
Projektets tidigare dokumentation användes som underlag för att beskriva bakgrund, mål, vald lösning, genomförande och tekniska val. Arbetet omfattade även sammanställning av testresultat, säkerhetsaspekter, användning av AI, problem och utmaningar samt möjliga vidareutvecklingar.
Presentationens innehåll planerades med fokus på projektets viktigaste funktioner och en demonstration av webbapplikationen.
## 6. Testning och resultat
Testning genomfördes löpande under utvecklingen för att kontrollera att applikationens funktioner fungerade som förväntat.
6.1 Automatiserade tester
Ett separat testprojekt skapades med xUnit. Där implementerades tio enhetstester för LessonFileValidator.
Testerna kontrollerar bland annat filvalidering och hantering av giltiga och ogiltiga filer.
Resultatet från testkörningen var:
•	10 godkända tester.
•	0 misslyckade tester.
•	0 överhoppade tester.
Detta visar att de tio automatiserade testerna för filvalideringen passerade vid den genomförda testkörningen.
6.2 Manuella tester
Utöver de automatiserade testerna genomfördes manuella kontroller av flera funktioner.
Följande funktioner och scenarier kontrollerades:
•	Uppladdning av PDF-filer.
•	Uppladdning av PPT- och PPTX-filer.
•	Avvisning av otillåtna filformat, exempelvis TXT.
•	Avvisning av tomma filer.
•	Kontroll av maximal filstorlek på 100 MB.
•	Nedladdning och öppning av PDF- och PPTX-filer.
•	Inloggning med administratörs- och lärarkonton.
•	Skapande av nya lärarkonton.
•	Åtkomst till användarhanteringen utifrån användarens roll.
•	Visning av lektionsdetaljer.
•	Hantering och radering av lektioner utifrån användarbehörighet.
De dokumenterade testerna visade bland annat att giltiga filer kunde laddas upp och att PDF- och PPTX-filer kunde laddas ner och öppnas. Behörighetsfunktionerna kontrollerades också genom inloggning med olika användarroller.
6.3 Bygg- och funktionstester
Projektet byggdes med kommandot dotnet build vid flera tillfällen under utvecklingen. Byggprocessen genomfördes utan rapporterade kompileringsfel vid de dokumenterade kontrollerna.
Applikationen startades även lokalt för att kontrollera att sidor och funktioner fungerade i webbläsaren.
Databasens migrationsstatus kontrollerades med Entity Framework Core. Resultatet visade att databasen redan var uppdaterad och att inga ytterligare migreringar behövde tillämpas vid kontrollen.
6.4 Sammanfattning av resultat
Projektets huvudsakliga funktioner har implementerats, bland annat användarhantering, lektionsregistrering, filuppladdning, sökning, filtrering, lektionsdetaljer och filnedladdning.
De tio automatiserade testerna för filvalideringen godkändes. De manuella kontrollerna visade att flera av applikationens centrala funktioner fungerade som planerat.
Projektet resulterade därmed i en fungerande grundversion av ett digitalt lektionsbibliotek för söndagsskolan.
## 7. Säkerhetsaspekter
Säkerhet har varit en viktig del av utvecklingen eftersom applikationen hanterar användarkonton och lektionsfiler som inte ska vara tillgängliga för obehöriga.
Autentisering och behörigheter
ASP.NET Core Identity används för att hantera autentisering och användarkonton. Applikationen har två roller: Administratör och Lärare.
Endast administratörer får skapa nya lärarkonton. Skyddade sidor och funktioner kräver inloggning, och användarnas roller används för att begränsa åtkomsten till olika delar av applikationen.
Skydd av lektionsmaterial
Lektionsbiblioteket, detaljsidorna och filnedladdningen skyddas med autentisering. Det innebär att användaren behöver vara inloggad för att komma åt dessa funktioner.
Filvalidering
Filuppladdningen har validering för att endast acceptera PDF-, PPT- och PPTX-filer. Tomma filer och filer som överskrider den maximala storleken på 100 MB ska avvisas.
Valideringen utförs på servern genom LessonFileValidator. En kompletterande kontroll i webbläsaren används för att informera användaren om filer som är för stora innan formuläret skickas. Serverns validering är den avgörande säkerhetskontrollen.
Skydd mot obehörig radering
Raderingsfunktionen använder POST-förfrågningar tillsammans med [ValidateAntiForgeryToken] för att skydda mot förfalskade förfrågningar.
Behörighetskontrollen skiljer mellan rollerna. Administratörer får radera alla lektioner, medan lärare endast får radera lektioner som de själva har skapat.
Skydd av känsliga uppgifter och HTTPS
Känsliga inloggningsuppgifter för administratörskontot hanteras med User Secrets i utvecklingsmiljön i stället för att skrivas direkt i källkoden.
HTTPS har konfigurerats för den lokala utvecklingsmiljön för att skydda kommunikationen mellan webbläsaren och applikationen.
## 8. Användning av AI
Under projektets gång har AI varit ett viktigt stöd i projektplaneringen, dokumentationen och utvecklingen av webbapplikationen. Jag har framför allt använt ChatGPT och den lokala AI-assistenten Ornith, men med olika syften och arbetsområden.
ChatGPT – stöd i projektplanering och dokumentation
ChatGPT har varit ett viktigt stöd redan från projektets första idéstadium. Jag började med en enkel idé om att skapa ett digitalt lektionsbibliotek för söndagsskolan. Med hjälp av ChatGPT kunde jag utveckla och konkretisera idén, formulera projektets syfte och omvandla den till en tydligare projektplan och ett fungerande utvecklingsprojekt.
ChatGPT användes bland annat som stöd för att ta fram och strukturera projektplaneringen:
•	Projektplanering: Utveckla projektidén, formulera projektets mål, omfattning och avgränsningar samt strukturera arbetet.
•	Tidsplan och Gantt-schema: Planera projektets aktiviteter, fördela arbetet över de fyra veckorna och skapa en tydlig tidsplan.
•	Projektstyrning och prioriteringar: Få stöd i att planera nästa steg, prioritera arbetsuppgifter och anpassa planen när nya behov eller tekniska utmaningar uppstod.
•	Projektdagbok: Strukturera och formulera dagliga rapporter över planerat arbete, genomförda aktiviteter, problem, beslut och nästa steg.
ChatGPT användes även som stöd vid utformningen av projektrapporten. Det hjälpte mig att strukturera rapportens olika avsnitt, förbättra formuleringar och förklara projektets tekniska lösningar på ett tydligt och sammanhängande sätt.
Ornith – stöd i programmering och teknisk förståelse
Jag använde även den lokala AI-assistenten Ornith som stöd under själva utvecklingen av applikationen. Den användes framför allt för att diskutera kodlösningar, förstå befintlig kod, få förslag på förbättringar och analysera hur olika funktioner kunde implementeras.
Jag använde inte förslagen direkt utan arbetade stegvis. Först bad jag Ornith att analysera den aktuella situationen och förklara ett föreslaget tillvägagångssätt. Därefter använde jag ChatGPT som ytterligare stöd för att granska förslagen, förstå deras syfte och diskutera eventuella risker eller brister. På så sätt kunde jag få en bättre förståelse för lösningen innan jag bestämde mig för att använda den i projektet.
Ett exempel på en prompt som jag använde med Ornith under utvecklingen av filvalideringen var:
Confirm which existing properties are relevant to file upload validation.
Briefly explain the proposed design for LessonFileValidator.cs.
Identify any important missing information you need before implementation.
Do not write code yet. Do not claim to have inspected files you have not seen. Do not repeat your introduction. Keep your response concise and wait for my confirmation.
Syftet med prompten var att få AI-assistenten att först undersöka vilka befintliga egenskaper som var relevanta, förklara en föreslagen lösning och identifiera eventuell information som saknades. Jag ville förstå och godkänna upplägget innan någon kod skrevs.
Utmaningar vid användning av AI
En utmaning som uppstod var att Ornith blev betydligt långsammare när projektet växte och mängden kod och information ökade. Svaren tog allt längre tid att generera, vilket påverkade arbetstakten och gjorde det mindre effektivt att använda verktyget för längre och mer komplexa frågor.
Därför behövde jag anpassa hur jag använde AI-verktygen och ibland dela upp frågor i mindre delar för att få mer konkreta och användbara svar.
Eget ansvar och granskning
AI-verktygen användes som stöd och ersatte inte mitt eget ansvar för utvecklingen. Jag behövde själv förstå vad koden gjorde, varför en viss lösning föreslogs och hur den påverkade applikationen.
Förslag från AI granskades och analyserades innan de användes. Jag använde även ChatGPT som ett kompletterande stöd för att diskutera och kontrollera lösningarnas lämplighet. Därefter testades funktionerna i projektet för att kontrollera att de fungerade som förväntat.
Det var därför viktigt att inte enbart förlita sig på AI-genererade svar, utan att själv kunna förstå, bedöma och ta ansvar för de tekniska beslut som fattades.
Sammanfattningsvis har ChatGPT främst hjälpt mig med projektplanering, prioritering och dokumentation, medan Ornith främst användes som ett tekniskt stöd vid programmering och kodförståelse. Kombinationen av dessa verktyg gjorde utvecklingsarbetet mer strukturerat och hjälpte mig att gå från en enkel projektidé till en fungerande webbapplikation.
## 9. Problem och utmaningar
Under projektets gång uppstod flera tekniska och praktiska utmaningar.
Databasanslutning och konfiguration
I början av projektet saknades databasen när den första anslutningen testades. Problemet löstes genom att kontrollera anslutningsinställningarna och skapa databasen med Entity Framework Core.
Filvalidering och filuppladdning
En utmaning var att säkerställa att endast tillåtna filformat accepterades och att filstorleken inte överskred 100 MB.
Det krävdes även kontroller för tomma filer, filändelser och filinnehåll. Filvalideringen utvecklades därför separat i LessonFileValidator och testades med xUnit.
Inloggning och användarbehörigheter
Konfigurationen av ASP.NET Core Identity krävde att användare, roller och autentiseringskontroller sattes upp korrekt.
Inloggningslänken ledde inledningsvis till en felaktig adress och gav felet 404 Not Found. Problemet löstes genom att länka direkt till Identity-sidan /Identity/Account/Login.
En annan utmaning var att skilja mellan administratörens och lärarens behörigheter, särskilt när det gäller hantering och radering av lektioner.
Utveckling och dokumentation
Projektet innehöll flera funktioner som behövde utvecklas och dokumenteras parallellt. Därför var det viktigt att regelbundet jämföra projektets faktiska utveckling med projektplanen och Gantt-schemat.
Arbetet med design, funktionalitet och dokumentation behövde också balanseras inom den tillgängliga projekttiden.
Utmaningar vid användning av AI
En utmaning var att AI-assistenten Ornith blev långsammare när projektet växte och mängden kod ökade. Det gjorde att vissa svar tog längre tid och påverkade arbetstakten.
## 10. Reflektion och möjliga vidareutvecklingar
Projektet har resulterat i en webbapplikation som samlar söndagsskolans lektionsmaterial på ett mer strukturerat sätt än den tidigare lagringslösningen.
En viktig förbättring är möjligheten att registrera lektioner med tillhörande information och filer. Sökning och filtrering gör det enklare att hitta material utifrån titel och åldersgrupp. Användarrollerna bidrar samtidigt till att skapa en tydligare struktur för vem som får administrera olika delar av applikationen.
Under utvecklingen blev det tydligt att planering, regelbunden testning och dokumentation är viktiga delar av ett projekt. Arbetet behövde ibland anpassas när tekniska problem uppstod eller när nya behov identifierades.
Möjliga vidareutvecklingar
Om projektet utvecklas vidare finns det flera funktioner som skulle kunna förbättra applikationen:
•	Utöka sökfunktionen så att även beskrivningar och andra lektionsuppgifter kan sökas.
•	Lägga till fler filter, exempelvis efter lärarnamn eller registreringsdatum.
•	Möjliggöra redigering av befintliga lektioner.
•	Lägga till förhandsvisning av PDF-filer direkt i webbläsaren.
•	Förbättra funktionen för att återställa lösenord. Funktionen finns redan i applikationen, men fungerar ännu inte som den ska.
•	Publicera applikationen på en molnplattform så att den inte längre är begränsad till en lokal utvecklingsmiljö. På så sätt kan flera användare komma åt systemet och använda det från olika platser.
•	Anpassa och driftsätta databasen i en molnmiljö så att den fungerar tillsammans med den publicerade applikationen och kan nås av användarna.
•	Utveckla mer omfattande automatiserade tester för inloggning, behörigheter och lektionshantering.
•	Genomföra ytterligare säkerhetskontroller och testa applikationen i en produktionsliknande miljö.
•	Förbättra tillgängligheten och användarupplevelsen på olika skärmstorlekar.
Slutlig reflektion
Sammanfattningsvis har projektet gett mig erfarenhet av att planera, utveckla, testa och dokumentera en webbaserad applikation. Jag har fått arbeta med flera delar av utvecklingsprocessen, från databasdesign och användarhantering till filuppladdning, behörigheter, testning och versionshantering.
Den utvecklade applikationen uppfyller flera av projektets centrala mål och utgör en grund för ett mer strukturerat digitalt lektionsbibliotek. Samtidigt finns det funktioner som kan förbättras och vidareutvecklas, framför allt lösenordsåterställning, molnpublicering och ytterligare tester.
Projektet har därmed gett både en fungerande grundlösning och värdefulla erfarenheter som kan användas i framtida utvecklingsarbete.