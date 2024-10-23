using Datadog.Trace.Annotations;

namespace EM.NCalc.Domain
{
	public class UnaryExpression : LogicalExpression
    {
		public UnaryExpression(UnaryExpressionType type, LogicalExpression expression)
		{
            Type = type;
            Expression = expression;
		}

	    public LogicalExpression Expression { get; set; }

	    public UnaryExpressionType Type { get; set; }

		[Trace]
		public override void Accept(LogicalExpressionVisitor visitor)
        {
            visitor.Visit(this);
        }
	}

	public enum UnaryExpressionType
	{
		Not,
        Negate,
        BitwiseNot
	}
}
