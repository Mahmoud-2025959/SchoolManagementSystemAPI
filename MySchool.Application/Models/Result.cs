using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Models
{
    public class Result
    {
        public bool Succeeded { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public string Message { get; set; }

        public static Result Success()
        {
            return new Result { Succeeded = true, Message = "Operation completed successfully" };
        }

        public static Result Success(string message)
        {
            return new Result { Succeeded = true, Message = message };
        }

        public static Result Failure(string error)
        {
            return new Result { Succeeded = false, Errors = new List<string> { error } };
        }

        // هذا الـ overload الجديد علشان ياخد List<string>
        public static Result Failure(IEnumerable<string> errors)
        {
            return new Result { Succeeded = false, Errors = errors.ToList() };
        }
    }

    public class Result<T> : Result
    {
        public T Data { get; set; }

        public static Result<T> Success(T data)
        {
            return new Result<T> { Succeeded = true, Data = data, Message = "Operation completed successfully" };
        }

        public static Result<T> Success(T data, string message)
        {
            return new Result<T> { Succeeded = true, Data = data, Message = message };
        }

        public static new Result<T> Failure(string error)
        {
            return new Result<T> { Succeeded = false, Errors = new List<string> { error } };
        }

        // هذا الـ overload الجديد علشان ياخد List<string>
        public static new Result<T> Failure(IEnumerable<string> errors)
        {
            return new Result<T> { Succeeded = false, Errors = errors.ToList() };
        }
    }
}
