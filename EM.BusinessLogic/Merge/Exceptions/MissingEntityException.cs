using System;

namespace EM.BusinessLogic.Merge.Exceptions
{
    public class MissingEntityException : MergeException
    {
        private readonly string entityName;
        private readonly int? entityId;

        public MissingEntityException()
        {

        }

        public MissingEntityException(string message)
            : base(message)
        {

        }

        public MissingEntityException(string message, Exception inner)
            : base(message, inner)
        {

        }

        public MissingEntityException(string message, string entityName, int entityId)
            : base(message)
        {
            this.entityName = entityName;
            this.entityId = entityId;
        }

        public override string Message
        {
            get
            {
                var message = base.Message;

                if (!string.IsNullOrEmpty(entityName))
                {
                    message = message + Environment.NewLine + entityName;
                    if (entityId.HasValue)
                    {
                        message += " ID: " + entityId.ToString();
                    }
                }

                return message;
            }
        }
    }
}
