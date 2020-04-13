namespace EM.BusinessLogic.Awards.Enums
{
    public enum AwardType
    {
        ALL,
        ISO,
        NQSO,
        CSAR,
        SSAR,
        PNQ,

        CPSU,
        CRSU,
        PSS,
        PSU,
        RSA,
        RSP,
        RSU,

        UKA, // rsa equivalent in the UK (MSSB)
        UKU, // rsu equivalent in the UK (MSSB)
        PSA, // phantom stock award (MSSB)
        DSU, // deferred stock unit (MSSB)

        CPSUM, // cpsu multi-tranche?
        CPSUB, // cpsu banking? different than just cpsu?
        PSSB,
        PSSM,
        PSUM,
        PSUB,

        PIU,  // Profits Interest Units Time Type
        PPIU, // Profits Interest Units Performance Type 

        // are these dead?
        SEC,
        SAR,
        RS,
        ISONQSO,
        OPTIONSARONLY

    }
}
