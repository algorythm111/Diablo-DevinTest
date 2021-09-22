using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.NCalc.Domain
{
    public class EvaluationVisitor : LogicalExpressionVisitor
    {
        private delegate T Func<T>();

        private readonly EvaluateOptions _options = EvaluateOptions.None;

        private bool IgnoreCase { get { return (_options & EvaluateOptions.IgnoreCase) == EvaluateOptions.IgnoreCase; } }

        public EvaluationVisitor(EvaluateOptions options)
        {
            _options = options;
        }

        public object Result { get; private set; }
        public object ExcelNativeFormulaResult { get; private set; }
        public bool SkipActualEvaluation { get; set; }
        public Type DataType { get; set; }

        [Trace]
        private object Evaluate(LogicalExpression expression)
        {
            expression.Accept(this);
            return Result;
        }

        [Trace]
        private object GetNativeExcelFormula(LogicalExpression expression)
        {
            ExcelNativeFormulaResult = "";
            expression.Accept(this);

            if (string.IsNullOrEmpty(ExcelNativeFormulaResult.ToString()))
                ExcelNativeFormulaResult = expression.ToString();

            return ExcelNativeFormulaResult;

        }

        [Transaction]
        public override void Visit(LogicalExpression expression)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        private static Type[] CommonTypes = new[] { typeof(Int64), typeof(Double), typeof(Boolean), typeof(DateTime), typeof(String), typeof(Decimal) };

        /// <summary>
        /// Gets the the most precise type.
        /// </summary>
        /// <param name="a">Type a.</param>
        /// <param name="b">Type b.</param>
        /// <returns></returns>
        [Trace]
        private static Type GetMostPreciseType(Type a, Type b)
        {
            foreach (Type t in CommonTypes)
            {
                if (a == t || b == t)
                {
                    return t;
                }
            }

            return a;
        }

        [Transaction]
        public int CompareUsingMostPreciseType(object a, object b)
        {
            Type mpt = GetMostPreciseType(a.GetType(), b.GetType());
            return Comparer.Default.Compare(Convert.ChangeType(a, mpt), Convert.ChangeType(b, mpt));
        }

        [Transaction]
        public override void Visit(TernaryExpression expression)
        {
            // Evaluates the left expression and saves the value
            expression.LeftExpression.Accept(this);
            bool left = Convert.ToBoolean(Result);

            if (left)
            {
                expression.MiddleExpression.Accept(this);
            }
            else
            {
                expression.RightExpression.Accept(this);
            }
        }

        [Trace]
        private static bool IsReal(object value)
        {
            var typeCode = Type.GetTypeCode(value.GetType());

            return typeCode == TypeCode.Decimal || typeCode == TypeCode.Double || typeCode == TypeCode.Single;
        }

        [Trace]
        private static bool IsNumber(object value)
        {
            double n;
            return double.TryParse(value.ToString(), out n);
        }

        [Trace]
        private static string CheckDate(String date)
        {
            try
            {
                DateTime dt = DateTime.Parse(date.Replace("'",""));
                return "DATEVALUE(" + date + ")";
            }
            catch
            {
                return date;
            }
        }

        [Transaction]
        public override void Visit(BinaryExpression expression)
        {
            // simulate Lazy<Func<>> behavior for late evaluation
            object leftValue = null;
            Func<object> left = () =>
                                 {
                                     if (leftValue == null)
                                     {
                                         expression.LeftExpression.Accept(this);
                                         leftValue = Result;
                                     }
                                     return leftValue;
                                 };

            // simulate Lazy<Func<>> behavior for late evaluation
            object rightValue = null;
            Func<object> right = () =>
            {
                if (rightValue == null)
                {
                    expression.RightExpression.Accept(this);
                    rightValue = Result;
                }
                return rightValue;
            };

            switch (expression.Type)
            {
                case BinaryExpressionType.And:
                    {
                        if (SkipActualEvaluation)
                        {
                            ExcelNativeFormulaResult = " AND((" + expression.LeftExpression + "), (" + expression.RightExpression + "))";
                        }
                        else
                        {
                            object leftResult = Evaluate(expression.LeftExpression);
                            object rightResult = Evaluate(expression.RightExpression);
                            Result = Convert.ToBoolean(Convert.ToInt64(leftResult)) && Convert.ToBoolean(Convert.ToInt64(rightResult));
                            DataType = Result.GetType();
                        }
                    }
                    break;

                case BinaryExpressionType.Or:

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = " OR((" + expression.LeftExpression + "), (" + expression.RightExpression + "))";
                    }
                    else
                    {
                        object _orleft = left();
                        object _orright = right();

                        if (_orleft != null && _orright != null)
                            Result = Convert.ToBoolean(_orleft) || Convert.ToBoolean(_orright);
                        DataType = Result.GetType();

                    }

                    break;

                case BinaryExpressionType.Div:

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "(" + expression.LeftExpression + ")/(" + expression.RightExpression + ")";
                    }
                    else
                    {
                        object _dvleft = left();
                        object _dvright = right();

                        if (_dvleft != null && _dvright != null)
                        {
                            Result = IsReal(_dvleft) || IsReal(_dvright)
                                     ? Numbers.Divide(_dvleft, _dvright)
                                     : Numbers.Divide(Convert.ToDecimal(_dvleft), _dvright);

                        }
                        DataType = Result.GetType();

                    }
                    break;

                case BinaryExpressionType.Equal:
                    // Use the type of the left operand to make the comparison

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " = " + CheckDate(expression.RightExpression.ToString());
                    }
                    else
                    {
                        object _eqlleft = left();
                        object _eqlright = right();

                        if (_eqlleft != null && _eqlright != null)
                            Result = CompareUsingMostPreciseType(_eqlleft, _eqlright) == 0;
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.Greater:
                    // Use the type of the left operand to make the comparison

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " > " + CheckDate(expression.RightExpression.ToString());
                    }
                    else
                    {
                        object _gleft = left();
                        object _gright = right();

                        if (_gleft != null && _gright != null)
                            Result = CompareUsingMostPreciseType(_gleft, _gright) > 0;
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.GreaterOrEqual:
                    // Use the type of the left operand to make the comparison

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " >= " + CheckDate(expression.RightExpression.ToString());
                    }
                    else
                    {
                        object _geleft = left();
                        object _geright = right();

                        if (_geleft != null && _geright != null)
                            Result = CompareUsingMostPreciseType(_geleft, _geright) >= 0;
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.Lesser:
                    // Use the type of the left operand to make the comparison

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " < " + CheckDate(expression.RightExpression.ToString());

                    }
                    else
                    {
                        object _lleft = left();
                        object _lright = right();

                        if (_lleft != null && _lright != null)
                            Result = CompareUsingMostPreciseType(_lleft, _lright) < 0;
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.LesserOrEqual:
                    // Use the type of the left operand to make the comparison

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " <= " + CheckDate(expression.RightExpression.ToString());
                    }
                    else
                    {
                        object _leleft = left();
                        object _leright = right();

                        if (_leleft != null && _leright != null)
                            Result = CompareUsingMostPreciseType(_leleft, _leright) <= 0;
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.Minus:

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " - " + expression.RightExpression;
                    }
                    else
                    {
                        object _mleft = left();
                        object _mright = right();

                        if (_mleft != null && _mright != null)
                            Result = Numbers.Soustract(_mleft, _mright);
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.Modulo:

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " % " + expression.RightExpression;
                    }
                    else
                    {
                        object _mdleft = left();
                        object _mdright = right();

                        if (_mdleft != null && _mdright != null)
                            Result = Numbers.Modulo(_mdleft, _mdright);
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.NotEqual:
                    // Use the type of the left operand to make the comparison

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " <> " + expression.RightExpression;
                    }
                    else
                    {
                        object _eqleft = left();
                        object _eqright = right();

                        if (_eqleft != null && _eqright != null)
                            Result = CompareUsingMostPreciseType(_eqleft, _eqright) != 0;

                        DataType = Result.GetType();

                    }
                    break;

                case BinaryExpressionType.Plus:

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " + " + expression.RightExpression;
                    }
                    else
                    {
                        object _left = left();
                        object _right = right();
                        Result = Numbers.Add(_left, _right);
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.Times:
                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "(" + expression.LeftExpression + ")*(" + expression.RightExpression + ")";
                    }
                    else
                    {
                        object __left = left();
                        object __right = right();
                        if (__left != null && __right != null)
                            Result = Numbers.Multiply(__left, __right);
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.BitwiseAnd:
                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = "CONCATENATE(" + expression.LeftExpression + " , " + expression.RightExpression + ")";
                    else
                    {
                        Result = String.Concat(left().ToString(), right().ToString());
                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.BitwiseOr:

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = expression.LeftExpression + " | " + expression.RightExpression;
                    }
                    else
                    {
                        object _brleft = left();
                        object _brright = right();
                        if (_brleft != null && _brright != null)
                            Result = Convert.ToUInt16(_brleft) | Convert.ToUInt16(_brright);

                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.BitwiseXOr:

                    if (SkipActualEvaluation)
                    {
                    }
                    else
                    {
                        object _bxrleft = left();
                        object _bxrright = right();
                        if (_bxrleft != null && _bxrright != null)
                            Result = Convert.ToUInt16(_bxrleft) ^ Convert.ToUInt16(_bxrright);

                        DataType = Result.GetType();
                    }
                    break;

                case BinaryExpressionType.LeftShift:
                    if (SkipActualEvaluation)
                    {

                    }
                    else
                    {
                        object _lsleft = left();
                        object _lsright = right();
                        if (_lsleft != null && _lsright != null)
                            Result = Convert.ToUInt16(_lsleft) << Convert.ToUInt16(_lsright);

                        DataType = Result.GetType();
                    }
                    break;


                case BinaryExpressionType.RightShift:
                    if (SkipActualEvaluation)
                    {

                    }
                    else
                    {
                        object _rsleft = left();
                        object _rsright = right();
                        if (_rsleft != null && _rsright != null)
                            Result = Convert.ToUInt16(_rsleft) >> Convert.ToUInt16(_rsright);

                        DataType = Result.GetType();
                    }
                    break;
            }
        }

        [Transaction]
        public override void Visit(UnaryExpression expression)
        {
            // Recursively evaluates the underlying expression
            expression.Expression.Accept(this);

            switch (expression.Type)
            {
                case UnaryExpressionType.Not:
                    Result = !Convert.ToBoolean(Result);
                    break;

                case UnaryExpressionType.Negate:
                    Result = Numbers.Soustract(0, Result);
                    break;

                case UnaryExpressionType.BitwiseNot:
                    Result = ~Convert.ToUInt16(Result);
                    break;
            }
        }

        [Transaction]
        public override void Visit(ValueExpression expression)
        {
            Result = expression.Value;
        }

        [Transaction]
        public override void Visit(Function function)
        {
            var args = new FunctionArgs
            {
                Parameters = new Expression[function.Expressions.Length]
            };

            // Don't call parameters right now, instead let the function do it as needed.
            // Some parameters shouldn't be called, for instance, in a if(), the "not" value might be a division by zero
            // Evaluating every value could produce unexpected behaviour
            for (int i = 0; i < function.Expressions.Length; i++)
            {
                args.Parameters[i] = new Expression(function.Expressions[i], _options);
                args.Parameters[i].EvaluateFunction += EvaluateFunction;
                args.Parameters[i].EvaluateParameter += EvaluateParameter;

                // Assign the parameters of the Expression to the arguments so that custom Functions and Parameters can use them
                args.Parameters[i].Parameters = Parameters;
            }

            // Calls external implementation
            OnEvaluateFunction(IgnoreCase ? function.Identifier.Name.ToLower() : function.Identifier.Name, args);

            // If an external implementation was found get the result back
            if (args.HasResult)
            {
                Result = args.Result;
                return;
            }
            switch (function.Identifier.Name.ToUpper())
            {
                //Text
                #region FIND
                case "FIND":

                    CheckCase("FIND", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        if (function.Expressions.Length == 3)
                            ExcelNativeFormulaResult = "IFERROR(FIND(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + "," + GetNativeExcelFormula(function.Expressions[2]) + " ),0)";
                        else
                            ExcelNativeFormulaResult = "IFERROR(FIND(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + " ),0)";
                    }
                    else
                    {
                        string strToFind = function.Expressions[0].ToString().Replace("[", "").Replace("]", "").Replace("\"", "").Replace("\'", "");
                        string strr = Evaluate(function.Expressions[1]).ToString();
                        int startPosn = 0;

                        if (function.Expressions.Length == 3)
                        {
                            startPosn = Convert.ToInt16(Evaluate(function.Expressions[2]));
                            if (startPosn == 0)
                                startPosn = 1;
                            startPosn = startPosn - 1;
                        }

                        if (startPosn < strr.Length)
                        {
                            Result = strr.Substring(startPosn).IndexOf(strToFind);
                            Result = Convert.ToInt16(Result) + 1;
                        }
                        else
                            Result = 0;

                        if (Result != null && Convert.ToInt16(Result) == -1)
                            Result = 0;
                    }

                    break;

                #endregion

                #region LEFT
                case "LEFT":

                    CheckCase("LEFT", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("LEFT() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "LEFT(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        int left_txt_position = Convert.ToInt16(Evaluate(function.Expressions[1]));
                        string left_txt = Evaluate(function.Expressions[0]).ToString();

                        if (left_txt_position > -1 && left_txt_position <= left_txt.Length)
                            Result = left_txt.Substring(0, left_txt_position);
                    }
                    break;

                #endregion

                #region LEN
                case "LEN":

                    CheckCase("LEN", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("LEN() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "LEN(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                        Result = Evaluate(function.Expressions[0]).ToString().Length;
                    break;

                #endregion

                #region LOWER
                case "LOWER":

                    CheckCase("LOWER", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("LOWER() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "LOWER(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                        Result = Evaluate(function.Expressions[0]).ToString().ToLower();
                    break;

                #endregion

                #region RIGHT
                case "RIGHT":

                    CheckCase("RIGHT", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("RIGHT() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "RIGHT(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        int right_txt_position = Convert.ToInt16(Evaluate(function.Expressions[1]));
                        string right_txt = Evaluate(function.Expressions[0]).ToString();

                        if (right_txt_position > -1 && right_txt_position <= right_txt.Length)
                            Result = Evaluate(function.Expressions[0]).ToString().Substring(right_txt.Length - right_txt_position);
                    }
                    break;

                #endregion

                #region SEARCH
                case "SEARCH":

                    CheckCase("SEARCH", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "SEARCH(\"" + GetNativeExcelFormula(function.Expressions[0]) + "\"," + GetNativeExcelFormula(function.Expressions[1]) + "," + GetNativeExcelFormula(function.Expressions[2]) + " )";
                    }
                    else
                    {
                        string pattern = function.Expressions[0].ToString().Replace("[", "").Replace("]", "").Replace("\"", "").Replace("\'", "");
                        string str = Evaluate(function.Expressions[1]).ToString();
                        int startPos = 0;

                        if (function.Expressions.Length == 3)
                        {
                            startPos = Convert.ToInt16(Evaluate(function.Expressions[2]));
                            if (startPos == 0)
                                startPos = 1;
                            startPos = startPos - 1;
                        }

                        if (startPos < str.Length)
                        {
                            Result = str.Substring(startPos).ToLower().IndexOf(pattern.ToLower());
                            Result = Convert.ToInt16(Result) + 1;
                        }
                        else
                            Result = 0;

                        if (Result != null && Convert.ToInt16(Result) == -1)
                            Result = 0;
                    }
                    break;

                #endregion

                #region TRIM
                case "TRIM":

                    CheckCase("TRIM", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("TRIM() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "TRIM(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                        Result = Evaluate(function.Expressions[0]).ToString().Trim();
                    break;

                #endregion

                #region TRIMLEFT
                case "TRIMLEFT":

                    CheckCase("TRIMLEFT", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("TRIMLEFT() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "TRIM(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                        Result = Evaluate(function.Expressions[0]).ToString().TrimStart();

                    break;

                #endregion

                #region TRIMRIGHT
                case "TRIMRIGHT":

                    CheckCase("TRIMRIGHT", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("TRIMRIGHT() takes exactly 1 arguments");
                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "TRIM(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                        Result = Evaluate(function.Expressions[0]).ToString().TrimEnd();
                    break;

                #endregion

                #region UPPER
                case "UPPER":

                    CheckCase("UPPER", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("UPPER() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "UPPER(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                        Result = Evaluate(function.Expressions[0]).ToString().ToUpper();
                    break;

                #endregion

                //Date & Time
                #region ADD_DAY
                case "ADD_DAY":

                    CheckCase("ADD_DAY", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("ADD_DAY() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATE(YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + "),MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + "),DAY(" + GetNativeExcelFormula(function.Expressions[0]) + ")+" + GetNativeExcelFormula(function.Expressions[1]) + ")";
                    }
                    else
                    {
                        DateTime AddDay_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out AddDay_Date))
                        {
                            int DaysToAdd = Convert.ToInt32(Evaluate(function.Expressions[1]).ToString());
                            Result = AddDay_Date.AddDays(DaysToAdd);
                        }
                    }

                    break;

                #endregion

                #region ADD_MONTH
                case "ADD_MONTH":

                    CheckCase("ADD_MONTH", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("ADD_MONTH() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATE(YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + "),MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + ")+" + GetNativeExcelFormula(function.Expressions[1]) + ",DAY(" + GetNativeExcelFormula(function.Expressions[0]) + "))";
                    }
                    else
                    {
                        DateTime AddMonth_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out AddMonth_Date))
                        {
                            int MonthsToAdd = Convert.ToInt32(Evaluate(function.Expressions[1]).ToString());
                            Result = AddMonth_Date.AddMonths(MonthsToAdd);
                        }
                    }

                    break;

                #endregion

                #region ADD_QUARTER
                case "ADD_QUARTER":

                    CheckCase("ADD_QUARTER", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("ADD_QUARTER() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATE(YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + "),MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + ")+" + GetNativeExcelFormula(function.Expressions[1]) + "*3 ,DAY(" + GetNativeExcelFormula(function.Expressions[0]) + "))";
                    }
                    else
                    {
                        DateTime AddQuarter_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out AddQuarter_Date))
                        {
                            int QuaterToAdd = Convert.ToInt32(Evaluate(function.Expressions[1]).ToString());
                            Result = AddQuarter_Date.AddMonths(QuaterToAdd * 3);
                        }
                    }

                    break;

                #endregion

                #region ADD_WEEK
                case "ADD_WEEK":

                    CheckCase("ADD_WEEK", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("ADD_WEEK() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATE(YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + "),MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + "),DAY(" + GetNativeExcelFormula(function.Expressions[0]) + ")+" + GetNativeExcelFormula(function.Expressions[1]) + "*7 )";
                    }
                    else
                    {
                        DateTime AddWeek_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out AddWeek_Date))
                        {
                            int WeekToAdd = Convert.ToInt32(Evaluate(function.Expressions[1]).ToString());
                            Result = AddWeek_Date.AddDays(WeekToAdd * 7);
                        }
                    }

                    break;

                #endregion

                #region ADD_YEAR
                case "ADD_YEAR":

                    CheckCase("ADD_YEAR", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("ADD_YEAR() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATE(YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + ")+" + GetNativeExcelFormula(function.Expressions[1]) + ",MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + "),DAY(" + GetNativeExcelFormula(function.Expressions[0]) + "))";
                    }
                    else
                    {
                        DateTime AddYear_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out AddYear_Date))
                        {
                            int YearsToAdd = Convert.ToInt32(Evaluate(function.Expressions[1]).ToString());
                            Result = AddYear_Date.AddYears(YearsToAdd);
                        }
                    }

                    break;

                #endregion

                #region DAY
                case "DAY":

                    CheckCase("DAY", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("DAY() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DAY(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        DateTime Day_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out Day_Date))
                            Result = Day_Date.Day;
                    }
                    break;

                #endregion

                #region DIFF_DAY
                case "DIFF_DAY":

                    CheckCase("DIFF_DAY", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("DIFF_DAY() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATEDIF(" + GetNativeExcelFormula(function.Expressions[0]) + ", " + GetNativeExcelFormula(function.Expressions[1]) + ", \"d\") ";
                    }
                    else
                    {
                        DateTime DayDiff_Date1;
                        DateTime DayDiff_Date2;

                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out DayDiff_Date1) && DateTime.TryParse(Evaluate(function.Expressions[1]).ToString(), out DayDiff_Date2))
                            Result = Math.Abs((DayDiff_Date1 - DayDiff_Date2).TotalDays);
                    }
                    break;

                #endregion

                #region DIFF_MONTH
                case "DIFF_MONTH":

                    CheckCase("DIFF_MONTH", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("DIFF_MONTH() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "DATEDIF(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ", \"m\")";
                    }
                    else
                    {
                        DateTime MonthDiff_Date1;
                        DateTime MonthDiff_Date2;

                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out MonthDiff_Date1) && DateTime.TryParse(Evaluate(function.Expressions[1]).ToString(), out MonthDiff_Date2))
                            Result = Math.Abs(((MonthDiff_Date1.Year - MonthDiff_Date2.Year) * 12) + MonthDiff_Date1.Month - MonthDiff_Date2.Month);
                    }
                    break;

                #endregion

                #region DIFF_QUARTER
                case "DIFF_QUARTER":

                    CheckCase("DIFF_QUARTER", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("DIFF_QUARTER() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "INT((DATEDIF(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ",\"m\"))/3)";
                    }
                    else
                    {
                        DateTime QuaterDiff_Date1;
                        DateTime QuaterDiff_Date2;

                        DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out QuaterDiff_Date1);
                        DateTime.TryParse(Evaluate(function.Expressions[1]).ToString(), out QuaterDiff_Date2);

                        double d1Quarter = GetQuarter(QuaterDiff_Date1.Month);
                        double d2Quarter = GetQuarter(QuaterDiff_Date2.Month);
                        double d1 = d2Quarter - d1Quarter;
                        double d2 = (4 * (QuaterDiff_Date2.Year - QuaterDiff_Date1.Year));
                        Result = Round(d1 + d2);
                    }

                    break;

                #endregion

                #region DIFF_WEEK
                case "DIFF_WEEK":

                    CheckCase("DIFF_WEEK", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("DIFF_WEEK() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "INT((DATEDIF(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ",\"d\"))/7)";
                    }
                    else
                    {
                        DateTime WeekDiff_Date1;
                        DateTime WeekDiff_Date2;

                        DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out WeekDiff_Date1);
                        DateTime.TryParse(Evaluate(function.Expressions[1]).ToString(), out WeekDiff_Date2);

                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out WeekDiff_Date1) && DateTime.TryParse(Evaluate(function.Expressions[1]).ToString(), out WeekDiff_Date2))
                        {
                            //  int StartWeek = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(WeekDiff_Date1, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                            // int EndWeek = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(WeekDiff_Date2, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                            // Result = Math.Abs(EndWeek - StartWeek);

                            Result = NumberOfWeeks(WeekDiff_Date1, WeekDiff_Date2);
                        }
                    }

                    break;

                #endregion

                #region DIFF_YEAR
                case "DIFF_YEAR":

                    CheckCase("DIFF_YEAR", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("DIFF_YEAR() takes exactly 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "INT(YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + ")-YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + "))";
                    }
                    else
                    {
                        DateTime YearDiff_Date1;
                        DateTime YearDiff_Date2;

                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out YearDiff_Date1) && DateTime.TryParse(Evaluate(function.Expressions[1]).ToString(), out YearDiff_Date2))
                        {
                            Result = Math.Abs(YearDiff_Date1.Year - YearDiff_Date2.Year);
                        }
                    }

                    break;

                #endregion

                #region TODAY
                case "TODAY":

                    CheckCase("TODAY", function.Identifier.Name);

                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = "TODAY()";
                    else
                        Result = DateTime.Now.Date;
                    break;

                #endregion

                #region WEEK
                case "WEEK":

                    CheckCase("WEEK", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("WEEK() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "WEEKNUM(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        DateTime Week_Date;
                        DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out Week_Date);

                        int weekNum = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(Week_Date, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);

                        Result = weekNum;
                    }
                    break;

                #endregion

                #region WEEKDAY
                case "WEEKDAY":

                    CheckCase("WEEKDAY", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "WEEKDAY(" + GetNativeExcelFormula(function.Expressions[0]) + ",2)";
                    }
                    else
                    {
                        int shift = 0;

                        if (CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek == DayOfWeek.Saturday)
                            shift = -1;
                        else if (CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek == DayOfWeek.Sunday)
                            shift = 0;
                        else if (CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek == DayOfWeek.Monday)
                            shift = 1;

                        DateTime WeekDay_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out WeekDay_Date))
                        {
                            if (function.Expressions.Length == 2)
                            {
                                int option = Convert.ToInt16(Evaluate(function.Expressions[1]).ToString());
                                if (option == 1)// Week starts on  Sunday to Saturday
                                {
                                    Result = (int)WeekDay_Date.DayOfWeek + shift + 1;
                                }
                                else if (option == 2)// Week starts on Monday  to Sunday
                                {
                                    if ((int)WeekDay_Date.DayOfWeek + shift == 0)
                                        Result = 7;
                                    else
                                        Result = (int)WeekDay_Date.DayOfWeek + shift;
                                }
                                else if (option == 3)// Week starts on Monday  to Sunday  (Subtract 1)
                                {
                                    if ((int)WeekDay_Date.DayOfWeek + shift == 0)
                                        Result = 6;
                                    else
                                        Result = (int)WeekDay_Date.DayOfWeek + shift - 1;
                                }
                                else if (option == 4)
                                    Result = WeekDay_Date.DayOfWeek.ToString();
                                else if (option == 5)
                                    Result = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedDayName(WeekDay_Date.DayOfWeek);
                            }
                            else
                            {
                                Result = (int)WeekDay_Date.DayOfWeek + shift + 1;
                            }
                        }
                    }
                    break;

                #endregion

                #region YEAR
                case "YEAR":

                    CheckCase("YEAR", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("YEAR() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "YEAR(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        DateTime Year_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out Year_Date))
                            Result = Year_Date.Year;
                    }

                    break;

                #endregion

                #region MONTH
                case "MONTH":

                    CheckCase("MONTH", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        DateTime Month_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out Month_Date))
                        {
                            if (function.Expressions.Length == 2)
                            {
                                int option = Convert.ToInt16(Evaluate(function.Expressions[1]).ToString());
                                if (option == 1)
                                    Result = Month_Date.Month;
                                else if (option == 2)
                                    Result = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Month_Date.Month);
                                else if (option == 3)
                                    Result = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Month_Date.Month);
                            }
                            else
                                Result = Month_Date.Month;
                        }
                    }
                    break;

                #endregion

                #region NOW
                case "NOW":

                    CheckCase("NOW", function.Identifier.Name);

                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = "NOW()";
                    else
                        Result = DateTime.Now;
                    break;

                #endregion

                #region QUARTER
                case "QUARTER":

                    CheckCase("QUARTER", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("QUARTER() takes exactly 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "ROUNDUP(MONTH(" + GetNativeExcelFormula(function.Expressions[0]) + "/3,0)";
                    }
                    else
                    {
                        DateTime Quarter_Date;
                        if (DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out Quarter_Date))
                            Result = (Quarter_Date.Month + 2) / 3;
                    }
                    break;

                #endregion

                //Maths
                #region ABS
                case "ABS":

                    CheckCase("ABS", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("ABS() takes exactly 1 argument");

                    if (SkipActualEvaluation)
                    {
                        string evaluteresult = GetNativeExcelFormula(function.Expressions[0]).ToString();
                        //                        IF(ISNUMBER(evaluteresult), evaluteresult, 0)
                        ExcelNativeFormulaResult = "ABS(IF(ISNUMBER(VALUE(" + evaluteresult + "))," + evaluteresult + ",0" + "))";
                    }
                        
                    else
                    {
                        string evaluteresult = Evaluate(function.Expressions[0]).ToString();
                        Result = Math.Abs(Convert.ToDecimal(IsNumeric(evaluteresult) ? evaluteresult : "0"));
                    }

                    break;

                #endregion

                #region CEILING
                case "CEILING":

                    CheckCase("CEILING", function.Identifier.Name);

                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = "CEILING(" + GetNativeExcelFormula(function.Expressions[0]) + ",1)";
                    else
                        Result = Math.Ceiling(Convert.ToDouble(Evaluate(function.Expressions[0])));
                    break;

                #endregion

                #region MOD
                case "MOD":

                    CheckCase("MOD", function.Identifier.Name);

                    if (function.Expressions.Length != 2)
                        throw new ArgumentException("MOD() takes exactly 2 argument");

                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = "MOD(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ")";
                    else
                        Result = Convert.ToDecimal(Evaluate(function.Expressions[0])) % Convert.ToDecimal(Evaluate(function.Expressions[1]));
                    break;

                #endregion

                #region ROUND
                case "ROUND":

                    CheckCase("ROUND", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "ROUND(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ")";
                    }
                    else
                    {
                        int decupplace = 1;
                        if (function.Expressions.Length != 2)
                            decupplace = 1;
                        else
                            decupplace = Convert.ToInt16(Evaluate(function.Expressions[1]));

                        MidpointRounding rounding = (_options & EvaluateOptions.RoundAwayFromZero) == EvaluateOptions.RoundAwayFromZero ? MidpointRounding.AwayFromZero : MidpointRounding.ToEven;
                        Result = Math.Round(Convert.ToDouble(Evaluate(function.Expressions[0])), decupplace, rounding);
                    }
                    break;

                #endregion

                #region ROUNDDOWN
                case "ROUNDDOWN":

                    CheckCase("ROUNDDOWN", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "ROUNDDOWN(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ")";
                    }
                    else
                    {
                        int decplace = 1;
                        if (function.Expressions.Length != 2)
                            decplace = 1;
                        else
                            decplace = Convert.ToInt16(Evaluate(function.Expressions[1]));

                        double adjustment = Math.Pow(10, decplace);
                        Result = Math.Floor(Convert.ToDouble(Evaluate(function.Expressions[0])) * adjustment) / adjustment;
                    }

                    break;

                #endregion

                #region ROUNDUP
                case "ROUNDUP":

                    CheckCase("ROUNDUP", function.Identifier.Name);

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "ROUNDUP(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + ")";
                    }
                    else
                    {
                        int decuppplace = 1;
                        if (function.Expressions.Length != 2)
                            decuppplace = 1;
                        else
                            decuppplace = Convert.ToInt16(Evaluate(function.Expressions[1]));
                        double adjustment = Math.Pow(10, decuppplace);
                        Result = Math.Ceiling(Convert.ToDouble(Evaluate(function.Expressions[0])) * adjustment) / adjustment;
                    }

                    break;

                #endregion

                #region SQRT
                case "SQRT":

                    CheckCase("SQRT", function.Identifier.Name);

                    if (function.Expressions.Length != 1)
                        throw new ArgumentException("SQRT() takes exactly 1 argument");

                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = "SQRT(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    else
                        Result = Math.Sqrt(Convert.ToDouble(Evaluate(function.Expressions[0])));

                    break;

                #endregion

                //Comparison
                #region IF
                case "IF":

                    CheckCase("IF", function.Identifier.Name);

                    if (function.Expressions.Length < 2)
                        throw new ArgumentException("IF() takes at least 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "IF((" + GetNativeExcelFormula(function.Expressions[0]) + "), (" + GetNativeExcelFormula(function.Expressions[1]) + "), (" + GetNativeExcelFormula(function.Expressions[2]) + "))";
                    }
                    else
                    {
                        var condition = Evaluate(function.Expressions[0]);
                        var param1 = Evaluate(function.Expressions[1]);
                        var param2 = Evaluate(function.Expressions[2]);
                        Result = Convert.ToBoolean(condition) ? param1 : param2;
                    }
                    break;

                #endregion

                #region BETWEEN
                case "BETWEEN":

                    CheckCase("BETWEEN", function.Identifier.Name);

                    if (function.Expressions.Length < 3)
                        throw new ArgumentException("BETWEEN() takes at least 3 arguments");


                    bool evaluationResult = false;

                    DateTime dtValue;
                    DateTime dtUpperBound;
                    DateTime dtLowerBound;

                    DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out dtValue);
                    DateTime.TryParse(function.Expressions[1].ToString().Replace("(", "").Replace(")", "").Replace(" ", "").Replace("[", "").Replace("]", "").Trim(), out dtUpperBound);
                    DateTime.TryParse(function.Expressions[2].ToString().Replace("(", "").Replace(")", "").Replace(" ", "").Replace("[", "").Replace("]", "").Trim(), out dtLowerBound);

                    if (!dtValue.Equals(DateTime.MinValue) && !dtUpperBound.Equals(DateTime.MinValue) && !dtLowerBound.Equals(DateTime.MinValue))
                    {
                        evaluationResult = dtValue <= dtUpperBound && dtValue >= dtLowerBound;
                        ExcelNativeFormulaResult = "IF(AND(" + GetNativeExcelFormula(function.Expressions[0]) + ">=DATE(" + dtLowerBound.Year + "," + dtLowerBound.Month + "," + dtLowerBound.Day + ")," + GetNativeExcelFormula(function.Expressions[0]) + "<=DATE(" + dtUpperBound.Year + "," + dtUpperBound.Month + "," + dtUpperBound.Day + ")),TRUE,FALSE)";
                    }
                    else
                    {
                        object value = Evaluate(function.Expressions[0]);
                        object upperBound = Evaluate(function.Expressions[1]);
                        object lowerBound = Evaluate(function.Expressions[2]);

                        if (IsNumber(value) && IsNumber(upperBound) && IsNumber(lowerBound))
                        {
                            evaluationResult = Convert.ToDouble(value) >= Convert.ToDouble(lowerBound) && Convert.ToDouble(value) <= Convert.ToDouble(upperBound);
                        }
                        else if (lowerBound.ToString().Length == 1 && upperBound.ToString().Length == 1)
                        {
                            int upperBoundCharCode = (int)upperBound;
                            int lowerBoundCharCode = (int)lowerBound;

                            for (int i = 0; i < value.ToString().Length; i++)
                            {
                                int charCode = (int)value.ToString()[i];

                                if (charCode < lowerBoundCharCode || charCode > upperBoundCharCode)
                                {
                                    evaluationResult = false;
                                    break;
                                }
                            }
                        }
                        ExcelNativeFormulaResult = "IF(AND(" + GetNativeExcelFormula(function.Expressions[0]) + ">=" + GetNativeExcelFormula(function.Expressions[2]) + "," + GetNativeExcelFormula(function.Expressions[0]) + "<=" + GetNativeExcelFormula(function.Expressions[1]) + "),TRUE,FALSE)";

                    }

                    Result = evaluationResult;
                    break;

                #endregion

                #region IN
                case "IN":

                    CheckCase("IN", function.Identifier.Name);

                    if (function.Expressions.Length < 2)
                        throw new ArgumentException("IN() takes at least 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "IF(IFERROR(FIND(" + GetNativeExcelFormula(function.Expressions[0]) + "," + GetNativeExcelFormula(function.Expressions[1]) + " ),0),TRUE,FALSE)";
                    }
                    else
                    {
                        bool evaluation = false;

                        List<DateTime> dtInDates = new List<DateTime>();
                        DateTime _tempDt;

                        for (int p = 1; p < function.Expressions.Length; p++)
                        {
                            DateTime.TryParse(function.Expressions[p].ToString().Replace("(", "").Replace(")", "").Replace(" ", "").Replace("[", "").Replace("]", "").Trim(), out _tempDt);

                            if (!_tempDt.Equals(DateTime.MinValue))
                                dtInDates.Add(_tempDt);

                        }

                        DateTime dtToSearch;
                        DateTime.TryParse(Evaluate(function.Expressions[0]).ToString(), out dtToSearch);

                        if (dtInDates != null && dtInDates.Count > 0 && !dtToSearch.Equals(DateTime.MinValue))
                        {
                            evaluation = dtInDates.Any(x => x.Equals(dtToSearch));
                        }
                        else
                        {
                            object tosearch = Evaluate(function.Expressions[0]);

                            for (int r = 1; r < function.Expressions.Length; r++)
                            {
                                if (function.Expressions[r].ToString().Trim() == tosearch.ToString().Trim())
                                {
                                    evaluation = true;
                                    break;
                                }
                            }
                        }
                        Result = evaluation;
                    }
                    break;

                #endregion

                #region ISNULL
                case "ISNULL":

                    CheckCase("ISNULL", function.Identifier.Name);

                    if (function.Expressions.Length < 1)
                        throw new ArgumentException("ISNULL() takes at least 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "ISBLANK(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        object objVal = Evaluate(function.Expressions[0]);

                        if (objVal == null)
                            Result = true;
                        else if (objVal != null && string.IsNullOrEmpty(objVal.ToString()))
                            Result = true;
                        else
                            Result = false;
                    }
                    break;

                #endregion

                #region ISBLANK
                case "ISBLANK":

                    CheckCase("ISBLANK", function.Identifier.Name);

                    if (function.Expressions.Length < 1)
                        throw new ArgumentException("ISNULL() takes at least 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "ISBLANK(" + GetNativeExcelFormula(function.Expressions[0]) + ")";
                    }
                    else
                    {
                        object objVal = Evaluate(function.Expressions[0]);

                        if (objVal == null)
                            Result = true;
                        else if (objVal != null && string.IsNullOrEmpty(objVal.ToString()))
                            Result = true;
                        else
                            Result = false;
                    }
                    break;

                #endregion

                #region LIKE
                case "LIKE":

                    CheckCase("LIKE", function.Identifier.Name);

                    if (function.Expressions.Length < 2)
                        throw new ArgumentException("LIKE() takes at least 2 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "IF(IFERROR(FIND(" + GetNativeExcelFormula(function.Expressions[1]) + "," + GetNativeExcelFormula(function.Expressions[0]) + " ),0),TRUE,FALSE)";
                    }
                    else
                    {
                        object inputtext = Evaluate(function.Expressions[0]);
                        object toFind = function.Expressions[1].ToString();
                        toFind = toFind.ToString().Replace("%", "").Replace("[", "").Replace("]", "").Replace("\"", "").Replace("\'", "");

                        Result = inputtext.ToString().Contains(toFind.ToString());
                    }
                    break;

                #endregion

                #region NOTNULL
                case "NOTNULL":

                    CheckCase("NOTNULL", function.Identifier.Name);

                    if (function.Expressions.Length < 1)
                        throw new ArgumentException("NOTNULL() takes at least 1 arguments");

                    if (SkipActualEvaluation)
                    {
                        ExcelNativeFormulaResult = "IF(NOT(ISBLANK(" + GetNativeExcelFormula(function.Expressions[0]) + ")),TRUE,FALSE)";
                    }
                    else
                    {
                        object objNullVal = Evaluate(function.Expressions[0]);

                        if (objNullVal != null && string.IsNullOrEmpty(objNullVal.ToString()))
                            Result = false;
                        if (objNullVal != null)
                            Result = true;
                        else
                            Result = false;
                    }
                    break;

                #endregion
                #region RUNNING_SUM
                case "RUNNING_SUM":  
                    
                    if (function.Expressions.Length < 1)
                        throw new ArgumentException("NOTNULL() takes at least 1 arguments");


                    if (SkipActualEvaluation)
                        ExcelNativeFormulaResult = function.Expressions[0];
                    else
                        Result = Convert.ToDouble(Evaluate(function.Expressions[0]));
                    break;
   
                #endregion
                default:
                    throw new ArgumentException("Function not found",
                        function.Identifier.Name);
            }
        }

        [Trace]
        private static bool IsNumeric(string s)
        {
            double Result;
            return double.TryParse(s, out Result);  // TryParse routines were added in Framework version 2.0.
        }

        [Trace]
        private void CheckCase(string function, string called)
        {
            if (IgnoreCase)
            {
                if (function.ToLower() == called.ToLower())
                {
                    return;
                }

                throw new ArgumentException("Function not found", called);
            }

            if (function != called)
            {
                throw new ArgumentException(String.Format("Function not found {0}. Try {1} instead.", called, function));
            }
        }

        public event EvaluateFunctionHandler EvaluateFunction;

        [Trace]
        private void OnEvaluateFunction(string name, FunctionArgs args)
        {
            if (EvaluateFunction != null)
                EvaluateFunction(name, args);
        }

        [Transaction]
        public override void Visit(Identifier parameter)
        {
            if (SkipActualEvaluation)
            {
                Result = "1";
                return;
            }

            if (Parameters.ContainsKey(parameter.Name))
            {
                // The parameter is defined in the hashtable
                if (Parameters[parameter.Name] is Expression)
                {
                    // The parameter is itself another Expression
                    var expression = (Expression)Parameters[parameter.Name];

                    // Overloads parameters 
                    foreach (var p in Parameters)
                    {
                        expression.Parameters[p.Key] = p.Value;
                    }

                    expression.EvaluateFunction += EvaluateFunction;
                    expression.EvaluateParameter += EvaluateParameter;

                    Result = ((Expression)Parameters[parameter.Name]).Evaluate();
                }
                else
                    Result = Parameters[parameter.Name];
            }
            else
            {
                // The parameter should be defined in a call back method
                var args = new ParameterArgs();

                // Calls external implementation
                OnEvaluateParameter(parameter.Name, args);

                if (!args.HasResult)
                    throw new ArgumentException("Parameter was not defined", parameter.Name);

                Result = args.Result;
                DataType = Result.GetType();
            }
        }

        public event EvaluateParameterHandler EvaluateParameter;

        [Trace]
        private void OnEvaluateParameter(string name, ParameterArgs args)
        {
            if (EvaluateParameter != null)
                EvaluateParameter(name, args);
        }

        public Dictionary<string, object> Parameters { get; set; }

        [Transaction]
        public static DateTime StartOfWeek(DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }

        [Trace]
        private static int GetQuarter(int nMonth)
        {
            if (nMonth <= 3)
                return 1;
            if (nMonth <= 6)
                return 2;
            if (nMonth <= 9)
                return 3;
            return 4;
        }

        [Trace]
        private static long Round(double dVal)
        {
            if (dVal >= 0)
                return (long)Math.Floor(dVal);
            return (long)Math.Ceiling(dVal);
        }

        [Trace]
        private static int NumberOfWeeks(DateTime dateFrom, DateTime dateTo)
        {
            TimeSpan Span = dateTo.Subtract(dateFrom);

            if (Span.Days <= 7)
            {
                if (dateFrom.DayOfWeek > dateTo.DayOfWeek)
                {
                    return 2;
                }

                return 1;
            }

            int Days = Span.Days - 7 + (int)dateFrom.DayOfWeek;
            int WeekCount = 1;
            int DayCount = 0;

            for (WeekCount = 1; DayCount < Days; WeekCount++)
            {
                DayCount += 7;
            }

            return WeekCount;
        }
    }
}
