namespace C__Basics_Session004
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //double[] price = { 25.5, 40.0, 33.75};

            //Console.WriteLine(price[1]);

            /*-----------------------------------------*/

            //int[,] shelfCopies = { {3, 5 },{ 1, 4 } };

            //Console.WriteLine(shelfCopies[1,0]);

            /*-----------------------------------------*/

            //PrintWelcomeMessage();

            /*-----------------------------------------*/

            // PrintBookTitle("Clean Code");

            /*-----------------------------------------*/

            //int pages = 400;

            //AddBonusPages(pages);

            /*-----------------------------------------*/

            //double[] prices = { 25.5, 40.0 };

            //ApplyDiscount(prices);

            /*-----------------------------------------*/

            //AddBonusPagesByRef(ref pages);

            /*-----------------------------------------*/

            //double[] prices = { 10.0, 12.5 };

            //ReplaceArray(ref prices);

            //Console.WriteLine(prices.Length);
            /*-----------------------------------------*/

            //TryGetPrice("Clean code");
            /*-----------------------------------------*/

            // PrintBookInfo("clean code");
            /*-----------------------------------------*/
            // PrintBookInfo(pages: 300, title: "Clean Code");

            /*-----------------------------------------*/

            PrintAllTitles("Clean Code", "Code Clean");

        }

        /*-----------------------------------------*/

        //static void PrintWelcomeMessage() {

        //    Console.WriteLine("Welcome to the Library!");
        //}

        /*-----------------------------------------*/

        //static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine($"Book Title {title}");
        //}

        /*-----------------------------------------*/

        //static void AddBonusPages(int pages)
        //{

        //    Console.WriteLine(pages + 50);
        //}

        /*-----------------------------------------*/

        //static void ApplyDiscount(double[] prices)
        //{

        //    double result;

        //  result =  prices[0] - 5;

        //    Console.WriteLine(result);

        //}
        /*-----------------------------------------*/

        //static void AddBonusPagesByRef(ref int pages)
        //{

        //    Console.WriteLine(pages + 50);
        //}
        /*-----------------------------------------*/

        //static void ReplaceArray(ref double[] prices){

        //     prices = new double[] { 10.0, 12.5, 15.0};

        //}
        /*-----------------------------------------*/

        //static bool TryGetPrice(string title, out double price)
        //{

        //    if (title == "Clean Code")
        //    {
        //        price = 25.5;
        //        return true ;
        //    }
        //    else
        //    {
        //        price = 0;
        //        return false;
        //    }
        //}
        /*-----------------------------------------*/

        //static  void PrintBookInfo(string title, int pages = 300)
        //{
        //     Console.WriteLine($"Title: {title} BookPages:{pages}");
        //}
        /*-----------------------------------------*/


        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine($"Title: {title} BookPages:{pages}");
        //}

        /*-----------------------------------------*/

        static void PrintAllTitles(params string[] titles)
        {

            foreach (var item in titles)
            {
                
                Console.WriteLine(item); 
            }
        }




    }
}
