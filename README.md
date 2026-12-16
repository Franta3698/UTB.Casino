# UTB.Casino

Studijní webová aplikace virtuálního kasina v ASP.NET Core MVC (.NET 10), PostgreSQL, EF Core a ASP.NET Core Identity. Kredity nemají skutečnou peněžní hodnotu.

## Architektura

- `UTB.Casino.Domain` – entity, doménové kontrakty a repository interfaces.
- `UTB.Casino.Application` – aplikační služby, ViewModely a validační atributy.
- `UTB.Casino.Infrastructure` – EF Core, PostgreSQL, Identity, migrace, repository a implementace služeb.
- `UTB.Casino.Web` – MVC Presentation, Razor Views a Area Admin.

## Požadavky

- .NET SDK 10.x
- PostgreSQL 16+ (nebo kompatibilní verze)

## Konfigurace databáze

V `UTB.Casino.Web/appsettings.json` nastavte `ConnectionStrings:DefaultConnection` podle svého PostgreSQL serveru. Hodnota `Password=CHANGE_ME` je pouze zástupná. Heslo nevkládejte do veřejného repozitáře; pro lokální vývoj jej můžete nastavit pomocí User Secrets nebo proměnné prostředí `ConnectionStrings__DefaultConnection`.

## Migrace a spuštění

Z kořenové složky solution spusťte:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef database update --project UTB.Casino.Infrastructure --startup-project UTB.Casino.Web
dotnet run --project UTB.Casino.Web
```

Web se otevře na URL uvedené v konzoli. Databáze se vytváří pomocí EF Core migrace `202612120001_InitialCasino`; aplikace sama automaticky nespouští `EnsureCreated`.

## Vytvoření administrátora

Při prvním spuštění lze administrátora vytvořit pomocí konfigurace (heslo neukládejte do repozitáře):

```bash
dotnet user-secrets init --project UTB.Casino.Web
dotnet user-secrets set "AdminSeed:Email" "admin@example.local" --project UTB.Casino.Web
dotnet user-secrets set "AdminSeed:Password" "Use-A-Strong-Password-123" --project UTB.Casino.Web
```

Poté spusťte aplikaci. Pokud účet neexistuje, vytvoří se s rolí `Admin` a virtuálním účtem. Role `Player` a `Admin` se vytvářejí idempotentně při startu. Nová registrace automaticky vytváří roli `Player` a počáteční zůstatek 1 000 Kč.

## Funkce

- registrace, přihlášení a odhlášení přes ASP.NET Core Identity;
- role `Player` a `Admin`;
- virtuální peněženka a transakční historie;
- ruleta (číslo nebo barva), automaty (trojice/pár) a kostky (tip součtu);
- historie herních relací;
- administrační správa her, uživatelů, účtů, bonusů, transakcí a herních relací;
- vlastní validační atribut `ValidBetAttribute` spolu s Data Annotations;
- Bootstrap responzivní rozhraní.

## Bezpečnostní a provozní poznámky

- Administrace je chráněna rolí `Admin`.
- Úprava uživatele přes administrační formulář nemění ani nezobrazuje `PasswordHash`.
- Sázka a vytvoření herní relace probíhají v jedné databázové transakci; vypořádání výhry a záznam transakce také.
- Hry používají náhodné výsledky pro demonstrační účely; nejde o produkční hazardní systém.
- Před produkčním nasazením doplňte HTTPS terminaci, ochranu proti zneužití a bezpečné tajemství databáze.

## Poznámka k ověření

Zdrojový balíček byl upraven v prostředí bez nainstalovaného .NET SDK, proto zde nebylo možné spustit `dotnet build` ani ověřit migraci proti běžící instanci PostgreSQL. Tyto dva kroky proveďte po rozbalení podle příkazů výše.
