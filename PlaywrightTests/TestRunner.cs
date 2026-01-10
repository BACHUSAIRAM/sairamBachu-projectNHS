using NUnit.Framework;
using TechTalk.SpecFlow;

namespace PlaywrightTests
{
    [SetUpFixture]
    public class TestRunner
    {
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            // Any global setup if needed
        }

        [OneTimeTearDown]
        public void GlobalTeardown()
        {
            // Any global teardown if needed
        }
    }
}
