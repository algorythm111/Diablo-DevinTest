using System;
using AutoMapper;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Menus;
using EM.DTO.Common;
using EM.DTO.Equityholders;
using EM.DTO.Menus;
using EM.Tests.Fixtures;
using Xunit;

namespace EM.Tests.MappingTests
{
    
    public class APIAutomapperTests : BaseTest
    {
        

        public APIAutomapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ValidAutomapConfigTest()
        {
            bool success = true;
            try
            {
                Mapper.AssertConfigurationIsValid();                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                success = false;
            }
            Assert.True(success);
        }


        // reinstate once we reach this part of the project
        public void ToAddressDTOMapTest()
        {

            var addressBO = new Address();
            addressBO.AddressLine1 = "foo1";
            addressBO.AddressLine2 = "foo2";
            addressBO.AddressLine3 = "foo3";
            addressBO.AddressLine4 = "foo4";
            addressBO.AsOfDate = new DateTime(2014,1,1);
            addressBO.AddressType = AddressType.Residential;
            addressBO.State = "CA";

            var dto = Mapper.Map<AddressDTO>(addressBO);

            Assert.Equal("foo1", dto.AddressLine1);
            Assert.Equal("foo2", dto.AddressLine2);
            Assert.Equal("foo3", dto.AddressLine3);
            Assert.Equal("foo4", dto.AddressLine4);
            Assert.Equal(new DateTime(2014, 1, 1), dto.AsOfDate);
            Assert.Equal("Residential", dto.AddressType);
            Assert.Equal("CA", dto.State);
        }

        // ignored until we implement equityholder
        public void ToEquityholdeerDTOMapTest()
        {

            var equityholderBO = new EquityHolder();
            equityholderBO.EquityHolderInfo.AnnualSalary = 5000;
            equityholderBO.AsOfDate = new DateTime(2014,1,1);
            equityholderBO.EquityHolderInfo.Citizenship = "USA";
            equityholderBO.ResidentialAddress = new Address() { AddressLine1 = "first address" };
            equityholderBO.BusinessAddress = new Address() { AddressLine1 = "second address" };
            equityholderBO.Id = 9;
            equityholderBO.EquityHolderCompanyInfo.IsOfficer = true;

            var dto = Mapper.Map<EquityHolderDTO>(equityholderBO);

            //Assert.Equal(5000, dto.EquityHolderInfo.AnnualSalary);
            //Assert.Equal(new DateTime(2014, 1, 1), dto.AsOfDate);
            //Assert.Equal("USA", dto.EquityHolderInfo.Citizenship);
            Assert.Equal(9, dto.Id);
            //Assert.Equal(true, dto.EquityHolderCompanyInfo.IsOfficer);
            //Assert.Equal("first address", dto.ResidentialAddress.AddressLine1);
            //Assert.Equal("second address", dto.BusinessAddress.AddressLine1);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ToMenuDTOMapTest()
        {

            var menuBO = new MenuItem();
            menuBO.Route = "I am a route";
            menuBO.SortOrder = 5;
            menuBO.Caption = "hello";

            var dto = Mapper.Map<MenuItemDTO>(menuBO);

            Assert.Equal("I am a route", dto.Route);
            Assert.Equal(5, dto.SortOrder);
            Assert.Equal("hello", dto.Caption);

        }

        // ignored until we implement equityholder
        public void FromEquityholderDTOMapTest()
        {

            var equityHolderDto = new EquityHolderDTO();
            //equityHolderDto.EquityHolderInfo.AnnualSalary = 5000;
            //equityHolderDto.AsOfDate = new DateTime(2014, 1, 1);
            //equityHolderDto.EquityHolderInfo.Citizenship = "USA";
            //equityHolderDto.ResidentialAddress = new AddressDTO() { AddressLine1 = "first address" };
            //equityHolderDto.BusinessAddress = new AddressDTO() { AddressLine1 = "second address" };
            equityHolderDto.Id = 9;
            //equityHolderDto.EquityHolderCompanyInfo.IsOfficer = true;

            var eqh = Mapper.Map<EquityHolder>(equityHolderDto);

            Assert.Equal(5000, eqh.EquityHolderInfo.AnnualSalary);
            Assert.Equal(new DateTime(2014, 1, 1), eqh.AsOfDate);
            Assert.Equal("USA", eqh.EquityHolderInfo.Citizenship);
            Assert.Equal(9, eqh.Id);
            Assert.Equal(true, eqh.EquityHolderCompanyInfo.IsOfficer);
            Assert.Equal("first address", eqh.ResidentialAddress.AddressLine1);
            Assert.Equal("second address", eqh.BusinessAddress.AddressLine1);
        }

        // reinstate once we reach this part of the project
        public void FromAddressDTOMapTest()
        {

            var addressDto = new AddressDTO();
            addressDto.AddressLine1 = "foo1";
            addressDto.AddressLine2 = "foo2";
            addressDto.AddressLine3 = "foo3";
            addressDto.AddressLine4 = "foo4";
            addressDto.AsOfDate = new DateTime(2014, 1, 1);
            addressDto.AddressType = "Work";
            addressDto.State = "CA";

            var dto = Mapper.Map<Address>(addressDto);

            Assert.Equal("foo1", dto.AddressLine1);
            Assert.Equal("foo2", dto.AddressLine2);
            Assert.Equal("foo3", dto.AddressLine3);
            Assert.Equal("foo4", dto.AddressLine4);
            Assert.Equal(new DateTime(2014, 1, 1), dto.AsOfDate);
            Assert.Equal(AddressType.Work, dto.AddressType);
            Assert.Equal("CA", dto.State);
        }

    }
}
