namespace Assignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine("The second prices: " + prices[1]);
            //#endregion
            //#region question 2
            //int[,] shelfCopies = { { 3,5 }, { 1,4 } };
            //Console.WriteLine("The number of copies on shelf 1, slot 0: " + shelfCopies[1 ,0]);
            #endregion

            #region question 3
           /* PrintWelcomeMessage()*/;
            #endregion

            #region question 4
            //string bookTitle = Console.ReadLine();
            //PrintBookTitle(bookTitle);
            #endregion

            #region question 5
            //int pages = 400;
            //AddBonusPages(pages); //450
            //Console.WriteLine("Original pages: " + pages); //400 because this is pass by value
            #endregion
            #region question 6
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine("The first price after discount: " + prices[0]); //20.5 because this is pass by reference
            #endregion
            #region question 7
            //int pages = 400;
            //AddBonusPagesByRef(ref pages); //450
            //Console.WriteLine("Original pages: " + pages); //450 because this is pass by reference works on the original variable
            #endregion
            #region question 8
            //double[] prices = { 10.0, 12.5, 15.0 };
            //ReplaceArray(ref prices);
            //Console.WriteLine("Array length: " + prices.Length);
            #endregion
            #region question 9 
            //Console.WriteLine(TryGetPrice("Clean Code", out double price));
            //Console.WriteLine("Price: " + price);
            #endregion
            #region question 10
            //PrintBookInfo(".NET Programming");
            //PrintBookInfo("C++", 500);
            #endregion
            #region question 11
            // PrintBookInfo(pages:300, title: "C# Programming");   
            #endregion
            #region question 12
            //PrintAllTitles("C# Programming", "Java Programming", "Python Programming");
            #endregion
        }
        //static void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library");
        //}
        //static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine("Book Title: " + title);
        //}
        //static void AddBonusPages(int pages)
        //{
        //    pages = pages + 50;
        //    Console.WriteLine("Total pages after bonus: " + pages);
        //}
        //static void ApplyDiscount(double[] prices)
        //{
        //    prices[0] -=5.0;
        //    Console.WriteLine("Total price after discount: " + prices[0]);
        //}
        //static void AddBonusPagesByRef(ref int pages)
        //{
        //    pages = pages + 50;
        //    Console.WriteLine("Total pages after bonus: " + pages);
        //}
        //static void ReplaceArray(ref double[] prices)
        //{
        //    prices = new double[] { 33.0, 20.0, 30.0,55,64 };

        //}
        //static bool TryGetPrice(string title, out double price)
        //{
        //    if (title == "Clean Code")
        //    {
        //        price = 25.5;
        //        return true;
        //    }

        //    else
        //        price = 0;
        //    return false;
        //}
        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine("Book Title: " + title);
        //    Console.WriteLine("Number of Pages: " + pages);
        //}
        //static void PrintAllTitles(params string[] titles)
        //{
        //    foreach (string title in titles)
        //    {
        //        Console.WriteLine("Book Title: " + title);
        //    }
        //}

    }
}
