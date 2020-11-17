using EM.NCalc.Domain;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.NCalc
{
    public class ParameterExtractionVisitor : LogicalExpressionVisitor
    {
        public HashSet<string> Parameters = new HashSet<string>();

        [Transaction]
        public override void Visit(NCalc.Domain.Identifier function)
        {
            //Parameter - add to list
            Parameters.Add(function.Name);
        }

        [Transaction]
        public override void Visit(NCalc.Domain.UnaryExpression expression)
        {
            expression.Accept(this);
        }

        [Transaction]
        public override void Visit(NCalc.Domain.BinaryExpression expression)
        {
            //Visit left and right
            expression.LeftExpression.Accept(this);
            expression.RightExpression.Accept(this);
        }

        [Transaction]
        public override void Visit(NCalc.Domain.TernaryExpression expression)
        {
            //Visit left, right and middle
            expression.LeftExpression.Accept(this);
            expression.RightExpression.Accept(this);
            expression.MiddleExpression.Accept(this);
        }

        [Transaction]
        public override void Visit(Function function)
        {
            foreach (var expression in function.Expressions)
            {
                expression.Accept(this);
            }
        }

        [Transaction]
        public override void Visit(LogicalExpression expression)
        {
            expression.Accept(this);
        }

        [Transaction]
        public override void Visit(ValueExpression expression)
        {

        }
    }
}
