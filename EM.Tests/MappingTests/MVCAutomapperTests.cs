using System;
using AutoMapper;
using Serilog;
using EM.UI.MVC.Mappings;
using NSubstitute;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class MVCAutomapperTests
    {
        // ignored until we implement equityholder
        public void ValidAutomapConfigTest()
        {
            var logger = Substitute.For<ILogger>();

            AutoMapperConfiguration.Configure(logger);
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
            Assert.Equal(true, success);
        }


        // ignored until we implement equityholder
        public void ToEquityHolderListViewModelTest()
        {
            //AutoMapperConfiguration.Configure();

            //var eqhDTO = new EquityHolderDTO();
            //eqhDTO.FirstName = "fname";
            //eqhDTO.LastName = "lname";
            //eqhDTO.EquityHolderCompanyInfo.HireDate = new DateTime(2014, 1, 1);
            //eqhDTO.EquityHolderCompanyInfo.IsBlackoutInsider = true;

            //var dto = Mapper.Map<EquityHolderViewModel>(eqhDTO);

            //Assert.Equal("fname lname", dto.Name);
            //Assert.Equal(new DateTime(2014, 1, 1).ToShortDateString(), dto.HireDate);
            //Assert.Equal("Yes", dto.IsBlackoutInsider);
        }

    }
}
