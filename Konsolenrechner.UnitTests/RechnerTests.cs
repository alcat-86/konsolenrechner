using Xunit;
using Konsolenrechner2;

namespace Konsolenrechner.UnitTests
{
    public class RechnerTests
    {
        [Fact]
        public void Addiere_Works()
        {
            Assert.Equal(8, Rechner.Addiere(5,3));
        }
    }
}
