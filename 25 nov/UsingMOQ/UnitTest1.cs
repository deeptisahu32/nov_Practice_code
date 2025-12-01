using Moq;

namespace UsingMOQ
{
    public class Tests
    {
        // stub version of moq
        [Test]
        public void Test1()
        {
            //how to use mock frame work
            //readymade way to work with stub and fake
            var m = new Mock<Imath>();
            m.Setup(c => c.Add(10, 20)).Returns("the sum is 30");// stub         



            ClientClass ob = new ClientClass(m.Object);
            var res = ob.AddClient(10, 20);

            Assert.That(res, Is.EqualTo("the sum is 30"));

        }
        [Test]// stub version of moq with data type support
        public void Test2()
        {
            // how to use mock framework
            // readymade way to work with sub and fake

            var m = new Mock<Imath>();
            m.Setup(c => c.Add(It.IsAny<int>(), It.IsAny<int>())).Returns("the sum is 30");



            ClientClass ob = new ClientClass(m.Object);
            var res = ob.AddClient(10, 20);// 

            Assert.That(res, Is.EqualTo("the sum is 30"));

        }
        [Test] // // stub version of moq with verify 
        public void Test3()
        {
            // how to use mock framework
            // readymade way to work with sub and fake

            var m = new Mock<Imath>();
            m.Setup(c => c.Add(It.IsAny<int>(), It.IsAny<int>())).Returns("the sum is 30");



            ClientClass ob = new ClientClass(m.Object);
            var res = ob.AddClient(50, 5);// 

            Assert.That(res, Is.EqualTo("the sum is 30"));


            // did u call the add method with parameter or not 
            // did u called the add method atleast once
            // its cross checking if mock is done properly or not
            m.Verify(x => x.Add(50, 5), Times.Once);


        }

        [Test]  // fake verion of MOQ
        public void Test5()
        {
            // how to use mock framework
            // readymade way to work with sub and fake

            var m = new Mock<DbInter>();
            m.Setup(c => c.GetData(It.IsAny<string>())).Returns((string d) => {
                List<string> st = new List<string>()
            {
                "India","canada","uk","us"
            };
                return st.Where(c => c.Contains(d)).ToList();

            });


            // "the sum is 30");2(It.IsAny<int>(), It.IsAny<int>())).Returns((int a, int b) => a + b);//fake


            ClientClass1 ob = new ClientClass1(m.Object);
            var res = ob.AddClient("u");// 

            Assert.That(res.Count, Is.GreaterThan(0));

        }

    }
}