namespace CQRS.Application.Common.Exceptions
{
    public class NotFoundException(string entity, int id) 
        : Exception($"the {entity} with id: '{id}' not found");
}
