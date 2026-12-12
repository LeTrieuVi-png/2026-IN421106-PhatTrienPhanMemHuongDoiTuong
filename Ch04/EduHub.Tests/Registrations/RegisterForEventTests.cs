using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly RegisterForEventCommandHandler _handler;

    public RegisterForEventTests()
    {
        _handler = new RegisterForEventCommandHandler(_events.Object, _registrations.Object,
            _uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);
    }

    private static Event NewEvent(int capacity = 10)
        => Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), capacity);

    private void Arrange(Event ev, Guid memberId, bool exists, int count)
    {
        _events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(exists);
        _registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(count);
    }

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        Arrange(ev, memberId, exists: false, count: 0);

        var dto = await _handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        Assert.Equal(memberId, dto.MemberId);
        _registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // _events chưa Setup nên GetByIdAsync trả null
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.HandleAsync(new RegisterForEventCommand(Guid.NewGuid(), Guid.NewGuid())));
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        Arrange(ev, memberId, exists: true, count: 0);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        var ev = NewEvent(capacity: 1);
        var memberId = Guid.NewGuid();
        Arrange(ev, memberId, exists: false, count: 1);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}