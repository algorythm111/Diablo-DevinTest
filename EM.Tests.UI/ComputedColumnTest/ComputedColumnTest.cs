using EM.NCalc;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.ComputedColumnTest
{
    public class ComputedColumnTest
    {
        [TestCase]
        public void Find()
        {
            object actualResult = null;
            var inputText = "certent";
            var textToFind = "r";
            var expectedResult = "r";
            string formula = "FIND([inputText],[textToFind],1)";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputText")
                        args.Result = inputText;
                    if (name == "textToFind")
                        args.Result = textToFind;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }
        [TestCase]
        public void Left()
        {
            object actualResult = null;
            object expectedResult = "ce";
            string formula = "LEFT([text],2)";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "certent";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }


        [TestCase]
        public void Len()
        {
            object actualResult = null;
            object expectedResult = 7;
            string formula = "LEN([text])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "certent";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Lower()
        {
            object actualResult = null;
            object expectedResult = "certent";
            string formula = "LOWER([text])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "CERTENT";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Right()
        {

            var inputText = "certent";
            object actualResult = null;
            object expectedResult = "nt";
            string formula = "RIGHT([inputText],2)";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputText;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Search()
        {
            var startPosition = 2;
            var pattern = "en";
            var searchableSting = "certent";
            string formula = "SEARCH([pattern],[text],[position])";

            object actualResult = null;
            object expectedResult = 2;

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "pattern")
                        args.Result = pattern;

                    if (name == "text")
                        args.Result = searchableSting;

                    if (name == "position")
                        args.Result = startPosition;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Trim()
        {
            object actualResult = null;
            object expectedResult = "certent";
            string formula = "TRIM([text])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "  certent  ";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCase]
        public void TrimLeft()
        {
            object actualResult = null;
            object expectedResult = "certent";
            string formula = "TRIMLEFT([text])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "  certent";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void TrimRight()
        {
            object actualResult = null;
            object expectedResult = "certent";
            string formula = "TRIMRIGHT([text])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "certent   ";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Upper()
        {
            object actualResult = null;
            object expectedResult = "CERTENT";
            string formula = "UPPER([text])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = "certent";
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        //Date & Time
        [TestCase]
        public void Add_Day()
        {
            var inputDate = new DateTime(2019, 2, 1);
            var daysToAdd = 10;

            object actualResult = null;
            object expectedResult = new DateTime(2019, 2, 11);

            string formula = "ADD_DAY([inputDate]," + daysToAdd + ")";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCase]
        public void Add_Month()
        {
            var inputDate = new DateTime(2019, 2, 1);
            var monthToAdd = 2;

            object actualResult = null;
            object expectedResult = new DateTime(2019, 4, 1);

            string formula = "ADD_MONTH([inputDate]," + monthToAdd + ")";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Add_Quarter()
        {
            var inputDate = new DateTime(2019, 2, 1);
            var quarterToAdd = 2;

            object actualResult = null;
            object expectedResult = new DateTime(2019, 8, 1);

            string formula = "ADD_QUARTER([inputDate]," + quarterToAdd + ")";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Add_Week()
        {
            var inputDate = new DateTime(2019, 2, 1);
            var weekToAdd = 2;

            object actualResult = null;
            object expectedResult = new DateTime(2019, 2, 15);

            string formula = "ADD_WEEK([inputDate]," + weekToAdd + ")";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Add_Year()
        {
            var inputDate = new DateTime(2019, 2, 1);
            var yearToAdd = 2;

            object actualResult = null;
            object expectedResult = new DateTime(2021, 2, 1);

            string formula = "ADD_YEAR([inputDate]," + yearToAdd + ")";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Day()
        {
            var inputDate = new DateTime(2019, 2, 1);
            object actualResult = null;
            object expectedResult = 1;

            string formula = "DAY([inputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Diff_Day()
        {
            var firstInputDate = new DateTime(2019, 2, 1);
            var secondInputDate = new DateTime(2019, 2, 20);
            object actualResult = null;
            object expectedResult = 19;

            string formula = "DIFF_DAY([firstInputDate],[secondInputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "firstInputDate")
                        args.Result = firstInputDate;
                    else
                        args.Result = secondInputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCase]
        public void Diff_Month()
        {
            var firstInputDate = new DateTime(2019, 2, 1);
            var secondInputDate = new DateTime(2019, 5, 1);
            object actualResult = null;
            object expectedResult = 3;

            string formula = "DIFF_MONTH([firstInputDate],[secondInputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "firstInputDate")
                        args.Result = firstInputDate;
                    else
                        args.Result = secondInputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Diff_Quarter()
        {
            var firstInputDate = new DateTime(2019, 2, 1);
            var secondInputDate = new DateTime(2019, 10, 1);
            object actualResult = null;
            object expectedResult = 2;

            string formula = "DIFF_QUARTER([firstInputDate],[secondInputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "firstInputDate")
                        args.Result = firstInputDate;
                    else
                        args.Result = secondInputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Diff_Week()
        {
            var firstInputDate = new DateTime(2019, 2, 1);
            var secondInputDate = new DateTime(2019, 2, 22);
            object actualResult = null;
            object expectedResult = 3;

            string formula = "DIFF_WEEK([firstInputDate],[secondInputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "firstInputDate")
                        args.Result = firstInputDate;
                    else
                        args.Result = secondInputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Diff_Year()
        {
            var firstInputDate = new DateTime(2019, 2, 1);
            var secondInputDate = new DateTime(2022, 2, 1);
            object actualResult = null;
            object expectedResult = 3;

            string formula = "DIFF_YEAR([firstInputDate],[secondInputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "firstInputDate")
                        args.Result = firstInputDate;
                    else
                        args.Result = secondInputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Today()
        {
            object actualResult = null;
            object expectedResult = DateTime.Now.Date;

            string formula = "TODAY([inputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Week()
        {
            var inputDate = new DateTime(2019, 2, 1);
            object actualResult = null;
            object expectedResult = 5;

            string formula = "WEEK([inputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Weekday()
        {

            var inputDate = new DateTime(2019, 2, 1);
            object actualResult = null;
            object expectedResult = 5;

            string formula = "WEEKDAY([inputDate],1)";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Year()
        {

            var inputDate = new DateTime(2019, 2, 1);
            object actualResult = null;
            object expectedResult = 2019;

            string formula = "YEAR([inputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Month()
        {
            var inputDate = new DateTime(2019, 2, 1);
            object actualResult = null;
            object expectedResult = 2;

            string formula = "MONTH([inputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Now()
        {
            object actualResult = null;
            object expectedResult = DateTime.Now;

            string formula = "NOW()";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Quarter()
        {
            var inputDate = new DateTime(2019, 2, 1);
            object actualResult = null;
            object expectedResult = 1;

            string formula = "QUARTER([inputDate])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputDate;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        //Maths
        [TestCase]
        public void Abs()
        {
            var inputValue = -10.220;
            object actualResult = null;
            object expectedResult = 10.220;

            string formula = "ABS([inputValue])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputValue;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Celling()
        {
            var inputValue = 10.220;
            object actualResult = null;
            object expectedResult = 11;

            string formula = "CEILING([inputValue])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputValue;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Mod()
        {
            var inputValue = 7;
            var modulo = 5;
            object actualResult = null;
            object expectedResult = 2;

            string formula = "MOD([inputValue],[modulo])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;
                    else
                        args.Result = modulo;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }
        [TestCase]
        public void Round()
        {
            var inputValue = 10.4877;
            var dec = 2;
            object actualResult = null;
            object expectedResult = 10.49;

            string formula = "ROUND([inputValue],[digit])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;
                    else
                        args.Result = dec;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Rounddown()
        {
            var inputValue = 10.4877;
            var digit = 2;
            object actualResult = null;
            object expectedResult = 10;

            string formula = "ROUNDDOWN([inputValue],[digit])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;
                    else
                        args.Result = digit;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Roundup()
        {
            var inputValue = 10.4877;
            var digit = 2;
            object actualResult = null;
            object expectedResult = 11;

            string formula = "ROUNDUP([inputValue],[digit])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;
                    else
                        args.Result = digit;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void Sqrt()
        {
            var inputValue = 25;
            object actualResult = null;
            object expectedResult = 5;

            string formula = "SQRT([inputValue])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {
                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    args.Result = inputValue;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        //Comparison
        [TestCase]
        public void If()
        {
            object actualResult = null;
            object expectedResult = "Yes";

            string formula = "IF( (100*4) > (5*20) , 'Yes','No')";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestCase]
        public void Between()
        {

            var inputValue = 200;
            var upperBound = 400;
            var lowerBound = 100;
            object actualResult = null;
            object expectedResult = true;

            string formula = "BETWEEN([inputValue],[upperBound],[lowerBound])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;

                    if (name == "upperBound")
                        args.Result = upperBound;

                    if (name == "lowerBound")
                        args.Result = lowerBound;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void In()
        {
            var inputValue = "def";
            var inText = "abc,def,ghi";
            object actualResult = null;
            object expectedResult = true;

            string formula = "IN([inputValue],[inText])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;

                    if (name == "inText")
                        args.Result = inText;

                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);



        }
        [TestCase]
        public void IsNull()
        {
            object inputValue = null;
            object actualResult = null;
            object expectedResult = true;

            string formula = "ISNULL([inputValue])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }

        [TestCase]
        public void Like()
        {
            var inputValue = "abc sample company";
            var textToFind = "sample";
            object actualResult = null;
            object expectedResult = true;

            string formula = "LIKE([inputValue],[textToFind])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;

                    if (name == "textToFind")
                        args.Result = textToFind;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);


        }

        [TestCase]
        public void NotNull()
        {
            object inputValue = "blankValue";
            object actualResult = null;
            object expectedResult = true;

            string formula = "NOTNULL([inputValue])";

            Expression e = new Expression(formula, EvaluateOptions.IgnoreCase);
            if (!e.HasErrors())
            {

                e.EvaluateParameter += delegate (string name, ParameterArgs args)
                {
                    if (name == "inputValue")
                        args.Result = inputValue;
                };

                actualResult = e.Evaluate();
            }

            Assert.AreEqual(expectedResult, actualResult);

        }
    }
}
