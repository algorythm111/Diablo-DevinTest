prompt <
prompt < Assign roles to the Autom8 user
prompt < 
set serveroutput on;

DECLARE

    current_schema VARCHAR2(256);
    user_id BS__EMS_USER.USERID%TYPE;
    user_roles sys.odcinumberlist;

BEGIN

    current_schema := upper(sys_context('userenv', 'current_schema'));

    IF current_schema not in
    (
        'DBABAML',
        'DBAEASI',
        'QAHFBAML',
        'QAHFDAILY',
        'QAHFWEEKLY',
        'QAINTBASE',
        'QAINTMAN',
        'QAINTNEW',
        'QAWEBBASE',
        'QAWEBMAN',
        'QAWEBNEW',
        'QABASEBAML',
        'QANEWBAML',
        'QAINTMANBAML',
        'QAWEBMANBAML',
        'QABLDBAML'
    )
    THEN
        dbms_output.put_line(current_schema || ' is not a QA environment');
        RETURN;
    END IF;

    user_roles := sys.odcinumberlist(
        205,    --AccountingAnonymous
        481,    --AccountingSetup
        521,    --BatchReportingOnly
        230,    --CustomerServiceRep
        30701,  --EmTestDrive
        23,     --ESPPPlanAdmin
        321,    --HrAdmin
        322,    --HrWithExercises
        4,      --ImplementationAdmin
        250,    --Modeling
        201,    --ReportsOnly
        50721,  --ReportBuilder
        31,     --SoaPptRo
        32,     --SoaTransactionsRo
        22,     --StockOptionAdmin
        1,      --SystemAdministrator
        16,     --Section16Admin
        9       --SecurityAdmin
    );

    SELECT USERID INTO user_id FROM BS__EMS_USER WHERE upper(loginid) = 'AUTOM8';

    MERGE INTO BS__EMS_USER_ROLE
    USING (SELECT ROLEID SRC_ROLEID from BS__EMS_ROLE JOIN table(user_roles) ON ROLEID = COLUMN_VALUE)
    ON (USERID = user_id AND ROLEID = SRC_ROLEID)
    WHEN NOT MATCHED THEN INSERT (USERID, ROLEID) VALUES(user_id, SRC_ROLEID);

    MERGE INTO BS__EMS_COMPANY_ROLE_USER
    USING (SELECT ROLEID SRC_ROLEID, COMPANYID SRC_COMPANYID from BS__EMS_COMPANY_ROLE JOIN table(user_roles) ON ROLEID = COLUMN_VALUE)
    ON (USERID = user_id AND ROLEID = SRC_ROLEID AND COMPANYID = SRC_COMPANYID)
    WHEN NOT MATCHED THEN INSERT (USERID, ROLEID, COMPANYID, SECURITYLEVEL) VALUES(user_id, SRC_ROLEID, SRC_COMPANYID, 2);

    MERGE INTO BS__EMS_COMPANY_ROLE_USER
    USING (SELECT ROLEID SRC_ROLEID from BS__EMS_COMPANY_ROLE JOIN table(user_roles) ON ROLEID = COLUMN_VALUE WHERE COMPANYID = 0)
    ON (USERID = user_id AND ROLEID = SRC_ROLEID AND COMPANYID = 0)
    WHEN NOT MATCHED THEN INSERT (USERID, ROLEID, COMPANYID, SECURITYLEVEL) VALUES(user_id, SRC_ROLEID, 0, 2);

    COMMIT;
    dbms_output.put_line('Assigned roles to Autom8 on ' || current_schema);

END;
/
