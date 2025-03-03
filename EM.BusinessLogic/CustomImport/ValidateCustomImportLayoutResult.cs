using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class ValidateCustomImportLayoutResult
    {
        public ValidateCustomImportLayoutResult(bool isValid, 
            List<MappingField> missingCustomImportLayoutColumns,
            List<string> invalidCustomImportLayoutColumnDateFormats,
            List<MappingField> nonNullableInvalidColumns, 
            bool isActionTypeValid, 
            bool isInvalidIgnoredLinesRegex,
            bool isOperationTypeValid)
        {
            MissingCustomImportLayoutColumns = missingCustomImportLayoutColumns;
            InvalidCustomImportLayoutColumnDateFormats = invalidCustomImportLayoutColumnDateFormats;
            NonNullableInvalidColumns = nonNullableInvalidColumns;
            IsActionTypeValid = isActionTypeValid;
            IsInvalidIgnoredLinesRegex = isInvalidIgnoredLinesRegex;
            IsOperationTypeValid = isOperationTypeValid;
            IsValid = isValid;
        }

        public List<MappingField> MissingCustomImportLayoutColumns { get; }

        public List<string> InvalidCustomImportLayoutColumnDateFormats { get; }

        public List<MappingField> NonNullableInvalidColumns { get; }

        public bool IsActionTypeValid { get; }
        public bool IsInvalidIgnoredLinesRegex { get; }

        public bool IsOperationTypeValid { get; }

        public bool IsValid { get; }
    }
}