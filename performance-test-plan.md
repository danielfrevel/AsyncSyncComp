## Phase 2: Test-Endpunkte entwickeln

### 2.1 Synchrone Endpunkte erstellen

**Aufgabe:** Controller mit synchronen DB-Operationen implementieren

**Prompt für Code-Generierung:**

```
Erstelle einen ASP.NET Core Controller "SyncTestController" mit folgenden SYNCHRONEN Endpunkten:
1. GET /api/sync/products - Lädt 100 Produkte (mit SqlCommand und ExecuteReader)
2. GET /api/sync/product/{id} - Lädt ein einzelnes Produkt mit Details
3. GET /api/sync/orders - Lädt 200 Orders mit JOIN zu Products
4. POST /api/sync/order - Erstellt eine neue Order (mit ExecuteNonQuery)

Zeige den kompletten Controller-Code.
```

### 2.2 Asynchrone Endpunkte erstellen

**Aufgabe:** Identische Controller mit asynchronen DB-Operationen implementieren

---

## Phase 3: Monitoring einrichten

### 3.1 dotnet-counters installieren

**Aufgabe:** Tool für .NET Performance-Metriken installieren

**Schritte:**

```bash
dotnet tool install -g dotnet-counters
```

**Verifizieren:**

```bash
dotnet-counters --version
```

### 3.2 Monitoring-Script erstellen

**Aufgabe:** Automatisiertes Script zum Aufzeichnen von Metriken

**Prompt für Code-Generierung:**

```
Erstelle ein Bash-Script (Linux/Mac) und ein PowerShell-Script (Windows) namens "start-monitoring" das:
1. Die Process-ID meiner laufenden ASP.NET App findet
2. dotnet-counters startet mit folgenden Counters:
   - System.Runtime (für Thread Pool, GC, Memory)
   - Microsoft.AspNetCore.Hosting (für Request Metrics)
3. Output als CSV speichert mit Zeitstempel im Dateinamen
4. Ein freundliches "Monitoring gestartet..." ausgibt

Zeige beide Scripts.
```

### 3.3 Test welche Metriken verfügbar sind

**Aufgabe:** Übersicht über alle verfügbaren Performance-Counter

**Schritte:**

```bash
# App starten
dotnet run

# In anderem Terminal: Verfügbare Counter anzeigen
dotnet-counters list

# Kurz monitoren um zu sehen was gemessen wird
dotnet-counters monitor --process-id <PID> System.Runtime
```

---

## Phase 4: Load-Testing mit k6

### 4.1 k6 installieren

**Aufgabe:** k6 Load-Testing Tool installieren

**Schritte:**

**Windows:**

```bash
winget install k6
```

**Mac:**

```bash
brew install k6
```

**Linux:**

```bash
sudo gpg -k
sudo gpg --no-default-keyring --keyring /usr/share/keyrings/k6-archive-keyring.gpg --keyserver hkp://keyserver.ubuntu.com:80 --recv-keys C5AD17C747E3415A3642D57D77C6C491D6AC1D69
echo "deb [signed-by=/usr/share/keyrings/k6-archive-keyring.gpg] https://dl.k6.io/deb stable main" | sudo tee /etc/apt/sources.list.d/k6.list
sudo apt-get update
sudo apt-get install k6
```

### 4.2 Load-Test Script für synchrone Endpunkte

**Aufgabe:** k6 Test-Script für Sync-Endpunkte erstellen

**Prompt für Code-Generierung:**

```
Erstelle ein k6 Load-Test Script "test-sync.js" mit folgenden Eigenschaften:
1. Testet die synchronen Endpunkte (/api/sync/*)
2. Stages:
   - Warm-up: 30s auf 10 User
   - Test 1: 2min bei 50 Users
   - Test 2: 2min bei 100 Users
   - Test 3: 2min bei 200 Users
   - Test 4: 2min bei 500 Users
   - Ramp-down: 30s auf 0 Users
3. Thresholds:
   - P95 Response Time < 2000ms
   - Error Rate < 5%
4. Scenarios:
   - 50% GET /products
   - 30% GET /orders
   - 20% GET /product/{random-id}
5. Think-time: 1-2 Sekunden zwischen Requests

Zeige das komplette k6 Script.
```

### 4.3 Load-Test Script für asynchrone Endpunkte

**Aufgabe:** k6 Test-Script für Async-Endpunkte erstellen

**Prompt für Code-Generierung:**

```
Erstelle ein k6 Load-Test Script "test-async.js" mit den GLEICHEN Eigenschaften wie test-sync.js,
aber testet die asynchronen Endpunkte (/api/async/*).
Zeige das komplette k6 Script.
```

### 4.4 Vergleichs-Script erstellen

**Aufgabe:** Script das beide Endpunkte parallel testet

**Prompt für Code-Generierung:**

```
Erstelle ein k6 Load-Test Script "test-comparison.js" das:
1. BEIDE Endpunkte (sync UND async) gleichzeitig testet
2. Verwendet k6 Tags um zwischen sync und async zu unterscheiden
3. Verwendet die gleichen Stages wie vorher
4. 50% Traffic zu sync, 50% zu async
5. Separate Thresholds für sync und async Endpunkte

Zeige das komplette k6 Script mit Tag-basierter Auswertung.
```

---

## Phase 5: Test-Durchführung

### 5.1 Baseline-Test (ohne Last)

**Aufgabe:** Grundlegende Funktionalität validieren

**Schritte:**

1. App starten: `dotnet run`
2. Manuell Endpunkte testen (Browser/curl):
   - `curl http://localhost:5000/api/sync/products`
   - `curl http://localhost:5000/api/async/products`
3. Verifizieren dass beide identische Ergebnisse liefern
4. Response-Times in Headers prüfen

### 5.2 Test 1: Synchrone Endpunkte unter Last

**Aufgabe:** Performance-Metriken für synchronen Code sammeln

**Schritte:**

```bash
# Terminal 1: App starten
dotnet run

# Terminal 2: Monitoring starten
./start-monitoring.sh  # oder .ps1 für Windows
# Output: metrics-sync-TIMESTAMP.csv

# Terminal 3: Load-Test starten
k6 run test-sync.js --out json=results-sync.json

# Nach Test: Monitoring mit Ctrl+C stoppen
```

**Pause:** 5 Minuten warten damit System abkühlt

### 5.3 Test 2: Asynchrone Endpunkte unter Last

**Aufgabe:** Performance-Metriken für asynchronen Code sammeln

**Schritte:**

```bash
# Terminal 1: App neu starten (frischer Zustand)
dotnet run

# Terminal 2: Monitoring starten
./start-monitoring.sh
# Output: metrics-async-TIMESTAMP.csv

# Terminal 3: Load-Test starten
k6 run test-async.js --out json=results-async.json

# Nach Test: Monitoring mit Ctrl+C stoppen
```

### 5.4 Test 3: Direkter Vergleich

**Aufgabe:** Beide Endpunkte parallel testen

**Schritte:**

```bash
# Terminal 1: App neu starten
dotnet run

# Terminal 2: Monitoring starten
./start-monitoring.sh
# Output: metrics-comparison-TIMESTAMP.csv

# Terminal 3: Load-Test starten
k6 run test-comparison.js --out json=results-comparison.json

# Nach Test: Monitoring stoppen
```

### 5.5 Wiederholung für Konsistenz

**Aufgabe:** Tests 2-3x wiederholen für statistische Signifikanz

**Hinweis:** Zwischen jedem Test-Durchlauf:

- App neu starten
- 5 Minuten warten
- System-Ressourcen prüfen (Task Manager/htop)

---

## Phase 6: Daten-Analyse

### 6.1 CSV-Daten strukturieren

**Aufgabe:** Metriken-Dateien organisieren und zusammenführen

**Prompt für Code-Generierung:**

```
Erstelle ein Python-Script "organize-data.py" das:
1. Alle metrics-*.csv Dateien im Verzeichnis findet
2. Sie umbenennt nach Schema: test-{sync|async|comparison}-run{1|2|3}.csv
3. Eine Zusammenfassung ausgibt: Dateiname, Größe, Zeitraum, Anzahl Datenpunkte
```

### 6.2 Thread-Pool Analyse

**Aufgabe:** Thread-Nutzung visualisieren und vergleichen

**Prompt für Code-Generierung:**

```
Erstelle ein Python-Script "analyze-threadpool.py" mit pandas und matplotlib das:
1. Lädt die CSV-Dateien von sync und async Tests
2. Extrahiert "ThreadPool Thread Count" über Zeit
3. Erstellt ein Line-Chart mit beiden Tests übereinander
4. Zeigt Min, Max, Average für beide
5. Speichert als "threadpool-comparison.png"

Verwende aussagekräftige Labels und Farben (rot=sync, grün=async).
```

### 6.3 Request-Rate Analyse

**Aufgabe:** Durchsatz (Requests/Sekunde) vergleichen

**Prompt für Code-Generierung:**

```
Erstelle ein Python-Script "analyze-throughput.py" das:
1. Lädt die k6 JSON-Ergebnisse (results-sync.json, results-async.json)
2. Berechnet Requests/Sekunde über Zeit
3. Erstellt ein Vergleichs-Chart
4. Zeigt die durchschnittlichen RPS für jede Stage
5. Speichert als "throughput-comparison.png"
```

### 6.4 Response-Time Analyse

**Aufgabe:** Latenz-Verteilung visualisieren

**Prompt für Code-Generierung:**

```
Erstelle ein Python-Script "analyze-latency.py" das:
1. Lädt k6 JSON-Ergebnisse
2. Extrahiert Response-Times (http_req_duration)
3. Erstellt Box-Plots für sync vs async
4. Zeigt P50, P95, P99 Werte an
5. Erstellt separate Charts für jede Last-Stufe (50, 100, 200, 500 Users)
6. Speichert als "latency-comparison.png"
```

### 6.5 Error-Rate Analyse

**Aufgabe:** Stabilität unter Last vergleichen

**Prompt für Code-Generierung:**

```
Erstelle ein Python-Script "analyze-errors.py" das:
1. Lädt k6 JSON-Ergebnisse
2. Berechnet Error-Rate über Zeit
3. Zeigt wann und bei welcher Last Fehler auftraten
4. Erstellt ein Stacked-Area-Chart
5. Speichert als "error-rate-comparison.png"
```

### 6.6 Zusammenfassender Report

**Aufgabe:** Alle Metriken in einer Übersicht

**Prompt für Code-Generierung:**

```
Erstelle ein Python-Script "generate-report.py" das:
1. Alle bisherigen Analysen zusammenführt
2. Eine HTML-Datei "performance-report.html" generiert mit:
   - Executive Summary (Key Findings)
   - Alle Grafiken eingebettet
   - Tabelle mit konkreten Zahlen (Sync vs Async):
     * Durchsatz (RPS)
     * Response Times (P50, P95, P99)
     * Thread Count (Avg, Max)
     * Error Rate
     * CPU/Memory Usage
   - Conclusio/Empfehlungen
3. Verwendet ein sauberes CSS-Template

Zeige den kompletten Code mit schönem Styling.
```

---

## Phase 7: Visualisierung & Präsentation

### 7.1 Grafiken erstellen

**Aufgabe:** Alle Analyse-Scripts ausführen

**Schritte:**

```bash
python organize-data.py
python analyze-threadpool.py
python analyze-throughput.py
python analyze-latency.py
python analyze-errors.py
python generate-report.py
```

**Erwartete Outputs:**

- threadpool-comparison.png
- throughput-comparison.png
- latency-comparison.png
- error-rate-comparison.png
- performance-report.html

### 7.2 Key-Findings dokumentieren

**Aufgabe:** Wichtigste Erkenntnisse zusammenfassen

**Prompt für Code-Generierung:**

```
Erstelle ein Markdown-Template "KEY-FINDINGS.md" mit Sections für:
1. Test-Setup (Umgebung, Konfiguration)
2. Erwartete Hypothesen
3. Tatsächliche Ergebnisse (mit Platzhaltern für Zahlen)
4. Überraschende Erkenntnisse
5. Conclusio
6. Empfehlungen für Production

Füge Platzhalter ein wie [SYNC_RPS] die ich später mit echten Zahlen ersetze.
```

### 7.3 README für Reproduzierbarkeit

**Aufgabe:** Dokumentation für andere die Test wiederholen wollen

**Prompt für Code-Generierung:**

```
Erstelle ein ausführliches README.md für das gesamte Projekt mit:
1. Überblick was getestet wird
2. Prerequisites (Software, Versionen)
3. Setup-Anleitung (Schritt-für-Schritt)
4. Wie man Tests ausführt
5. Wie man Ergebnisse analysiert
6. Troubleshooting-Section
7. Struktur des Repositories

Verwende klare Sections und Code-Blocks.
```

---

## Phase 8: Optimierung & Erweiterte Tests (Optional)

### 8.1 Datenbank-Latenz simulieren

**Aufgabe:** Realistische Netzwerk-Verzögerungen testen

**Prompt für Code-Generierung:**

```
Zeige mir wie ich in meinen Test-Controllern eine künstliche Verzögerung von 50-100ms
einbauen kann (mit WAITFOR DELAY in SQL oder Thread.Sleep/Task.Delay in C#).
Erstelle Varianten der Controller: SlowSyncController und SlowAsyncController.
```

### 8.2 Connection-Pool Exhaustion Test

**Aufgage:** Verhalten bei erschöpftem Connection-Pool testen

**Prompt für Code-Generierung:**

```
Zeige mir wie ich den SQL Server Connection Pool auf 10 Verbindungen limitiere
(in Connection String). Erstelle ein k6 Script das 100 parallele Requests macht
um zu sehen wie sich sync vs async bei Pool-Exhaustion verhalten.
```

### 8.3 Memory-Leak Detection

**Aufgabe:** Memory-Verbrauch über längere Zeit überwachen

**Prompt für Code-Generierung:**

```
Erweitere mein monitoring-script um auch Memory-Dumps zu erstellen mit dotnet-dump.
Erstelle ein k6 Script das 30 Minuten lang konstant Last erzeugt.
Zeige wie ich danach nach Memory-Leaks suche.
```

---

## Phase 9: Cleanup & Archivierung

### 9.1 Ergebnisse archivieren

**Aufgabe:** Alle Test-Artefakte strukturiert speichern

**Struktur:**

```
performance-test-results/
├── raw-data/
│   ├── metrics-sync-*.csv
│   ├── metrics-async-*.csv
│   └── results-*.json
├── analysis/
│   ├── *.png (alle Grafiken)
│   └── performance-report.html
├── docs/
│   ├── KEY-FINDINGS.md
│   └── TEST-PROTOCOL.md
└── scripts/
    └── alle Python-Scripts
```

### 9.2 Datenbank cleanup

**Aufgabe:** Test-Datenbank aufräumen oder archivieren

**Prompt für Code-Generierung:**

```
Erstelle ein SQL-Script "cleanup.sql" das:
1. Alle Test-Orders löscht die während der Tests erstellt wurden
2. Die Datenbank zurücksetzt auf Ursprungszustand
3. Optional: Backup erstellt vor dem Cleanup
```

### 9.3 Repository finalisieren

**Aufgabe:** Git-Repository mit allen Artefakten erstellen

**Schritte:**

```bash
git init
git add .
git commit -m "Initial commit: Async vs Sync Performance Test"
git tag v1.0-test-results
```

---

## Erwartete Ergebnisse & Hypothesen

### Was wir erwarten zu sehen:

**Synchroner Code:**

- ❌ Thread-Pool wächst auf 100-200+ Threads
- ❌ Response-Times steigen exponentiell bei >200 Users
- ❌ Durchsatz plateaut früh (max ~500-800 RPS)
- ❌ Höhere Error-Rate bei Spitzenlast
- ❌ CPU-Zeit verschwendet durch Context-Switching

**Asynchroner Code:**

- ✅ Thread-Pool bleibt niedrig (~10-30 Threads)
- ✅ Response-Times bleiben relativ konstant
- ✅ Durchsatz skaliert linear weiter (>2000 RPS)
- ✅ Niedrige Error-Rate auch bei hoher Last
- ✅ Effizientere CPU-Nutzung

**Typische Verhältnisse:**

- 2-4x höherer Durchsatz (async vs sync)
- 5-10x weniger Threads benötigt
- 50-80% niedrigere P95 Response-Times bei hoher Last

---

## Checkliste vor dem Start

- [ ] .NET 10 SDK installiert
- [ ] SQL Server läuft und erreichbar
- [ ] dotnet-counters installiert (`dotnet tool list -g`)
- [ ] k6 installiert (`k6 version`)
- [ ] Python 3.x mit pandas, matplotlib installiert
- [ ] Mindestens 8GB RAM verfügbar
- [ ] Keine anderen resource-intensiven Programme laufen
- [ ] Firewall erlaubt localhost:5000
- [ ] Genug Disk Space für Logs/Metrics (~1-2 GB)

---

## Troubleshooting

### Problem: "Port already in use"

**Lösung:** Ändere Port in Properties/launchSettings.json oder töte Prozess

### Problem: dotnet-counters findet Prozess nicht

**Lösung:** `dotnet-counters ps` zeigt alle .NET Prozesse

### Problem: k6 "connection refused"

**Lösung:** Prüfe ob App läuft: `curl http://localhost:5000/api/sync/products`

### Problem: SQL Connection Timeout

**Lösung:** Erhöhe Timeout in Connection String: `Connection Timeout=60`

### Problem: Zu viele Threads (auch bei async)

**Lösung:** Prüfe ob wirklich async/await verwendet wird, nicht `.Result` oder `.Wait()`

---

## Nächste Schritte

Nach Abschluss dieses Plans hast du:

- ✅ Funktionierende Test-Anwendung
- ✅ Umfassende Performance-Metriken
- ✅ Visuelle Beweise für async Vorteile
- ✅ Reproduzierbaren Test-Setup
- ✅ Dokumentation & Report

**Empfohlene Erweiterungen:**

1. Gleiche Tests mit Entity Framework Core wiederholen
2. Tests mit unterschiedlichen DB-Latenzen (LAN vs WAN)
3. Microservice-Szenario (Service A ruft Service B)
4. Vergleich mit Dapper als ORM
5. Kubernetes/Docker Deployment Performance
