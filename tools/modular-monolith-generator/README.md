# Modular Monolith Generator

Skapa en modulär monolit i C# och .NET 11 från terminalen. Du anger ett projektnamn och väljer vilka moduler som ska ingå. Generatorn skapar en Visual Studio-solution med ett ASP.NET Core Minimal API, ett delat klassbibliotek och ett klassbibliotek per modul. Därefter kör den `dotnet build` på lösningen.

## Kom igång

**Öppna terminalen i den katalog där du vill att det nya projektets mapp ska skapas.** Generatorn använder terminalens aktuella arbetskatalog. Om du står i `C:\Projects` och skriver `Customer Management System` skapas lösningen i `C:\Projects\customer-management-system\`. Programmet kan ligga i en separat verktygskatalog.

1. Installera [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). Kör `dotnet --list-sdks` och kontrollera att en version som börjar med `11.` visas. Generatorn använder SDK:t för att bygga lösningen och behöver tillgång till NuGet-paketen för OpenAPI och Scalar.
2. Packa upp paketet för din dator. På Mac hittar du processortypen under **Apple-menyn → Om den här datorn**.

   | Dator | Paket |
   |---|---|
   | Windows x64 | `ModularMonolithGenerator-win-x64.zip` |
   | Mac med Apple-chip | `ModularMonolithGenerator-osx-arm64.zip` |
   | Mac med Intel-processor | `ModularMonolithGenerator-osx-x64.zip` |

3. Starta generatorn enligt ett av exemplen nedan. Anpassa sökvägarna efter var du packade upp programmet.

### Windows – PowerShell

Exemplet utgår från att du lagt exe-filen i `C:\Tools\ModularMonolithGenerator` och vill skapa lösningen under `C:\Projects`.

```powershell
Set-Location "C:\Projects"
& "C:\Tools\ModularMonolithGenerator\ModularMonolithGenerator.exe"
```

### macOS – Terminal

Packa upp hela paketet i `~/Tools/ModularMonolithGenerator`. Behåll filerna tillsammans. Kör sedan följande för att skapa lösningen under `~/Projects`:

```bash
mkdir -p "$HOME/Projects"
cd "$HOME/Projects"
dotnet "$HOME/Tools/ModularMonolithGenerator/ModularMonolithGenerator.dll"
```

Du kan också starta den plattformsspecifika programfilen direkt från samma arbetskatalog:

```bash
chmod +x "$HOME/Tools/ModularMonolithGenerator/ModularMonolithGenerator"
"$HOME/Tools/ModularMonolithGenerator/ModularMonolithGenerator"
```

## Ange projektnamn och moduler

```text
Project Name: Customer Management System
Add modules? (y/n): y
Press Enter on an empty module name to finish.
Module Name: Customers
Module Name: Products
Module Name:
```

Tryck **Enter på en tom rad** efter sista modulen. Välj **n** om du bara vill skapa API-projektet och Shared. Generatorn lägger till suffixet `Module` automatiskt. I exemplet blir modulnamnen `CustomersModule` och `ProductsModule`. Om målkatalogen redan finns avbryts genereringen.

## Det här skapas

```text
customer-management-system/
├── customer-management-system.slnx
└── src/
    ├── CustomerManagementSystem.Api/
    │   ├── CustomerManagementSystem.Api.csproj
    │   ├── Program.cs
    │   ├── Configuration/
    │   │   ├── CorsConfiguration.cs
    │   │   └── ScalarConfiguration.cs
    │   └── Properties/launchSettings.json
    ├── Shared/
    │   ├── Shared.csproj
    │   └── Contracts/
    └── Modules/
        ├── CustomersModule/
        │   ├── CustomersModule.csproj
        │   ├── Endpoints.cs
        │   └── RegistrationExtensions.cs
        └── ProductsModule/
            ├── ProductsModule.csproj
            ├── Endpoints.cs
            └── RegistrationExtensions.cs
```

API-projektet är förvalt startprojekt och refererar till Shared och alla moduler. Varje modul refererar till Shared. Lägg modulens HTTP-endpoints i `Endpoints.cs` och registrera dess tjänster i `RegistrationExtensions.cs`. Generatorn kopplar in båda i API-projektets `Program.cs`.

## Starta det genererade API:t

Öppna `customer-management-system.slnx` i Visual Studio och tryck **F5**, eller kör följande från katalogen där du startade generatorn:

```bash
cd customer-management-system
dotnet run --project src/CustomerManagementSystem.Api/CustomerManagementSystem.Api.csproj --launch-profile https
```

Öppna [Scalar](https://localhost:8100/scalar) för att testa modulernas endpoints. I exemplet finns bland annat `GET /api/customers/`. Utvecklingsprofilen använder HTTPS på port **8100** och HTTP på port **8000**.
