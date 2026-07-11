namespace MySchool.Shared.Wrappers
{
    public class Response<T>
    {
        public T? Data { get; set; }
        public int Code { get; set; }
        public List<string> Errors { get; set; } = new();
        public DateTime Timestamp { get; set; }
        public Guid CorrelationId { get; set; }
        public bool Succeeded { get; set; }

        public Response()
        {
            Timestamp = DateTime.UtcNow;
        }

        public static Response<T> Success(T data, int code = BusinessCode.Success)
        {
            return new Response<T>
            {
                Data = data,
                Code = code,
                Succeeded = true,
                Timestamp = DateTime.UtcNow
            };
        }

        public static Response<T> Failure(List<string> errors, int code = BusinessCode.InternalError)
        {
            return new Response<T>
            {
                Errors = errors,
                Code = code,
                Succeeded = false,
                Timestamp = DateTime.UtcNow
            };
        }

        public static Response<T> Failure(string error, int code = BusinessCode.InternalError)
        {
            return new Response<T>
            {
                Errors = new List<string> { error },
                Code = code,
                Succeeded = false,
                Timestamp = DateTime.UtcNow
            };
        }
    }
}
