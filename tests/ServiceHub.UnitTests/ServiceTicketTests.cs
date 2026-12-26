using ServiceHub.Domain;
using ServiceHub.Domain.ServiceTickets;

namespace ServiceHub.UnitTests;

public class ServiceTicketTests
{
    [Fact]
    public void NewTicket_StartsAsReceived()
    {
        var ticket = new ServiceTicket(Guid.NewGuid(), "Screen is broken");

        Assert.Equal(ServiceTicketStatus.Received, ticket.Status);
    }

    [Fact]
    public void ChangeStatus_WhenAllowed_UpdatesStatus()
    {
        var ticket = new ServiceTicket(Guid.NewGuid(), "Screen is broken");

        ticket.ChangeStatus(ServiceTicketStatus.Diagnosing);

        Assert.Equal(ServiceTicketStatus.Diagnosing, ticket.Status);
    }

    [Fact]
    public void ChangeStatus_WhenNotAllowed_ThrowsException()
    {
        var ticket = new ServiceTicket(Guid.NewGuid(), "Screen is broken");

        Assert.Throws<BusinessRuleException>(
            () => ticket.ChangeStatus(ServiceTicketStatus.Delivered));

        Assert.Equal(ServiceTicketStatus.Received, ticket.Status);
    }
}