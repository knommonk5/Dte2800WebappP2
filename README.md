# Bruktbørsen – Blazor-klient

Individuell porteføljeoppgave, del 2, i Webapp 2.

Bruktbørsen er en markedsplass for kjøp og salg av brukte varer. Løsningen består av en Blazor Web App i .NET 10 og REST-API-et fra del 1. Klienten henter og lagrer forretningsdata gjennom API-et og har ingen egen database. API-et bruker SQLite og Entity Framework Core.

Repository: [knommonk5/Dte2800WebappP2](https://github.com/knommonk5/Dte2800WebappP2).

## Funksjonalitet

- Søke, filtrere, sortere og bla i annonser.
- Forhåndsvise annonser og åpne egne annonsesider.
- Registrere bruker, logge inn og logge ut.
- Opprette, redigere og fjerne egne aktive annonser.
- Gi bud, trekke bud og se egne og mottatte bud.
- Akseptere eller avslå bud som selger.
- Lagre favoritter fra annonsekort og annonsesider.
- Se prisforslag, prisvurdering, prishistorikk og markedsstatistikk.
- Opprette, endre navn og slette kategorier som Admin.
- Bruke mobiltilpasset grensesnitt og velge mellom tre fargetemaer.

## Prosjektstruktur

| Prosjekt | Ansvar |
| --- | --- |
| `Bruktborsen.Api` | REST-API, autentisering, forretningsregler, analyseberegninger og databasetilgang. |
| `Bruktborsen.Web` | Blazor-server, SSR, Server-komponenter, cookieautentisering og mellomendepunkter for nettleserklienten. |
| `Bruktborsen.Web.Client` | WebAssembly-komponenter for annonseeditor og markedsinnsikt. |
| `Bruktborsen.Contracts` | Delte DTO-er, enums, valideringsmodeller og tjenestegrensesnitt. |
| `Bruktborsen.Tests` | Enhets- og integrasjonstester av API-et og tjenestene. |

`Bruktborsen.slnx` samler prosjektene. Dokumentasjon ligger i `docs` og følger innleveringen.

## Nødvendig programvare

- .NET 10 SDK.
- Entity Framework Core CLI 10.x. Kommandoen nedenfor installerer versjon 10.0.0, som prosjektet er utviklet med.
- En nettleser.
- Git dersom prosjektet skal klones fra GitHub.

En separat databaseserver er ikke nødvendig. SQLite-databasen opprettes med migrasjonene.

Oppstartskommandoene nedenfor er skrevet for **Windows CMD**. Begge applikasjonene må kjøre samtidig.

## 1. Hent prosjektet

Pakk ut innleveringsfilen, eller klon `develop` fra GitHub:

```cmd
git clone --branch develop https://github.com/knommonk5/Dte2800WebappP2.git
cd Dte2800WebappP2
```

Alle videre kommandoer kjøres fra prosjektroten, der `Bruktborsen.slnx` ligger. Ved oppstart i et nytt CMD-vindu må du gå til denne mappen først.

## 2. Gjenopprett pakker og bygg

Kontroller at .NET 10 SDK er installert:

```cmd
dotnet --list-sdks
```

Gjenopprett avhengighetene og bygg hele løsningen:

```cmd
dotnet restore Bruktborsen.slnx
dotnet build Bruktborsen.slnx
```

## 3. Klargjør databasen og HTTPS

Installer EF Core CLI dersom verktøyet ikke er installert fra før:

```cmd
dotnet tool install --global dotnet-ef --version 10.0.0
```

Kontroller verktøyet:

```cmd
dotnet ef --version
```

Kjør migrasjonene fra prosjektroten:

```cmd
dotnet ef database update --project Bruktborsen.Api
```

Migrasjonene oppretter og oppdaterer databaseskjemaet. Dette må gjøres **før API-et startes mot en ny eller tom database**. `IdentitySeeder` oppretter roller, men oppretter ikke databaseskjemaet.

Godkjenn utviklingssertifikatet ved første oppstart på maskinen:

```cmd
dotnet dev-certs https --trust
```

## 4. Start API-et først

Åpne **CMD-vindu 1** i prosjektroten:

```cmd
set SeedData__Enabled=true
dotnet run --project Bruktborsen.Api --launch-profile https
```

HTTPS-profilen bruker utviklingsmiljøet. `SeedData__Enabled=true` aktiverer demonstrasjonsdata og testbrukere ved API-oppstart. Eksisterende data nullstilles ikke.

Vent til API-et har startet før du starter webappen. La vinduet kjøre.

## 5. Start webappen

Åpne **CMD-vindu 2** i samme prosjektrot:

```cmd
dotnet run --project Bruktborsen.Web --launch-profile https
```

Åpne deretter **[https://localhost:7100](https://localhost:7100)** i nettleseren. La både API- og Web-vinduet kjøre mens appen brukes.

Bruk HTTPS-adressen. Innloggingen bruker en Secure-cookie.

### Porter og adresser

| Tjeneste | Adresse |
| --- | --- |
| Webapp, HTTPS | https://localhost:7100 |
| Webapp, HTTP | http://localhost:5100 |
| API, HTTPS | https://localhost:7089 |
| API, HTTP | http://localhost:5055 |
| Scalar, Development | https://localhost:7089/scalar/v1 |
| OpenAPI, Development | https://localhost:7089/openapi/v1.json |

Stopp applikasjonene med `Ctrl+C` i hvert CMD-vindu.

## Konfigurasjon av API-adresse

Webappens API-adresse ligger i `Bruktborsen.Web/appsettings.json`:

```json
{
  "Api": {
    "BaseUrl": "https://localhost:7089/"
  }
}
```

Utdraget viser innstillingen for API-et. Behold de øvrige innstillingene i filen.

Dersom API-et startes på en annen adresse eller port, oppdateres `Api:BaseUrl` tilsvarende. Nettleserklientene bruker webappens egne mellomendepunkter; de trenger ikke en separat hardkodet API-adresse.

## Demonstrasjonsbrukere

Når demonstrasjonsdataene er opprettet, kan følgende brukere benyttes:

| E-post | Rolle | Passord |
| --- | --- | --- |
| `admin@brukt.no` | Admin | `Brukt2026!` |
| `ola@brukt.no` | User | `Brukt2026!` |
| `kari@brukt.no` | User | `Brukt2026!` |
| `per@brukt.no` | User | `Brukt2026!` |

For å prøve kjøper- og selgerflyten samtidig kan Ola brukes som selger i et vanlig nettleservindu og Kari som kjøper i et privat vindu. Vanlige faner i samme nettleser deler normalt innlogging.

Øktinformasjonen ligger i minnet på webserveren. Etter omstart av webappen må brukeren logge inn på nytt.

## Brukerflyt

### Annonser og prisinformasjon

Søk og filtre ligger i URL-en, slik at treff kan deles og bokmerkes. Trykk på illustrasjonen for forhåndsvisning eller på tittelen for å åpne annonsesiden.

Ved oppretting og redigering hentes prisforslag når kategori og tilstand er valgt. Forslaget erstatter bare annonseprisen når brukeren trykker «Bruk foreslått pris». Annonsesiden viser prisvurdering og registrerte prisendringer.

Kategoriillustrasjonene er merket som illustrasjoner og er ikke bilder av de faktiske varene.

### Bud og favoritter

«Mine bud» inneholder egne bud og mottatte bud i separate faner. Fra «Mine annonser» kan selger også åpne budene for én bestemt annonse.

Et bud må være minst halvparten av annonseprisen. Brukeren kan ikke by på sin egen annonse eller ha flere ventende bud på samme annonse. Ventende bud kan trekkes tilbake av kjøper eller behandles av selger.

Aksept krever bekreftelse. API-et markerer varen som solgt og avslår øvrige ventende bud på annonsen. Solgte annonser kan ikke endres eller fjernes.

Favoritter kan lagres fra annonsekort og annonsesider. På favorittsiden blir et kort stående når hjertet fjernes, slik at brukeren kan gjenopprette favoritten under samme besøk. Ved neste besøk er fjernede favoritter borte. Oversikten viser aktive annonser.

### Admin og markedsinnsikt

Admin kan opprette kategorier, endre navn og slette kategorier som ikke har annonser. API-et håndhever tilgang og forretningsregler.

Markedsinnsikt viser nøkkeltall, kategorisammenligning og utfyllende statistikk. Hele markedet bruker gjennomsnittspris, mens valgt kategori viser medianpris. Manglende eller lite datagrunnlag forklares i grensesnittet.

## Render modes og autentisering

| Side eller område | Render mode |
| --- | --- |
| Forside, annonseliste og annonsedetaljer | Static SSR som hovedinnhold. |
| Budfelt og favoritthjerter | InteractiveServer. |
| Min side, budoversikt, favorittoversikt og Admin | InteractiveServer. |
| Oppretting og redigering av annonser | InteractiveWebAssembly. |
| Markedsinnsikt | InteractiveWebAssembly. |
| Innlogging, registrering og utlogging | Static SSR med vanlige POST-skjemaer. |

Interaktive komponenter bruker persistent komponenttilstand for å overføre innlastede data fra prerenderingen. WebAssembly-komponentene bruker delte grensesnitt med egne implementasjoner for server og nettleser.

Webserveren håndterer cookieautentisering og oppbevarer API-tokenene på serveren. Nettleseren får ikke tokenene i localStorage. API-et kontrollerer også eierskap og roller ved beskyttede handlinger.

## Testing

Testing er gjennomført fortløpende under fasene, med bygging, automatiserte tester og manuell utprøving av brukerflyter, mobilvisning og temaer.

Kjør testene fra prosjektroten i et eget CMD-vindu. Slå av demonstrasjonsdata i dette vinduet, slik at testenes egne data ikke kolliderer med seed-data:

```cmd
set SeedData__Enabled=false
dotnet build Bruktborsen.slnx
dotnet test Bruktborsen.Tests\Bruktborsen.Tests.csproj --no-build --verbosity minimal
```

Denne innstillingen gjelder CMD-vinduet der kommandoen kjøres; API-et kan fortsatt kjøre med demonstrasjonsdata i sitt eget vindu.

Testprosjektet dekker API-et og tjenestene. Det erstatter ikke manuell kontroll av Blazor-grensesnittet. GitHub Actions bygger og tester løsningen ved pull requests mot og push til `develop` og `main`.

## Dokumentasjon og video

Prosjektdokumentasjonen beskriver arkitektur, render modes, autentisering, prerendering, analysemodulen, designvalg, testing og refleksjon. Omtalen av KI-bruk er samlet der.

Videogjennomgangen demonstrerer løsningen og forklarer de viktigste valgene. Dokumentasjon og video følger innleveringen.
