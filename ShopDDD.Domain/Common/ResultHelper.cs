using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Common
{
    public static class ResultHelper
    {
        //In class zadim ta hey tekrar code ba Result nakonim haminaro seda konim
        public static Result Success(string message, object? data = null)
        {
            return new Result
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }

        public static Result Failure(string message)
        {
            return new Result
            {
                IsSuccess = false,
                Message = message
            };
        }

        public static Result FromException(Exception ex)
        {
            return Failure(ex.Message);
        }
    }
}
