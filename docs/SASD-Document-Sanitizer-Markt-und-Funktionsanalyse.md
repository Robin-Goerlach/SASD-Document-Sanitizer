# SASD Document Sanitizer – Markt- und Funktionsanalyse

**Stand:** 26. August 2026  
**Zweck:** Funktionssammlung bestehender Werkzeuge zur Dokumentanonymisierung, Pseudonymisierung, Schwärzung und Dokumentbereinigung als Grundlage für die mögliche Konzeption eines **SASD Document Sanitizer**.

> **Hinweis:** Dieses Dokument ist eine technische Produkt- und Funktionsanalyse, keine Rechtsberatung. Aussagen wie „DSGVO-ready“, „GDPR-aligned“ oder „compliant“ werden, soweit sie von Herstellern stammen, als Herstellerangaben verstanden. Ob ein konkreter Arbeitsablauf rechtlich ausreichend ist, hängt vom Einzelfall ab.

---

## 1. Ausgangspunkt und Ziel der Analyse

Für die Verarbeitung eines Vertrags oder eines anderen vertraulichen Dokuments durch ein KI-System ist klassisches **Schwärzen** nur bedingt hilfreich. Zwar kann eine korrekt ausgeführte Schwärzung Informationen sicher entfernen, sie zerstört jedoch gleichzeitig Kontext. Eine KI kann einen Vertrag besser analysieren, wenn aus:

> Peter Müller, Musterstraße 17, 64283 Darmstadt

beispielsweise

> PERSON_1, ADRESSE_1, ORT_1

wird, anstatt:

> ███████████, █████████████████████████

Für einen auf KI-Nutzung ausgerichteten Sanitizer sind deshalb insbesondere folgende Fähigkeiten interessant:

1. automatische Erkennung personenbezogener und vertraulicher Informationen;
2. nachvollziehbare manuelle Prüfung der Erkennung;
3. konsistente Ersetzung durch Pseudonyme bzw. Platzhalter;
4. Erhalt der semantischen Struktur des Dokuments;
5. vollständig lokale Verarbeitung des Originals;
6. Entfernung versteckter Informationen und Metadaten;
7. sichere Ausgabe einer neuen Datei, ohne das Original zu verändern;
8. technische Verifikation, dass keine unerwünschten Originalinformationen zurückgeblieben sind;
9. optional kontrollierte Re-Identifizierung nach einer externen KI-Verarbeitung;
10. Protokollierung und Nachweis darüber, was erkannt und verändert wurde.

Diese Analyse betrachtet deshalb nicht nur klassische PDF-Schwärzungsprogramme, sondern auch Lösungen, die Pseudonymisierung, automatische PII-Erkennung, Offline-Verarbeitung oder Dokument-Sanitization anbieten.

---

# 2. Begriffe

## 2.1 Schwärzung / Redaction

Bei einer korrekten Schwärzung werden sensible Inhalte **dauerhaft aus der Zieldatei entfernt**. Ein schwarzes Rechteck, das lediglich über vorhandenem Text liegt, ist keine sichere Schwärzung.

Schwärzung ist besonders geeignet für:

- Veröffentlichung von Dokumenten;
- Akteneinsicht;
- Ausdruck;
- Herausgabe von Dokumentkopien;
- irreversible Entfernung einzelner Inhalte.

Für KI-Verarbeitung ist sie weniger ideal, weil der entfernte Inhalt keinen semantisch nutzbaren Ersatz erhält.

---

## 2.2 Pseudonymisierung

Bei der Pseudonymisierung wird ein Originalwert durch einen Ersatzwert ersetzt, beispielsweise:

- `Peter Müller` → `PERSON_1`
- `Lisa Müller` → `PERSON_2`
- `m.mueller@example.org` → `EMAIL_1`
- `DE12 3456 ...` → `IBAN_1`

Der Zusammenhang des Textes bleibt damit weitgehend erhalten.

Eine reversible Pseudonymisierung speichert zusätzlich eine geschützte Zuordnung:

```text
PERSON_1 -> Peter Müller
PERSON_2 -> Lisa Müller
EMAIL_1  -> m.mueller@example.org
```

Das ermöglicht später eine kontrollierte Re-Identifizierung.

**Wichtig:** Reversible Pseudonymisierung ist datenschutzrechtlich nicht dasselbe wie echte Anonymisierung.

---

## 2.3 Anonymisierung

Bei echter Anonymisierung soll eine Re-Identifizierung der betroffenen Person vernünftigerweise nicht mehr möglich sein. Ein Produkt, das reversible Tokens verwendet, kann technisch von „anonymize“ sprechen; aus DSGVO-Sicht handelt es sich bei reversibler Zuordnung jedoch typischerweise um **Pseudonymisierung**, nicht um endgültige Anonymisierung.

---

## 2.4 Sanitization / Dokumentbereinigung

Sanitization betrachtet nicht nur den sichtbaren Haupttext. Zu entfernen bzw. zu prüfen sind je nach Dateiformat unter anderem:

- Autor und andere Dokumenteigenschaften;
- Kommentare;
- Änderungsverfolgung;
- frühere Versionen;
- versteckter Text;
- Kopf- und Fußzeilen;
- Wasserzeichen;
- Custom XML;
- Anhänge;
- eingebettete Dateien und Objekte;
- Formulardaten;
- JavaScript;
- Aktionen und Links;
- versteckte PDF-Ebenen;
- eingebettete Suchindizes;
- nicht sichtbare oder überdeckte Objekte;
- EXIF-/Bildmetadaten;
- Signaturen und Signaturdaten;
- Dateipfade und Serverinformationen.

Für einen sicheren KI-Upload ist diese Schicht mindestens ebenso wichtig wie die Ersetzung sichtbarer Namen.

---

# 3. Berücksichtigte Programme und Systeme

Die folgende Analyse berücksichtigt primär diese Produkte bzw. Funktionen:

1. **Docuflair Mask Desktop**
2. **Docuflair Redact & Mask – Server**
3. **Omit Redact**
4. **Local PII Redaction**
5. **CaseGuard Studio**
6. **Adobe Acrobat Pro**
7. **PDF-XChange Editor**
8. **LibreOffice Redaction / Auto-Redact**
9. **Microsoft Word Document Inspector**

Dabei wurden Docuflair Desktop und Server getrennt betrachtet, weil sie dieselbe Grundidee mit deutlich unterschiedlichem Funktionsumfang umsetzen.

Die ersten vier Produkte sind für einen möglichen SASD Document Sanitizer besonders interessant, weil sie über klassisches manuelles Schwärzen hinausgehen. CaseGuard ist vor allem bei automatischer Erkennung und Massendokumentverarbeitung interessant. Acrobat, PDF-XChange, LibreOffice und Word liefern wichtige Referenzfunktionen für sichere Dokumentbereinigung und Formatbesonderheiten.

---

# 4. Funktionsmatrix

Legende:

- **✅** = in den ausgewerteten Herstellerunterlagen ausdrücklich dokumentiert
- **◐** = eingeschränkt, nur in bestimmter Edition oder nur indirekt vorhanden
- **—** = in den ausgewerteten Herstellerunterlagen nicht als entsprechende Funktion gefunden; dies ist kein Beweis, dass eine Funktion technisch unmöglich ist

| Funktion | Docuflair Mask Desktop | Docuflair Server | Omit Redact | Local PII Redaction | CaseGuard Studio | Acrobat Pro | PDF-XChange | LibreOffice | Word Inspector |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Lokale Dokumentverarbeitung | ✅ | ✅ On-Prem | ✅ | ✅ | ✅ | ✅ Desktop | ✅ Desktop | ✅ | ✅ |
| Betrieb ohne Cloud für Kernfunktion | ✅ | ✅ | ✅ | ✅ | ✅/◐ je AI-Modell | ✅ | ✅ | ✅ | ✅ |
| Air-Gap-tauglicher Betrieb | ◐ | ✅ On-Prem | ✅ | ✅ | ✅ | ◐ | ◐ | ✅ | ✅ |
| Automatische PII-Erkennung | ✅ | ✅ | ✅ | ✅ | ✅ | ◐ Muster/Suche | ◐ Muster/Suche | ◐ Auto-Redact | — |
| Namen erkennen | ✅ | ✅ | ✅ | ✅ | ✅ AI | — automatisch | — semantisch | nur definierte Ziele | — |
| Adressen erkennen | ✅ | ✅ | ✅ | ✅/Kategorien | ✅ AI | — automatisch | — semantisch | per Regel/Ziel | — |
| E-Mail erkennen | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ Muster | ✅ Muster | ✅ vordefinierte Muster | — |
| Telefonnummer erkennen | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ Muster | ✅ Muster | ✅ vordefinierte Muster | — |
| IBAN/Bankdaten | ✅ | ✅ | ✅ | ◐ | ✅ | ◐ Muster | per Regex | per Regex | — |
| IDs/Kennnummern | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ Muster, localeabhängig | ✅ Muster/Regex | ✅/Regex | — |
| Regex / eigene Muster | ✅ | ✅ | ✅ | ✅ | ✅ | ◐ Patterns | ✅ | ✅ | — |
| Wortlisten / Exact Match | ✅ | ✅ | ✅/Policies | ✅ | ✅ Search Lists | ✅ Suche | ✅ Wortlisten | ✅ Targets | — |
| Ausnahmeliste / Whitelist | ✅ | ✅ | ◐ Policy | ◐ Custom Profile | ◐ Listen | — | — | — | — |
| OCR | ✅ | ✅ | ✅ | — für textbasierte Inputs angegeben | ✅ | ✅ Acrobat OCR separat | ✅ | ◐ via LO/Import | — |
| Scans/Bilder als Quelle | ✅ | ✅ | ✅ | — Schwerpunkt Textdokumente | ✅ | ✅ | ✅ | ✅ | — |
| Manuelle Trefferprüfung | ✅ | ✅ | ✅ optional | ✅ Preview | ✅ | ✅ | ✅ | ✅ | ✅ Ergebnisse |
| Treffer kategorisieren | ✅ | ✅ | ✅ | ✅ | ✅ | ◐ | ◐ | über Targets | nach Datentyp der Prüfung |
| Konfidenz-/Risikobewertung | ◐ Erkennungsprofile | ◐ | „Fast/Accuracy“ | Messwerte/Profile | AI-Erkennung | — | — | — | — |
| Pseudonyme statt Balken | ✅ | ✅ | ✅ Tokens | ✅ Tokens | — | — | ◐ Overlay/Replace, nicht Mapping-System | — | — |
| Konsistente Pseudonyme | ✅ | ✅ | ✅ Tokens/Vault | ✅ nummerierte Tokens | — | — | — | — | — |
| Dokumentübergreifend stabile Pseudonyme | ✅ | ✅ | ◐ Vault | nicht klar dokumentiert | — | — | — | — | — |
| Reversible Pseudonymisierung | ✅ | ✅ | ✅ Vault | — | — | — | — | — | — |
| Re-Identifizierung | ✅ | ✅ | ✅ | — | — | — | — | — | — |
| Original↔Pseudonym-Mapping | ✅ intern | ✅ + CSV/JSON | ✅ AES-256 Vault | — | — | — | — | — | — |
| Originaldatei unverändert lassen | ✅ Arbeitskopie | ✅ | ✅ ausdrücklich | ✅ Ausgabe separat | ✅ Projektworkflow | ✅ neue Datei empfohlen | ✅ möglich | ✅ Quelle bleibt | ✅ Kopie empfohlen |
| Ausgabe wieder als Office-Datei | ✅ | ◐ | formatabhängig | ❌ Ausgabe TXT dokumentiert | ◐ Export | PDF | PDF | PDF | DOCX bleibt DOCX |
| PDF-Ausgabe | ✅ | ✅ | ✅ | — TXT | ✅ | ✅ | ✅ | ✅ | via Word möglich |
| Batch-Verarbeitung | — Desktop | ✅ | ✅ Ordner | ✅ | ✅ | ✅ Action Wizard | ✅ PDF-Tools | ◐ Ziele wiederverwendbar | — |
| CLI | — | ✅ Utility/REST | ✅ | — | — öffentlich nicht zentral | — | ✅ PDF-Tools/Automatisierung | ✅ UNO/CLI allgemein | — |
| REST-API | — | ✅ | — | — | — | — | — | — | — |
| Audit Trail | — Desktop | ✅ | ✅ HTML Report | — | ✅ Gründe/Reports | — | — | — | — |
| Rollen/Berechtigungen | — | ✅ RBAC | Enterprise Policies | — | ✅ Enterprise/Team | — | — | — | — |
| Freigabe-Workflow | — | ✅ | optional Review | Benutzerprüfung | ✅ Workflow | manuell | manuell | manuell | manuell |
| Metadatenbereinigung | ◐ Export | ✅ | ◐ Convert angekündigt / Redact-Report | — | ◐ | ✅ | ✅ Sanitize | durch Pixel-PDF teilweise entschärft | ✅ |
| Kommentare/Revisionen bereinigen | ◐ formatabhängig | ✅/Export | ◐ | — | ◐ | ✅ PDF-Kommentare | ✅ Sanitize | PDF-Neuerzeugung | ✅ |
| Anhänge/eingebettete Daten prüfen | ◐ | ✅ | ◐ | — | ◐ | ✅ | ✅ Sanitize | nicht Kernfunktion | Word Inspector teilweise |
| Wasserzeichen | ✅ | ✅ | — | — | ✅ | ✅ Redaction Overlay | ✅ | — | findet/entfernt Wasserzeichen |
| Direkte KI-Anbindung | ✅ optional | ◐ Workflow | Clipboard-Schutz für KI | ausdrücklich als Vorbereitung | — | — | — | — | — |
| Geschützten Inhalt an KI senden | ✅ | möglich im Workflow | ✅ über bereinigtes Copy/Paste | manuell | manuell | manuell | manuell | manuell | manuell |
| KI-Antwort lokal re-identifizieren | ✅ | ✅ | ✅ bei Token-Text prinzipiell | — | — | — | — | — | — |
| Fail-closed-Konzept | — ausdrücklich | ◐ Warnungen/Workflow | ✅ ausdrücklich | — | — | — | — | — | — |
| Keine Telemetrie | nicht als Hauptclaim | On-Prem abhängig | ✅ ausdrücklich | ✅ ausdrücklich | lokale Dateiverarbeitung | — | — | — | — |

---

# 5. Detailanalyse der einzelnen Programme

# 5.1 Docuflair Mask Desktop

## 5.1.1 Charakter

Docuflair Mask Desktop ist eine lokale Arbeitsplatzanwendung für Windows und macOS. Sie ist für einzelne Dokumente vorgesehen und kombiniert Schwärzung mit echter **Pseudonymisierungsfunktion**.

Nach Herstellerangaben laufen Erkennung, OCR, Schwärzung, Pseudonymisierung und Export lokal. Eine Internetverbindung wird nach der Lizenzaktivierung nur benötigt, wenn der optionale KI-Assistent benutzt wird.

Für unseren Anwendungsfall ist dies aktuell eine der wichtigsten Referenzlösungen.

## 5.1.2 Dokumentimport

Unterstützt werden laut Hersteller unter anderem:

- PDF;
- Word;
- Excel;
- PowerPoint;
- OpenDocument;
- Text;
- EML;
- MSG;
- HTML;
- PNG;
- JPEG;
- TIFF;
- Scans.

Damit wird nicht nur PDF als Endformat betrachtet, sondern ein deutlich breiterer Dokumentfluss.

## 5.1.3 OCR

Die Desktop-Version beinhaltet lokale OCR.

Dokumentierte Eigenschaften:

- 18 OCR-Sprachen;
- Verarbeitung vollständig lokal;
- Verarbeitung von Scans und Fotos;
- Anzeige der OCR-Erkennungen;
- keine GPU erforderlich;
- CPU-basierte Verarbeitung.

Für einen Sanitizer ist die Möglichkeit wichtig, nicht nur eine unsichtbare OCR-Textebene zu erzeugen, sondern dem Benutzer anzeigen zu können, **welcher Text tatsächlich erkannt wurde**.

## 5.1.4 Automatische PII-Erkennung

Docuflair beschreibt seine Erkennung als regelbasiert und deterministisch.

Genannt werden unter anderem:

- Namen;
- Adressen;
- IBAN;
- E-Mail-Adressen;
- Telefonnummern;
- Datumsangaben;
- Steuernummern;
- weitere nationale Kennnummern.

Es existieren mehrere Erkennungsprofile:

- Schnell;
- Standard;
- Tief;
- Erweitert bzw. einzeln konfigurierbare Suchmuster.

Die Engine nutzt laut Hersteller insbesondere:

- Muster;
- Prüfsummen;
- Wortlisten;
- nationale Erkennungsregeln.

Das ist bemerkenswert, weil Docuflair gerade **nicht ausschließlich auf eine schwer nachvollziehbare LLM-Blackbox setzt**.

## 5.1.5 Manuelle Erkennung und Korrektur

Der Benutzer kann:

- einzelne Wörter markieren;
- alle Vorkommen eines Wortes markieren;
- Wortfolgen markieren;
- ganze Bereiche markieren;
- Sätze oder Absätze behandeln;
- Rechtecke für nicht-textuelle Informationen setzen;
- Unterschriften, Stempel und Fotos behandeln;
- Einträge in ein Wörterbuch übernehmen;
- die Aktion eines Eintrags ändern.

Damit folgt die Anwendung einem sinnvollen Prinzip:

> automatische Erkennung erzeugt Vorschläge, der Mensch behält die Kontrolle.

## 5.1.6 Wörterbuch

Das Wörterbuch ist eine zentrale Stärke des Systems.

Ein Eintrag kann beispielsweise enthalten:

- Originalbegriff;
- Ersetzung/Pseudonym;
- Aktion;
- Typ;
- Stil;
- Toleranz;
- Aktiv-/Inaktiv-Status.

Mögliche Typen sind in der Serverdokumentation unter anderem:

- Wort;
- Wortpaar;
- regulärer Ausdruck;
- regulärer Ausdruck für eine ganze Zeile.

Interessant ist die **Toleranz für OCR- oder Tippfehler**. Dadurch kann beispielsweise eine geringfügig falsch erkannte Schreibweise trotzdem derselben Regel zugeordnet werden.

## 5.1.7 Ausnahmeliste

Docuflair besitzt zusätzlich das Gegenstück zum Wörterbuch: eine Ausnahmeliste.

Beispiel:

- ein Firmenname wird fälschlich als Personenname erkannt;
- der Benutzer nimmt ihn in die Ausnahmeliste auf;
- spätere automatische Läufe lassen ihn unangetastet.

Für einen produktiven Sanitizer ist diese Funktion sehr wichtig, weil automatische Erkennung ohne lernbare Ausnahmen schnell lästig wird.

## 5.1.8 Pseudonymisierung

Statt Informationen zu vernichten, können sie durch Ersatzwerte ersetzt werden.

Beispiel:

```text
Original:
Andreas Lehnhardt unterschreibt den Vertrag.

Pseudonymisiert:
Ibrahim Siebendar unterschreibt den Vertrag.
```

oder funktionaler:

```text
PERSON_1 unterschreibt den Vertrag.
```

Dokumentierte Eigenschaften:

- Pseudonyme statt schwarzer Balken;
- Kontext bleibt lesbar;
- gleiche Person kann dokumentübergreifend dasselbe Pseudonym erhalten;
- Zuordnung wird lokal gespeichert;
- kontrollierte Re-Identifizierung.

Gerade für KI-Verarbeitung ist das ein erheblicher Vorteil gegenüber Schwärzung.

## 5.1.9 Re-Identifizierung

Ein pseudonymisiertes Dokument kann zusammen mit seinem passenden Vorgang lokal wieder in Originalwerte zurückgeführt werden.

Das eröffnet einen interessanten KI-Arbeitsablauf:

```text
Original
   ↓
lokale Pseudonymisierung
   ↓
KI erhält nur Pseudonyme
   ↓
KI erzeugt Analyse/Text
   ↓
lokale Re-Identifizierung der KI-Ausgabe
```

Damit muss die externe KI die realen Personendaten zu keinem Zeitpunkt erhalten.

## 5.1.10 Ausgabe

Mögliche Ausgaben:

- geschützte PDF-Kopie;
- Office-Dokument im Originalformat;
- Ersatznamen als echter Text;
- Direktdruck;
- optionales Wasserzeichen.

Dass Pseudonyme in Office-Dateien wieder als **echter Text** geschrieben werden können, ist für KI-Workflows wertvoller als ein rein bildbasierter PDF-Export.

## 5.1.11 Direkte KI-Anbindung

Mask Desktop besitzt einen optionalen KI-Assistenten.

Dabei gelten laut Hersteller Schutzmechanismen:

- nur die bereits geschützte Fassung wird übertragen;
- Übertragung benötigt explizite Bestätigung;
- bei Dokumenten ohne Schutzmaßnahmen erfolgt eine zusätzliche Warnung;
- eigener API-Schlüssel des Anwenders;
- API-Schlüssel wird lokal verschlüsselt gespeichert;
- verschiedene KI-Anbieter möglich;
- Originalwerte können in Antworten anschließend lokal wieder eingeblendet werden.

Diese Integration kommt unserer Idee eines **Privacy Gateway vor KI-Systemen** sehr nahe.

## 5.1.12 Einschränkungen gegenüber der Serverversion

Die Desktop-Version besitzt laut Produktvergleich nicht:

- Mehrbenutzerprojekte;
- Rollenmodell;
- serverseitige Freigabeprozesse;
- umfassenden Audit-Trail;
- REST-API;
- zentrale Warteschlangen;
- Massenexport großer Bestände.

---

# 5.2 Docuflair Redact & Mask – Server

Die Serverversion erweitert das Desktop-Konzept zu einer Organisationsplattform.

## 5.2.1 Betrieb

Möglichkeiten:

- On-Premises;
- Windows- oder Linux-Server;
- Weboberfläche;
- Private-Cloud-Variante laut Herstellerangebot;
- mandantenfähige Nutzung.

## 5.2.2 Projektbasierter Workflow

Der dokumentierte Workflow führt unter anderem durch:

1. Upload;
2. Dokumentverarbeitung;
3. automatische PII-Erkennung;
4. Überprüfung im Viewer;
5. Wörterbuch-/Regelanwendung;
6. Freigabe;
7. Export.

## 5.2.3 Rollen und Rechte

Die Serverlösung bietet:

- Benutzer;
- Gruppen;
- Rollen;
- Mandanten;
- rollenbasierte Zugriffskontrolle;
- abgestufte Downloadrechte.

Dokumentierte Downloadstufen umfassen beispielsweise:

- vollständiger Download;
- nur PDF;
- nur geschützte Fassung;
- kein Download.

## 5.2.4 Wörterbuch und Pseudonymmapping

Zusätzlich zur Desktop-Funktion gibt es zentrale Verwaltung.

Funktionen:

- projektweites Wörterbuch;
- Ausnahmeliste;
- Wort/Wortpaar;
- Regex;
- Zeilen-Regex;
- OCR-/Tippfehlertoleranz;
- Aktivieren/Deaktivieren von Regeln;
- JSON-Import;
- JSON-Export;
- Übernahme aus anderen Projekten;
- Original↔Pseudonym-Mapping als CSV bzw. JSON;
- Import von Personennamen aus Active Directory;
- automatische Pseudonymvorschläge;
- Warnung bei mehrdeutiger Pseudonymzuordnung.

## 5.2.5 Bereichsregeln

Feste Bereiche können projektweit behandelt werden.

Beispiel:

- Briefkopf;
- standardisiertes Adressfeld;
- immer gleiche Formularposition;
- Seitenfuß mit interner Kennung.

Das ist für wiederkehrende Dokumentvorlagen effizient.

## 5.2.6 Audit und Integrität

Dokumentierte Funktionen umfassen:

- Dokumentverlauf;
- Versionierung;
- System-Audit-Log;
- Mandantenverlauf;
- Integritätsprüfung mit SHA-256;
- dokumentierte Freigaben.

## 5.2.7 Aufbewahrung und Legal Hold

Die Plattform besitzt Funktionen für:

- projektbezogene Löschregeln;
- Aufbewahrungsfristen;
- Papierkorb;
- Legal Hold;
- Sperre vorzeitiger Löschung.

Das geht deutlich über einen Desktop-Sanitizer hinaus, liefert aber gute Anforderungen für eine mögliche Enterprise-Ausbaustufe.

## 5.2.8 Verschlüsselung

Dokumentiert sind unter anderem:

- optionale Verschlüsselung der Dokumentablage;
- Masterkey;
- verschlüsselte Speicherung sensibler Einstellungen und Kennwörter.

## 5.2.9 Automatisierung

Die Serverversion bietet:

- REST-API;
- API-Schlüssel;
- Warteschlangen;
- Massenimport;
- Massenexport;
- Kommandozeilenwerkzeug;
- Importer;
- Exporter;
- Monitoring-/Health-Endpunkte.

Dies macht die Lösung auch für automatisierte Dokument-Pipelines geeignet.

---

# 5.3 Omit Redact

## 5.3.1 Charakter und Status

Omit Redact ist zum Untersuchungszeitpunkt als **Beta** verfügbar und verfolgt sehr konsequent einen Local-Only-Ansatz.

Der Hersteller nennt:

- keine Cloud;
- kein Benutzerkonto;
- keine Telemetrie;
- Offline-Betrieb;
- Originaldateien werden nicht verändert;
- neue Ausgabedateien werden erzeugt;
- Fail-closed-Philosophie.

Für einen SASD Sanitizer ist Omit deshalb konzeptionell sehr interessant.

## 5.3.2 Eingabe

Dokumentiert sind unter anderem:

- Text;
- E-Mail;
- CSV;
- Excel;
- PDF;
- Bilder;
- OCR;
- ganze Ordner;
- Zwischenablage;
- Audio innerhalb der Produktsuite.

## 5.3.3 Einzeldateien und Batch

Der Benutzer kann:

- eine Datei bearbeiten;
- einen ganzen Ordner verarbeiten;
- Massenvorgänge ausführen;
- die Engine über CLI in Pipelines verwenden.

Der Hersteller beschreibt die gleiche Engine für Einzel- und Batchverarbeitung.

## 5.3.4 Automatische Erkennung

Omit gruppiert Treffer nach Typ, beispielsweise:

- Person;
- E-Mail;
- IBAN;
- IDs;
- weitere PII-Kategorien.

Der Hersteller unterscheidet Erkennungsstufen bzw. Modelle, unter anderem:

- Fast;
- Accuracy.

Omit veröffentlicht eigene Benchmarkwerte. Diese sind als **Herstellerbenchmarks** zu behandeln und nicht als unabhängige Validierung.

## 5.3.5 Review

Treffer werden gruppiert angezeigt.

Der Benutzer kann:

- erkannte Treffer bestätigen;
- False Positives entfernen;
- vollständig automatisch arbeiten.

Damit lässt sich sowohl ein „One Click“- als auch ein kontrollierter Review-Prozess abbilden.

## 5.3.6 Fail-closed

Omit hebt ausdrücklich ein Fail-closed-Prinzip hervor.

Die Idee:

> Bei Unsicherheit lieber nicht unbemerkt eine möglicherweise sensible Ausgabe erzeugen.

Ein echter Sanitizer sollte daraus eine noch präzisere technische Regel ableiten:

- unsichere Treffer markieren;
- Export ggf. blockieren;
- Benutzerentscheidung verlangen;
- finalen Leak-Test durchführen.

## 5.3.7 Reversible Tokens / Vault

Omit kann Informationen durch Tokens ersetzen und diese Zuordnung in einem Vault speichern.

Beispiel:

```text
Robin Meier -> PERSON_1
```

Die Originalwerte können später wiederhergestellt werden.

Der Hersteller spricht teilweise von „anonymize“. Da eine Re-Identifizierung über den Vault möglich ist, sollte diese Funktion in einer SASD-Terminologie klar als **reversible Pseudonymisierung** bezeichnet werden.

## 5.3.8 Vault-Schutz

Omit gibt für den Vault AES-256 an.

Für einen Sanitizer ergeben sich daraus Anforderungen wie:

- Mapping niemals unverschlüsselt neben der Exportdatei speichern;
- Vault getrennt vom pseudonymisierten Dokument behandeln;
- Benutzerzugriff kontrollieren;
- optional automatische Löschfristen;
- sicherer Schlüssel-/Passwortschutz.

## 5.3.9 Audit

Jeder Lauf erzeugt laut Hersteller einen HTML-Bericht.

Protokolliert werden beispielsweise:

- Redaction;
- Pseudonymisierung;
- De-Pseudonymisierung;
- Anzahl veränderter Stellen;
- Zeitpunkte.

Das ist eine starke Referenzfunktion für Nachvollziehbarkeit.

## 5.3.10 Clipboard Guard / „Protect“

Besonders interessant ist die Zwischenablagefunktion.

Die Idee:

1. Benutzer kopiert Text;
2. Omit überprüft ihn lokal;
3. personenbezogene Daten werden ersetzt;
4. erst der bereinigte Text gelangt beispielsweise in ChatGPT, Copilot, Gemini oder Claude.

Damit wird nicht nur der Datei-Upload geschützt, sondern auch der häufige **Copy-and-Paste-Datenabfluss**.

Für einen SASD Document Sanitizer wäre eine optionale spätere Zwischenablagefunktion sehr interessant.

## 5.3.11 Deployment

Dokumentiert:

- Windows 10/11;
- Offline-Installer;
- keine Telemetrie;
- Offline-Lizenzschlüssel;
- Enterprise Policy Controls angekündigt bzw. angeboten;
- Volume-/Site-Lizenzierung;
- CLI;
- macOS zum Untersuchungszeitpunkt angekündigt.

---

# 5.4 Local PII Redaction

## 5.4.1 Charakter

Local PII Redaction ist eine Windows-Desktop-Anwendung mit einem sehr klaren Ziel:

> PII lokal entfernen, bevor Mitarbeiter Inhalte an kommerzielle KI-Systeme weitergeben.

Diese Positionierung entspricht dem gedachten SASD-Anwendungsfall sehr direkt.

## 5.4.2 Local-only-Konzept

Dokumentiert sind:

- kein Cloud-Upload;
- keine Telemetrie;
- kein Sign-in;
- keine Cloud-Aktivierung;
- keine automatischen Updates;
- keine Runtime-Netzwerkaufrufe;
- Offline-Lizenzdateien;
- manuell durch IT ausrollbare Updates;
- Betrieb kann per Firewall überprüft werden.

Dieser „Beweisbarkeit durch Netzsperre“-Ansatz ist als Vertrauensmerkmal bemerkenswert.

## 5.4.3 Eingabeformate

Dokumentiert sind textbasierte:

- PDF;
- DOCX;
- TXT;
- Markdown.

Mehrere Dokumente können gemeinsam hinzugefügt werden.

## 5.4.4 Ausgabe

Eine wichtige Einschränkung:

Die Produktseite beschreibt für den aktuellen Workflow **redigierte TXT-Ausgaben**.

Damit eignet sich das Programm primär dafür, den **Textinhalt** eines Dokuments sicher für KI-Nutzung bereitzustellen. Das ursprüngliche Layout eines Vertrages wird damit nicht in derselben Weise erhalten wie bei Docuflair.

Für den SASD Sanitizer wäre deshalb die Erhaltung von DOCX/PDF-Struktur ein wichtiges Differenzierungsmerkmal.

## 5.4.5 PII-Kategorien

In den veröffentlichten Evaluationen erscheinen unter anderem:

- ID;
- URL;
- Username;
- IP-Adresse;
- Account Number;
- Password;
- Full Name;
- Email;
- City;
- Phone;
- Organisation;
- Job Area;
- Product;
- Publication.

Das zeigt, dass die Lösung nicht nur offensichtliche personenbezogene Daten betrachtet, sondern auch semantische Entitäten.

## 5.4.6 Profile

Es gibt:

- Strict;
- benutzerdefinierte Profile.

Profile können für unterschiedliche Arbeitsbereiche definiert werden, beispielsweise:

- Lehre;
- Forschung;
- Recht;
- HR;
- operative Aufgaben.

Dadurch muss beispielsweise ein Datum nicht zwingend in jedem Workflow anonymisiert werden.

## 5.4.7 Eigene Regeln

Das Produkt unterstützt laut Beschreibung zusätzlich:

- benutzerdefinierte exakte Begriffe;
- reguläre Ausdrücke.

Das ist wichtig für organisationsspezifische Informationen, die ein allgemeines PII-Modell nicht kennen kann.

## 5.4.8 Tokenbasierte Ersetzung

Das gezeigte Prinzip ist semantisch sinnvoll:

```text
Amira Patel
→ [NAME_1]

Chatsworth Medical Centre
→ [ORGANISATION_1]

12 April 2026
→ [DATE_1]
```

Damit bleibt ein Text für eine KI analysierbar.

Eine dokumentierte reversible Mapping-/Re-Identifizierungsfunktion wie bei Docuflair oder Omit wurde in den ausgewerteten Produktinformationen nicht gefunden.

---

# 5.5 CaseGuard Studio

## 5.5.1 Charakter

CaseGuard Studio ist eine umfangreiche Windows-Anwendung für Redaction über sehr viele Medientypen hinweg.

Die Software adressiert unter anderem:

- Dokumente;
- Bilder;
- Video;
- Audio.

Für unseren Zweck ist primär die Dokumentfunktion relevant.

## 5.5.2 Unterstützte Dokumentformate

Der Hersteller nennt unter anderem:

- PDF;
- DOC;
- DOCX;
- PPT;
- PPTX;
- PPS;
- PPSX;
- XLS;
- XLSX;
- CSV;
- XMP.

Zusätzlich werden zahlreiche Bild-, Audio- und Videoformate unterstützt.

## 5.5.3 Betriebsmodell

CaseGuard ist lokal installiert.

Dokumentiert sind:

- Windows 10/11;
- On-Premises-Verarbeitung;
- Offline-Schlüssel;
- Air-Gap-Einsatz;
- lokales AI-Modell;
- alternativ Cloud-AI für bestimmte Funktionen.

Wichtig: CaseGuard unterscheidet zwischen lokalem und Cloud-Modell. Bei Verwendung des lokalen Modells bleiben entsprechende Daten auf dem Gerät. Bestimmte Online-Funktionen können dagegen externe Dienste verwenden.

## 5.5.4 Find & Redact

Der Benutzer kann:

- einzelne Wörter suchen;
- Phrasen suchen;
- ein einzelnes Vorkommen bearbeiten;
- alle Vorkommen bearbeiten.

## 5.5.5 Search Lists

Wiederverwendbare Suchlisten können erstellt werden.

Eigenschaften:

- Exact Match;
- Whole Word;
- Case Sensitive;
- Wildcards;
- Kategorien;
- Redaction Reason;
- wiederverwendbare Listen.

Das ist für wiederkehrende Vertragsparteien, interne Personen oder organisationsspezifische Begriffe interessant.

## 5.5.6 Pattern Detection

Unterstützt werden vordefinierte und eigene Muster.

Beispiele:

- E-Mail;
- Telefonnummer;
- Social Security Number;
- ZIP/Postal Patterns;
- Kreditkarteninformationen;
- eigene Regular Expressions.

## 5.5.7 AI Search / AI Document Analysis

Die KI kann PII-Kategorien im Dokument erkennen.

In Herstellerunterlagen werden unter anderem genannt:

- Namen;
- Telefonnummern;
- Adressen;
- E-Mail;
- SSN;
- Kreditkarteninformationen;
- Bankinformationen;
- Benutzernamen;
- Passnummern;
- URLs;
- Organisationsnamen;
- weitere Kategorien.

Der Benutzer kann Sprache und zu analysierende Seiten festlegen.

## 5.5.8 OCR

OCR dient dazu, Scans bzw. nicht durchsuchbare Dokumente maschinenlesbar zu machen.

OCR kann auch in Bulk-Prozessen eingesetzt werden.

## 5.5.9 AI Image

CaseGuard kann Bilder innerhalb eines Dokuments automatisch erkennen und bearbeiten.

Das ist relevant für:

- Unterschriften;
- Ausweisbilder;
- Logos;
- Screenshots;
- eingebettete Bildinhalte.

## 5.5.10 Manuelle Redaction

Möglich sind:

- frei positionierte Redaction-Bereiche;
- Text;
- Grafiken;
- ganze Seiten;
- Farben zur Kategorisierung;
- Redaction Reasons.

## 5.5.11 Redaction Reasons

Eine interessante Compliance-Funktion:

Jeder Änderung kann ein Grund zugeordnet werden.

Beispielsweise:

- personenbezogene Daten;
- medizinische Daten;
- Bankdaten;
- nicht freizugebende interne Information.

Eigene Reason-Sets sind möglich.

Für einen Sanitizer könnte daraus ein **Reason/Policy-System** entstehen.

## 5.5.12 Templates

Eine Redaction-Konfiguration kann als Template gespeichert und auf strukturell gleichartige Dokumente angewendet werden.

Besonders nützlich für:

- Formulare;
- standardisierte Verträge;
- Rechnungen;
- Behördenformulare;
- HR-Dokumente.

## 5.5.13 Bulk Processing

CaseGuard besitzt umfangreiche Batch-Funktionen.

Dokumentiert:

- beliebig viele Dateien in einem Lauf;
- Find & Redact in Bulk;
- OCR in Bulk;
- Templates in Bulk;
- Watermarks in Bulk;
- AI-basierte Verarbeitung.

## 5.5.14 Grenzen für unseren Anwendungsfall

In den ausgewerteten offiziellen Unterlagen wurde keine mit Docuflair/Omit vergleichbare **reversible Pseudonymisierung mit stabilem Original↔Pseudonym-Mapping** gefunden.

CaseGuard ist deshalb vor allem als Referenz für:

- Erkennung;- Review;
- OCR;
- Batch;
- Templates;
- Audit-/Reason-Funktionen

interessant.

---

# 5.6 Adobe Acrobat Pro

Acrobat Pro ist kein spezialisierter KI-Pseudonymisierer, aber eine wichtige Referenz für **PDF-Sanitization**.

## 5.6.1 Sichtbare Redaction

Acrobat kann:

- Text markieren;
- Bilder markieren;
- ganze Seiten markieren;
- Markierungen vor dem Anwenden prüfen;
- Redaction dauerhaft anwenden.

## 5.6.2 Suche

„Find Text and Redact“ unterstützt:

- einzelnes Wort;
- Phrase;
- mehrere Wörter/Phrasen;
- Muster.

Treffer können vor dem Anwenden ausgewählt werden.

## 5.6.3 Redaction Codes und Overlay Text

Acrobat kann statt eines neutralen Balkens Text bzw. Codes in der Redaction-Fläche darstellen.

Beispiele:

```text
[PERSONAL DATA]
[GDPR]
[CONFIDENTIAL]
```

Das ist allerdings kein vollwertiges Pseudonym-Mapping-System.

## 5.6.4 Sanitize Document

Dies ist für einen SASD Sanitizer besonders wichtig.

Acrobat unterscheidet zwischen:

- sichtbarer Redaction;
- Entfernung versteckter Informationen.

Zu den von Adobe genannten potenziell sensiblen Inhalten gehören:

- Metadaten;
- eingebettete Inhalte;
- Dateianhänge;
- Scripts;
- versteckte Ebenen;
- eingebettete Suchindizes;
- Formulardaten;
- Kommentare;
- Markups;
- versteckte Daten früherer Speicherstände;
- verdeckter Text;
- verdeckte Bilder;
- nicht referenzierte Daten;
- Links;
- Actions;
- JavaScript;
- überlappende Objekte;
- Lesezeichen;
- Signaturfelder und Formularaktionen;
- gelöschte oder zugeschnittene Inhalte.

Eine professionelle Sanitization-Engine sollte eine vergleichbar breite Prüfliste besitzen.

## 5.6.5 Stärken

- etablierte PDF-Engine;
- sichere dauerhafte Redaction;
- umfangreiche Hidden-Content-Prüfung;
- Such- und Pattern-Funktionen;
- gute PDF-spezifische Abdeckung.

## 5.6.6 Grenzen für KI-Pseudonymisierung

Nicht als Kernfunktionen dokumentiert:

- semantische automatische Personenerkennung wie `Peter Müller`;
- stabile Pseudonyme;
- verschlüsseltes Mapping;
- Re-Identifizierung;
- KI-Antwort-Re-Identifizierung.

---

# 5.7 PDF-XChange Editor

PDF-XChange Editor ist insbesondere unter Windows eine interessante technische Referenz.

## 5.7.1 Redaction

Funktionen:

- Bereiche markieren;
- ausgewählte Redactions anwenden;
- alle Redactions anwenden;
- Farben;
- Overlay-Text;
- Schriftart;
- Schriftgröße;
- Ausrichtung;
- wiederholter Overlay-Text.

Aktuelle Versionen bieten außerdem verschiedene Darstellungsarten wie:

- Standardfläche;
- Blur;
- stärkeren Blur;
- Pixelation;
- stärkere Pixelation.

Für sichere Anonymisierung muss dabei zwischen bloßer Darstellung und tatsächlichem Entfernen des zugrunde liegenden Inhalts unterschieden werden. Die eigentliche Redaction-Funktion entfernt nach Herstellerangaben den zugrunde liegenden Inhalt.

## 5.7.2 Find and Redact

Unterstützt:

- einzelnes Wort;
- Phrase;
- mehrere Wörter/Phrasen;
- Groß-/Kleinschreibung;
- Whole Word;
- Regular Expressions;
- gespeicherte Wortlisten;
- geladene Wortlisten;
- vordefinierte Pattern;
- eigene Pattern.

Vordefinierte Muster umfassen unter anderem:

- Telefonnummern;
- Kreditkartennummern;
- Social Security Numbers;
- E-Mail;
- Datumsangaben.

## 5.7.3 Objekttext ersetzen

Bemerkenswert ist, dass bei objektbasiertem Text – etwa in Kommentaren – gefundener Text:

- gelöscht oder
- durch definierten Text ersetzt

werden kann.

Dies ist jedoch noch kein konsistentes, dokumentweites Pseudonymisierungssystem.

## 5.7.4 Sanitize Document

PDF-XChange besitzt eine eigene Sanitization-Funktion.

Der Benutzer kann auswählen, welche Dokumentbestandteile bereinigt werden sollen. Zusätzlich kann bei bestimmten Sanitization-Verfahren eine Rasterisierungsauflösung festgelegt werden.

## 5.7.5 Batch / PDF-Tools

Mit PDF-Tools können Abläufe aus mehreren Aktionen zusammengesetzt werden.

Ein „Find and Redact“-Workflow kann beispielsweise enthalten:

1. Eingabedateien auswählen;
2. Find and Redact;
3. Dokumenteigenschaften verändern;
4. Datei speichern;
5. Ergebnis anzeigen.

Batch- und Multi-Thread-Verarbeitung sind vorgesehen.

Das ist eine gute Referenz für eine spätere **Pipeline Engine**.

---

# 5.8 LibreOffice Redaction / Auto-Redact

LibreOffice ist besonders interessant, weil es kostenlos, Open Source und lokal einsetzbar ist.

## 5.8.1 Grundprinzip

Writer-, Calc- oder Impress-Dokumente werden für die Redaction als Arbeitskopie an Draw übergeben.

Das Original bleibt unverändert.

## 5.8.2 Manuelle Werkzeuge

Verfügbar:

- Rechteck-Redaction;
- Freeform-Redaction;
- Vorschau;
- schwarzer Export;
- weißer Export.

Beim finalen Export werden die geschützten Bereiche als Pixel ausgegeben. Der ursprüngliche redigierte Inhalt ist in der resultierenden PDF nicht mehr selektierbar.

## 5.8.3 Auto-Redact

LibreOffice besitzt eine oft übersehene automatische Redaction.

Ziele können als Regeln definiert werden.

Typen:

- Text;
- Regular Expression;
- Predefined Pattern.

Vordefinierte Patterns können beispielsweise typische Informationen wie:

- Kreditkartennummern;
- E-Mail-Adressen;
- weitere standardisierte Daten

erkennen.

## 5.8.4 Wiederverwendbare Targets

Auto-Redact-Ziele können:

- angelegt;
- bearbeitet;
- gelöscht;
- gespeichert;
- geladen

werden.

Die Target-Liste kann als JSON gespeichert und in andere Dokumente übernommen werden.

## 5.8.5 Stärken

- kostenlos;
- Open Source;
- vollständig lokal;
- keine Cloud erforderlich;
- Text/Regex/Pattern;
- Writer/Calc/Impress;
- sichere pixelbasierte PDF-Ausgabe;
- Original bleibt erhalten.

## 5.8.6 Grenzen

Für unseren Zweck fehlen vor allem:

- semantische automatische Namens-/Organisationserkennung;
- konsistente Pseudonyme;
- Re-Identifizierung;
- Mapping-Vault;
- moderner Review-Workflow;
- Audit Trail;
- systematische Hidden-Content-/Leak-Prüfung über alle Quellformate;
- Erhalt eines editierbaren pseudonymisierten DOCX mit Ersatztext.

LibreOffice ist deshalb eher eine sehr gute **Schwärzungs- und Regelreferenz** als ein fertiges Privacy Gateway für KI.

---

# 5.9 Microsoft Word – Document Inspector

Der Document Inspector ist kein Anonymisierungsprogramm. Er ist trotzdem eine sehr wichtige Referenz, weil er zeigt, welche Informationen in einer DOCX-Datei außerhalb des sichtbaren Haupttextes stecken können.

## 5.9.1 Kommentare und Überarbeitungen

Word kann prüfen bzw. entfernen:

- Kommentare;
- Änderungsmarkierungen aus „Änderungen nachverfolgen“;
- Dokumentversionsinformationen;
- Freihandanmerkungen.

Diese Daten können Namen von Bearbeitern und frühere Textstände offenlegen.

## 5.9.2 Dokumenteigenschaften und persönliche Informationen

Prüfbare Informationen umfassen unter anderem:

- Autor;
- Betreff;
- Titel;
- Benutzername;
- Name des letzten Bearbeiters;
- Dokumentserverinformationen;
- Verwaltungsrichtlinien;
- Content-Type-Informationen;
- E-Mail-Kopfzeilen;
- Routing-/Review-Informationen;
- Vorlagenname;
- weitere benutzerdefinierte Eigenschaften.

## 5.9.3 Kopf- und Fußzeilen

Geprüft werden:

- Kopfzeilen;
- Fußzeilen;
- Wasserzeichen.

Ein Sanitizer darf personenbezogene Daten dort nicht übersehen.

## 5.9.4 Hidden Text

Word erkennt Text, der explizit mit dem Schriftattribut „ausgeblendet“ versehen ist.

Microsoft weist aber selbst darauf hin, dass nicht jede Form unsichtbaren Textes erkannt wird, beispielsweise weißer Text auf weißem Hintergrund.

Daraus folgt eine wichtige Anforderung:

> Ein SASD Leak Scanner darf sich nicht ausschließlich auf die vom Quellprogramm bereitgestellten „Hidden“-Flags verlassen.

## 5.9.5 Custom XML

DOCX-Dateien können benutzerdefinierte XML-Daten enthalten. Word kann diese erkennen und entfernen.

Für einen eigenen Sanitizer muss deshalb das **gesamte OOXML-Paket** untersucht werden, nicht nur `word/document.xml`.

## 5.9.6 Nicht sichtbare Objekte

Word kann bestimmte unsichtbar formatierte Objekte erkennen. Microsoft dokumentiert aber auch Grenzen, beispielsweise bei Objekten, die lediglich durch andere Objekte verdeckt werden.

## 5.9.7 Konsequenz für einen SASD Sanitizer

Eine DOCX-Prüfung sollte mindestens alle relevanten ZIP-/OOXML-Komponenten untersuchen:

```text
[Content_Types].xml
_rels/
docProps/
word/document.xml
word/header*.xml
word/footer*.xml
word/comments*.xml
word/footnotes.xml
word/endnotes.xml
word/people.xml
word/settings.xml
word/customXml/
word/embeddings/
word/media/
word/_rels/
```

Zusätzlich müssen Beziehungen zu eingebetteten Objekten, externen Links und Medien geprüft werden.

---

# 6. Besonders wertvolle Funktionen für einen SASD Document Sanitizer

Aus der Konkurrenzanalyse lassen sich folgende Funktionsgruppen ableiten.

## 6.1 Import

Mindestens:

- DOCX;
- PDF mit Textebene;
- Scan-PDF;
- TXT;
- Markdown;
- Bilder.

Später:

- XLSX;
- PPTX;
- ODT/ODS/ODP;
- EML;
- MSG;
- HTML.

---

## 6.2 Erkennungs-Engine

Mehrstufig statt ausschließlich KI:

### Stufe A – deterministische Erkennung

- E-Mail;
- Telefonnummer;
- IBAN;
- Kreditkartennummer;
- Steuer-ID;
- IP-Adresse;
- URL;
- Datumswerte;
- Kundennummern;
- Aktenzeichen;
- Kennzeichen;
- benutzerdefinierte Regex.

### Stufe B – Wörterbücher

- deutsche Vornamen;
- Nachnamen;
- Ortsnamen;
- Straßenbegriffe;
- organisationsinterne Personen;
- bekannte Kunden/Lieferanten;
- benutzerdefinierte Wörterbücher.

### Stufe C – Kontextregeln

Beispiele:

```text
Herr <NAME>
Frau <NAME>
geboren am <DATE>
wohnhaft <ADDRESS>
vertreten durch <NAME>
Ansprechpartner <NAME>
Kontoinhaber <NAME>
IBAN <IBAN>
```

### Stufe D – lokale NER

Lokale Named Entity Recognition für:

- Person;
- Organisation;
- Ort;
- Adresse;
- Datum;
- Funktion/Rolle;
- Produkt;
- sonstige sensible Entitäten.

### Stufe E – optionale lokale KI

Ein lokales Sprachmodell könnte schwierige Kontextfälle klassifizieren, sollte aber **nicht die einzige Erkennungsschicht** sein.

---

# 6.3 Entity Resolution

Eine der wichtigsten Funktionen fehlt bei vielen klassischen Tools.

Der Sanitizer sollte erkennen, dass:

```text
Peter Müller
Herr Müller
P. Müller
Herr Peter Müller
Müller
```

möglicherweise dieselbe Person bezeichnen.

Gleichzeitig muss er unterscheiden können:

```text
Peter Müller
Lisa Müller
```

obwohl beide denselben Nachnamen besitzen.

Mögliche Informationsquellen:

- Titel;
- Vorname;
- Geschlechtshinweis im Text;
- Vertragsrolle;
- Adresse;
- E-Mail;
- räumliche Nähe im Dokument;
- vorherige sichere Zuordnungen;
- Benutzerbestätigung.

---

# 6.4 Konsistente Pseudonymisierung

Vorgeschlagene Modi:

### Neutral

```text
PERSON_1
PERSON_2
ORGANISATION_1
ADDRESS_1
EMAIL_1
IBAN_1
```

### Lesbar

```text
Person A
Person B
Unternehmen A
Adresse A
```

### Synthetisch

```text
Peter Müller -> Thomas Berger
Lisa Müller  -> Claudia Weber
```

Der neutrale Modus ist technisch am eindeutigsten. Synthetische Ersatznamen erhalten dagegen natürlichere Texte für Sprachmodelle.

---

# 6.5 Relationship Preservation

Nicht nur Werte, sondern Beziehungen müssen erhalten bleiben.

Original:

```text
Peter Müller vermietet die Wohnung an Lisa Müller.
Herr Müller übergibt Frau Müller am 1. Oktober die Schlüssel.
```

Pseudonymisiert:

```text
PERSON_1 vermietet die Wohnung an PERSON_2.
PERSON_1 übergibt PERSON_2 am DATE_1 die Schlüssel.
```

Das ist für KI-Analyse wesentlich wertvoller als Schwärzung.

---

# 6.6 Whitelist und Exceptions

Notwendig:

- „diesen Begriff niemals ersetzen“;
- „diesen Firmennamen stehen lassen“;
- „dieses Datum ist nicht personenbezogen“;
- projektspezifische Whitelist;
- globale Whitelist;
- einmalige Ausnahme;
- persistente Ausnahme.

---

# 6.7 Custom Detection Rules

Benutzer bzw. Administrator sollten definieren können:

- exakte Begriffe;
- Regex;
- Prüfziffern;
- Präfixe;
- Kontextregeln;
- eigene Entity-Kategorien;
- eigene Ersetzungsstrategie.

---

# 6.8 Review UI

Trefferliste beispielsweise:

| Status | Fundstelle | Typ | Konfidenz | Aktion | Ersatz |
|---|---|---|---:|---|---|
| ✓ | Peter Müller | PERSON | 98 % | Pseudonymisieren | PERSON_1 |
| ✓ | Musterstraße 17 | ADDRESS | 99 % | Pseudonymisieren | ADDRESS_1 |
| ? | Müller GmbH | ORGANISATION | 71 % | Prüfen | ORGANISATION_1 |
| ✗ | Darmstadt | LOCATION | 55 % | Behalten | — |

Wünschenswert:

- Sprung zur Fundstelle;
- farbliche Kategorien;
- „alle gleichen Treffer“;
- „nur diesen Treffer“;
- „als gleiche Person zusammenführen“;
- „als verschiedene Personen trennen“;
- Whitelist;
- Regel aus Auswahl erstellen.

---

# 6.9 Strict / Balanced / Custom Profiles

Nach Vorbild vorhandener Produkte:

## Strict

Maximale Datenminimierung. Lieber mehr ersetzen als eine Identifikation riskieren.

## Balanced

Personenbezogene Daten entfernen, aber fachlichen Kontext möglichst erhalten.

## AI Contract Review

Speziell für Verträge:

- Parteien pseudonymisieren;
- Adressen pseudonymisieren;
- Kontaktinformationen pseudonymisieren;
- Bankdaten pseudonymisieren;
- konkrete Vertragsbeträge optional erhalten;
- Fristen und Vertragsdaten optional erhalten;
- Unternehmensnamen konfigurierbar;
- Vertragsrollen erhalten.

## Custom

Jede Kategorie separat ein-/ausschaltbar.

---

# 6.10 Reversible Vault

Optionaler lokaler Vault:

- verschlüsselte Original↔Pseudonym-Zuordnung;
- getrennt von der Exportdatei;
- Passwort-/Key-Schutz;
- keine Originaldaten in Logdateien;
- optional automatische Löschung;
- Export des Mappings nur bewusst;
- Audit über Re-Identifizierungen.

---

# 6.11 Re-Identifizierung von KI-Ergebnissen

Sehr wertvolle Funktion:

```text
1. Sanitizer:
   Peter Müller -> PERSON_1

2. Upload:
   Nur PERSON_1 geht an die KI.

3. KI:
   "PERSON_1 sollte insbesondere § 4 prüfen."

4. Sanitizer:
   "Peter Müller sollte insbesondere § 4 prüfen."
```

Dabei verlässt der Originalname den lokalen Rechner nicht.

---

# 6.12 Clipboard Guard

Nach dem Omit-Prinzip könnte eine spätere Funktion prüfen:

- kopierten Text;
- eingefügte E-Mail-Inhalte;
- Browser-Paste;
- Chat-Paste.

Vor dem Einfügen in eine externe Anwendung könnte ein Dialog erscheinen:

```text
3 sensible Angaben erkannt:

[✓] Peter Müller          -> PERSON_1
[✓] peter@example.org     -> EMAIL_1
[✓] DE12 3456 ...         -> IBAN_1

[Bereinigten Text kopieren]
[Abbrechen]
```

Ein automatisches unbemerktes Umschreiben der Zwischenablage sollte vermieden werden; die Benutzerkontrolle ist wichtig.

---

# 6.13 Metadaten- und Hidden-Content-Sanitizer

Nach Acrobat, PDF-XChange und Word sollte ein SASD Sanitizer explizit prüfen.

## PDF

- Document Info;
- XMP;
- Anhänge;
- Kommentare;
- Formulardaten;
- Formularaktionen;
- JavaScript;
- Links und Actions;
- versteckte Ebenen;
- eingebettete Dateien;
- eingebettete Suchindizes;
- nicht sichtbarer Text;
- überdeckte Objekte;
- gelöschte/zugeschnittene Inhalte;
- Signaturen;
- eingebettete Medien.

## DOCX

- Core Properties;
- Extended Properties;
- Custom Properties;
- Kommentare;
- Tracked Changes;
- Autoreninformationen;
- Header;
- Footer;
- Footnotes;
- Endnotes;
- Custom XML;
- Embedded Objects;
- externe Beziehungen;
- Hyperlinks;
- Bilder und Bildmetadaten;
- versteckter Text;
- Vorlagenbezüge;
- Dokumentserverinformationen;
- Macro/VBA bei DOCM.

---

# 6.14 Verification Engine / Leak Test

Dies ist aus Sicht dieser Analyse eines der stärksten möglichen Differenzierungsmerkmale.

Nach dem Export wird die **Ausgabedatei erneut vollständig analysiert**.

Beispiel:

```text
FINAL VERIFICATION

[PASS] Original-Personenname "Peter Müller" nicht gefunden
[PASS] Original-E-Mail nicht gefunden
[PASS] Original-IBAN nicht gefunden
[PASS] Keine Kommentare
[PASS] Keine Track-Changes-Daten
[PASS] Keine benutzerdefinierten XML-Personendaten
[PASS] Keine eingebetteten Dateien
[PASS] Keine verdächtigen Metadaten

[WARN] "Herr Müller" möglicherweise verbleibende Referenz auf PERSON_1
[FAIL] Originalwert in word/header2.xml gefunden
```

Bei `FAIL` sollte der Export im strengen Modus **nicht freigegeben** werden.

---

# 6.15 Fail-Closed Export

Ein möglicher Sicherheitsmodus:

```text
Exportstatus: BLOCKIERT

Grund:
2 nicht bestätigte Treffer mit hoher Sensitivität.
1 Originalwert im versteckten Dokumentinhalt gefunden.

Das Dokument wurde nicht als "Sanitized" freigegeben.
```

Das wäre sicherer als ein Tool, das nach einem Verarbeitungslauf grundsätzlich eine scheinbar fertige Datei ausgibt.

---

# 6.16 Audit Report

Automatisch erzeugbarer Bericht:

- Quelldatei-Hash;
- Ausgabedatei-Hash;
- Datum/Uhrzeit;
- Sanitizer-Version;
- verwendetes Profil;
- aktivierte Erkennungsregeln;
- Anzahl erkannter Entities;
- Anzahl bestätigter Entities;
- Anzahl verworfener False Positives;
- Kategorien;
- Art der Ersetzung;
- Ergebnis der Hidden-Content-Prüfung;
- Ergebnis des Leak-Tests;
- Re-Identifizierungsstatus;
- keine Klartext-PII im normalen Auditbericht.

Optional könnte ein separat geschützter Detailbericht existieren.

---

# 7. Vergleich nach dem eigentlichen KI-Anwendungsfall

## 7.1 Für „Dokument zum Drucken oder Veröffentlichen“

Besonders geeignet:

- Adobe Acrobat Pro;
- PDF-XChange Editor;
- LibreOffice;
- CaseGuard;
- Docuflair Redact.

Hier ist irreversible Schwärzung sinnvoll.

## 7.2 Für „Vertrag an eine KI geben, Kontext erhalten“

Besonders interessant:

1. **Docuflair Mask Desktop / Mask Server**
2. **Omit Redact**
3. **Local PII Redaction**

Docuflair ist hierbei funktional besonders komplett, weil Pseudonymisierung und Re-Identifizierung einschließlich KI-Workflow ausdrücklich vorgesehen sind.

Omit ist konzeptionell besonders interessant durch:

- Offline-First;
- Vault;
- Audit;
- CLI;
- Batch;
- Clipboard Guard;
- Fail-closed.

Local PII Redaction ist interessant durch:

- extrem klaren AI-Preprocessing-Anwendungsfall;
- lokale Verarbeitung;
- einfache Profile;
- semantische PII-Kategorien.

Seine aktuelle TXT-Ausgabe ist für layouttreue Vertragsverarbeitung allerdings ein deutlicher Nachteil.

## 7.3 Für „keine Daten irgendwohin senden“

Besonders konsequent dokumentiert:

- Omit;
- Local PII Redaction;
- Docuflair Mask Desktop;
- CaseGuard mit lokalem/offline Modell;
- LibreOffice.

Bei CaseGuard muss bewusst zwischen lokalem und Cloud-AI-Modell unterschieden werden.

---

# 8. Was die bestehenden Produkte unterschiedlich gut lösen

## Docuflair

**Stärkste Punkte:**

- Pseudonymisierung;
- stabile Zuordnungen;
- Re-Identifizierung;
- breite Dateiformate;
- Office-Ausgabe;
- OCR;
- deterministische Erkennung;
- Wörterbuch/Ausnahmen;
- direkter KI-Workflow;
- Serverausbau mit Enterprise-Funktionen.

## Omit

**Stärkste Punkte:**

- Local-only als Grundprinzip;
- Vault;
- Audit Report;
- Batch;
- CLI;
- Clipboard Guard;
- Fail-closed;
- einfache Überprüfbarkeit der Offline-Aussage.

## Local PII Redaction

**Stärkste Punkte:**

- sehr direkter Fokus auf sichere KI-Nutzung;
- einfache Bedienidee;
- Profile;
- lokale Verarbeitung;
- semantische Kategorien;
- exakte Begriffe und Regex.

**Größte erkennbare Einschränkung:**

- aktueller Workflow exportiert bereinigten Text als TXT und erhält damit das Ursprungsdokument nicht vollständig.

## CaseGuard

**Stärkste Punkte:**

- sehr breite automatische Erkennung;
- OCR;
- Dokument/Bild/Audio/Video;
- Search Lists;
- Redaction Reasons;
- Templates;
- Batch;
- Air-Gap;
- lokale und Cloud-AI auswählbar.

## Acrobat Pro

**Stärkste Punkte:**

- gründliche PDF-Sanitization;
- versteckte Inhalte;
- PDF-spezifische Sicherheit;
- etablierter Workflow.

## PDF-XChange

**Stärkste Punkte:**

- leistungsfähige Suche;
- Regex;
- Wortlisten;
- Sanitize;
- Batch-Pipelines;
- gute Windows-Desktop-Integration.

## LibreOffice

**Stärkste Punkte:**

- kostenlos/Open Source;
- vollständig lokal;
- Auto-Redact;
- Regex;
- wiederverwendbare JSON-Targets;
- sichere pixelbasierte PDF-Ausgabe.

## Word Document Inspector

**Stärkste Punkte:**

- zeigt sehr gut die versteckten Gefahren von Office-Dokumenten;
- Kommentare;
- Track Changes;
- Versionen;
- Autorinformationen;
- Header/Footer;
- Wasserzeichen;
- Hidden Text;
- Custom XML.

---

# 9. Mögliche Differenzierung eines SASD Document Sanitizer

Ein neues Produkt wäre wenig interessant, wenn es lediglich eine weitere Oberfläche zum Zeichnen schwarzer Rechtecke wäre.

Eine sinnvolle Produktidee wäre stattdessen:

> **Local-first Privacy Gateway für Dokumente vor KI- und externer Verarbeitung**

Kernpunkte:

1. vollständig lokale Analyse;
2. deterministische Erkennung plus lokale NER;
3. transparente Erklärung jedes Treffers;
4. konsistente Pseudonymisierung;
5. Entity Resolution;
6. Beziehungserhalt;
7. verschlüsselter optionaler Mapping-Vault;
8. Re-Identifizierung von KI-Antworten;
9. DOCX- und PDF-Sanitization;
10. Format- und Layout-Erhalt;
11. erneute vollständige Analyse der Ausgabedatei;
12. Fail-closed;
13. Audit Report;
14. keine Cloudpflicht;
15. keine Telemetrie als mögliche Produktvorgabe;
16. Batch und CLI in späterer Ausbaustufe;
17. Clipboard Guard als spätere Ergänzung.

Besonders interessant wäre eine Kombination, die in dieser Form bei keinem der betrachteten Produkte vollständig zusammenkommt:
```text
Docuflair:
Pseudonymisierung + Re-Identifizierung + Office-Erhalt

Omit:
Fail-Closed + Vault + Audit + Clipboard + CLI

Acrobat/PDF-XChange:
gründliche Hidden-Content-Sanitization

Word:
DOCX-interne Leak-Erkennung

CaseGuard:
Search Lists + Templates + Batch + Reasons

Local PII Redaction:
extrem einfacher AI-Preprocessing-Workflow

SASD:
diese Konzepte in einem transparenten Local-First-Workflow
+ abschließender unabhängiger Leak-Test
```

---

# 10. Vorläufige Priorisierung für einen möglichen SASD-Prototyp

## Muss in einer ersten brauchbaren Version vorhanden sein

- DOCX-Import;
- textbasierter PDF-Import;
- TXT/Markdown;
- exakte Suchbegriffe;
- Regex;
- E-Mail;
- Telefon;
- IBAN;
- Datum;
- IP;
- URL;
- einfache Namens-/Organisations-Erkennung;
- Review-Oberfläche;
- konsistente Tokens;
- Whitelist;
- Custom Rules;
- neues Ausgabedokument, Original niemals verändern;
- DOCX-Metadatenbereinigung;
- PDF-Metadatenbereinigung soweit technisch unterstützt;
- Leak-Test gegen alle ersetzten Originalwerte;
- Exportbericht.

## Sehr wichtig für den nächsten Ausbau

- OCR;
- lokale NER;
- Entity Resolution;
- verschlüsselter Mapping-Vault;
- Re-Identifizierung;
- semantische Vertragsrollen;
- Batch;
- Profile;
- Template-Regeln;
- detaillierte Hidden-Content-Prüfung;
- SHA-256-Integritätsnachweise.

## Später / Enterprise

- Clipboard Guard;
- CLI;
- REST-API;
- Watch Folder;
- Rollen/Rechte;
- Freigaben;
- Audit-System;
- zentrale Policies;
- AD/LDAP-Import;
- Massenbetrieb;
- DMS-Connectoren;
- zentrale On-Prem-Servervariante.

---

# 11. Quellen und untersuchte Herstellerinformationen

Abruf bzw. Prüfung: **26.08.2026**

## Docuflair

- Docuflair Mask Desktop  
  https://www.docuflair.com/de/pages/produkte/mask-desktop.html

- Docuflair Mask – Pseudonymisierung  
  https://www.docuflair.com/de/pages/produkte/pseudonymisierung.html

- Docuflair Redact & Mask Dokumentation  
  https://docs.docuflair.com/en/redact/

- Wörterbuch und Ausnahmeliste  
  https://docs.docuflair.com/en/redact/mandanten-admin/schwaerzung-und-pseudonymisierung-verwalten/

- Wörterbuch, Ausnahmen und Erkennung  
  https://docs.docuflair.com/en/redact/grundlagen/regeln-und-profile/

- DSGVO und Compliance – Funktionsbeschreibung  
  https://docs.docuflair.com/en/redact/grundlagen/dsgvo/

- Utilities  
  https://docs.docuflair.com/de/redact/utilities/

- System REST API  
  https://docs.docuflair.com/en/redact/system-admin/system-rest-api/

## Omit

- Omit Systems / Omit Redact  
  https://omitsys.com/

Die untersuchte Produktseite enthält insbesondere Angaben zu Offline-Verarbeitung, Batch, CLI, Audit Report, Vault, reversiblen Tokens und Clipboard-Schutz.

## Local PII Redaction

- Local PII Redaction  
  https://localpiiredaction.com/

Die Produktseite dokumentiert insbesondere Offline-Betrieb, Profile, PII-Kategorien, Batch-Import und TXT-Ausgabe.

## CaseGuard

- CaseGuard FAQ  
  https://caseguard.com/faqs/

- Document Redaction Guide  
  https://caseguard.com/help-center/manual/document-redaction-guide/

- Toolbar / Document Tools  
  https://caseguard.com/help-center/manual/toolbar-overview/

- Search Lists  
  https://caseguard.com/help-center/manual/create-redaction-lists/

- Pattern Detection  
  https://caseguard.com/help-center/manual/pattern-based-redaction/

- Bulk Processing  
  https://caseguard.com/help-center/manual/bulk-processing-overview/

- Bulk Find & Redact  
  https://caseguard.com/help-center/manual/bulk-find-and-redact/

- Bulk Template Redaction  
  https://caseguard.com/help-center/manual/bulk-template-pdf-redaction/

- Offline / Local AI  
  https://caseguard.com/help/manual-advanced-redaction-settings/how-to-effortlessly-switch-between-online-and-offline-ai-models-in-caseguard-studio/

## Adobe Acrobat

- Redact and Sanitize PDFs  
  https://helpx.adobe.com/acrobat/desktop/protect-documents/redact-pdfs/redacting-sanitizing.html

- Sanitize PDFs  
  https://helpx.adobe.com/acrobat/desktop/protect-documents/redact-pdfs/sanitize.html

- Types of Redactable Data  
  https://helpx.adobe.com/acrobat/desktop/protect-documents/redact-pdfs/redactable-data.html

- Search and Redact Text  
  https://helpx.adobe.com/in/acrobat/desktop/protect-documents/redact-pdfs/redact-text.html

## PDF-XChange

- PDF-XChange Editor – Redacting Pages and Sanitizing Documents  
  https://help.pdf-xchange.com/pdfxe11/redacting-pages-and-sanitizing-documents.html

- PDF-XChange Features Overview  
  https://help.pdf-xchange.com/pdfxt11/features-overview.html

- PDF-Tools Find and Redact  
  https://help.pdf-xchange.com/pdfxp10/find-and-redact_t_2.html

## LibreOffice

- LibreOffice Redaction  
  https://help.libreoffice.org/latest/en-US/text/shared/guide/redaction.html

- LibreOffice Automatic Redaction  
  https://help.libreoffice.org/latest/en-GB/text/shared/guide/auto_redact.html

- LibreOffice Writer Guide 25.2  
  https://books.libreoffice.org/en/WG252/WG252-WriterGuide.pdf

## Microsoft Word

- Microsoft Support – Entfernen ausgeblendeter Daten und persönlicher Informationen mit der Dokumentprüfung  
  https://support.microsoft.com/de-DE/Office/collab-files/remove-hidden-data-and-personal-information-by-inspecting-documents-presentations-or-workbooks

---

# 12. Fazit

Der Markt besitzt bereits mehrere ernsthafte Lösungen. Die grundlegende Idee eines lokalen Dokument-Sanitizers ist daher **nicht neu**.

Für den speziellen Anwendungsfall **„Dokument sicher an eine KI übergeben und dabei den fachlichen Kontext erhalten“** sind jedoch nicht alle Redaction-Produkte gleich gut geeignet.

Die interessantesten vorhandenen Konzepte sind:

- **Docuflair:** konsistente Pseudonymisierung und Re-Identifizierung;
- **Omit:** Local-only, Vault, Audit, Fail-closed und Clipboard-Schutz;
- **Local PII Redaction:** einfacher AI-Preprocessing-Workflow;
- **CaseGuard:** umfassende Erkennung, Templates und Batch;
- **Acrobat/PDF-XChange:** gründliche PDF-Sanitization;
- **Word:** Aufdeckung von Office-spezifischem Hidden Content;
- **LibreOffice:** offene, lokale und regelbasierte Redaction.

Ein möglicher SASD Document Sanitizer sollte deshalb **nicht primär als Schwärzungsprogramm** gedacht werden. Der attraktivere Ansatz wäre ein lokales, nachvollziehbares und überprüfbares **Privacy Gateway**:

```text
Dokument
   ↓
Extraktion + OCR
   ↓
PII/Confidential Detection
   ↓
Entity Resolution
   ↓
Human Review
   ↓
konsistente Pseudonymisierung
   ↓
Metadata/Hidden-Content Sanitization
   ↓
Export
   ↓
unabhängiger Leak-Test
   ↓
Freigabe für externe KI
   ↓
optional lokale Re-Identifizierung des Ergebnisses
```

Der **abschließende Leak-Test** erscheint dabei als besonders sinnvolle Sicherheitsfunktion: Nicht nur darauf vertrauen, dass die erste Verarbeitung korrekt war, sondern die erzeugte Datei wie ein potentiell unsicheres Fremddokument **noch einmal vollständig untersuchen**.

Damit würde der Schwerpunkt von „Informationen verdecken“ zu **„nachweisbar eine sichere Arbeitskopie für externe Verarbeitung erzeugen“** verschoben.