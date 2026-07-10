using System;
using System.Collections.Generic;
using System.Linq;

namespace MySchool.Domain.Entities
{
    public class Response<T>
    {
        public bool Succeeded { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
        public int StatusCode { get; set; } = 200;

        public Response() { }

        public Response(T data, string message)
        {
            Succeeded = true;
            Data = data;
            Message = message;
        }

        public Response(string message)
        {
            Succeeded = false;
            Message = message;
        }

        public static Response<T> Success()
        {
            return new Response<T> { Succeeded = true };
        }

        public static Response<T> Success(string message)
        {
            return new Response<T> { Succeeded = true, Message = message };
        }

        public static Response<T> Success(T data, string message)
        {
            return new Response<T> { Succeeded = true, Data = data, Message = message };
        }

        public static Response<T> Success(T data, string message, int statusCode)
        {
            return new Response<T> { Succeeded = true, Data = data, Message = message, StatusCode = statusCode };
        }

        public static Response<T> Fail()
        {
            return new Response<T> { Succeeded = false };
        }

        public static Response<T> Fail(string message)
        {
            return new Response<T> { Succeeded = false, Message = message };
        }

        public static Response<T> Fail(string message, int statusCode)
        {
            return new Response<T> { Succeeded = false, Message = message, StatusCode = statusCode };
        }

        public static Response<T> Fail(string message, List<string> errors)
        {
            return new Response<T> { Succeeded = false, Message = message, Errors = errors };
        }

        public static Response<T> Fail(string message, List<string> errors, int statusCode)
        {
            return new Response<T> { Succeeded = false, Message = message, Errors = errors, StatusCode = statusCode };
        }

        public static Response<T> Fail(List<string> errors)
        {
            return new Response<T> { Succeeded = false, Errors = errors };
        }

        public override string ToString()
        {
            return Succeeded ?
                Message :
                Errors == null || Errors.Count == 0 ?
                    Message :
                    $"{Message} : {string.Join(",", Errors)}";
        }
    }

    public class ResponseResult
    {
        public bool Succeeded { get; set; }
        public string PROJ_Library_Name { get; set; } // Optional property
        public string Message { get; set; }
        public int StatusCode { get; set; } = 200;

        public static ResponseResult Success(string message = "Operation completed successfully")
        {
            return new ResponseResult { Succeeded = true, Message = message };
        }

        public static ResponseResult Fail(string message = "Operation failed")
        {
            return new ResponseResult { Succeeded = false, Message = message };
        }

        public static ResponseResult Fail(string message, int statusCode)
        {
            return new ResponseResult { Succeeded = false, Message = message, StatusCode = statusCode };
        }
    }
}