namespace TestProject3
{
    public class Tests
    {

        /**
        //1.SUPPOSE YOU DONT WANT TO RUN MANUALLY ONE BY ONE SO YOU CAN USE RUN ALL TEST
        //BUT IF YOU WANT TO RUN SOME TEST NOT ALL THEN 
        //THEN YOU CAN USE IGNORE KEWWORD TO IGNORE THAT TEST
        **/



        [Test]
        [Category("SimpleMath")]
        [TestCase(10, 10, 20)]
        [TestCase(20, 20, 40)]
        public void Test1(int a, int b, int c)
        {
            mathproject3 ob = new mathproject3();
            int result = ob.Add(a, b);
            Assert.AreEqual(result, c);

        }


        [Test]
        [Category("SimpleMath")]
        [TestCase(10, 10, 100)]
        [TestCase(20, 20, 400)]
        //here i used ignore keyword
        [Ignore("This test not completed yet...")]
        public void Test2(int a, int b, int c)
        {

            mathproject3 ob1 = new mathproject3();
            int result = ob1.Mul(a, b);
            Assert.AreEqual(result, c);
        }


        [Test]
        [Category("SimpleMath")]
        [TestCase(10, 10, 0)]
        [TestCase(12, 2, 10)]
        public void Test3(int a, int b, int c)
        {
            mathproject3 ob2 = new mathproject3();
            int result = ob2.Sub(a, b);
            Assert.AreEqual(result, c);
        }

        [Test]
        [Category("Datafile")]
        public void Test4()
        {
            mathproject3 ob3 = new mathproject3();
            var result = ob3.Database(10, 10);
            Assert.AreEqual(result, 20);
        }
        [Test]
        [Category("Datafile")]
        public void Test5()
        {
            mathproject3 ob4 = new mathproject3();
            var result = ob4.Database(10, 10);
            Assert.AreEqual(result, 20);
        }
    }
}