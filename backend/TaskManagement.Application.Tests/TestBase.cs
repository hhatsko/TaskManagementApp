using Moq;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests;

public class TestBase
{
    protected Mock<IUnitOfWork> MockUnitOfWork { get; }

    protected TestBase()
    {
        MockUnitOfWork = new Mock<IUnitOfWork>();
    }
}
