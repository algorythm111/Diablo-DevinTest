using System;
using System.Collections.Generic;
using System.Data;
using EM.BusinessLogic.CapControls.Schedules;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Common
{
	public class DebtsDividends
	{
		public decimal Principal { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public DebtFreqency Frequency { get; set; }
		public decimal InterestRate { get; set; }
		public DebtCalcType CalcType { get; set; }
		public DebtPaymentType PaymentTypeID { get; set; }
		public bool ConvertInterestCT { get; set; }
		public decimal ConvertPPS { get; set; }
		public decimal ConvertDiscount { get; set; }
		public List<Debt> DebtList { get; set; }
		public List<Debt> DSLDebtList { get; set; }
		private bool overflow = false;
		private short overflowDays = 0;
		public bool HideInCaptable { get; set; }
		public DebtScheduleList DebtSchedule { get; set; }
		public decimal Interest { get; set; }
		public DebtDivType DDType { get; set; }

		public DebtsDividends(decimal principal, DebtFreqency freqency, DebtCalcType calcType, bool conInterestCT, DebtPaymentType paymentTypeID, DebtScheduleList dsl, DateTime? endDate, DebtDivType ddType)
		{
			DDType = ddType;

			HideInCaptable = false;
			Principal = principal;
			//            StartDate = startDate;
			if (endDate != null)
				EndDate = (DateTime)endDate;

			Frequency = freqency;
			//            InterestRate = interestRate;
			CalcType = calcType;
			ConvertInterestCT = conInterestCT;
			PaymentTypeID = paymentTypeID;
			DebtSchedule = dsl;

			if (dsl != null)
			{
				if (dsl.DebtSchedule.Count > 0)
				{
					StartDate = dsl.DebtSchedule[0].StartDate;

					if ((EndDate.Year == 1) || (EndDate > dsl.DebtSchedule[dsl.DebtSchedule.Count - 1].EndDate))
						EndDate = dsl.DebtSchedule[dsl.DebtSchedule.Count - 1].EndDate;
				}
			}
		}

		[Trace]
		private short GetPeriods(DateTime startDate, DateTime endDate, short periodDiv, DebtFreqency df)
		{
			overflow = false;
			short totalMonths = 0;
			DateTime tmpEndDate = endDate.AddDays(1);

			DateTime d1 = (df == DebtFreqency.Daily) ? startDate.AddDays(1) : startDate.AddMonths(1);
			while (d1 <= tmpEndDate)
			{
				totalMonths++;
				d1 = (df == DebtFreqency.Daily) ? d1.AddDays(1) : d1.AddMonths(1);
			}
			// Get the end month based on period
			DateTime perEndDate = DateTime.Now;
			//perEndDate = startDate.AddMonths((((totalMonths) / periodDiv) * periodDiv) + 1);
			perEndDate = (df == DebtFreqency.Daily) ? startDate.AddDays((((totalMonths) / periodDiv) * periodDiv)) : startDate.AddMonths((((totalMonths) / periodDiv) * periodDiv));

			// Get the remaining days between the period end and the end date
			TimeSpan remainDays = tmpEndDate - perEndDate;
			short remainingDays = (short)remainDays.TotalDays;

			// Get any leap days in the remaining days to remove
			short leapDays = CapHelper.GetLeapDaysBetween(perEndDate, tmpEndDate);

			remainingDays -= leapDays;
			if (remainingDays < 0)
				remainingDays = 0;

			// Check if first day is leap day
			leapDays = CapHelper.GetLeapDaysBetween(startDate, startDate.AddDays(1));
			remainingDays -= leapDays;

			// Get the leapdays between the two dates
			leapDays = CapHelper.GetLeapDaysBetween(startDate, endDate);

			if (remainingDays > 0 || leapDays > 0)
			{
				overflow = true;
				overflowDays = (short)(remainingDays + leapDays);
			}

			return Convert.ToInt16(totalMonths / periodDiv);
		}

		[Transaction]
		public void CreateDebtSchedule(DebtDaysYears dayYears)
		{
			DebtList = new List<Debt>();

			short freqMonthAdd = 0;
			short freqPeriodPerYear = 0;
			switch (Frequency)
			{
				case DebtFreqency.Annual:
					freqMonthAdd = 12;
					freqPeriodPerYear = 1;
					break;
				case DebtFreqency.Monthly:
					freqMonthAdd = 1;
					freqPeriodPerYear = 12;
					break;
				case DebtFreqency.Daily:
					freqMonthAdd = 1;
					freqPeriodPerYear = (dayYears == DebtDaysYears.Y365) ? (short)365 : (short)360;
					break;
				case DebtFreqency.Quarterly:
					freqMonthAdd = 3;
					freqPeriodPerYear = 4;
					break;
				case DebtFreqency.SemiAnnual:
					freqMonthAdd = 6;
					freqPeriodPerYear = 2;
					break;
			}

			short periods = GetPeriods(StartDate, EndDate, freqMonthAdd, Frequency);

			if (CalcType == DebtCalcType.Amortize)
				RunAmortization(Principal, StartDate, periods, InterestRate, freqMonthAdd, freqPeriodPerYear, Frequency, dayYears);
			else if (CalcType == DebtCalcType.NonCompound)
				RunNonCompounding(Principal, StartDate, periods, InterestRate, freqMonthAdd, freqPeriodPerYear, EndDate, Frequency, dayYears);
			else
				RunCompounding(Principal, StartDate, periods, InterestRate, freqMonthAdd, freqPeriodPerYear, EndDate, Frequency, dayYears);
		}

		[Transaction]
		public void RunNonCompounding(decimal principal, DateTime startDate, short periods, decimal interestRate, short freqMonthAdd, short freqPeriodPerYear, DateTime endDate, DebtFreqency freq, DebtDaysYears dayYears)
		{
			decimal curBalance = principal;
			decimal cumInterest = 0;
			DateTime curDate = startDate;
			decimal prevBalance = principal;

			// Calculate debt schedule
			for (short i = 0; i < periods + 1; i++)
			{
				if (curBalance <= 0)
					break;

				// calculate interest and cumulative interest
				decimal interest = 0;

				// Get interestrate from Debt Schedule
				if (DebtSchedule != null)
				{
					if (DebtSchedule.DebtSchedule.Count > 0)
						interestRate = DebtSchedule.GetInterestRate(curDate, i, freqMonthAdd, freqPeriodPerYear, false, freq, dayYears);
				}

				if (i > 0)
				{
					interest = (decimal)(principal * (interestRate / freqPeriodPerYear));
					cumInterest = DebtList[i - 1].CumInterest + interest;
					curBalance += interest;
					if (PaymentTypeID == DebtPaymentType.InterestPaid)
						curBalance = principal;
				}

				if (PaymentTypeID == DebtPaymentType.InterestPaid)
					cumInterest = 0;
				Debt curDebt = new Debt(i,
										curDate,
										(decimal)curBalance,
										0,
										interest,
										(decimal)cumInterest,
										interestRate);
				DebtList.Add(curDebt);

				// Increment date
				curDate = startDate.AddMonths((i + 1) * freqMonthAdd);

				// Handle last period with overflow
				if ((i == periods) && (overflow))
				{
					interestRate = DebtSchedule.GetInterestRate(endDate, i, freqMonthAdd, freqPeriodPerYear, true, freq, dayYears);

					interest = (decimal)((principal * interestRate) * ((decimal)overflowDays / (decimal)((dayYears == DebtDaysYears.Y365) ? 365 : 360)));
					curBalance += interest;
					cumInterest += interest;

					if (PaymentTypeID == DebtPaymentType.InterestPaid)
					{
						cumInterest = 0;
						curBalance = principal;
					}
					curDebt = new Debt((short)(i + 1),
									   endDate,
									   (decimal)curBalance,
									   (decimal)0,
									   interest,
									   (decimal)cumInterest,
									   interestRate);
					DebtList.Add(curDebt);
				}
				//                else
				//                {
				//                    curBalance = principal + principal * (interestRate / freqPeriodPerYear) * (i + 1);

				//                    if (PaymentTypeID == DebtPaymentType.InterestPaid)
				//                        curBalance = principal;
				//                }
			}
		}

		[Transaction]
		public void RunCompounding(decimal principal, DateTime startDate, short periods, decimal interestRate, short freqMonthAdd, short freqPeriodPerYear, DateTime endDate, DebtFreqency freq, DebtDaysYears dayYears)
		{
			decimal curBalance = principal;
			decimal cumInterest = 0;
			DateTime curDate = startDate;
			decimal prevBalance = principal;

			// Calculate debt schedule
			for (short i = 0; i < periods + 1; i++)
			{
				if (curBalance <= 0)
					break;

				// Calculate interest, balance, cum interest
				decimal interest = 0;
				prevBalance = curBalance;

				if (DebtSchedule != null)
				{
					if (DebtSchedule.DebtSchedule.Count > 0)
						interestRate = DebtSchedule.GetInterestRate(curDate, i, freqMonthAdd, freqPeriodPerYear, false, freq, dayYears);
				}

				if (i > 0)
				{
					interest = prevBalance * (interestRate / freqPeriodPerYear);
					cumInterest += interest;
					curBalance = principal + cumInterest;
				}

				if (PaymentTypeID == DebtPaymentType.InterestPaid)
				{
					prevBalance = curBalance = principal;
					interest = (decimal)(principal * (interestRate / freqPeriodPerYear));
					cumInterest = 0;
				}

				Debt curDebt = new Debt(i,
										curDate,
										(decimal)curBalance,
										(decimal)0,
										interest,
										(decimal)cumInterest,
										interestRate);
				DebtList.Add(curDebt);

				// Handle last period with overflow
				if ((i == periods) && (overflow))
				{
					interestRate = DebtSchedule.GetInterestRate(endDate, i, freqMonthAdd, freqPeriodPerYear, true, freq, dayYears);

					interest = (decimal)((curBalance * interestRate) * ((decimal)overflowDays / (decimal)((dayYears == DebtDaysYears.Y365) ? 365 : 360)));
					curBalance += interest;
					cumInterest += interest;

					if (PaymentTypeID == DebtPaymentType.InterestPaid)
					{
						curBalance = principal;
						cumInterest = 0;
					}

					curDebt = new Debt((short)(i + 1),
									   endDate,
									   (decimal)curBalance,
									   (decimal)0,
									   interest,
									   (decimal)cumInterest,
									   interestRate);
					DebtList.Add(curDebt);
				}

				// Increment date
				curDate = (freq == DebtFreqency.Daily) ? startDate.AddDays((i + 1) * freqMonthAdd) : startDate.AddMonths((i + 1) * freqMonthAdd);
			}
		}

		[Transaction]
		public void RunAmortization(decimal principal, DateTime startDate, short periods, decimal interestRate, short freqMonthAdd, short freqPeriodPerYear, DebtFreqency freq, DebtDaysYears dayYears)
		{
			decimal curBalance = principal;
			decimal cumInterest = 0;
			DateTime curDate = startDate;
			decimal prevBalance = principal;

			// Get first interest rate
			if (DebtSchedule != null)
			{
				if (DebtSchedule.DebtSchedule.Count > 0)
					interestRate = DebtSchedule.GetInterestRate(curDate, 1, freqMonthAdd, freqPeriodPerYear, false, freq, dayYears);
			}

			// Get interestrate from Debt Schedule
			DebtList.Add(new Debt(0, curDate, curBalance, 0, 0, cumInterest, interestRate));

			// Calculate debt schedule
			for (short i = 1; i < periods + 1; i++)
			{
				// We are done
				if (curBalance <= 0)
					break;

				// calculate interest and cumulative interest
				interestRate = 0;

				// Get interestrate from Debt Schedule
				if (DebtSchedule != null)
				{
					if (DebtSchedule.DebtSchedule.Count > 0)
						interestRate = DebtSchedule.GetInterestRate(curDate, i, freqMonthAdd, freqPeriodPerYear, false, freq, dayYears);
				}

				// Calculate payment
				decimal pay = 0;
				pay = principal / (decimal)((1 - (1 / Math.Pow((double)(1 + (interestRate / freqPeriodPerYear)), ((periods * freqMonthAdd) / freqMonthAdd)))) / (double)(interestRate / freqPeriodPerYear));

				// Calculate cumulative interest
				cumInterest += (curBalance * (interestRate / freqPeriodPerYear));

				// Calculate interest
				decimal interest = 0;
				interest = (decimal)(curBalance * (interestRate / freqPeriodPerYear));

				// Calculate current balance
				curBalance = (curBalance - pay + interest);

				// Increment date
				curDate = startDate.AddMonths(i * freqMonthAdd);

				Debt curDebt = new Debt((short)(i),
										curDate,
										(decimal)curBalance,
										(decimal)pay,
										interest,
										(decimal)cumInterest,
										interestRate);
				DebtList.Add(curDebt);
			}
		}

		[Transaction]
		public decimal GetDebtValue(DebtCalcType ct, DebtPaymentType paymentTypeID, decimal principal, DateTime closeDate, DebtDaysYears dayYears)
		{
			Debt curDebt = GetDebtItem(ct, paymentTypeID, principal, closeDate, dayYears);

			PaymentTypeID = paymentTypeID;
			decimal debtVal = 0;

			if (ct == DebtCalcType.Amortize)
			{
				if (curDebt != null)
				{
					debtVal = curDebt.Balance;
					Interest = curDebt.CumInterest;
				}
			}
			else
			{
				if (paymentTypeID == DebtPaymentType.InterestAccrues)
				{
					if (curDebt != null)
					{
						debtVal = DebtList[DebtList.Count - 1].Balance;
						Interest = DebtList[DebtList.Count - 1].CumInterest;
					}
				}
				else
				{
					if (curDebt != null)
					{
						debtVal = principal + DebtList[DebtList.Count - 1].Interest;
						// Per danny,return interest when dividend
						Interest = (DDType == DebtDivType.Debt) ? DebtList[DebtList.Count - 1].CumInterest : DebtList[DebtList.Count - 1].Interest;
					}
				}
			}

			return (DDType == DebtDivType.Debt) ? debtVal : Interest;
		}

		[Trace]
		private Debt GetDebtItem(DebtCalcType ct, DebtPaymentType paymentTypeID, decimal principal, DateTime closeDate, DebtDaysYears dayYears)
		{
			Debt curDebt = null;

			PaymentTypeID = paymentTypeID;
			if (ct == DebtCalcType.Amortize)
			{
				int cnt = 0;
				foreach (Debt d in DebtList)
				{
					if (d.PaymentDate >= closeDate)
					{
						if (d.PaymentDate != closeDate)
							if (cnt != 0)
								cnt--;

						curDebt = DebtList[cnt];

						TimeSpan remainDays = closeDate - curDebt.PaymentDate;

						if (remainDays.TotalDays > 0)
						{
							short overDays = (short)remainDays.TotalDays;
							decimal simpleInt = (decimal)((curDebt.Balance * curDebt.InterestRate) * ((decimal)overDays / (decimal)((dayYears == DebtDaysYears.Y365) ? 365 : 360)));

							curDebt.Balance += simpleInt;
							curDebt.CumInterest += simpleInt;
							curDebt.Interest += simpleInt;
						}

						break;
					}
					cnt++;
				}
			}
			else
			{
				if (DebtList.Count - 1 >= 0)
					curDebt = DebtList[DebtList.Count - 1];
			}

			return curDebt;
		}

		[Transaction]
		public static void CalculateDebtsOverTime(DataTable dt, DateTime closeDate, int clientID, int capTableVersionId,
			out Dictionary<string, DebtDetail> debtDetail, out Dictionary<string, DebtDetail> debtDetailPref, out decimal totalDebtValue, AllClientData clientData = null)
		{
			debtDetail = new Dictionary<string, DebtDetail>();
			debtDetailPref = new Dictionary<string, DebtDetail>();
			totalDebtValue = 0;

			// Loop through all debt issues and calculate current value
			foreach (DataRow row in dt.Rows)
			{
				DebtDaysYears dayYears = (DebtDaysYears)Convert.ToByte(row["daysInYear"]);

				SecurityIssueTypes sit = (SecurityIssueTypes)Convert.ToByte(row["securityIssueTypeID"]);
				if (sit == SecurityIssueTypes.ConDebt || sit == SecurityIssueTypes.Debt)
				{
					// Get the calc type for the given debt issue
					DebtCalcType ct = DebtCalcType.Amortize;
					switch (Convert.ToByte(row["calcTypeID"]))
					{
						case 1:
							ct = DebtCalcType.NonCompound;
							break;
						case 2:
							ct = DebtCalcType.Compound;
							break;
					}

					// Determine if debt is in range to be included
					DateTime endDate;
					DebtScheduleList dsl = new DebtScheduleList();
					dsl.LoadSchedule(clientID, row["securitySeriesID"].ToString(), capTableVersionId, Convert.ToDateTime(row["comDate"]), ScheduleTypes.Debt, null, null, clientData);

					DateTime startDate = dsl.DebtSchedule[0].StartDate;
					DateTime maturityDate = dsl.DebtSchedule[dsl.DebtSchedule.Count - 1].EndDate;

					bool bInclude = false;
					if (maturityDate >= closeDate)
					{
						endDate = closeDate;
						bInclude = true;
					}
					else
						endDate = maturityDate;


					if (startDate > closeDate)
						bInclude = false;

					if (dt.Columns.Contains("maturityDate"))
					{
						row.BeginEdit();
						row["maturityDate"] = maturityDate;
						row.EndEdit();
					}

					string debtType = row["debtType"].ToString();
					// Run the debt schedule
					if (bInclude)
					{
						decimal unconvertedDebt = 0;

						DebtsDividends debt = null;

						if (row["debtUnconverted"] != DBNull.Value)
						{
							unconvertedDebt = Convert.ToDecimal(row["debtUnconverted"]);
							debt = new DebtsDividends(unconvertedDebt, (DebtFreqency)Convert.ToByte(row["FrequencyID"]), ct, row["ConvertInterestCT"] == DBNull.Value ? true : Convert.ToBoolean(row["ConvertInterestCT"]), (DebtPaymentType)Convert.ToByte(row["paymentTypeID"]), dsl, (ct == DebtCalcType.Amortize) ? maturityDate : endDate, DebtDivType.Debt);
						}
						else
						{
							debt = new DebtsDividends(Convert.ToDecimal(row["principal"]), (DebtFreqency)Convert.ToByte(row["FrequencyID"]), ct, row["ConvertInterestCT"] == DBNull.Value ? true : Convert.ToBoolean(row["ConvertInterestCT"]), (DebtPaymentType)Convert.ToByte(row["paymentTypeID"]), dsl, (ct == DebtCalcType.Amortize) ? maturityDate : endDate, DebtDivType.Debt);
						}
						decimal curDV = 0;
						decimal totalInterest = 0;
						//SAFE's dont have interest accrual.  So adding a condition here so the interest does not get calculated.
						if (debtType != "Safe")
                        {
							debt.CreateDebtSchedule(dayYears);
							//                        decimal curDV = debt.GetDebtValue(ct, (DebtPaymentType)Convert.ToByte(row["paymentTypeID"]), Convert.ToDecimal(row["principal"]), closeDate);
							curDV = debt.GetDebtValue(ct, (DebtPaymentType)Convert.ToByte(row["paymentTypeID"]), debt.Principal, endDate, dayYears);
							totalDebtValue += curDV;

							// Get interest value for Capitalization Scorecard
							Debt curDebt = debt.GetDebtItem(debt.CalcType, debt.PaymentTypeID, debt.Principal, (DateTime)endDate, dayYears);
							
							if (curDebt != null)
							{
								if ((debt.PaymentTypeID == DebtPaymentType.InterestAccrues) || (debt.PaymentTypeID == DebtPaymentType.NA))
									totalInterest = curDebt.CumInterest;
								else
									totalInterest = curDebt.Interest;
							}
						}   

						debt.ConvertPPS = Convert.ToDecimal(row["ConvertPPS"]);
						debt.ConvertDiscount = Convert.ToDecimal(row["ConvertDiscount"]);

						bool debtIntoCommon = Convert.ToBoolean(row["DebtIntoCommon"]);

						decimal prin = (debt.ConvertInterestCT) ? curDV : debt.Principal;

						decimal remainShares = 0;

						if ((prin) > 0)
						{
							decimal pps = debt.ConvertPPS;

							if ((pps - (pps * debt.ConvertDiscount)) > 0)
								remainShares = (prin) / (pps - (pps * debt.ConvertDiscount));
							else
								remainShares = 0;

							remainShares = decimal.Truncate(remainShares);
						}

						if ((debtIntoCommon) || ((SecurityIssueTypes)Convert.ToByte(row["SecurityIssueTypeID"]) == SecurityIssueTypes.Debt))
						{
							debtDetail.Add(row["issueID"].ToString(),
											new DebtDetail(row["DebtName"].ToString(), curDV, (SecurityIssueTypes)Convert.ToByte(row["SecurityIssueTypeID"]), unconvertedDebt, Convert.ToDecimal(row["principal"]), Convert.ToDecimal(row["debtConverted"]), debt.Interest, Convert.ToInt32(row["affiliateID"]), row["securitySeriesID"].ToString(), debt.StartDate, debt.EndDate, debt.CalcType, debt.PaymentTypeID, row["ConvertPPS"] == DBNull.Value ? -999 : Convert.ToDecimal(row["ConvertPPS"]), remainShares, debt.ConvertInterestCT, debt.Principal, totalInterest, row["clientProvidedID"].ToString(), row["name"].ToString(), Convert.ToDateTime(row["originalIssueDate"]), row["seriesIssueStatusDesc"].ToString(), new Guid(row["securitySeriesGUID"].ToString())));
						}
						else
						{
							// Ignore non-convertible
							if ((SecurityIssueTypes)Convert.ToByte(row["SecurityIssueTypeID"]) == SecurityIssueTypes.ConDebt)
							{
								debtDetailPref.Add(row["issueID"].ToString(),
												 new DebtDetail(row["DebtName"].ToString(), curDV, (SecurityIssueTypes)Convert.ToByte(row["SecurityIssueTypeID"]), unconvertedDebt, Convert.ToDecimal(row["principal"]), Convert.ToDecimal(row["debtConverted"]), debt.Interest, Convert.ToInt32(row["affiliateID"]), row["securitySeriesID"].ToString(), debt.StartDate, debt.EndDate, debt.CalcType, debt.PaymentTypeID, row["ConvertPPS"] == DBNull.Value ? -999 : Convert.ToDecimal(row["ConvertPPS"]), remainShares, debt.ConvertInterestCT, debt.Principal, totalInterest, row["clientProvidedID"].ToString(), row["name"].ToString(), Convert.ToDateTime(row["originalIssueDate"]), row["seriesIssueStatusDesc"].ToString(), new Guid(row["securitySeriesGUID"].ToString())));
							}
						}
					}
				}
			}
		}

		[Transaction]
		public static decimal CalculateDivsOverTime(DateTime closeDate, int clientID, DebtCalcType ct, string secID, DateTime? comDate,
			decimal principal, DebtFreqency freqID, DebtPaymentType payTypeID, DebtDaysYears dayYears, ScheduleList sl, int capTableVersionId)
		{
			decimal curDV = 0;

			// Determine if debt is in range to be included
			DateTime endDate;
			DebtScheduleList dsl = new DebtScheduleList();
			dsl.LoadSchedule(clientID, secID, capTableVersionId, comDate, ScheduleTypes.Dividend, closeDate, sl);

			DateTime startDate = dsl.DebtSchedule[0].StartDate;
			DateTime maturityDate = dsl.DebtSchedule[dsl.DebtSchedule.Count - 1].EndDate;

			bool bInclude = false;

			if (maturityDate >= closeDate)
			{
				endDate = closeDate;
				bInclude = true;
			}
			else
				endDate = maturityDate;

			if (startDate > closeDate)
				bInclude = false;

			// Run the debt schedule
			if (bInclude)
			{
				DebtsDividends debt = null;
				debt = new DebtsDividends(principal, freqID, ct, true, payTypeID, dsl, (ct == DebtCalcType.Amortize) ? maturityDate : endDate, DebtDivType.Dividend);

				debt.CreateDebtSchedule(dayYears);
				curDV = debt.GetDebtValue(ct, payTypeID, debt.Principal, endDate, dayYears);
			}
			return curDV;
		}

		[Transaction]
		public static Dictionary<decimal, DebtDetail> AggDebtsByPrice(Dictionary<string, DebtDetail> debtDetail, out int totalConDebt, out int totalNonConDebt)
		{
			Dictionary<decimal, DebtDetail> result = new Dictionary<decimal, DebtDetail>();

			totalConDebt = 0;
			totalNonConDebt = 0;

			foreach (KeyValuePair<string, DebtDetail> kv in debtDetail)
			{
				DebtDetail dd = kv.Value;

				decimal key = dd.ConvertPPS;

				if (result.ContainsKey(key))
				{
					DebtDetail det = result[key];
					det.Converted += dd.Converted;
					det.OustandingDebtValue += dd.OustandingDebtValue;
					det.Unconverted += dd.Unconverted;
					det.Principal += dd.Principal;
					det.RemainShares += dd.RemainShares;
					det.TotalInterest += dd.TotalInterest;
				}
				else
				{
					result.Add(dd.ConvertPPS,
								new DebtDetail(dd.DebtDesc, dd.OustandingDebtValue, dd.SecIssueType, dd.Unconverted, dd.Principal, dd.Converted, dd.Interest, dd.AffiliateID, dd.SeriesID, dd.StartDate, dd.MaturityDate, dd.CalcType, dd.PayType, dd.ConvertPPS, dd.RemainShares, dd.ConvertsInterestCT, dd.PrincipalFromDebts, dd.TotalInterest, "", dd.SeriesName, dd.IssueDate, dd.IssueStatus, dd.SecuritySeriesGUID));

					if (dd.SecIssueType == SecurityIssueTypes.ConDebt)
						totalConDebt++;
					else
						totalNonConDebt++;
				}
			}

			return result;
		}

		[Transaction]
		public static Dictionary<string, DebtDetail> AggDebtsByInvestor(Dictionary<string, DebtDetail> debtDetail, out int totalConDebt, out int totalNonConDebt)
		{
			Dictionary<string, DebtDetail> result = new Dictionary<string, DebtDetail>();

			totalConDebt = 0;
			totalNonConDebt = 0;

			foreach (KeyValuePair<string, DebtDetail> kv in debtDetail)
			{
				DebtDetail dd = kv.Value;

				if (dd.AffiliateID != null)
				{
					string key = ((int)dd.AffiliateID).ToString() + dd.SeriesID.ToString();

					if (result.ContainsKey(key))
					{
						DebtDetail det = result[key];
						det.Converted += dd.Converted;
						det.OustandingDebtValue += dd.OustandingDebtValue;
						det.Unconverted += dd.Unconverted;
						det.Principal += dd.Principal;
						det.RemainShares += dd.RemainShares;
						det.TotalInterest += dd.TotalInterest;
					}
					else
					{
						result.Add(key,
									new DebtDetail(dd.DebtDesc, dd.OustandingDebtValue, dd.SecIssueType,
													dd.Unconverted, dd.Principal, dd.Converted, dd.Interest,
													dd.AffiliateID, dd.SeriesID, dd.StartDate, dd.MaturityDate,
													dd.CalcType, dd.PayType, dd.ConvertPPS, dd.RemainShares,
													dd.ConvertsInterestCT, dd.PrincipalFromDebts, dd.TotalInterest, "",
													dd.SeriesName, dd.IssueDate, dd.IssueStatus, dd.SecuritySeriesGUID));
					}
				}
			}

			return result;
		}

		[Transaction]
		public static Dictionary<string, DebtDetail> AggDebtsBySeries(Dictionary<string, DebtDetail> debtDetail, out int totalConDebt, out int totalNonConDebt)
		{
			Dictionary<string, DebtDetail> result = new Dictionary<string, DebtDetail>();

			totalConDebt = 0;
			totalNonConDebt = 0;

			foreach (KeyValuePair<string, DebtDetail> kv in debtDetail)
			{
				DebtDetail dd = kv.Value;

				string key = dd.SeriesID;

				if (result.ContainsKey(key))
				{
					DebtDetail det = result[key];
					det.Converted += dd.Converted;
					det.OustandingDebtValue += dd.OustandingDebtValue;
					det.Unconverted += dd.Unconverted;
					det.Principal += dd.Principal;
					det.RemainShares += dd.RemainShares;
					det.TotalInterest += dd.TotalInterest;
				}
				else
				{
					result.Add(key, new DebtDetail(dd.DebtDesc, dd.OustandingDebtValue, dd.SecIssueType, dd.Unconverted, dd.Principal,
													dd.Converted, dd.Interest, dd.AffiliateID, dd.SeriesID, dd.StartDate, dd.MaturityDate,
													dd.CalcType, dd.PayType, dd.ConvertPPS, dd.RemainShares, dd.ConvertsInterestCT,
													dd.PrincipalFromDebts, dd.TotalInterest, "", dd.SeriesName, dd.IssueDate, dd.IssueStatus,
													dd.SecuritySeriesGUID));

					if (dd.SecIssueType == SecurityIssueTypes.ConDebt)
						totalConDebt++;
					else
						totalNonConDebt++;
				}
			}

			return result;
		}
	}
}
