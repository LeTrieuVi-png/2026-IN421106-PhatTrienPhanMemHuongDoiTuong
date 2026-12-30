using EduHub.Application.CheckIns;
using Moq;
using Xunit;

namespace EduHub.Tests.CheckIns;

public class CheckInServiceTests
{
    [Fact]
    public async Task CheckIn_EventNotFound_ReturnsEventNotFound()
    {
        var qr = new Mock<IQrTokenService>();
        var repo = new Mock<ICheckInRepository>();
        var service = new CheckInService(qr.Object, repo.Object, TimeProvider.System);

        var result = await service.CheckInAsync(Guid.NewGuid(), Guid.NewGuid(), "qr");

        Assert.Equal(CheckInOutcome.EventNotFound, result.Outcome);
    }

    [Fact]
    public async Task CheckIn_ExpiredQr_ReturnsExpiredQr()
    {
        var eventId = Guid.NewGuid();
        var payloadEventId = eventId;
        var qr = new Mock<IQrTokenService>();
        qr.Setup(q => q.Validate("old-qr", out payloadEventId)).Returns(QrValidation.Expired);
        var repo = new Mock<ICheckInRepository>();
        repo.Setup(r => r.EventExistsAsync(eventId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new CheckInService(qr.Object, repo.Object, TimeProvider.System);

        var result = await service.CheckInAsync(Guid.NewGuid(), eventId, "old-qr");

        Assert.Equal(CheckInOutcome.ExpiredQr, result.Outcome);
    }
}