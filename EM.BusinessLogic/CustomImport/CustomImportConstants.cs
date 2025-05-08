namespace EM.BusinessLogic.CustomImport
{
    public static class RequirementTypeConstants
    {
        public const string Key = "K";
        public const string NotNull = "N";
        public const string Optional = "O";
        public const string OptionalOnInsertButNotNullOnUpdate = "U";
    }

    public static class CustomImportFileConfigCode
    {
        public const string ValidateForErrorsOnlyAction = "VALIDATE_FOR_ERRORS_ONLY_ACTION";
        public const string ImportIfNoErrorsAction = "IMPORT_IF_NO_ERRORS_ACTION";
        public const string ImportSkippingErrorsAction = "IMPORT_SKIPPING_ERRORS_ACTION";
        public const string InsertImportType = "INSERT_IMPORT_TYPE";
        public const string UpdateImportType = "UPDATE_IMPORT_TYPE";
        public const string InsertAndUpdateImportType = "INSERT_AND_UPDATE_IMPORT_TYPE";
    }

    public static class CustomImportSpecificColumnTypeCode
    {
        public const string EquityHolderAttribute = "EquityHolderAttribute";
        public const string EquityHolderAttributeAsOfDate = "EquityHolderAttributeAsOfDate";
        public const string GrantAttribute = "GrantAttribute";
    }

    public static class LayoutType
    {
        public const string CustomImport = "C";
        public const string FlexImport = "F";
    }
}
