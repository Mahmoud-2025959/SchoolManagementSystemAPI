namespace MySchool.Domain.Entities
{
    public class IdentityResponse
    {
        public bool Succeeded { get; protected set; }
        public string Message { get; protected set; }
        public List<string> Errors { get; set; }

        public static IdentityResponse Success()
        {
            return new IdentityResponse { Succeeded = true };
        }

        public static IdentityResponse Success(string message)
        {
            return new IdentityResponse { Succeeded = true, Message = message };
        }

        public static IdentityResponse Fail()
        {
            return new IdentityResponse { Succeeded = false };
        }

        public static IdentityResponse Fail(string message)
        {
            return new IdentityResponse { Succeeded = false, Message = message };
        }

        public static IdentityResponse Fail(string message, List<string> errors)
        {
            return new IdentityResponse { Succeeded = false, Message = message, Errors = errors };
        }

        public static IdentityResponse Fail(List<string> errors)
        {
            return new IdentityResponse { Succeeded = false, Errors = errors };
        }
    }
}
