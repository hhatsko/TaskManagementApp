using FluentAssertions;
using Xunit;

namespace TaskManagement.Integration.Tests.GraphQL;

public class MutationTests : TestBase
{
    [Fact]
    public async Task GraphQLEndpoint_ShouldBeAccessible()
    {
        // Arrange
        var query = @"
        {
            ""query"": ""{ __typename }""
        }";

        var content = new StringContent(query, System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await Client.PostAsync("/graphql", content);

        // Assert
        response.Should().NotBeNull();
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }
}
