using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.API.GraphQL
{
    public class EmailType : ObjectType<Email>
    {
        protected override void Configure(IObjectTypeDescriptor<Email> descriptor)
        {
            descriptor.Name("Email");
            descriptor.Field(e => e.Value).Type<NonNullType<StringType>>();
        }
    }
}
