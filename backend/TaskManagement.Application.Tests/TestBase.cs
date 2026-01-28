using Moq;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests
{
    public class TestBase
    {
        protected Mock<IUnitOfWork> MockUnitOfWork { get; }

        protected TestBase()
        {
            MockUnitOfWork = new Mock<IUnitOfWork>();
        }
    }
    // This base class provides a mock IUnitOfWork for use in application layer tests.
    // If you have common setup/teardown logic, you can add it here.
}
