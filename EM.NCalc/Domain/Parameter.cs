using Datadog.Trace.Annotations;

namespace EM.NCalc.Domain
{
	public class Identifier : LogicalExpression
	{
		public Identifier(string name)
		{
            Name = name;
		}

	    public string Name { get; set; }

		[Trace]
		public override void Accept(LogicalExpressionVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
