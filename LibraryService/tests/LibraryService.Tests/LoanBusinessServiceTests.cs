using LibraryService.Application.Dtos.Loans;
using LibraryService.Application.Services;
using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using MapsterMapper;
using Moq;
using Xunit;

namespace LibraryService.Tests;

public sealed class LoanBusinessServiceTests
{
    [Fact]
    public async Task BorrowAsync_WhenBookAndMemberExistAndBookIsFree_ShouldCreateLoanAndMarkBookBorrowed()
    {
        // Arrange
        var book = new Book { Id = "b1", Title = "T", Author = "A", PublishedYear = 2020, IsBorrowed = false };
        var member = new Member { Id = "m1", FullName = "John Doe", Email = "john@doe.com" };

        var bookRepo = new Mock<IBookRepository>();
        var memberRepo = new Mock<IMemberRepository>();
        var loanRepo = new Mock<ILoanRecordRepository>();
        var mapper = new Mock<IMapper>();

        bookRepo.Setup(r => r.GetByIdAsync("b1", It.IsAny<CancellationToken>())).ReturnsAsync(book);
        memberRepo.Setup(r => r.GetByIdAsync("m1", It.IsAny<CancellationToken>())).ReturnsAsync(member);
        bookRepo.Setup(r => r.UpdateAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        loanRepo.Setup(r => r.CreateAsync(It.IsAny<LoanRecord>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("loan1");

        mapper.Setup(m => m.Map<LoanRecordResponse>(It.IsAny<LoanRecord>()))
            .Returns((LoanRecord lr) => new LoanRecordResponse(lr.Id, lr.BookId, lr.MemberId, lr.BorrowedAtUtc, lr.ReturnedAtUtc));

        var sut = new LoanBusinessService(bookRepo.Object, memberRepo.Object, loanRepo.Object, mapper.Object);

        // Act
        var result = await sut.BorrowAsync(new BorrowBookRequest("b1", "m1"));

        // Assert
        Assert.Equal("loan1", result.Id);
        Assert.Equal("b1", result.BookId);
        Assert.Equal("m1", result.MemberId);

        bookRepo.Verify(r => r.UpdateAsync(It.Is<Book>(b => b.IsBorrowed && b.BorrowedByMemberId == "m1"), It.IsAny<CancellationToken>()), Times.Once);
        loanRepo.Verify(r => r.CreateAsync(It.IsAny<LoanRecord>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task BorrowAsync_WhenBookAlreadyBorrowed_ShouldThrow()
    {
        // Arrange
        var book = new Book { Id = "b1", Title = "T", Author = "A", PublishedYear = 2020, IsBorrowed = true, BorrowedByMemberId = "someone" };
        var member = new Member { Id = "m1", FullName = "John Doe", Email = "john@doe.com" };

        var bookRepo = new Mock<IBookRepository>();
        var memberRepo = new Mock<IMemberRepository>();
        var loanRepo = new Mock<ILoanRecordRepository>();
        var mapper = new Mock<IMapper>();

        bookRepo.Setup(r => r.GetByIdAsync("b1", It.IsAny<CancellationToken>())).ReturnsAsync(book);
        memberRepo.Setup(r => r.GetByIdAsync("m1", It.IsAny<CancellationToken>())).ReturnsAsync(member);

        var sut = new LoanBusinessService(bookRepo.Object, memberRepo.Object, loanRepo.Object, mapper.Object);

        // Act + Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.BorrowAsync(new BorrowBookRequest("b1", "m1")));
        loanRepo.Verify(r => r.CreateAsync(It.IsAny<LoanRecord>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
