using NewRelic.Api.Agent;

namespace EM.NCalc.Domain
{
	public class Identifier : LogicalExpression
	{
		public Identifier(string name)
		{
            Name = name;
		}

	    public string Name { get; set; }

		[Transaction]
		public override void Accept(LogicalExpressionVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
