namespace LibraryService.Application.Dtos.Members;

public sealed record MemberResponse(
    string Id,
    string FullName,
    string Email
);
