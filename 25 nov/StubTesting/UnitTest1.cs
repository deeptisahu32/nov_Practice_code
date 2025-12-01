namespace StubTesting
{
    public class Tests
    {
        [Test]
        public void Test1()
        {
            /**
            RealClass real = new RealClass();// realclass
            ClientClass ob = new ClientClass(real);
            **/

            // if real real one is not available so we can create dummy one like i created Stubclass

            StubClass stubClass = new StubClass();
            ClientClass ob = new ClientClass(stubClass);
            var result = ob.AddClient(10, 20);
            Assert.AreEqual(result, "the sum is 30");
        }
    }
}