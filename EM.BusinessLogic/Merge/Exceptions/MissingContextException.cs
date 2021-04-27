using System;

namespace EM.BusinessLogic.Merge.Exceptions
{
    public class MissingContextException : MergeException
    {
        private readonly string fieldName;

        public MissingContextException()
        {

        }

        public MissingContextException(string message)
            : base(message)
        {

        }

        public MissingContextException(string message, Exception inner)
            : base(message, inner)
        {

        }

        public MissingContextException(string message, string fieldName)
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
