using System;
using System.Linq;

namespace EM.BusinessLogic.Merge.Exceptions
{
    public class TagArgumentException : MergeException
    {
        private readonly string[] arguments;

        public TagArgumentException()
        {

        }

        public TagArgumentException(string message)
            : base(message)
        {

        }

        public TagArgumentException(string message, Exception inner)
            : base(message, inner)
        {

        }

        public TagArgumentException(string message, params string[] arguments)
            : base(message)
        {
            this.arguments = arguments;
        }

        public override string Message
        {
            get
            {
                var message = base.Message;

                if (arguments != null && arguments.Any())
                {
                    message += " Arguments: " + string.Join(":", arguments);
                }

                return message;
            }
        }
    }
}
