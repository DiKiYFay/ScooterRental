namespace ScooterRental.Api.Exceptions
{
    // Сутність не знайдено -> 404 Not Found
    public class NotFoundException(string message) : Exception(message);

    // Порушено бізнес-правило -> 409 Conflict
    public class BusinessRuleException(string message) : Exception(message);

    // Немає прав на чужий ресурс -> 403 Forbidden
    public class ForbiddenException(string message) : Exception(message);
}
