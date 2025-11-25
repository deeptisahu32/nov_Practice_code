namespace TestProject1
{
    public class Tests
    {
        // here we will do unit testing ?
        //what  to test 

        //  we write code for unit testing
        [Test]
       
        public void Test1()
        {
            //this method for testing add emthod
            // for doing the testing there is 3 steps

            //1.Arrange
            // keeping objects and required parameter ready
            mathproject1 ob=new mathproject1();
            int a = 10;
            int b = 10;


            //2.Act
            // executes add methods retrive the result
            int result=ob.Add(a, b);

            //3.Assert
            // iam expecting output as 15
            // weather program will return same output or not
            Assert.That(result, Is.EqualTo(20));

        }
        [Test]
        public void Test2()
        {
            //this method for testing Sub method
            //step 1
            mathproject1 ob1=new mathproject1();
            int a = 20;
            int b = 10;

            //step 2

            int result = ob1.Sub(a, b);

            //step 3

            Assert.AreEqual(result, 10);


        }
    }
}