# github-actions-learning

## .NET-Projekt und rudimentäre Pipeline anlegen

1. Neues Repository in GitHub anlegen
2. Das angelegte git-Repository lokal auschecken
3. C#-Solution mit .NET-Klassenbibiliothek anlegen (`TaxCalculator`)
   - `Class1.cs` umbenennen in `UmsatzsteuerRechner.cs`
   - Klasse + Enum implementieren
4. xUnit-Testprojekt dazu anlegen (`TaxCalculator.Tests`)
   - AwesomeAssertions-Paket installieren
   - Dependency auf's Projekt `TaxCalculator` hinzufügen
   - `UnitTest1.cs` umbenennen in `UmsatzsteuerRechnerTests.cs`
5. Initialen Commit anlegen
6. Commit pushen
7. GibHub-Action anlegen
   - Vorlage `.NET`
   - Anpassen (Name, Anzeigename, Framework-Version)
   - GitHub Action-Versionen

## Linting mittels CSharpier hinzufügen

1. Tool-Manifest anlegen: `dotnet new tool-manifest`
2. Manifest in Ordner verschieben: `.config`
3. CSharpier installieren: `dotnet tool install csharpier`
4. CSharpier-Job in Pipeline hinzufügen:

```
    check_formatting:
        runs-on: ubuntu-latest
        name: Check formatting
        steps:
        - uses: actions/checkout@v6
        - run: |
            dotnet tool restore
            dotnet csharpier check .

    ...
    build_and_test:
        needs: check_formatting
    ...

```

5. Commit anlegen und pushen
6. Pipeline begutachten und feststellen, dass der Linting-Job fehlschlägt.
7. CSharpier in Visual Studio konfigurieren + Über Kommandozeile ausführen
   - `dotnet csharpier format .`
8. Commit anlegen und pushen
9. Pipeline begutachten

## Gitleaks einbinden (Scan for Leaked Secrets)

1. Gitleaks-Job in Pipeline hinzufügen (und `needs` von anderen Jobs anpassen):

```
    scan_leaked_secrets:
        needs: check_formatting
        name: Detect leaked secrets
        runs-on: ubuntu-latest
        steps:
        - uses: actions/checkout@v6
            with:
            fetch-depth: 0
        - uses: gitleaks/gitleaks-action@v3
            env:
            GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

2. Commit anlegen und pushen
3. Pipeline begutachten
4. Commit mit hard-gecodetem API-Key `a9K2mP8xQ4vL7nR1zW5jC==` anlegen und Pull-Request erstellen
5. Pull-Request verwerfen und schließen

## Code Coverage

4. Coverage-Job in Pipeline hinzufügen (`needs` vom nachfolgenden Job anpassen):

```

check_code_coverage:
    needs: scan_leaked_secrets
    runs-on: ubuntu-latest
    name: Check code coverage
    steps:
      - uses: actions/checkout@v6
      - name: Setup .NET
        uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 10.0.x
      - name: Restore dependencies
        run: dotnet restore
      - name: Build
        run: dotnet build --no-restore --configuration Release
      - name: Test with Coverlet
        run: >
          dotnet test --configuration Release
          --collect:"XPlat Code Coverage"
          --results-directory ./coverage
      - name: Upload Coverage Report
        uses: actions/upload-artifact@v6
        with:
          name: coverage-report
          path: ./coverage/**/coverage.cobertura.xml

```
