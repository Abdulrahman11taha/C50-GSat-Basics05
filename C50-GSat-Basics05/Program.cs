namespace C50_GSat_Basics05
{
    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            //Book book = new Book();
            // Console.WriteLine(book.password); compile time error because "password" is private and could be use only inside her class 
            #endregion

            #region Question 2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);  
            //yes it compile because internal can be accessed in any place inside the same project
            #endregion

            #region Question 3
            //Add a public string Title; field to Book. Set it and print it from Main.
            Book book = new Book();
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion
        }
    }
}
