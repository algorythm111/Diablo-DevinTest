using System;

namespace EM.BusinessLogic.Merge
{
    public class NoContextException : MergeException
    {
        private readonly string fieldName;

        public NoContextException()
        {

        }

        public NoContextException(string message)
            : base(message)
        {

        }

        public NoContextException(string message, Exception inner)
            : base(message, inner)
        {

        }

        public NoContextException(string message, string fieldName)
            : base(message)
        {
            this.fieldName = fieldName;
        }

        public override string Message
        {
            get
            {
                var s = base.Message;
                if (!string.IsNullOrEmpty(fieldName))
                {
                    return s + Environment.NewLine + fieldName;
                }
                else
                {
                    return s;
                }
            }
        }
    }
}
