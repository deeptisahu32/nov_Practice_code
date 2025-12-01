
using NUnit.Framework;

namespace UsingFakeTesing
{
    public class Tests
    {
        [Test]
        public void Test()
        {
            // Arrange
            FakeClass fakeClass = new FakeClass();
            ClientClass clientClass = new ClientClass(fakeClass);

            // Act
            var result = clientClass.AddClient("u");

            // Assert
            Assert.That(result.Count, Is.GreaterThan(0));
        }
    }
}
