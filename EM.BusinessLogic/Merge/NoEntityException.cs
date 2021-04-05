using System;

namespace EM.BusinessLogic.Merge
{
    public class NoEntityException : MergeException
    {
        private readonly string entityName;
        private readonly int? entityId;

        public NoEntityException()
        {

        }

        public NoEntityException(string message)
            : base(message)
        {

        }

        public NoEntityException(string message, Exception inner)
            : base(message, inner)
        {

        }

        public NoEntityException(string message, string entityName, int entityId)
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
