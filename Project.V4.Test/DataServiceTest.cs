using Project.V4.Lib;

namespace Project.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CountBooksTest()
        {
            string[] books = { "Книга 1", "Книга 2", "Книга 3" };

            DataService service = new DataService();
            int result = service.CountBooks(books);

            Assert.AreEqual(3, result);
        }
    }
}