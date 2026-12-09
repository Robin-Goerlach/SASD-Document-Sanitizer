# Lastenheft – SASD Document Sanitizer

**Projekt:** SASD Document Sanitizer  
**Dokumenttyp:** Lastenheft  
**Version:** 0.1 (Arbeitsstand)  
**Stand:** 26. August 2026  
**Status:** Entwurf zur fachlichen Abstimmung  
**Organisation:** SASD – Scientific & Software Development

---

## 1. Zweck des Dokuments

Dieses Lastenheft beschreibt die fachlichen Anforderungen an den **SASD Document Sanitizer**.

Das Produkt soll vertrauliche und personenbezogene Inhalte in Dokumenten **lokal erkennen, nachvollziehbar prüfen, konsistent pseudonymisieren bzw. anonymisieren und technisch bereinigen**, bevor die Dokumente an externe Systeme, insbesondere KI-Dienste wie ChatGPT, Claude, Copilot oder vergleichbare Dienste, weitergegeben werden.

Das Lastenheft beschreibt bewusst **was** das Produkt leisten soll und **welche fachlichen Qualitäts- und Sicherheitsziele** erreicht werden müssen. Konkrete technische Architekturentscheidungen, Bibliotheken, Programmiersprachen, Datenbanktechnologien, UI-Frameworks und Implementierungsdetails sind nicht Bestandteil dieses Dokuments und gehören in ein späteres Pflichtenheft bzw. Architekturdokument.

---

# 2. Ausgangssituation

Verträge, Personalunterlagen, Korrespondenz, Gutachten, Angebote, Rechnungen, Bewerbungsunterlagen und viele andere geschäftliche Dokumente enthalten personenbezogene oder vertrauliche Informationen.

Gleichzeitig besteht ein zunehmender praktischer Bedarf, solche Dokumente mit KI-Systemen zu analysieren, beispielsweise um:

- Verträge zusammenzufassen;
- problematische Klauseln zu finden;
- Fristen zu extrahieren;
- Unterschiede zwischen Vertragsversionen zu erklären;
- juristische oder technische Texte verständlich zusammenzufassen;
- Formulierungen zu verbessern;
- strukturierte Informationen aus Dokumenten zu gewinnen;
- Fragen zu einem Dokument beantworten zu lassen.

Eine manuelle Schwärzung ist für diesen Zweck häufig unbefriedigend. Sie entfernt zwar Informationen, zerstört aber zugleich semantische Zusammenhänge.

Beispiel:

```text
Peter Müller vermietet die Wohnung an Lisa Müller.
Herr Müller übergibt Frau Müller am 1. Oktober die Schlüssel.
```

Eine klassische Schwärzung könnte daraus machen:

```text
███████████ vermietet die Wohnung an ███████████.
██████████ übergibt ███████████ am 1. Oktober die Schlüssel.
```

Für eine KI bleibt zwar die Satzstruktur sichtbar, die Beziehung der beteiligten Personen kann aber verloren gehen.

Eine strukturierte Pseudonymisierung wäre wesentlich hilfreicher:

```text
PERSON_1 vermietet die Wohnung an PERSON_2.
PERSON_1 übergibt PERSON_2 am DATE_1 die Schlüssel.
```

Das Ziel des SASD Document Sanitizer ist daher nicht primär das optische Schwärzen, sondern die Erstellung einer **fachlich verwertbaren, datenschutzbewussten und technisch überprüften Arbeitskopie**.

---

# 3. Produktvision

Der SASD Document Sanitizer soll ein **lokales Privacy Gateway für Dokumente** werden.

Der gewünschte Grundablauf lautet:

```text
Originaldokument
      ↓
lokale Analyse
      ↓
Erkennung sensibler Inhalte
      ↓
menschliche Prüfung
      ↓
konsistente Pseudonymisierung / Anonymisierung
      ↓
Bereinigung von Metadaten und versteckten Inhalten
      ↓
Export einer neuen Arbeitskopie
      ↓
unabhängiger Leak-Test
      ↓
Freigabe
      ↓
externe Verarbeitung, z. B. durch KI
```

Optional soll ein geschützter lokaler Zuordnungsspeicher eine spätere Re-Identifizierung ermöglichen:

```text
PERSON_1 → Peter Müller
PERSON_2 → Lisa Müller
```

Dadurch kann beispielsweise eine KI-Antwort lokal wieder in den Originalkontext zurückgeführt werden, ohne dass die realen Identitäten vorher an den externen Dienst übermittelt wurden.

---

# 4. Leitprinzipien

Der SASD Document Sanitizer soll sich an folgenden fachlichen Grundprinzipien orientieren.

## 4.1 Local First

Originaldokumente und Originalwerte sollen standardmäßig den lokalen Rechner bzw. die kontrollierte lokale Umgebung nicht verlassen.

Eine Cloud-Verarbeitung darf nicht Voraussetzung für die Kernfunktionen sein.

---

## 4.2 Pseudonymisierung vor Schwärzung

Für Dokumente, die anschließend durch eine KI oder einen Menschen inhaltlich weiterverarbeitet werden sollen, ist eine konsistente semantische Ersetzung grundsätzlich gegenüber einer reinen optischen Schwärzung zu bevorzugen.

Schwärzung bleibt dort sinnvoll, wo keine semantisch brauchbare Ersetzung möglich oder gewünscht ist, beispielsweise:

- handschriftliche Unterschriften;
- biometrische Bildinformationen;
- bestimmte Fotos;
- Siegel;
- Stempel;
- nicht interpretierbare Bildbereiche;
- Informationen, die endgültig entfernt werden sollen.

---

## 4.3 Mensch bleibt Kontrollinstanz

Automatische Erkennung darf den Benutzer unterstützen, aber nicht darüber hinwegtäuschen, dass Erkennung fehlerhaft sein kann.

Vor dem Export muss der Benutzer erkennen können:

- was gefunden wurde;
- warum es gefunden wurde;
- welcher Kategorie der Treffer zugeordnet ist;
- welche Aktion vorgesehen ist;
- wodurch der Wert ersetzt wird;
- welche Treffer unsicher sind.

---

## 4.4 Fail Closed statt „Best Effort und trotzdem exportieren“

Wenn der Sanitizer relevante Unsicherheiten oder verbliebene Originalwerte erkennt, soll ein strenger Betriebsmodus den Export bzw. die Freigabe blockieren können.

Ein Dokument soll nicht allein deshalb als „sicher“ gelten, weil die erste Erkennungsrunde abgeschlossen wurde.

---

## 4.5 Verification after Transformation

Die erzeugte Ausgabedatei soll **nach** der Pseudonymisierung und Bereinigung erneut vollständig untersucht werden.

Der Sanitizer soll damit nicht nur behaupten, dass er sensible Informationen entfernt hat, sondern diese Aussage technisch soweit möglich überprüfen.

---

## 4.6 Original bleibt unverändert

Der Sanitizer darf Originaldateien nicht überschreiben.

Jeder Verarbeitungsvorgang erzeugt eine neue Arbeits- bzw. Exportdatei.

---

## 4.7 Transparenz

Das Produkt soll nachvollziehbar machen, welche Regeln und Erkennungsverfahren zu einem Treffer geführt haben.

Eine rein undurchsichtige Blackbox-Erkennung ist nicht ausreichend.

---

## 4.8 Datenschutzbegriffe korrekt verwenden

Das Produkt soll fachlich zwischen mindestens folgenden Zuständen unterscheiden:

- unverarbeitetes Original;
- pseudonymisierte Arbeitskopie;
- irreversibel bereinigte/anonymisierte Arbeitskopie;
- geschwärzte Arbeitskopie.

Eine reversible Ersetzung darf nicht irreführend als garantiert „vollständig anonym“ bezeichnet werden.

---

# 5. Ziele

## 5.1 Hauptziele

Der SASD Document Sanitizer soll:

1. sensible Informationen in Dokumenten automatisiert erkennen;
2. dem Benutzer eine vollständige und verständliche Prüfung ermöglichen;
3. erkannte Informationen konsistent durch Ersatzwerte ersetzen;
4. Beziehungen und Dokumentkontext möglichst erhalten;
5. versteckte Informationen und Metadaten erkennen und bereinigen;
6. eine neue sichere Arbeitskopie erzeugen;
7. die Arbeitskopie nach ihrer Erzeugung nochmals auf verbliebene sensible Inhalte prüfen;
8. einen nachvollziehbaren Prüfbericht erzeugen;
9. ohne Cloudzwang arbeiten;
10. eine spätere Erweiterung um automatisierte oder organisationsweite Nutzung ermöglichen.

---

## 5.2 Sekundärziele

Das Produkt soll darüber hinaus:

- wiederkehrende Dokumenttypen effizient bearbeiten;
- wiederverwendbare Regeln und Profile unterstützen;
- Fehlalarme reduzieren;
- eine sichere Re-Identifizierung ermöglichen können;
- langfristig Batch- und Automatisierungsfunktionen unterstützen;
- auch für technisch weniger erfahrene Anwender verständlich bleiben.

---

# 6. Nicht-Ziele

Folgende Funktionen gehören nicht zum primären Produktzweck:

- allgemeine Dokumentenverwaltung;
- vollständiges DMS;
- vollständige Vertragsverwaltung;
- juristische Bewertung von Verträgen;
- automatische Rechtsberatung;
- OCR-Archivsystem;
- allgemeines Data-Loss-Prevention-System für das gesamte Unternehmensnetz;
- Cloudspeicher;
- Ersatz für Verschlüsselungs- oder Berechtigungskonzepte;
- vollständige Malware-Analyse von Dokumenten;
- automatische Entscheidung darüber, ob eine konkrete Weitergabe juristisch zulässig ist.

Das Produkt soll technische und organisatorische Datenschutzmaßnahmen unterstützen, aber keine rechtliche Einzelfallprüfung ersetzen.

---

# 7. Zielgruppen

## 7.1 Einzelanwender

Beispiele:

- Selbstständige;
- Entwickler;
- Administratoren;
- Berater;
- Recruiter;
- Studierende;
- Forschende;
- Autoren;
- private Nutzer mit vertraulichen Dokumenten.

---

## 7.2 Kleine und mittlere Unternehmen

Typische Einsatzbereiche:

- Personalwesen;
- Einkauf;
- Vertrieb;
- Vertragsprüfung;
- Projektmanagement;
- IT;
- Kundenservice;
- Verwaltung.

---

## 7.3 Datenschutzbewusste Organisationen

Beispiele:

- Kanzleien;
- Behörden;
- Forschungseinrichtungen;
- Bildungseinrichtungen;
- Gesundheitsorganisationen;
- Vereine;
- Organisationen mit vertraulichen Kunden- oder Mitgliederdaten.

---

## 7.4 Technische Administratoren

Spätere Zielgruppe für:

- zentrale Policies;
- Deployment;
- Batch-Betrieb;
- CLI;
- Serverbetrieb;
- Audit;
- Benutzer- und Rollenverwaltung.

---

# 8. Benutzerrollen

## R-01 Anwender

Der Anwender verarbeitet Dokumente, prüft Treffer und erzeugt bereinigte Arbeitskopien.

## R-02 Prüfer

Ein Prüfer kann in späteren Ausbaustufen Dokumente oder Verarbeitungsergebnisse kontrollieren und freigeben.

## R-03 Administrator

Der Administrator verwaltet später:

- Regeln;
- Profile;
- zentrale Whitelists;
- globale Wörterbücher;
- Richtlinien;
- Berechtigungen;
- Aufbewahrung.

## R-04 Automatisierter Client

Eine spätere CLI, API oder Batch-Komponente kann Dokumente kontrolliert ohne interaktive UI verarbeiten.

---

# 9. Priorisierung

Die Anforderungen werden mit folgenden Prioritäten versehen.

- **MUSS** – erforderlich für einen fachlich sinnvollen Produktkern.
- **SOLL** – hoher Nutzen; sollte möglichst früh umgesetzt werden.
- **KANN** – sinnvolle Erweiterung.
- **SPÄTER** – bewusst für eine spätere Produktstufe vorgesehen.

---

# 10. Funktionale Anforderungen

# 10.1 Dokumentimport

## LF-IMP-001 – DOCX importieren

**Priorität:** MUSS

Das System muss Microsoft-Word-Dokumente im DOCX-Format einlesen und analysieren können.

Es müssen nicht nur sichtbare Absätze betrachtet werden, sondern auch relevante Bestandteile des Dokumentcontainers.

---

## LF-IMP-002 – Textbasierte PDF-Dateien importieren

**Priorität:** MUSS

Das System muss PDF-Dateien mit vorhandener Textebene einlesen und deren Textinhalte positionsbezogen analysieren können.

---

## LF-IMP-003 – TXT-Dateien importieren

**Priorität:** MUSS

Reine Textdateien müssen verarbeitet werden können.

---

## LF-IMP-004 – Markdown-Dateien importieren

**Priorität:** MUSS

Markdown-Dateien sollen ohne Verlust der grundlegenden Textstruktur analysiert werden können.

---

## LF-IMP-005 – Scan-PDF importieren

**Priorität:** SOLL

PDF-Dateien ohne verwertbare Textebene sollen über lokale OCR erschlossen werden können.

---

## LF-IMP-006 – Bilddateien importieren

**Priorität:** SOLL

Mindestens typische Bildformate sollen als Dokumentquelle verarbeitet werden können, insbesondere wenn sie Scans oder Fotos von Dokumenten enthalten.

---

## LF-IMP-007 – Weitere Office-Formate

**Priorität:** SPÄTER

Später sollen unter anderem unterstützt werden:

- XLSX;
- PPTX;
- ODT;
- ODS;
- ODP;
- EML;
- MSG;
- HTML.

---

## LF-IMP-008 – Originaldatei schützen

**Priorität:** MUSS

Das System darf die importierte Originaldatei nicht überschreiben.

Alle Änderungen müssen auf einer internen Arbeitskopie oder einer neu erzeugten Ausgabedatei erfolgen.

---

# 10.2 Inhaltsanalyse

## LF-ANA-001 – Vollständige Textanalyse

**Priorität:** MUSS

Das System muss alle zugänglichen textuellen Inhalte eines Dokuments analysieren.

Dazu gehören, soweit das Dateiformat dies vorsieht:

- Haupttext;
- Tabellen;
- Textfelder;
- Kopfzeilen;
- Fußzeilen;
- Fußnoten;
- Endnoten;
- Kommentare;
- eingebettete Textbereiche;
- Formulare;
- sichtbare Beschriftungen.

---

## LF-ANA-002 – Analyse versteckter Inhalte

**Priorität:** MUSS

Das System muss nach nicht unmittelbar sichtbaren oder leicht übersehbaren Informationen suchen.

Dazu gehören insbesondere:

- ausgeblendeter Text;
- Änderungsverfolgung;
- Kommentare;
- frühere bzw. noch eingebettete Textstände;
- Metadaten;
- benutzerdefinierte Eigenschaften;
- Custom XML;
- eingebettete Dateien;
- externe Referenzen;
- PDF-Anhänge;
- PDF-Ebenen;
- Formularwerte;
- Skripte und Aktionen, soweit vorhanden.

---

## LF-ANA-003 – Dokumentstruktur erhalten

**Priorität:** SOLL

Bei der Analyse sollen Textabschnitte möglichst ihrer Dokumentposition zugeordnet bleiben.

Der Benutzer muss einen Treffer im Kontext der Originalseite bzw. des Originalabschnitts sehen können.

---

# 10.3 Deterministische Erkennung

## LF-DET-001 – E-Mail-Adressen

**Priorität:** MUSS

E-Mail-Adressen müssen automatisch erkannt werden.

---

## LF-DET-002 – Telefonnummern

**Priorität:** MUSS

Telefonnummern sollen anhand geeigneter nationaler und internationaler Muster erkannt werden.

---

## LF-DET-003 – IBAN

**Priorität:** MUSS

IBAN-Werte müssen erkannt werden.

Nach Möglichkeit soll zusätzlich eine formale Plausibilitäts- bzw. Prüfziffernkontrolle erfolgen.

---

## LF-DET-004 – IP-Adressen

**Priorität:** MUSS

IPv4- und IPv6-Adressen sollen erkannt werden.

---

## LF-DET-005 – URLs

**Priorität:** MUSS

Internet- und Intranet-URLs müssen als eigene Kategorie erkannt werden können.

---

## LF-DET-006 – Datumsangaben

**Priorität:** MUSS

Datumsangaben sollen erkannt werden.

Der Benutzer muss konfigurieren können, ob Datumswerte in einem konkreten Profil als sensibel gelten.

---

## LF-DET-007 – Kenn- und Identifikationsnummern

**Priorität:** SOLL

Typische Kennnummern sollen erkannt werden können.

Beispiele:

- Steuer-IDs;
- Kundennummern;
- Personalnummern;
- Versicherungsnummern;
- Aktenzeichen;
- Vertragsnummern;
- Kontonummern;
- sonstige organisationsspezifische IDs.

---

## LF-DET-008 – Reguläre Ausdrücke

**Priorität:** MUSS

Der Benutzer muss eigene Regex-Regeln definieren können.

---

## LF-DET-009 – Prüfziffern und Validierung

**Priorität:** SOLL

Wo ein Datenformat formale Validierungsregeln besitzt, soll das System diese nutzen können, um Fehlalarme zu reduzieren.

---

# 10.4 Wörterbuch- und Listenfunktionen

## LF-DIC-001 – Benutzerdefinierte Begriffsliste

**Priorität:** MUSS

Der Benutzer muss eigene Begriffe hinterlegen können, die immer als sensibel gelten.

---

## LF-DIC-002 – Globale und projektbezogene Regeln

**Priorität:** SOLL

Regeln sollen entweder:

- global;
- profilbezogen;
- projektbezogen;
- nur für einen Verarbeitungsvorgang

gelten können.

---

## LF-DIC-003 – Whitelist / Ausnahmeliste

**Priorität:** MUSS

Der Benutzer muss Begriffe explizit von der Ersetzung ausschließen können.

Beispiele:

- Firmenname darf erhalten bleiben;
- Stadtname ist für diesen Zweck unkritisch;
- Produktname wurde fälschlich als Person erkannt.

---

## LF-DIC-004 – Regeln aus einer Fundstelle erzeugen

**Priorität:** SOLL

Aus einem manuell ausgewählten Text soll direkt eine neue Regel oder Ausnahmeregel erzeugt werden können.

---

## LF-DIC-005 – Import und Export von Regeln

**Priorität:** SOLL

Regeln und Listen sollen exportiert und wieder importiert werden können.

Dadurch können Teams, Projekte und Installationen dieselben Policies verwenden.

---

# 10.5 Semantische Entitätserkennung

## LF-NER-001 – Personennamen erkennen

**Priorität:** MUSS

Das System muss Personennamen erkennen können, auch wenn sie nicht durch ein einfaches reguläres Muster bestimmbar sind.

Beispiele:

```text
Peter Müller
Lisa Maria Müller
Dr. Peter Müller
Herr Müller
Frau Schneider
```

---

## LF-NER-002 – Organisationen erkennen

**Priorität:** SOLL

Firmen, Behörden, Vereine und andere Organisationen sollen als eigene Kategorie erkannt werden können.

---

## LF-NER-003 – Ortsangaben erkennen

**Priorität:** SOLL

Orts-, Stadt- und Regionsangaben sollen erkannt werden.

Der Benutzer muss bestimmen können, ob diese im konkreten Profil ersetzt werden.

---

## LF-NER-004 – Adressen erkennen

**Priorität:** MUSS

Das System muss postalische Adressen erkennen.

Dabei soll es zusammengehörige Bestandteile möglichst als gemeinsame Entität behandeln können.

Beispiel:

```text
Peter Müller
Musterstraße 17
64283 Darmstadt
```

---

## LF-NER-005 – Rollen und Funktionen erkennen

**Priorität:** SOLL

Das System soll fachliche Rollen erkennen bzw. mit einer erkannten Person verknüpfen können.

Beispiele:

- Vermieter;
- Mieter;
- Geschäftsführer;
- Arbeitnehmer;
- Arbeitgeber;
- Ansprechpartner;
- Sachbearbeiter;
- Kunde;
- Lieferant.

---

## LF-NER-006 – Erkennung muss lokal möglich sein

**Priorität:** MUSS

Semantische Erkennung darf für die Kernfunktion keine zwingende externe Cloud-KI voraussetzen.

---

# 10.6 Entity Resolution

## LF-ENT-001 – Gleichbedeutende Personennennungen zusammenführen

**Priorität:** SOLL

Das System soll erkennen können, dass verschiedene Schreibweisen wahrscheinlich dieselbe Person bezeichnen.

Beispiel:

```text
Peter Müller
Herr Peter Müller
Herr Müller
P. Müller
```

---

## LF-ENT-002 – Namensgleichheit unterscheiden

**Priorität:** SOLL

Das System soll nicht automatisch alle Personen mit demselben Nachnamen zusammenführen.

Beispiel:

```text
Peter Müller
Lisa Müller
```

müssen als unterschiedliche Personen behandelt werden können.

---

## LF-ENT-003 – Manuelles Zusammenführen

**Priorität:** MUSS

Der Benutzer muss zwei oder mehr erkannte Entitäten manuell als identisch markieren können.

---

## LF-ENT-004 – Manuelles Trennen

**Priorität:** MUSS

Der Benutzer muss eine fälschlich zusammengeführte Entität wieder aufteilen können.

---

## LF-ENT-005 – Beziehungserhalt

**Priorität:** SOLL

Bei der Pseudonymisierung sollen Beziehungen zwischen Entitäten erhalten bleiben.

Beispiel:

```text
Peter Müller vermietet an Lisa Müller.
Herr Müller übergibt Frau Müller die Schlüssel.
```

soll konsistent zu:

```text
PERSON_1 vermietet an PERSON_2.
PERSON_1 übergibt PERSON_2 die Schlüssel.
```

werden.

---

# 10.7 Trefferbewertung

## LF-CON-001 – Konfidenzwert

**Priorität:** SOLL

Automatisch erkannte Treffer sollen nach Möglichkeit mit einer Erkennungssicherheit bzw. Konfidenz versehen werden.

---

## LF-CON-002 – Erkennungsgrund anzeigen

**Priorität:** MUSS

Zu einem Treffer soll angezeigt werden können, warum er erkannt wurde.

Beispiele:

- Regex;
- IBAN-Prüfung;
- Wörterbuch;
- Kontextregel;
- lokales NER-Modell;
- Benutzerregel.

---

## LF-CON-003 – Risikoklasse

**Priorität:** SOLL

Treffer sollen zusätzlich einer Risikoklasse zugeordnet werden können.

Beispiel:

- kritisch;
- hoch;
- mittel;
- niedrig.

Eine IBAN oder Personalausweisnummer kann beispielsweise strenger behandelt werden als eine allgemeine Ortsangabe.

---

# 10.8 Review-Oberfläche

## LF-REV-001 – Trefferübersicht

**Priorität:** MUSS

Alle erkannten sensiblen Inhalte müssen in einer zentralen Liste sichtbar sein.

Mindestens anzuzeigen:

- Originalfundstelle;
- Kategorie;
- Konfidenz;
- vorgesehene Aktion;
- Ersatzwert;
- Status.

---

## LF-REV-002 – Fundstelle im Dokument anzeigen

**Priorität:** MUSS

Der Benutzer muss direkt von einem Treffer zur entsprechenden Position im Dokument navigieren können.

---

## LF-REV-003 – Treffer bestätigen

**Priorität:** MUSS

Ein Benutzer muss einen automatisch erkannten Treffer bestätigen können.

---

## LF-REV-004 – Treffer ablehnen

**Priorität:** MUSS

Ein Benutzer muss einen False Positive ablehnen können.

---

## LF-REV-005 – Trefferkategorie ändern

**Priorität:** MUSS

Ein Treffer muss einer anderen Kategorie zugeordnet werden können.

---

## LF-REV-006 – Einzelnes Vorkommen ändern

**Priorität:** MUSS

Ein einzelnes Vorkommen muss unabhängig von anderen Vorkommen bearbeitet werden können.

---

## LF-REV-007 – Alle gleichen Vorkommen behandeln

**Priorität:** MUSS

Der Benutzer muss eine Aktion auf alle als identisch erkannten Vorkommen anwenden können.

---

## LF-REV-008 – Unsichere Treffer hervorheben

**Priorität:** MUSS

Unsichere oder widersprüchliche Erkennungen müssen klar sichtbar sein.

---

## LF-REV-009 – Review ohne Fachwissen

**Priorität:** SOLL

Die Oberfläche soll so gestaltet sein, dass auch Benutzer ohne Kenntnisse über Regex, NER oder Dateiformat-Innereien Entscheidungen treffen können.

---

# 10.9 Pseudonymisierung

## LF-PSY-001 – Neutrale Tokens

**Priorität:** MUSS

Das System muss neutrale Ersatzwerte erzeugen können.

Beispiele:

```text
PERSON_1
PERSON_2
ORGANISATION_1
ADDRESS_1
EMAIL_1
PHONE_1
IBAN_1
DATE_1
```

---

## LF-PSY-002 – Lesbare Platzhalter

**Priorität:** SOLL

Alternativ sollen benutzerfreundliche Platzhalter möglich sein.

Beispiele:

```text
Person A
Person B
Unternehmen A
Adresse A
```

---

## LF-PSY-003 – Synthetische Ersatzwerte

**Priorität:** KANN

Später sollen auf Wunsch plausible synthetische Ersatzwerte erzeugt werden können.

Beispiel:

```text
Peter Müller → Thomas Berger
Lisa Müller → Claudia Weber
```

Dabei muss sichergestellt sein, dass keine unbeabsichtigte Verwechslung mit realen Personen suggeriert wird.

---

## LF-PSY-004 – Konsistenz innerhalb eines Dokuments

**Priorität:** MUSS

Eine Entität muss innerhalb eines Dokuments immer denselben Ersatzwert erhalten.

---

## LF-PSY-005 – Konsistenz über mehrere Dokumente

**Priorität:** SOLL

Optional soll dieselbe Entität innerhalb eines Projekts oder Vorgangs dokumentübergreifend denselben Ersatzwert erhalten.

---

## LF-PSY-006 – Kategorieabhängige Ersetzung

**Priorität:** MUSS

Für jede Kategorie soll definierbar sein, ob sie:

- erhalten bleibt;
- pseudonymisiert wird;
- irreversibel anonymisiert wird;
- entfernt wird;
- geschwärzt wird.
---

# 10.10 Irreversible Anonymisierung

## LF-ANO-001 – Irreversibler Modus

**Priorität:** MUSS

Der Benutzer muss eine Arbeitskopie erzeugen können, für die kein Mapping zur Wiederherstellung gespeichert wird.

---

## LF-ANO-002 – Keine versteckte Rückabbildung

**Priorität:** MUSS

Bei irreversibler Verarbeitung dürfen Originalwerte nicht in versteckten Metadaten, Logs, Arbeitsdateien oder Exportdaten zurückbleiben.

---

## LF-ANO-003 – Status eindeutig kennzeichnen

**Priorität:** MUSS

Das System muss eindeutig anzeigen, ob eine Ausgabe:

- pseudonymisiert;
- irreversibel bereinigt;
- geschwärzt

wurde.

---

# 10.11 Reversible Pseudonymisierung und Vault

## LF-VLT-001 – Mapping-Vault

**Priorität:** SOLL

Das System soll optional eine Zuordnung zwischen Original- und Ersatzwerten speichern können.

---

## LF-VLT-002 – Vault verschlüsseln

**Priorität:** MUSS, sobald Vault vorhanden

Ein Mapping-Vault darf nicht ungeschützt im Klartext abgelegt werden.

---

## LF-VLT-003 – Vault und Exportdatei trennen

**Priorität:** MUSS

Die pseudonymisierte Datei darf nicht selbst die Zuordnung zu ihren Originalwerten enthalten.

---

## LF-VLT-004 – Re-Identifizierung

**Priorität:** SOLL

Eine pseudonymisierte Datei bzw. Textantwort soll kontrolliert mit Hilfe des passenden Vaults re-identifiziert werden können.

---

## LF-VLT-005 – Selektive Re-Identifizierung

**Priorität:** KANN

Der Benutzer soll später auswählen können, welche Kategorien oder Entitäten wiederhergestellt werden.

---

## LF-VLT-006 – Re-Identifizierung protokollieren

**Priorität:** SOLL

Re-Identifizierungsvorgänge sollen protokolliert werden können, ohne unnötig Originalwerte in normale Logs zu schreiben.

---

# 10.12 Sanitization von DOCX

## LF-DOCX-001 – Core Properties prüfen

**Priorität:** MUSS

Eigenschaften wie Autor, letzter Bearbeiter, Titel und weitere personenbezogene Metadaten müssen geprüft werden.

---

## LF-DOCX-002 – Kommentare

**Priorität:** MUSS

Kommentare und Kommentatoreninformationen müssen erkannt und auf Wunsch entfernt werden.

---

## LF-DOCX-003 – Änderungsverfolgung

**Priorität:** MUSS

Tracked Changes bzw. Revisionen müssen erkannt werden.

Vor einem Export muss klar sein, ob frühere Textstände noch im Dokument enthalten sind.

---

## LF-DOCX-004 – Kopf- und Fußzeilen

**Priorität:** MUSS

Header und Footer müssen in die Analyse einbezogen werden.

---

## LF-DOCX-005 – Fuß- und Endnoten

**Priorität:** MUSS

Fußnoten und Endnoten müssen geprüft werden.

---

## LF-DOCX-006 – Custom XML

**Priorität:** MUSS

Benutzerdefinierte XML-Daten im Dokumentcontainer müssen erkannt und auf sensible Daten geprüft werden.

---

## LF-DOCX-007 – Eingebettete Dateien und Objekte

**Priorität:** SOLL

Eingebettete Inhalte müssen erkannt und dem Benutzer angezeigt werden.

---

## LF-DOCX-008 – Externe Beziehungen

**Priorität:** SOLL

Externe Links und Beziehungen sollen identifiziert werden.

---

## LF-DOCX-009 – Bilder und Metadaten

**Priorität:** SOLL

Bildmetadaten und eingebettete Bildinformationen sollen auf sensible Inhalte geprüft werden können.

---

# 10.13 Sanitization von PDF

## LF-PDF-001 – Dokumentmetadaten

**Priorität:** MUSS

PDF-Metadaten müssen geprüft und bereinigt werden können.

---

## LF-PDF-002 – Kommentare und Annotationen

**Priorität:** MUSS

Kommentare, Notizen und Markups müssen erkannt werden.

---

## LF-PDF-003 – Formulardaten

**Priorität:** MUSS

Formularwerte müssen geprüft werden.

---

## LF-PDF-004 – Anhänge

**Priorität:** MUSS

In PDF eingebettete oder angehängte Dateien müssen erkannt werden.

---

## LF-PDF-005 – versteckte Ebenen

**Priorität:** SOLL

Nicht sichtbare oder deaktivierte PDF-Ebenen sollen erkannt werden.

---

## LF-PDF-006 – JavaScript und Actions

**Priorität:** SOLL

Enthaltene Skripte und Dokumentaktionen sollen erkannt und in einer sicheren Arbeitskopie standardmäßig entfernt oder deaktiviert werden können.

---

## LF-PDF-007 – überdeckte Inhalte

**Priorität:** SOLL

Text oder Bilder, die nur optisch durch andere Objekte verdeckt sind, dürfen nicht als sicher entfernt gelten.

---

## LF-PDF-008 – zugeschnittene oder nicht sichtbare Inhalte

**Priorität:** SOLL

Soweit technisch möglich, sollen außerhalb des sichtbaren Seitenbereichs verbliebene oder lediglich zugeschnittene Inhalte erkannt werden.

---

# 10.14 Behandlung von Bildern und Unterschriften

## LF-IMG-001 – Bildbereiche markieren

**Priorität:** SOLL

Der Benutzer muss sensible Bereiche eines Bildes manuell markieren können.

---

## LF-IMG-002 – Unterschriften erkennen

**Priorität:** KANN

Das System soll später typische handschriftliche Unterschriftsbereiche automatisch als mögliche sensible Inhalte erkennen.

---

## LF-IMG-003 – QR-Codes und Barcodes

**Priorität:** SOLL

QR-Codes und Barcodes sollen erkannt bzw. zumindest als potenzielle Datenträger markiert werden können.

---

## LF-IMG-004 – Bildmetadaten

**Priorität:** SOLL

EXIF- und ähnliche Metadaten sollen bereinigt werden können.

---

# 10.15 Profile

## LF-PRF-001 – Strict

**Priorität:** MUSS

Ein strenges Profil soll maximale Datenminimierung priorisieren.

Unsichere personenbezogene Treffer sollen eher zur Prüfung vorgeschlagen als stillschweigend ignoriert werden.

---

## LF-PRF-002 – Balanced

**Priorität:** MUSS

Ein ausgewogenes Profil soll personenbezogene Daten entfernen bzw. pseudonymisieren, aber fachlichen Kontext möglichst erhalten.

---

## LF-PRF-003 – AI Contract Review

**Priorität:** MUSS

Ein spezielles Profil für Vertragsanalysen soll mindestens folgende Voreinstellungen anbieten:

- natürliche Personen pseudonymisieren;
- Anschriften pseudonymisieren;
- Telefonnummern pseudonymisieren;
- E-Mail-Adressen pseudonymisieren;
- Bankdaten pseudonymisieren;
- Identifikationsnummern pseudonymisieren;
- Unternehmensnamen konfigurierbar behandeln;
- Rollen wie Vermieter/Mieter erhalten;
- Beträge standardmäßig erhalten;
- Vertragsfristen und Vertragsdaten standardmäßig erhalten, sofern nicht anders gewünscht;
- Unterschriften entfernen bzw. unkenntlich machen;
- Metadaten und versteckte Inhalte bereinigen.

---

## LF-PRF-004 – Custom

**Priorität:** MUSS

Der Benutzer muss für jede relevante Datenkategorie eine eigene Aktion definieren können.

---

## LF-PRF-005 – Profile speichern

**Priorität:** SOLL

Eigene Profile sollen gespeichert und wiederverwendet werden können.

---

# 10.16 Export

## LF-EXP-001 – Neue Datei erzeugen

**Priorität:** MUSS

Jeder Export muss eine neue Datei erzeugen.

---

## LF-EXP-002 – Pseudonymisierte DOCX-Ausgabe

**Priorität:** MUSS

Bei DOCX-Dokumenten soll eine pseudonymisierte, weiter bearbeitbare DOCX-Arbeitskopie erzeugt werden können.

---

## LF-EXP-003 – PDF-Ausgabe

**Priorität:** MUSS

Eine bereinigte PDF-Datei muss erzeugt werden können.

---

## LF-EXP-004 – Textausgabe

**Priorität:** SOLL

Für reine KI-Verarbeitung soll alternativ eine bereinigte Text- oder Markdown-Ausgabe erzeugt werden können.

---

## LF-EXP-005 – Layout möglichst erhalten

**Priorität:** SOLL

Bei DOCX und PDF soll das ursprüngliche Layout soweit fachlich sinnvoll und technisch möglich erhalten bleiben.

---

## LF-EXP-006 – Exportdateien eindeutig kennzeichnen

**Priorität:** MUSS

Ausgabedateien sollen eindeutig als bereinigte Arbeitskopie erkennbar sein.

Beispiel:

```text
Vertrag.sanitized.docx
Vertrag.sanitized.pdf
```

---

# 10.17 Verification Engine / Leak Test

## LF-VER-001 – Vollständige Nachprüfung

**Priorität:** MUSS

Die exportierte Datei muss nach der Verarbeitung erneut analysiert werden.

Die Nachprüfung darf sich nicht lediglich auf den internen Bearbeitungsstatus verlassen.

---

## LF-VER-002 – Suche nach Originalwerten

**Priorität:** MUSS

Alle im Verarbeitungsvorgang ersetzten Originalwerte müssen in der endgültigen Datei erneut gesucht werden.

---

## LF-VER-003 – Containerprüfung

**Priorität:** MUSS

Bei containerbasierten Formaten wie DOCX muss die endgültige Datei auch intern auf verbliebene Originalwerte geprüft werden.

---

## LF-VER-004 – Metadatenprüfung

**Priorität:** MUSS

Die Nachprüfung muss Metadaten einbeziehen.

---

## LF-VER-005 – Kommentare und Revisionen prüfen

**Priorität:** MUSS

Die Nachprüfung muss verbliebene Kommentare und Änderungsdaten erkennen.

---

## LF-VER-006 – Unsichere Restreferenzen

**Priorität:** SOLL

Das System soll nach Varianten eines ersetzten Wertes suchen.

Beispiel:

```text
Original: Peter Müller

Prüfen auf:
Peter Müller
P. Müller
Herr Müller
Müller
```

Dabei müssen mögliche Namensgleichheiten berücksichtigt werden.

---

## LF-VER-007 – PASS/WARN/FAIL

**Priorität:** MUSS

Der Leak-Test muss mindestens die Zustände:

- PASS;
- WARN;
- FAIL

kennen.

---

## LF-VER-008 – Fail-Closed-Modus

**Priorität:** MUSS

Im strengen Modus darf eine Datei mit FAIL-Status nicht als freigegebene Sanitized-Datei ausgegeben werden.

---

## LF-VER-009 – Freigabe trotz Warnung

**Priorität:** SOLL

Bei WARN muss eine bewusste Benutzerentscheidung möglich sein.

---

# 10.18 Audit und Nachweis

## LF-AUD-001 – Verarbeitungsbericht

**Priorität:** MUSS

Das System muss für einen Verarbeitungsvorgang einen Bericht erzeugen können.

---

## LF-AUD-002 – Berichtsinhalte

**Priorität:** MUSS

Der Bericht soll mindestens enthalten:

- Quelldateiname;
- Zeitpunkt;
- verwendetes Profil;
- Sanitizer-Version;
- Anzahl erkannter Entitäten;
- Kategorien;
- Anzahl bestätigter Treffer;
- Anzahl abgelehnter Treffer;
- Anzahl manueller Ergänzungen;
- Art der Ersetzung;
- Ergebnis der Sanitization;
- Ergebnis des Leak-Tests;
- Status PASS/WARN/FAIL.

---

## LF-AUD-003 – Hashwerte

**Priorität:** SOLL

Für Quelle und Ausgabe sollen kryptografische Hashwerte dokumentiert werden können.

---

## LF-AUD-004 – Keine unnötige PII im Bericht

**Priorität:** MUSS

Der normale Auditbericht darf nicht selbst zu einem neuen Speicherort für Klartext-PII werden.

---

## LF-AUD-005 – Detailbericht

**Priorität:** KANN

Optional kann ein besonders geschützter Detailbericht existieren, der genauere Zuordnungen enthält.

---

# 10.19 Re-Identifizierung externer KI-Ergebnisse

## LF-AIR-001 – Textantwort importieren

**Priorität:** SOLL

Ein aus einer externen KI kopierter oder gespeicherter Text soll lokal eingelesen werden können.

---

## LF-AIR-002 – Tokens zurückübersetzen

**Priorität:** SOLL

Bekannte Pseudonyme sollen mit Hilfe des zugehörigen Vaults in Originalwerte zurückübersetzt werden können.

---

## LF-AIR-003 – Unbekannte Tokens melden

**Priorität:** MUSS

Wenn eine Antwort unbekannte oder veränderte Token enthält, darf das System diese nicht raten, sondern muss die Unsicherheit anzeigen.

---

## LF-AIR-004 – Originalantwort erhalten

**Priorität:** MUSS

Der externe Antworttext muss unverändert gespeichert bzw. erhalten bleiben können; die re-identifizierte Fassung ist eine neue Arbeitskopie.

---

# 10.20 Zwischenablage-Schutz

## LF-CLP-001 – Clipboard Guard

**Priorität:** SPÄTER

Das Produkt soll später kopierten Text vor einer Weitergabe an externe Anwendungen lokal prüfen können.

---

## LF-CLP-002 – Keine stille Manipulation

**Priorität:** MUSS, sobald Clipboard Guard vorhanden

Die Zwischenablage darf nicht unbemerkt verändert werden.

Der Benutzer muss die bereinigte Fassung ausdrücklich bestätigen.

---

## LF-CLP-003 – Vorschau

**Priorität:** SOLL

Vor dem Kopieren der bereinigten Version soll eine kurze Übersicht erkannter Informationen angezeigt werden.

---

# 10.21 Batch und Automatisierung

## LF-BAT-001 – Mehrere Dateien

**Priorität:** SPÄTER

Mehrere Dokumente sollen in einem gemeinsamen Verarbeitungsvorgang analysiert werden können.

---

## LF-BAT-002 – Gemeinsamer Kontext

**Priorität:** SPÄTER

Bei zusammengehörigen Dokumenten sollen Entitäten dokumentübergreifend konsistent pseudonymisiert werden können.

---

## LF-BAT-003 – Watch Folder

**Priorität:** SPÄTER

Ein überwachter Eingangsordner kann später Dokumente automatisiert einer definierten Policy zuführen.

---

## LF-BAT-004 – CLI

**Priorität:** SPÄTER

Für automatisierte Abläufe soll eine Kommandozeilenschnittstelle vorgesehen werden.

---

## LF-BAT-005 – REST/API

**Priorität:** SPÄTER

Eine Server- oder Enterprise-Ausbaustufe kann eine Programmierschnittstelle anbieten.

---

# 11. Sicherheitsanforderungen

## LS-001 – Keine Cloudpflicht

**Priorität:** MUSS

Alle Kernfunktionen müssen ohne Übertragung von Originaldokumenten an externe Dienste verfügbar sein.

---

## LS-002 – Keine Telemetrie mit Dokumentinhalten

**Priorität:** MUSS

Dokumentinhalte oder erkannte Originalwerte dürfen nicht als Telemetrie übertragen werden.

---

## LS-003 – Optionale Telemetrie nur transparent

**Priorität:** SOLL

Sollte später technische Telemetrie angeboten werden, muss sie:

- transparent beschrieben;
- standardmäßig restriktiv;
- ohne Dokumentinhalte;
- deaktivierbar

sein.

---

## LS-004 – Temporäre Dateien minimieren

**Priorität:** MUSS

Zwischendateien mit sensiblen Inhalten sollen auf das notwendige Minimum beschränkt werden.

---

## LS-005 – Temporäre Dateien bereinigen

**Priorität:** MUSS

Nicht mehr benötigte temporäre Arbeitsdateien müssen kontrolliert entfernt werden.

---

## LS-006 – Keine Klartext-PII in Logs

**Priorität:** MUSS

Normale technische Logs dürfen keine unnötigen Originalwerte enthalten.

---

## LS-007 – Sichere Fehlerbehandlung

**Priorität:** MUSS

Ein Programmabsturz oder Verarbeitungsfehler darf nicht zu einer fälschlich als „sanitized“ gekennzeichneten Datei führen.

---

## LS-008 – Vertrauenswürdiger Status

**Priorität:** MUSS

Der Sicherheitsstatus einer Datei muss eindeutig aus dem tatsächlichen Verarbeitungsergebnis abgeleitet werden.

---

## LS-009 – Keine unbemerkte externe Verbindung

**Priorität:** MUSS

Wenn eine Funktion Daten an einen externen Dienst übertragen würde, muss dies vorher klar erkennbar sein und ausdrücklich bestätigt werden.

---

# 12. Datenschutzanforderungen

## LD-001 – Datenminimierung

Das Produkt soll nur die Daten speichern, die zur gewählten Funktion erforderlich sind.

---

## LD-002 – Zweckbindung der internen Daten

Zwischendaten und Mappinginformationen dürfen nur zur Sanitization bzw. Re-Identifizierung dienen.

---

## LD-003 – Benutzerkontrolle

Der Benutzer muss bestimmen können, welche Kategorien entfernt, pseudonymisiert oder erhalten werden.

---

## LD-004 – Reversible und irreversible Modi trennen

Die Benutzeroberfläche muss deutlich unterscheiden zwischen:

- reversibler Pseudonymisierung;
- irreversibler Bereinigung.

---

## LD-005 – Kein Sicherheitsversprechen ohne Prüfung

Die Software soll nicht den Eindruck vermitteln, ein Dokument sei allein durch das Anklicken von „Anonymisieren“ rechtlich garantiert anonym.

---

# 13. Qualitätsanforderungen

## LQ-001 – Nachvollziehbarkeit

Ein erkannter Treffer soll nachvollziehbar sein.

---

## LQ-002 – Fehlertoleranz

Das System soll mit beschädigten oder ungewöhnlichen Dokumenten kontrolliert umgehen und einen Fehlerstatus statt einer unsicheren Ausgabe erzeugen.

---

## LQ-003 – Performance

Typische Verträge und Bürodateien sollen auf einem normalen Arbeitsplatzrechner interaktiv bearbeitbar bleiben.

---

## LQ-004 – Offline-Fähigkeit

Die Kernfunktionen müssen ohne Internetverbindung nutzbar sein.

---

## LQ-005 – Bedienbarkeit

Ein normaler Büroanwender soll einen Standardvertrag ohne Spezialwissen bearbeiten können.

---

## LQ-006 – Expertenmodus

Fortgeschrittene Anwender sollen detaillierte Regeln, Regex, Profile und technische Prüfdetails verwenden können.

---

## LQ-007 – Reproduzierbarkeit

Bei identischem Dokument, identischem Regelstand und deterministischen Erkennungsverfahren soll das Ergebnis reproduzierbar sein.

---

## LQ-008 – Transparenter Einsatz probabilistischer Verfahren

Werden statistische oder KI-basierte Verfahren eingesetzt, muss erkennbar sein, dass ein Treffer aus einem probabilistischen Verfahren stammt.

---

# 14. Typische Nutzungsszenarien

# 14.1 Vertragsanalyse mit externer KI

1. Benutzer öffnet einen Vertrag.
2. Das System analysiert Text, Metadaten und Dokumentstruktur.
3. Personen, Anschriften, E-Mail, IBAN und weitere sensible Daten werden gefunden.
4. Der Benutzer überprüft die Treffer.
5. Personen werden konsistent als PERSON_1, PERSON_2 usw. ersetzt.
6. Rollen wie Vermieter und Mieter bleiben erhalten.
7. Unterschriften werden entfernt bzw. unkenntlich gemacht.
8. Metadaten und versteckte Inhalte werden bereinigt.
9. Eine neue DOCX- oder PDF-Arbeitskopie wird erzeugt.
10. Der Leak-Test analysiert diese Datei erneut.
11. Nur bei ausreichendem Status wird sie als freigegebene Arbeitskopie markiert.
12. Diese Datei kann anschließend extern verarbeitet werden.

---

# 14.2 Mehrere Dokumente desselben Vorgangs

1. Benutzer importiert Vertrag, Nachtrag und Korrespondenz.
2. Peter Müller wird in allen drei Dokumenten als dieselbe Person erkannt bzw. vom Benutzer zusammengeführt.
3. Das System verwendet überall `PERSON_1`.
4. Lisa Müller erhält `PERSON_2`.
5. Die KI kann anschließend Beziehungen über mehrere Dokumente hinweg verstehen.

Diese Funktion ist insbesondere für spätere Batch- bzw. Projektfunktionen vorgesehen.

---

# 14.3 Unsichere Namenszuordnung

Dokument enthält:

```text
Peter Müller
Lisa Müller
Herr Müller
```

Das System erkennt, dass „Herr Müller“ wahrscheinlich Peter Müller bezeichnet, markiert die Zuordnung aber als unsicher.

Der Benutzer entscheidet:

```text
Herr Müller = Peter Müller
```

Danach wird die Zuordnung konsistent angewandt.

---

# 14.4 Versteckter Originalwert

Der sichtbare Vertrag ist korrekt pseudonymisiert, aber in einer DOCX-Kopfzeile befindet sich noch:

```text
Peter Müller
```

Die Verification Engine findet den Wert und setzt:

```text
FAIL
```

Der Export wird im Strict-Modus blockiert.

---

# 14.5 KI-Antwort re-identifizieren

Pseudonymisierter Vertrag:

```text
PERSON_1 muss gemäß § 4 innerhalb von 14 Tagen reagieren.
```

KI-Antwort:

```text
PERSON_1 sollte die Frist aus § 4 besonders beachten.
```

Der Benutzer übergibt die Antwort lokal an den Sanitizer.

Ausgabe:

```text
Peter Müller sollte die Frist aus § 4 besonders beachten.
```

---

# 15. Fehlerszenarien

## FE-001 – Dokument kann nicht vollständig gelesen werden

Das System muss den Vorgang mit einer verständlichen Warnung bzw. einem Fehlerstatus beenden.

Es darf keine Freigabe suggerieren.

---

## FE-002 – OCR unsicher

Unsichere OCR-Ergebnisse müssen markiert werden.

Der Benutzer muss erkennen können, wenn ein sensibler Bereich aufgrund schlechter Scanqualität möglicherweise nicht korrekt gelesen wurde.

---

## FE-003 – Unbekanntes eingebettetes Objekt

Ein unbekanntes eingebettetes Objekt darf nicht stillschweigend ignoriert werden.

Mindestens eine Warnung ist erforderlich.

---

## FE-004 – Leak-Test schlägt fehl

Die Ausgabe erhält keinen PASS-Status.

Im Strict-Modus wird die Freigabe blockiert.

---

## FE-005 – Vault fehlt

Eine Re-Identifizierung darf nicht durch Raten erfolgen.

Wenn der passende Vault fehlt, muss das System die Wiederherstellung ablehnen.

---

# 16. Abnahmekriterien für einen ersten produktiv nutzbaren Kern

Ein erster produktiv nutzbarer Stand soll mindestens folgende Kriterien erfüllen.

## AK-001

DOCX und textbasierte PDF können importiert werden.

## AK-002

E-Mail, Telefonnummer, IBAN, URL, IP-Adresse und mindestens grundlegende Personennamen können automatisch erkannt werden.

## AK-003

Der Benutzer kann Treffer bestätigen, verwerfen, zusammenführen und trennen.

## AK-004

Personen und andere ausgewählte Kategorien können konsistent durch Tokens ersetzt werden.

## AK-005

Eine pseudonymisierte DOCX- oder PDF-Arbeitskopie kann erzeugt werden.

## AK-006

Die Originaldatei bleibt unverändert.

## AK-007

DOCX-Metadaten, Kommentare, Änderungsverfolgung, Kopf-/Fußzeilen und relevante versteckte Inhalte werden geprüft.

## AK-008

PDF-Metadaten, Kommentare, Formulardaten und Anhänge werden geprüft.

## AK-009

Die exportierte Datei wird nach der Erzeugung nochmals auf alle ersetzten Originalwerte geprüft.

## AK-010

Der Leak-Test liefert PASS, WARN oder FAIL.

## AK-011

Bei FAIL kann ein Strict-Profil die Freigabe blockieren.

## AK-012

Ein Auditbericht kann erzeugt werden, ohne Klartext-PII unnötig zu vervielfältigen.

## AK-013

Der gesamte Kernworkflow funktioniert ohne Upload des Originaldokuments zu einem externen Dienst.

---

# 17. Sinnvolle Produktstufen

Diese Produktstufen sind keine technische Implementierungsplanung, sondern eine fachliche Priorisierung.

## Produktstufe A – Local Document Sanitizer

Schwerpunkt:
- DOCX;
- PDF;
- TXT/Markdown;
- lokale Erkennung;
- Review;
- Token-Pseudonymisierung;
- Profile;
- Sanitization;
- Leak-Test;
- Audit.

Dies bildet den eigentlichen Produktkern.

---

## Produktstufe B – Intelligent Privacy Gateway

Zusätzlich:

- OCR;
- lokale semantische NER;
- Entity Resolution;
- Vault;
- Re-Identifizierung;
- bessere Bildanalyse;
- dokumentübergreifende Konsistenz.

---

## Produktstufe C – Workflow und Automatisierung

Zusätzlich:

- Batch;
- Watch Folder;
- CLI;
- wiederverwendbare Templates;
- zentral verwaltete Policies;
- Audit-Historie.

---

## Produktstufe D – Organisation / Enterprise

Zusätzlich:

- Serverbetrieb;
- REST-API;
- Benutzer;
- Rollen;
- Freigabeprozesse;
- zentrale Regelverwaltung;
- Verzeichnisdienst-Integration;
- Mandantenfähigkeit;
- zentrale Compliance-Policies.

---

# 18. Bewusst nachrangige Funktionen

Folgende Funktionen sind sinnvoll, sollen den Produktkern aber nicht verzögern:

- direkte ChatGPT-/Claude-/Copilot-Integration;
- Plugin-System;
- vollständige DMS-Anbindung;
- automatische juristische Klassifizierung;
- Audio-/Video-Redaction;
- mobile Apps;
- Cloud-Synchronisation;
- komplexe Team-Workflows;
- vollständiges Enterprise-RBAC.

Die Kernkompetenz des Produkts soll zunächst die **zuverlässige lokale Dokumentbereinigung und überprüfbare Pseudonymisierung** sein.

---

# 19. Abgrenzung zu klassischer Schwärzungssoftware

Der SASD Document Sanitizer soll sich bewusst von einem reinen Redaction-Tool unterscheiden.

Ein klassisches Redaction-Tool beantwortet primär:

> „Welche Informationen sollen im Dokument nicht mehr sichtbar sein?“

Der SASD Document Sanitizer soll zusätzlich beantworten:

> „Wie können wir sensible Informationen entfernen oder ersetzen, ohne den fachlichen Zusammenhang für eine nachfolgende Verarbeitung unnötig zu zerstören?“

und:

> „Wie können wir technisch überprüfen, dass in der erzeugten Arbeitskopie keine unerwünschten Originalinformationen zurückgeblieben sind?“

Diese beiden Punkte – **semantischer Kontext** und **nachgelagerte Verifikation** – bilden den fachlichen Kern des Produkts.

---

# 20. Aus der Marktanalyse berücksichtigte Referenzprodukte

Dieses Lastenheft wurde aus einer vorhergehenden Funktions- und Marktanalyse abgeleitet.

Berücksichtigt wurden insbesondere:

1. **Docuflair Mask Desktop**
   - lokale Verarbeitung;
   - automatische PII-Erkennung;
   - Wörterbuch;
   - Ausnahmeliste;
   - Pseudonymisierung;
   - Re-Identifizierung;
   - Office-Ausgabe;
   - KI-Workflow.

2. **Docuflair Redact & Mask Server**
   - zentrale Regeln;
   - Rollen;
   - Audit;
   - Batch;
   - API;
   - organisationsweite Verarbeitung.

3. **Omit Redact**
   - Local-only;
   - Vault;
   - reversible Tokens;
   - Audit;
   - Fail-closed;
   - CLI;
   - Clipboard Guard.

4. **Local PII Redaction**
   - AI-Preprocessing;
   - lokale Verarbeitung;
   - PII-Profile;
   - semantische Kategorien;
   - Tokenersetzung.

5. **CaseGuard Studio**
   - automatische Erkennung;
   - Search Lists;
   - Pattern Detection;
   - OCR;
   - Templates;
   - Batch;
   - Redaction Reasons;
   - Air-Gap.

6. **Adobe Acrobat Pro**
   - PDF-Redaction;
   - Sanitize Document;
   - Hidden-Content-Entfernung;
   - PDF-spezifische Sicherheitsprüfung.

7. **PDF-XChange Editor**
   - Regex;
   - Wortlisten;
   - Find-and-Redact;
   - Sanitize;
   - Batch-Pipelines.

8. **LibreOffice Redaction / Auto-Redact**
   - lokale Open-Source-Verarbeitung;
   - Textregeln;
   - Regex;
   - wiederverwendbare Redaction Targets.

9. **Microsoft Word Document Inspector**
   - Kommentare;
   - Änderungsverfolgung;
   - Dokumenteigenschaften;
   - Hidden Text;
   - Header/Footer;
   - Custom XML;
   - Office-spezifische Leckquellen.

Die Zielsetzung des SASD Document Sanitizer besteht nicht darin, jedes Detail aller genannten Produkte nachzubauen. Es wurden diejenigen Funktionen ausgewählt, die für einen **lokalen, nachvollziehbaren und KI-tauglichen Sanitization-Workflow** den größten fachlichen Nutzen bieten.

---

# 21. Zusammenfassung der Muss-Anforderungen

Der fachliche Kern lässt sich auf folgende Muss-Anforderungen verdichten:

1. **Local First:** Originaldaten verlassen für Kernfunktionen nicht den lokalen Rechner.
2. **DOCX/PDF:** Die wichtigsten Vertrags- und Büroformate werden unterstützt.
3. **Automatische Erkennung:** Typische personenbezogene Daten werden erkannt.
4. **Semantische Namenserkennung:** Personen und Adressen werden nicht nur über Regex behandelt.
5. **Human Review:** Automatische Treffer werden transparent geprüft.
6. **Konsistente Tokens:** Dieselbe Person bleibt dieselbe pseudonymisierte Person.
7. **Manuelles Merge/Split:** Der Benutzer kann Entity-Zuordnungen korrigieren.
8. **Profile:** Strict, Balanced, AI Contract Review und Custom.
9. **Hidden-Content-Sanitization:** Metadaten, Kommentare, Revisionen und eingebettete Informationen werden geprüft.
10. **Originalschutz:** Das Original wird niemals überschrieben.
11. **Pseudonymisierte DOCX/PDF-Arbeitskopie:** Das Ergebnis bleibt für KI-Analyse brauchbar.
12. **Verification Engine:** Die Ausgabedatei wird vollständig erneut untersucht.
13. **Leak Test:** Originalwerte dürfen nicht unbemerkt im Export verbleiben.
14. **PASS/WARN/FAIL:** Der Sicherheitsstatus ist klar.
15. **Fail Closed:** Kritische Funde können die Freigabe blockieren.
16. **Audit:** Ein nachvollziehbarer Bericht dokumentiert den Verarbeitungsvorgang.
17. **Keine irreführende Terminologie:** Pseudonymisiert ist nicht automatisch anonymisiert.

---

# 22. Schlussfolgerung

Der SASD Document Sanitizer soll kein weiteres Werkzeug zum Zeichnen schwarzer Rechtecke werden.

Der fachliche Schwerpunkt liegt auf der Erzeugung einer **sicheren, lokal erzeugten, semantisch weiterhin brauchbaren Arbeitskopie**.

Das Produkt soll sensible Entitäten erkennen, ihre Beziehungen verstehen, den Benutzer in die Entscheidung einbeziehen, konsistente Ersatzwerte erzeugen, versteckte Dokumentinformationen bereinigen und anschließend das Ergebnis unabhängig verifizieren.

Der entscheidende Qualitätsanspruch lautet:

> **Nicht die erfolgreiche Transformation allein entscheidet darüber, ob ein Dokument freigegeben wird – sondern die nachgelagerte Prüfung der tatsächlich erzeugten Datei.**

Damit soll der SASD Document Sanitizer insbesondere für den Einsatz vor externer KI-Verarbeitung ein hohes Maß an Transparenz, Kontrolle und technischer Nachprüfbarkeit bieten.