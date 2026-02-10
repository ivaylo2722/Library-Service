using LibraryService.Application.Dtos.Books;
using LibraryService.Application.Dtos.Members;
using LibraryService.Application.Dtos.Loans;
using LibraryService.Domain.Entities;
using Mapster;

namespace LibraryService.Application.Mapping;

public static class MapsterConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Book, BookResponse>();
        config.NewConfig<Member, MemberResponse>();
        config.NewConfig<LoanRecord, LoanRecordResponse>();
    }
}
