using NewRelic.Api.Agent;

namespace EM.NCalc.Domain
{
	public class Function : LogicalExpression
	{
		public Function(Identifier identifier, LogicalExpression[] expressions)
		{
            Identifier = identifier;
            Expressions = expressions;
		}

	    public Identifier Identifier { get; set; }

	    public LogicalExpression[] Expressions { get; set; }

		[Transaction]
		public override void Accept(LogicalExpressionVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
