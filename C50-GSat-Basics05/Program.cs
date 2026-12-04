namespace C50_GSat_Basics05
{
    class Book
    {
        private string password = "secret";
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            Book book = new Book();
           // Console.WriteLine(book.password); compile time error because "password" is private and could be use only inside her class 
            #endregion
    }
    }
}
