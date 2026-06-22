using Server;
using System.Security.Claims;

namespace Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ReadTest()
        {
            try
            {
                var tasks = new List<Task>();

                for (int i = 0; i < 10; i++)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        Assert.That(Class.GetCount(), Is.EqualTo(0));
                    }));
                }

                Task.WaitAll(tasks.ToArray());
            }
            catch(Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void WriteTest()
        {
            try
            {
                var tasks = new List<Task>();

                for (int i = 0; i < 10; i++)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        Class.AddToCount(i);
                        Assert.That(Class.GetCount(), Is.EqualTo(i));
                    }));
                }
                Task.WaitAll(tasks.ToArray());
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [Test]
        public void ReadWriteTest()
        {
            try
            {
                Class.AddToCount(5);
                Assert.That(Class.GetCount(), Is.EqualTo(5));
                Class.AddToCount(3);
                Class.AddToCount(9);
                Assert.That(Class.GetCount(), Is.EqualTo(9));
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
    }
}
