using System;
using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Common
{
    public class Address : BaseEntity
    {
        public Address()
        {
    
        }

        public Address(string addressLine1, string addressLine2, string addressLine3, string addressLine4, string city, string state, string district, 
                        string postalCode, string country, string phone, string fax, AddressType addressType, DateTime asOfDate)
        {
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            AddressLine3 = addressLine3;
            AddressLine4 = addressLine4;
            City = city;
            State = state;
            District = district;
            PostalCode = postalCode;
            Country = country;
            Phone = phone;
            Fax = fax;
            AddressType = addressType;
            AsOfDate = asOfDate;
        }

        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string AddressLine4 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string StateCode { get; set; }
        public string District { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public string Phone { get; set; }
        public string CellPhone { get; set; }
        public string Fax { get; set; }
        public AddressType AddressType { get; set; }
        public DateTime AsOfDate { get; set; }

        [Trace]
        protected bool Equals(Address other)
        {
            return string.Equals(AddressLine1, other.AddressLine1) && 
                string.Equals(AddressLine2, other.AddressLine2) && 
                string.Equals(City, other.City) && 
                string.Equals(AddressLine3, other.AddressLine3) && 
                string.Equals(AddressLine4, other.AddressLine4) && 
                string.Equals(State, other.State) && 
                string.Equals(District, other.District) && 
                string.Equals(PostalCode, other.PostalCode) && 
                string.Equals(Country, other.Country) && 
                string.Equals(Phone, other.Phone) && 
                string.Equals(Fax, other.Fax) && 
                string.Equals(CellPhone, other.CellPhone) &&
                AddressType == other.AddressType &&
                AsOfDate == other.AsOfDate;
        }

        [Transaction]
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Address) obj);
        }

        [Transaction]
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (AddressLine1 != null ? AddressLine1.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (AddressLine2 != null ? AddressLine2.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (City != null ? City.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (AddressLine3 != null ? AddressLine3.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (AddressLine4 != null ? AddressLine4.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (State != null ? State.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (District != null ? District.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (PostalCode != null ? PostalCode.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (Country != null ? Country.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (Phone != null ? Phone.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (Fax != null ? Fax.GetHashCode() : 0);
                hashCode = (hashCode*397) ^ (int) AddressType;
                hashCode = (hashCode*397) ^ AsOfDate.GetHashCode();
                return hashCode;
            }
        }

        [Transaction]
        public static bool operator ==(Address left, Address right)
        {
            return Equals(left, right);
        }

        [Transaction]
        public static bool operator !=(Address left, Address right)
        {
            return !Equals(left, right);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new AddressValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
