using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class ValidateCustomImportLayoutResult(bool isValid, List<MappingField> missingCustomImportLayoutColumns, List<MappingField> nonNullableInvalidColumns)
    {
        public List<MappingField> MissingCustomImportLayoutColumns { get; } = missingCustomImportLayoutColumns;
        public List<MappingField> NonNullableInvalidColumns { get; } = nonNullableInvalidColumns;

        public bool IsValid { get; } = isValid;
    }
}