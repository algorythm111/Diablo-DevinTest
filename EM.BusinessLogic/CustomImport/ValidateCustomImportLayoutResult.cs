using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class ValidateCustomImportLayoutResult
    {
        public ValidateCustomImportLayoutResult(bool isValid, List<MappingField> missingCustomImportLayoutColumns, List<MappingField> nonNullableInvalidColumns)
        {
            MissingCustomImportLayoutColumns = missingCustomImportLayoutColumns;
            NonNullableInvalidColumns = nonNullableInvalidColumns;
            IsValid = isValid;
        }

        public List<MappingField> MissingCustomImportLayoutColumns { get; }
        public List<MappingField> NonNullableInvalidColumns { get; }

        public bool IsValid { get; }
    }
}