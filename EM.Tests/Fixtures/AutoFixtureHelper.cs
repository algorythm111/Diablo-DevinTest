using AutoFixture;
using System.Linq;

namespace EM.Tests.Fixtures
{
    public static class AutoFixtureHelper
    {
        public static Fixture GetFixture()
        {
            Fixture fixture = new Fixture();
            fixture.Behaviors.Add(new OmitOnRecursionBehavior());
            fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(behavior => fixture.Behaviors.Remove(behavior));
            return fixture;
        }
    }
}
