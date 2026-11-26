using System;
using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    public class ResultObject
    {
        public bool Success { get; set; } = true;

        public readonly List<string> _messages = new List<string>();

        public string Message => string.Join(Environment.NewLine, _messages);

        public ResultObject AddError(string errorMessage)
        {
            Success = false;
            _messages.Add(errorMessage);
            return this;
        }
    }

    public class ResultObject<T> : ResultObject
    {
        public T Data { get; set; }

        public ResultObject() : base()
        {
            Data = default(T);
        }

        public ResultObject(T data) : this()
        {
            Data = data;
        }
    }
}
