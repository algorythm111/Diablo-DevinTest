using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

namespace EM.Services.Mappings.FromDTO.Companies
{
	/// <summary>
    /// 
    /// </summary>
	public class FromFixExerciseSettingsDTOProfile : Profile
	{
		/// <summary>
        /// Automapper configuration
        /// </summary>
	    protected override void Configure()
		{
		    Mapper.CreateMap<FixExerciseSettingsDTO, FixExerciseSettings>()
		        .ForMember(dest => dest.ExerciseDateNonSaleMarketClosedRule,
		            src =>
		                src.ResolveUsing(
		                    x => ReverseCompaniesEnumMapping.MapExerciseRule(x.ExerciseDateNonSaleMarketClosedRule)));

		}
	}
}