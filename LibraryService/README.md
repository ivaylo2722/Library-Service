# LibraryService (N-tier ASP.NET Core Web API)

Тема: **Библиотека / заемане на книги**

## Покритие на изискванията
- ✅ N-tier architecture: `Domain` (Entities + Interfaces), `Infrastructure` (Mongo repositories), `Application` (services/validators/mapping), `Api` (controllers)
- ✅ Поне 2 модела: `Book`, `Member` (има и `LoanRecord`)
- ✅ Поне 2 репоситорита: `BookRepository`, `MemberRepository` (+ `LoanRecordRepository`)
- ✅ Поне 2 сървиса: `BookService`, `MemberService`
- ✅ Поне 1 бизнес сървис с 2 инжектнати интерфейса: `LoanBusinessService` (инжектира `IBookRepository`, `IMemberRepository` + `ILoanRecordRepository`)
- ✅ Един контролер за CRUD: `BooksController`
- ✅ Един контролер за бизнес сървиса: `LoansController`
- ✅ Serilog (Program.cs + appsettings.json)
- ✅ Dependency Injection (DependencyInjection.cs в Application и Infrastructure)
- ✅ IConfiguration -> IOptionsMonitor (MongoContext)
- ✅ Swagger
- ✅ HealthCheck: `/health` (Mongo)
- ✅ Mapper: Mapster
- ✅ FluentValidator: `CreateBookRequestValidator`
- ✅ MongoDB
- ✅ Unit tests (xUnit + Moq): 1 позитивен + 1 негативен сценарий за `BorrowAsync`

## Стартиране
1. Пусни MongoDB локално (docker):
   ```bash
   docker run -d --name mongo -p 27017:27017 mongo:7
   ```
2. Настрой `Mongo:ConnectionString` при нужда в `src/LibraryService.Api/appsettings.json`
3. Build/Run от Visual Studio или:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project src/LibraryService.Api
   ```
4. Swagger: `/swagger`
5. Health: `/health`

## Примерни заявки
- `POST /api/books`
- `POST /api/members`
- `POST /api/loans/borrow`
- `POST /api/loans/return`
