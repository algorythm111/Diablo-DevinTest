using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.Equityholders;
using EM.DTO.Transactions;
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
                foreach(var item in (IEnumerable<object>)value)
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
            if ((value is WarrantDTO warrant) && 
                (IsMasked(MaskableProperty.DisplayName, maskingConfiguration) ||
                IsMasked(MaskableProperty.FirstName, maskingConfiguration) ||
                IsMasked(MaskableProperty.LastName, maskingConfiguration) ||
                IsMasked(MaskableProperty.MiddleName, maskingConfiguration) ||
                IsMasked(MaskableProperty.OwnerName, maskingConfiguration)))
            {
                warrant.OwnerName = string.Empty;
            }
            
            PropertyInfo[] properties = value.GetType().GetProperties();
            
            foreach (var propertyInfo in properties)
            {
                object[] attribute = propertyInfo.GetCustomAttributes(typeof(MaskAttribute), true);
                if (attribute.Length > 0)
                {
                    MaskAttribute myAttribute = (MaskAttribute)attribute[0];

                    if (myAttribute.PropertyName == MaskableProperty.DisplayName &&
                        (IsMasked(MaskableProperty.FirstName, maskingConfiguration) ||
                        IsMasked(MaskableProperty.LastName, maskingConfiguration)))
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
                        )
                        {
                            maskingConfiguration.Add(myAttribute.PropertyName + "ASOFDATE");
                        }

                        try { propertyInfo.SetValue(value, null); } catch (Exception ex) { }
                        try { propertyInfo.SetValue(value, string.Empty); } catch(Exception ex) { }
                        try { propertyInfo.SetValue(value, (decimal)0); } catch(Exception ex) { }
                        try { propertyInfo.SetValue(value, 0); } catch(Exception ex) { }
                        try { propertyInfo.SetValue(value, DateTime.MinValue); } catch(Exception ex) { }
                        try { propertyInfo.SetValue(value, false); } catch(Exception ex) { }
                    }
                }
            }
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
                    if(uc.ObjectKey == confName)
                    {
                        uc.ValueFromCode = string.Empty;
                    }
                }
            }

        }

        [Trace]
        private bool IsMasked(MaskableProperty maskableProperty, IList<string> maskingConfiguration)
        {
            switch(maskableProperty)
            {
                case MaskableProperty.FirstName:
                    return maskingConfiguration.Contains("FIRSTNAME-EMS_EQUITYHOLDER-11");
                case MaskableProperty.MiddleName:
                    return maskingConfiguration.Contains("MIDDLENAME-EMS_EQUITYHOLDER-11");
                case MaskableProperty.LastName:
                    return maskingConfiguration.Contains("LASTNAME-EMS_EQUITYHOLDER-11");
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
                    foreach(var conf in maskingConfiguration)
                    {
                        var confName = conf.Split('-')[0];
                        if(maskableProperty.ToString().ToUpper() == confName.ToUpper())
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
