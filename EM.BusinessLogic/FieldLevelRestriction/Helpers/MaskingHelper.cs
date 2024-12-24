using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction.Processors
{
    public class MaskingHelper
    {

        private const string EQUITYHOLDER_ATTRIBUTE_PREFIX = "PA-";

        private IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;
        private int selectedCompanyId { get; set; }
        private int selectedUserId { get; set; }
        IList<string> maskingConfiguration { get; set; }

        public MaskingHelper(IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionMaskingRepository)
        {
            _fieldLevelRestrictionMaskingRepository = fieldLevelRestrictionMaskingRepository ?? throw new ArgumentNullException(nameof(fieldLevelRestrictionMaskingRepository));
        }

        [Trace]
        public void FetchConfiguration(int companyId, int userId)
        {
            if (selectedCompanyId == companyId && selectedUserId == userId)
            { return; }

            selectedCompanyId = companyId;
            selectedUserId = userId;
            maskingConfiguration = _fieldLevelRestrictionMaskingRepository.GetMaskingConfiguration(companyId, userId).Result;
        }


        [Trace]
        public void ReplaceEquityHolderFields(int companyId, int userId, EquityHolderDTO obj, EquityHolderDTO objOld)
        {
            var configs = _fieldLevelRestrictionMaskingRepository.GetMaskMembersByUserId(userId, companyId).Result;

            if (configs == null) return;

            var isProfileMasked = configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.Profile)?.IsSelected == true;
            var isUDFMasked = configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.UDF)?.IsSelected == true;
            var isPaMasked = configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.ParticipantAttribute)?.IsSelected == true;


            foreach (var config in configs
                .Where(x => x.IsSelected &&
                (x.ParentMemberId == (int)MaskCategroy.PersonalInfo ||
                x.ParentMemberId == (int)MaskCategroy.Status ||
                x.ParentMemberId == (int)MaskCategroy.Name)))
            {
                switch (config.DisplayName)
                {
                    case "FIRST NAME":
                        obj.FirstName = objOld.FirstName;
                        break;
                    case "LAST NAME":
                        obj.LastName = objOld.LastName;
                        break;
                    case "MIDDLE NAME":
                        obj.MiddleName = objOld.MiddleName;
                        break;
                    case "OWNER NAME":
                        obj.OwnerName = objOld.OwnerName;
                        break;
                    case "PARTICIPANT ID":
                        obj.EquityHolderCode = objOld.EquityHolderCode;
                        break;
                    case "BIRTH DATE":
                        obj.DateOfBirth = objOld.DateOfBirth;
                        break;
                    case "RETIREMENT ELIGIBILITY DATE":
                        obj.RetirementEligibilityDate = objOld.RetirementEligibilityDate;
                        break;
                    case "TAX RETIREMENT ELIGIBILITY DATE":
                        obj.TaxationREDate = objOld.TaxationREDate;
                        break;
                    case "NICKNAME":
                        obj.NickName = objOld.NickName;
                        break;
                    case "TAX ID":
                        obj.TaxID = objOld.TaxID;
                        break;
                    case "TRANSFER AGENT ACCOUNT #":
                        obj.TransferAgentAccountNumber = objOld.TransferAgentAccountNumber;
                        break;
                    case "SECURITY OWNER CATEGORY":
                        obj.EquityHolderInfo.SecurityHolderCategory = objOld.EquityHolderInfo.SecurityHolderCategory;
                        obj.EquityHolderInfo.SecurityHolderCategoryAsOf = objOld.EquityHolderInfo.SecurityHolderCategoryAsOf;
                        break;
                    case "SECURITY OWNER GROUP":
                        obj.EquityHolderInfo.SecurityHolderGroup = objOld.EquityHolderInfo.SecurityHolderGroup;
                        obj.EquityHolderInfo.SecurityHolderGroupAsOf = objOld.EquityHolderInfo.SecurityHolderGroupAsOf;
                        break;
                    case "REFERENCE FIELD":
                        obj.ReferenceField = objOld.ReferenceField;
                        break;


                    case "COMPENSATION SOURCE":
                        obj.EquityHolderInfo.CompensationSource = objOld.EquityHolderInfo.CompensationSource;
                        obj.EquityHolderInfo.CompensationSourceAsOf = objOld.EquityHolderInfo.CompensationSourceAsOf;
                        break;
                    case "STATUS":
                        obj.EquityHolderCompanyInfo.Status = objOld.EquityHolderCompanyInfo.Status;
                        obj.EquityHolderCompanyInfo.StatusAsOf = objOld.EquityHolderCompanyInfo.StatusAsOf;
                        break;
                    case "HIRE DATE":
                        obj.EquityHolderCompanyInfo.HireDate = objOld.EquityHolderCompanyInfo.HireDate;
                        obj.EquityHolderCompanyInfo.HireDateAsOf = objOld.EquityHolderCompanyInfo.HireDateAsOf;
                        break;
                    case "TERMINATION DATE":
                        obj.EquityHolderCompanyInfo.TerminationDate = objOld.EquityHolderCompanyInfo.TerminationDate;
                        obj.EquityHolderCompanyInfo.TerminationDateAsOf = objOld.EquityHolderCompanyInfo.TerminationDateAsOf;
                        break;
                    case "CITIZENSHIP":
                        obj.EquityHolderInfo.Citizenship = objOld.EquityHolderInfo.Citizenship;
                        obj.EquityHolderInfo.CitizenshipAsOf = objOld.EquityHolderInfo.CitizenshipAsOf;
                        break;
                    case "TERMINATION REASON":
                        obj.EquityHolderCompanyInfo.TerminationType = objOld.EquityHolderCompanyInfo.TerminationType;
                        obj.EquityHolderCompanyInfo.TerminationTypeAsOf = objOld.EquityHolderCompanyInfo.TerminationTypeAsOf;
                        break;
                    case "EXERCISE TAX TREATMENT":
                        obj.EquityHolderInfo.ExerciseTaxTreatment = objOld.EquityHolderInfo.ExerciseTaxTreatment;
                        obj.EquityHolderInfo.ExerciseTaxTreatmentAsOf = objOld.EquityHolderInfo.ExerciseTaxTreatmentAsOf;
                        break;
                    case "RELATIONSHIP":
                        obj.EquityHolderCompanyInfo.Relationship = objOld.EquityHolderCompanyInfo.Relationship;
                        obj.EquityHolderCompanyInfo.RelationshipAsOf = objOld.EquityHolderCompanyInfo.RelationshipAsOf;

                        break;
                    case "HOME COUNTRY":
                        obj.EquityHolderInfo.HomeCountry = objOld.EquityHolderInfo.HomeCountry;
                        obj.EquityHolderInfo.HomeCountryAsOf = objOld.EquityHolderInfo.HomeCountryAsOf;
                        break;
                    case "10b5-1":
                        obj.EquityHolderInfo.Is10b51 = objOld.EquityHolderInfo.Is10b51;
                        obj.EquityHolderInfo.Is10b51AsOf = objOld.EquityHolderInfo.Is10b51AsOf;
                        break;
                    case "HOST COUNTRY":
                        obj.EquityHolderInfo.HostCountry = objOld.EquityHolderInfo.HostCountry;
                        obj.EquityHolderInfo.HostCountryAsOf = objOld.EquityHolderInfo.HostCountryAsOf;
                        break;
                    case "EXPATRIATE TAX STATUS":
                        obj.EquityHolderInfo.ExpatriateTaxStatus = objOld.EquityHolderInfo.ExpatriateTaxStatus;
                        obj.EquityHolderInfo.ExpatriateTaxStatusAsOf = objOld.EquityHolderInfo.ExpatriateTaxStatusAsOf;
                        break;
                    case "ANNUAL SALARY":
                        obj.EquityHolderInfo.AnnualSalary = objOld.EquityHolderInfo.AnnualSalary;
                        obj.EquityHolderInfo.AnnualSalaryAsOf = objOld.EquityHolderInfo.AnnualSalaryAsOf;
                        break;
                    case "TAX GROUP":
                        obj.EquityHolderInfo.TaxGroup = objOld.EquityHolderInfo.TaxGroup;
                        obj.EquityHolderInfo.TaxGroupAsOf = objOld.EquityHolderInfo.TaxGroupAsOf;
                        break;
                    case "COMMENTS":
                        obj.Comments = objOld.Comments;
                        break;

                }
            }

            if (isProfileMasked || isUDFMasked)
            {
                obj.EquityHolderBrokerData = objOld.EquityHolderBrokerData;
            }
            else
            {
                foreach (var oldCode in objOld.EquityHolderBrokerData.UserCodes)
                {
                    var udfSetting = configs
                        .FirstOrDefault(x => x.ParentMemberId == (int)MaskCategroy.UDF && x.DisplayName == oldCode.ObjectKey);
                    if (udfSetting?.IsSelected != true) continue;

                    var newCode = obj.EquityHolderBrokerData.UserCodes
                     .Find(x => x.ObjectKey == oldCode.ObjectKey);
                    if (newCode == null)
                    {

                        obj.EquityHolderBrokerData.UserCodes.Add(oldCode);
                    }
                    else
                    {
                        newCode.ValueFromCode = oldCode.ValueFromCode;
                    }
                }
            }

            if (isProfileMasked || isPaMasked)
            {
                obj.EquityHolderAttributes = objOld.EquityHolderAttributes;
            }
            else
            {
                foreach (var oldAttr in objOld.EquityHolderAttributes)
                {
                    var attrSetting = configs
                        .FirstOrDefault(x => x.ParentMemberId == (int)MaskCategroy.ParticipantAttribute && x.MemberId == oldAttr.AttributeId);
                    if (attrSetting?.IsSelected != true) continue;

                    var newAttr = obj.EquityHolderAttributes?
                     .FirstOrDefault(x => x.AttributeId == oldAttr.AttributeId);
                    if (newAttr == null)
                    {
                        obj.EquityHolderAttributes.Add(oldAttr);
                    }
                    else
                    {
                        newAttr.Value = oldAttr.Value;
                        newAttr.AsOfDate = oldAttr.AsOfDate;
                    }
                }
            }

            if (configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.Employment)?.IsSelected == true)
            {
                var status = obj.EquityHolderCompanyInfo.Status;
                var statusAsOf = obj.EquityHolderCompanyInfo.StatusAsOf;
                var relationship = obj.EquityHolderCompanyInfo.Relationship;
                var relationshipAsOf = obj.EquityHolderCompanyInfo.RelationshipAsOf;
                var terminationType = obj.EquityHolderCompanyInfo.TerminationType;
                var terminationAsOf = obj.EquityHolderCompanyInfo.TerminationTypeAsOf;
                obj.EquityHolderCompanyInfo = objOld.EquityHolderCompanyInfo;

                obj.EquityHolderCompanyInfo.Status = status;
                obj.EquityHolderCompanyInfo.StatusAsOf = statusAsOf;
                obj.EquityHolderCompanyInfo.Relationship = relationship;
                obj.EquityHolderCompanyInfo.RelationshipAsOf = relationshipAsOf;
                obj.EquityHolderCompanyInfo.TerminationType = terminationType;
                obj.EquityHolderCompanyInfo.TerminationTypeAsOf = terminationAsOf;

            }


            if (configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.Contact)?.IsSelected == true)
            {
                obj.EmailAddress = objOld.EmailAddress;
                obj.BusinessAddress = objOld.BusinessAddress;
                obj.ResidentialAddress = objOld.ResidentialAddress;
            }


            if (configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.TaxWithholding)?.IsSelected == true)
            {
                obj.TaxWithholdings = objOld.TaxWithholdings;
            }

            if (configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.Compensation)?.IsSelected == true)
            {
                obj.CompensationHistory = objOld.CompensationHistory;
            }

            if (configs?.FirstOrDefault(x => x.MemberId == (int)MaskCategroy.Beneficiaries)?.IsSelected == true)
            {
                obj.Beneficiaries = objOld.Beneficiaries;
            }
        }

        /// <summary>
        /// FetchConfiguration method should be called before calling this method
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        [Trace]
        public void Mask<T>(T value)
        {

            if (maskingConfiguration == null) return;

            if (value is IEnumerable<object>)
            {
                foreach (var item in (IEnumerable<object>)value)
                {
                    MaskObject(item);
                }
            }
            else
            {
                MaskObject(value);
            }
        }

        [Trace]
        private void MaskObject<T>(T value)
        {
            PropertyInfo[] properties = value.GetType().GetProperties();

            foreach (var propertyInfo in properties)
            {
                object[] attribute = propertyInfo.GetCustomAttributes(typeof(MaskAttribute), true);
                if (attribute.Length > 0)
                {
                    MaskAttribute myAttribute = (MaskAttribute)attribute[0];


                    if (myAttribute.PropertyName == MaskableProperty.HireDate ||
                        myAttribute.PropertyName == MaskableProperty.HireDateAsOfDate ||
                        myAttribute.PropertyName == MaskableProperty.TerminationDate ||
                        myAttribute.PropertyName == MaskableProperty.TerminationDateAsOfDate)
                    { }

                    if (myAttribute.PropertyName == MaskableProperty.DisplayName &&
                        (IsMasked(MaskableProperty.FirstName, maskingConfiguration) ||
                        IsMasked(MaskableProperty.LastName, maskingConfiguration) ||
                        IsMasked(MaskableProperty.MiddleName, maskingConfiguration) ||
                        IsMasked(MaskableProperty.OwnerName, maskingConfiguration)))
                    {
                        try { propertyInfo.SetValue(value, string.Empty); } catch (Exception ex) { }
                    }

                    if (
                        IsMasked(myAttribute.PropertyName, maskingConfiguration)
                    )
                    {
                        if (myAttribute.PropertyName == MaskableProperty.CompensationSource
                        || myAttribute.PropertyName == MaskableProperty.Citizenship
                        || myAttribute.PropertyName == MaskableProperty.Is10b51
                        || myAttribute.PropertyName == MaskableProperty.Status
                        || myAttribute.PropertyName == MaskableProperty.HireDate
                        || myAttribute.PropertyName == MaskableProperty.TerminationDate
                        || myAttribute.PropertyName == MaskableProperty.TerminationReason
                        || myAttribute.PropertyName == MaskableProperty.ExerciseTaxTreatment
                        || myAttribute.PropertyName == MaskableProperty.Relationship
                        || myAttribute.PropertyName == MaskableProperty.HomeCountry
                        || myAttribute.PropertyName == MaskableProperty.HostCountry
                        || myAttribute.PropertyName == MaskableProperty.ExpatriateTaxStatus
                        || myAttribute.PropertyName == MaskableProperty.AnnualSalary
                        || myAttribute.PropertyName == MaskableProperty.Title
                        || myAttribute.PropertyName == MaskableProperty.Department
                        || myAttribute.PropertyName == MaskableProperty.Section
                        || myAttribute.PropertyName == MaskableProperty.Subsidiary
                        || myAttribute.PropertyName == MaskableProperty.ExperienceGroup
                        || myAttribute.PropertyName == MaskableProperty.SecurityOwnerCategory
                        || myAttribute.PropertyName == MaskableProperty.SecurityOwnerGroup
                        || myAttribute.PropertyName == MaskableProperty.TerminationReason
                        || myAttribute.PropertyName == MaskableProperty.BlackoutInsider
                        || myAttribute.PropertyName == MaskableProperty.Section16Insider
                        || myAttribute.PropertyName == MaskableProperty.Officer
                        || myAttribute.PropertyName == MaskableProperty.Director
                        || myAttribute.PropertyName == MaskableProperty.NamedExecutive
                        || myAttribute.PropertyName == MaskableProperty.IsOver10PercentOwner
                        || myAttribute.PropertyName == MaskableProperty.TaxGroup
                    )
                        {
                            maskingConfiguration.Add(myAttribute.PropertyName + "ASOFDATE");
                        }

                        if (IsNullable(propertyInfo)) { propertyInfo.SetValue(value, null); }
                        else if (propertyInfo.PropertyType == typeof(string)) { propertyInfo.SetValue(value, string.Empty); }
                        else if (propertyInfo.PropertyType == typeof(bool)) { propertyInfo.SetValue(value, false); }
                        else if (propertyInfo.PropertyType == typeof(int)) { propertyInfo.SetValue(value, 0); }
                        else if (propertyInfo.PropertyType == typeof(decimal)) { propertyInfo.SetValue(value, (decimal)0); }
                        else if (propertyInfo.PropertyType == typeof(DateTime)) { propertyInfo.SetValue(value, DateTime.MinValue); }
                    }
                }
            }
        }

        private static bool IsNullable(PropertyInfo property)
        {
            // Get the type of the property
            Type propertyType = property.PropertyType;

            // If it's a reference type, it is nullable
            if (!propertyType.IsValueType)
            {
                return true;
            }

            // If it's a value type, check if it's a nullable value type (Nullable<T>)
            return Nullable.GetUnderlyingType(propertyType) != null;
        }

        /// <summary>
        /// FetchConfiguration method should be called before calling this method
        /// </summary>
        /// <param name="value"></param>
        [Trace]
        public void MaskEquityHolderAttributes(IList<EquityHolderAttributeMappingDto> value)
        {
            if (maskingConfiguration == null) return;

            foreach (var att in value)
            {
                if (IsEquityHolderAttributeMasked(att.Name))
                {
                    att.Value = string.Empty;
                    att.AsOfDate = DateTime.MinValue;
                }

            }
        }

        /// <summary>
        /// FetchConfiguration method should be called before calling this method
        /// </summary>
        /// <param name="userCodesDTOs"></param>
        [Trace]
        public void MaskUserDefinedFields(IList<UserCodesDTO> userCodesDTOs)
        {
            if (maskingConfiguration == null) return;

            foreach (var uc in userCodesDTOs)
            {
                foreach (var conf in maskingConfiguration.Where(mc => mc.Contains("USERCODE")))
                {
                    var confName = conf.Split('-')[0];
                    if (uc.ObjectKey == confName)
                    {
                        uc.ValueFromCode = string.Empty;
                    }
                }
            }

        }

        [Trace]
        private bool IsMasked(MaskableProperty maskableProperty, IList<string> maskingConfiguration)
        {

            if (maskableProperty == MaskableProperty.TaxGroup ||
               maskableProperty == MaskableProperty.TaxationRetirementEligibilityDate ||
               maskableProperty == MaskableProperty.Status)
            { }

            switch (maskableProperty)
            {
                case MaskableProperty.FirstName:
                    return maskingConfiguration.Any(x => x.Contains("FIRSTNAME-EMS_EQUITYHOLDER"));
                case MaskableProperty.MiddleName:
                    return maskingConfiguration.Any(x => x.Contains("MIDDLENAME-EMS_EQUITYHOLDER"));
                case MaskableProperty.LastName:
                    return maskingConfiguration.Any(x => x.Contains("LASTNAME-EMS_EQUITYHOLDER"));
                case MaskableProperty.HomeCountry:
                    return maskingConfiguration.Contains("HOMECOUNTRY-EMS_EQUITYHOLDER_DATA-12");
                case MaskableProperty.Is10b51:
                    return maskingConfiguration.Contains("10B5-1-EMS_EQUITYHOLDER_DATA-12");
                case MaskableProperty.Branch:
                    return maskingConfiguration.Contains("BRANCH/LOCATION-EMS_EQUITYHOLDER_LOOKUP_CATEG-21");
                case MaskableProperty.TaxYearWithHolding:
                    return maskingConfiguration.Contains("TAXYEAR-EMS_TAX_ITEM_WITHHOLDING-41");
                case MaskableProperty.YTDAmountWithHolding:
                    return maskingConfiguration.Contains("YTDAMOUNT-EMS_TAX_ITEM_WITHHOLDING-41");
                case MaskableProperty.TaxYear:
                    return maskingConfiguration.Contains("TAXYEAR-EMS_EQUITYHOLDER_YTD_COMP-51");
                case MaskableProperty.YTDAmount:
                    return maskingConfiguration.Contains("YTDAMOUNT-EMS_EQUITYHOLDER_YTD_COMP-51");
                case MaskableProperty.IsOver10PercentOwner:
                    return maskingConfiguration.Contains(">10%SHAREHOLDER-EMS_EQUITYHOLDER_DATA-21");
                case MaskableProperty.TransferAgentAccount:
                    return maskingConfiguration.Contains("TRANSFERAGENTACCOUNT#-EMS_EQUITYHOLDER-11");
                case MaskableProperty.Country:
                    return maskingConfiguration.Contains("HOMECOUNTRY-EMS_EQUITYHOLDER_LOCATION-31");
                case MaskableProperty.HomeDistrict:
                    return maskingConfiguration.Contains("HOMEDISTRICT/REGION-EMS_EQUITYHOLDER_LOCATION-31");


                default:
                    foreach (var conf in maskingConfiguration)
                    {
                        var confName = conf.Split('-')[0];
                        if (maskableProperty.ToString().ToUpper() == confName.ToUpper())
                        {
                            return true;
                        }
                    }
                    break;

            }
            return false;
        }

        [Trace]
        private bool IsEquityHolderAttributeMasked(string name)
        {
            return maskingConfiguration.Contains(EQUITYHOLDER_ATTRIBUTE_PREFIX + name);
        }
    }
}
