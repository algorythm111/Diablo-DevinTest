// Ambient declaration for the validation service (validation.svc.js)

interface ValidationService {
    setFieldDirty: (field: angular.IFormController) => void;
    setFormDirty: (form: angular.IFormController) => void;
    setFormPristine: (form: angular.IFormController) => void;
}
