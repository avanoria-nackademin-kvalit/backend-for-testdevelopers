# ClimateRelay

ClimateRelay skickar mätdata från en väderstation till ditt API. Du väljer ett mätvärde med `-type` och anger API:ts fullständiga endpoint med `-url`. Appen hämtar det senaste värdet från en MQTT-brokern direkt vid start och därefter en gång per minut. Varje mätvärde skickas som ett HTTP-anrop med metoden `POST` och innehållstypen `application/json`.

## Kom igång

1. **Starta ditt API.** Ta reda på vilken URL som tar emot mätvärdet via `POST`. I exemplen används `http://localhost:5000/api/measurements/outside/temperature`. Byt adress, port och sökväg till dem som ditt API använder.
2. **Packa upp rätt zip-fil.** De färdigbyggda versionerna innehåller .NET-körtiden och alla beroenden.

   | Dator | Fil |
   |---|---|
   | Windows med x64-processor | `climate-relay-win-x64.zip` |
   | Mac med Apple-chip, exempelvis M1 eller M2 | `climate-relay-osx-arm64.zip` |
   | Mac med Intel-processor | `climate-relay-osx-x64.zip` |

   På Mac ser du vilken processor du har under **Apple-menyn → Om den här datorn**.

3. **Öppna en terminal i den uppackade mappen.** Kör kommandot för ditt operativsystem. Här väljer vi utetemperatur.

**Windows – PowerShell**

```powershell
.\ClimateRelay.exe -type outside-temp -url "http://localhost:5000/api/measurements/outside/temperature"
```

**Mac – Terminal**

```bash
./ClimateRelay -type outside-temp -url "http://localhost:5000/api/measurements/outside/temperature"
```

Låt terminalen vara öppen medan appen körs. Avsluta med **Ctrl+C**.

## Välj mätvärde

Ange ett av följande värden efter `-type`. ClimateRelay väljer motsvarande MQTT-topic automatiskt. Ange mottagande endpoint separat med `-url`.

| `-type` | Mätvärde | Enhet | MQTT-topic |
|---|---|---|---|
| `outside-temp` | Utetemperatur | °C | `climate/measurements/outside/temperature` |
| `inside-temp` | Innetemperatur | °C | `climate/measurements/inside/temperature` |
| `inside-humidity` | Luftfuktighet inomhus | % | `climate/measurements/inside/humidity` |
| `inside-pressure` | Lufttryck inomhus | hPa | `climate/measurements/inside/pressure` |

Du kan köra flera mätvärden samtidigt genom att starta en instans per terminalfönster. Varje instans får ett eget MQTT-klient-ID. Flera studenter kan därför också välja samma mätvärde och skicka det till varsitt API.

## Vad tar mitt API emot?

ClimateRelay vidarebefordrar sensorns JSON oförändrad. För utetemperatur kan terminalen exempelvis visa följande när ditt API svarar med HTTP 200:

```text
Mottaget: {"deviceId":"temp-outside-01","type":"temperature","location":"outside","value":2.5,"unit":"°C","timestamp":"2026-12-04 08:15 +01:00"}
Skickat vidare: HTTP 200
```

Raden efter `Mottaget:` visar JSON-objektet som skickas i anropets body. `timestamp` anger när sensorn gjorde mätningen. Sensorerna mäter var femte minut, medan ClimateRelay skickar varje minut. Ditt API kan därför ta emot samma värde med samma tidsstämpel flera gånger.

## Om ett anrop misslyckas

Terminalen visar felmeddelandet eller den HTTP-status som ditt API returnerade. Vid exempelvis `404 Not Found`, kontrollera sökvägen i `-url`. Vid `405 Method Not Allowed`, kontrollera att endpointen accepterar `POST`. ClimateRelay gör ett nytt försök med senaste mätvärdet nästa minut.

## Kör från källkod

För att ändra appen, packa upp `climate-relay-source.zip` och öppna `ClimateRelay.csproj` i Visual Studio eller Visual Studio Code, eller kör följande i projektmappen med .NET 11 SDK installerat:

```bash
dotnet run -- -type outside-temp -url "http://localhost:5000/api/measurements/outside/temperature"
```
