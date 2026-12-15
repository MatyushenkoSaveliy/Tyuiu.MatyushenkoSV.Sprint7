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
        [TestMethod]
        public void SumYearsTest()
        {
            int[] years = { 2000, 2010, 2020 };

            DataService service = new DataService();
            int result = service.SumYears(years);

            Assert.AreEqual(6030, result);
        }
    }
}