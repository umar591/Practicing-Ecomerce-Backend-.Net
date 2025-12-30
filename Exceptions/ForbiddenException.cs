namespace Ecomerce.Exceptions{

    public class ForbiddenException : ApiException
{
    public ForbiddenException(string message = "Forbidden") : base(message, 403) { }
}

}