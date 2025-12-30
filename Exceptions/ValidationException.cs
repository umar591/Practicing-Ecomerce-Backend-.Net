namespace Ecomerce.Exceptions{

    public class ValidationException : ApiException
{
    public ValidationException(string message) : base(message, 422) { }
}

}