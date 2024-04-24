using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using EM.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;

namespace EM.Entities.Repositories
{
    public class GetTableNameQueryResult
    {
        public string TableName { get; set; }
    }

    public class DeltaFilesRepository : IDeltaFilesRepository
    {
        private readonly IOracleContext _oracleContext;

        public DeltaFilesRepository(IOracleContext oracleContext, ILogger<DeltaFilesRepository> logger)
        {
            _oracleContext = oracleContext;
        }

        public Dictionary<string, int> DeleteRedundantNextGenDeltaHistoryRecords()
        {
            var transaction = _oracleContext.Database.BeginTransaction();
            var schema = ConfigurationManager.AppSettings["DefaultSchema"];
            var selectNextGenDeltaHistoryTableNamesQuery = $@"
                SELECT DISTINCT table_name as TableName
                FROM all_tables
                WHERE owner = '{schema}'
                  and table_name like 'DELTA_EXPORT_NEXTGEN_%'
            ";
            var nextGenDeltaHistoryTableNames = _oracleContext.Database.SqlQuery<GetTableNameQueryResult>(selectNextGenDeltaHistoryTableNamesQuery).Select(x => x.TableName).ToList();

            try
            {
                var results = nextGenDeltaHistoryTableNames.Select(deltaHistoryTableName => _oracleContext.Database.ExecuteSqlCommand($@"
                    delete from {deltaHistoryTableName} dht
                     where dht.transferqueueid not in
                           (SELECT transferqueueid
                              FROM (SELECT tq.transferqueueid,
                                           ROW_NUMBER() OVER(PARTITION BY tq.connectorcompanyfileid ORDER BY tq.asofdate DESC, tq.completiontimestamp DESC, tq.transferqueueid DESC) as rn
                                      from ems_transfer_queue tq
                                     where tq.transferqueueid in
                                           (select dht.transferqueueid
                                              from {deltaHistoryTableName} dht
                                             group by dht.transferqueueid)
                                       and tq.queuestateid = 9 -- select completed transfer queues
                                    )
                             WHERE rn = 1 -- do no remove latest successfully completed transfer queue items
                             UNION ALL
                             SELECT transferqueueid
                             from ems_transfer_queue tq
                             where tq.transferqueueid in
                                   (select dht.transferqueueid
                                      from {deltaHistoryTableName} dht
                                      group by dht.transferqueueid)
                               and tq.queuestateid not in (9, 10) -- do not remove items that are still in progress
                           ) 
                ")).ToList();

                transaction.Commit();
                _oracleContext.SaveChanges();

                var result = new Dictionary<string, int>(nextGenDeltaHistoryTableNames.Count);
                for (var i = 0; i < nextGenDeltaHistoryTableNames.Count; i++)
                {
                    result.Add(nextGenDeltaHistoryTableNames[i], results[i]);
                }

                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
