using Newtonsoft.Json.Linq;
using System;

namespace TestProject2
{

    // like here we have to writetestcase again and again so we for not using this we can create separate method
    // and that method should be static and with object so we don't need to write testcase again and again
    //using TestCaseSource
    public class Tests
    {
        private static object[] MyCombination =
        {
            new object[]{10,10,20},
            new object[]{20,-10,10 },
            new object[]{30,-10,20},
            new object[]{-30,-10,-40}
        };

        //now if we do not want to use taest case and testcasesource then we can store all values in sepearte tst csv file
        static IEnumerable<object[]> GetDataFromCsv()
        {
            foreach (var line in File.ReadAllLines("C:\\Users\\deeptisa\\OneDrive - Infinite Computer Solutions(India) Limited\\Desktop\training_session_2\\nov\\Practice\\24 nov\\TestProject2\\Data.csv"))
            {
                var parts = line.Split(',');
                yield return new object[]
                {
                    int.Parse(parts[0]),
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                };
            }
        }

        [Test]
        //[TestCase(10,10,20)]
        //[TestCase(20,-10,10)]
        //[TestCase(30,-10,20)]
        //[TestCase(-30,-10,-40)]

        //we do not need to write testcase we can use TestCaseSource with creating object of values



        //[TestCaseSource(nameof(MyCombination))]

        // we can use csv file

        [TestCaseSource(nameof (MyCombination))]
        public void Test1(int a, int b, int c)
        {
            mathproject2 ob = new mathproject2();

            // we do not need to write separatly a,b we can use testcase for that
            //int a = 10;
            //int b = 10;

            int result = ob.Add(a, b);
            Assert.AreEqual(c, result);

        }

        


        [Test]
        [TestCase(2,2,4)]
        [TestCase(3,-3,-9)]
        [TestCase(-4,-4,16)]
        public void Test2(int a,int b,int c)
        {
            mathproject2 ob1=new mathproject2();
            int result = ob1.Mul(a, b);
            Assert.AreEqual(c, result);
        }
    }
}