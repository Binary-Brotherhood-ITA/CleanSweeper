# CleanSweeper på Render

Projektet bruger .NET 10. Klienten og API'et har hver sin Dockerfil.
Tilføj filerne med deres medfølgende mappestruktur til roden af CleanSweeper-repositoryet, og push en branch til GitHub.

## Backend

Opret en Web Service på Render fra den GitHub-branch, der har Dockerfilerne. Vælg Docker og den ønskede instanstype. Til eksamensdemoen kan I starte med Free.

| Indstilling | Værdi |
| --- | --- |
| Root Directory | Lad feltet stå tomt |
| Dockerfile Path | `./Backend/Dockerfile` |
| Docker Build Context Directory | `.` |
| Health Check Path | `/health` |
| Port | `10000` |

Tilføj `MongoDB__ConnectionString` i Render som en miljøvariabel med forbindelsen til jeres database med eksamensdata. Angiv også `MongoDB__DatabaseName`, hvis databasen har et andet navn end `CleanSweeperDB`. Brug fiktive testdata til den offentliggjorte demo. Læg forbindelsesstrengen direkte i Render.

Afprøv backendens adresse med `/health` til sidst. Siden skal svare `OK`. Databaseforbindelsen afprøves derefter gennem login i appen.

## Frontend

Opret endnu en Web Service fra samme branch med Docker. Brug samme region og instanstype som backenden.

| Indstilling | Værdi |
| --- | --- |
| Root Directory | Lad feltet stå tomt |
| Dockerfile Path | `./Frontend/Dockerfile` |
| Docker Build Context Directory | `.` |
| Health Check Path | `/` |
| Port | `10000` |

Tilføj `API_HOST` som miljøvariabel. Brug backendens værtsnavn, fx `cleansweeper-api.onrender.com`. Frontenden sender API-kaldene videre til den adresse.

Afprøv frontendens offentlige adresse med én testkonto pr. rolle. Gennemfør en tildeling, tidsregistrering og kontrol i historikken. Brug frontendens adresse på afleveringssliden.

## Lokal kørsel fra deployment-branchen

Backend bruger eksisterende `.NET User Secrets`, fx nøglen `MongoDB:ConnectionString`, når projektet køres lokalt med udviklingsprofilen i Rider.
