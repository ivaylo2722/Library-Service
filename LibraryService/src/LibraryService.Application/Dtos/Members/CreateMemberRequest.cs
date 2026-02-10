namespace LibraryService.Application.Dtos.Members;

public sealed record CreateMemberRequest(
    string FullName,
    string Email
);
