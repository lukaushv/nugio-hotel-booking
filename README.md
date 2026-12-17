# NUGIOS — Legacy Hotel Booking API

საწყისი პროექტი სასტუმროს დაჯავშნის არსებული ფუნქციონალით. პროექტი იყენებს ASP.NET Core Controllers-ს, Microsoft.Data.SqlClient-ს და SQL Server-ს. ტექნიკური დავალება ცალკე დოკუმენტით არის მოწოდებული.

## 1. წინაპირობები

- .NET 10 SDK (`dotnet --version`)
- Microsoft SQL Server 2022 ან Docker + Docker Compose
- SQL Server-ისთვის Docker-ის გამოყენებისას რეკომენდებულია x86-64 გარემო. ARM64 მოწყობილობაზე გამოიყენეთ ხელმისაწვდომი SQL Server instance.
- HTTP Client (მაგ. Visual Studio, Rider, Postman ან curl)

## 2. მონაცემთა ბაზის გაშვება Docker-ით

პროექტის root დირექტორიაში დააკოპირეთ `.env.example` ფაილი სახელით `.env` და `CHANGE_ME` შეცვალეთ ძლიერი, ლოკალური პაროლით (მინიმუმ 8 სიმბოლო, დიდი და პატარა ასოები, ციფრები და სპეციალური სიმბოლო). იგივე პაროლი გამოიყენეთ API-ის კონფიგურაციაში. `.env` არ ატვირთოთ Git-ში.

```sh
docker compose up -d --wait
```

მონაცემთა ბაზის ინიციალიზაცია (მხოლოდ ერთხელ, ცარიელ გარემოზე):

```sh
docker compose exec -T db sh -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -i /scripts/00-init.sql'
```

სკრიპტი შექმნის `NugiosLegacyBooking` ბაზას, ცხრილებს, საწყის მონაცემებსა და Stored Procedure-ს. Seed-ის გაშვების ბოლოს გამოჩნდება `SeedDateUtc`.

## 3. არსებული SQL Server-ის გამოყენება (Docker-ის ალტერნატივა)

SQL Server-ის ლოკალურ სატესტო instance-ზე, SSMS-ით ან სხვა SQL Client-ით, გაუშვით შემდეგი ფაილები თანმიმდევრობით:

1. `database/01-schema.sql`
2. `database/02-seed.sql`
3. `database/03-procedures.sql`

ინიციალიზაცია განკუთვნილია ცარიელი სატესტო ბაზისთვის. გამოიყენეთ ცალკე development გარემო; არ გაუშვათ სკრიპტები production ბაზაზე.

## 4. API-ის კონფიგურაცია და გაშვება

Root დირექტორიიდან მიუთითეთ Connection String .NET User Secrets-ის გამოყენებით. `YOUR_LOCAL_PASSWORD` ჩაანაცვლეთ თქვენი პაროლით. Docker-ის ალტერნატივის შემთხვევაში შეცვალეთ Server და ავტორიზაციის შესაბამისი მონაცემებიც.

```sh
dotnet user-secrets set --project src/Nugios.Legacy.Api/Nugios.Legacy.Api.csproj "ConnectionStrings:BookingDatabase" "Server=localhost,14333;Database=NugiosLegacyBooking;User Id=sa;Password=YOUR_LOCAL_PASSWORD;Encrypt=True;TrustServerCertificate=True"
dotnet restore Nugios.Legacy.sln
dotnet build Nugios.Legacy.sln
```

`TrustServerCertificate=True` და `sa` გამოიყენება მხოლოდ იზოლირებულ ლოკალურ გარემოში. Connection String ასევე შეიძლება მიუთითოთ `ConnectionStrings__BookingDatabase` გარემოს ცვლადით.

**Bash / zsh:**

```sh
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Nugios.Legacy.Api/Nugios.Legacy.Api.csproj --no-launch-profile -- --urls http://localhost:5080
```

**PowerShell:**

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project src/Nugios.Legacy.Api/Nugios.Legacy.Api.csproj --no-launch-profile -- --urls http://localhost:5080
```

API-ის მისამართი: `http://localhost:5080`.

## 5. არსებული API

| Method | Endpoint |
| --- | --- |
| GET | `/api/hotels/{hotelId}/availability?checkIn=YYYY-MM-DD&checkOut=YYYY-MM-DD&quantity=1` |
| POST | `/api/bookings` |
| GET | `/api/bookings/{id}` |

`requests.http` ფაილში მოცემულია მოთხოვნების მაგალითები. `checkIn` და `checkOut` შეცვალეთ SeedDateUtc-ის შესაბამისი თარიღებით (+1 და +3 დღე). Check-out თარიღი არ შედის ღამეების რაოდენობაში.

საწყისი მონაცემები მოიცავს ორ სასტუმროს (`1`, `2`), ოთხ ნომრის ტიპს (`101`, `102`, `201`, `202`), 14-დღიან Inventory-ს განსხვავებული ფასებითა და ერთ არსებულ ჯავშანს (`Id=1`). ოთახის ტიპები `101`, `102` ეკუთვნის პირველ სასტუმროს; `201`, `202` — მეორეს. თითოეული ახალი ჯავშანი ცვლის ხელმისაწვდომ რაოდენობას. საწყისი თარიღის გადამოწმება ასევე შესაძლებელია არსებული ჯავშნის `checkIn` მნიშვნელობით (SeedDateUtc + 1).

## 6. მონაცემთა განულება (მხოლოდ ამ პროექტის Docker გარემოში)

ქვემოთ მოცემული ბრძანება წაშლის ამ Compose პროექტის მონაცემთა ბაზის volume-ს და ყველა მასში შენახულ ცვლილებას. გამოიყენეთ მხოლოდ მაშინ, როცა ახალი საწყისი მონაცემები გჭირდებათ.

```sh
docker compose down -v
docker compose up -d --wait
docker compose exec -T db sh -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -i /scripts/00-init.sql'
```

Docker-ის გარეშე გამოიყენეთ ახალი, ცარიელი development instance ან ხელით გაასუფთავეთ მხოლოდ ამ დავალებისთვის გამოყოფილი მონაცემთა ბაზა.

## 7. ფაილების სტრუქტურა

- `src/Nugios.Legacy.Api` — არსებული API-ის კოდი
- `database` — SQL Schema, Seed და Stored Procedure
- `requests.http` — არსებული Endpoint-ების მაგალითები
- `compose.yaml` — SQL Server-ის ლოკალური გარემო
