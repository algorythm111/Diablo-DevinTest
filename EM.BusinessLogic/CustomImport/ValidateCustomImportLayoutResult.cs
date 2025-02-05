using System.Collections.Generic;

namespace EM.BusinessLogic.CustomImport
{
    public class ValidateCustomImportLayoutResult
    {
        public ValidateCustomImportLayoutResult(bool isValid, 
            List<MappingField> missingCustomImportLayoutColumns, 
            List<MappingField> nonNullableInvalidColumns, 
            bool isActionTypeValid, 
            bool isOperationTypeValid)
        {
            MissingCustomImportLayoutColumns = missingCustomImportLayoutColumns;
            NonNullableInvalidColumns = nonNullableInvalidColumns;
            IsActionTypeValid = isActionTypeValid;
            IsOperationTypeValid = isOperationTypeValid;
            IsValid = isValid;
        }

        public List<MappingField> MissingCustomImportLayoutColumns { get; }

        public List<MappingField> NonNullableInvalidColumns { get; }

        public bool IsActionTypeValid { get; }

        public bool IsOperationTypeValid { get; }

        public bool IsValid { get; }
    }
}