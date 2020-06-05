using EM.BusinessLogic.Interfaces;
using System.Linq;

namespace EM.Entities.Repositories.Infrastructure
{
    internal class Sequence : ISequence
    {
        private readonly IOracleContext _db;

        public string Name { get; private set; }

        public Sequence(IOracleContext db, string sequenceName)
        {
            _db = db;
            this.Name = sequenceName;
        }

        public decimal GetNextVal()
        {
            return _db.Database.SqlQuery<decimal>($"SELECT {this.Name}.NEXTVAL FROM DUAL").FirstOrDefault();
        }
    }
}
