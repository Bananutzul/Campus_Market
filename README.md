# Campus Market

## Pornire cu Docker

Ai nevoie de Docker Desktop pornit în modul Linux containers.

În PowerShell, din directorul proiectului:

```powershell
if (-not (Test-Path .env)) { Copy-Item .env.example .env }
docker compose up --build -d
docker compose ps
```

Aplicația este disponibilă la <http://localhost:8080>. La prima pornire, Compose descarcă imaginile necesare, pornește SQL Server și apoi construiește și pornește aplicația. Migrările bazei de date se aplică automat. Pentru logurile de pornire:

```powershell
docker compose logs -f web db
```

Schimbă `MSSQL_SA_PASSWORD` în `.env` înainte de utilizare. Valoarea din `.env.example` este doar pentru dezvoltare locală; nu o folosi într-un mediu public sau de producție. Fișierul `.env` nu este inclus în Git.

### Comenzi utile

```powershell
# Oprește serviciile fără să ștergi datele persistente
docker compose down

# Repornește și reconstruiește serviciile în fundal
docker compose up --build -d

# Urmărește logurile
docker compose logs -f web db

# Oprește serviciile și șterge baza de date și imaginile încărcate
docker compose down -v
```

Ultima comandă șterge ireversibil volumele persistente `sqlserver-data` și `market-uploads`.
