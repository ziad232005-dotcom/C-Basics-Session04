namespace C__Basics_Session04
{
    internal class Program
    {
        #region Question 03

        // 03. Method Without Parameters
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion

        #region Question 04

        // 04. Method With Parameters
        public static void PrintBookTitle(string title)
        {
            Console.WriteLine($" Book title: {title}");
        }
        #endregion

        #region Question 05

        // 05. Pass By Value

        public static void AddBonusPages(int pages) //passing by value 
        {
            pages += 50;
        }
        #endregion

        #region Question 06

        // 06. Passing Arrays to Methods
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] = prices[0] - 5;
        }
        #endregion

        #region Question 07

        // 07. Pass By Reference (ref)
        public static void AddBonusPages(ref int pages) 
        {
            pages += 50;
        }
        #endregion

        #region Question 08

        // 08. Replace Array Using ref
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion

        #region Question 09

        // 09. Out Parameter
        public static bool TryGetPrice(string title, out double price)
        {
            if (title =="clean code")
            {
                price = 25.5;
                return true;
            }
            else 
            {
                price = 0;
                return false;
            }
            
           
        }
        #endregion

        #region Question 10 -11
        //10-11 Method
        public static void  PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book: {title}, Pages: {pages}");
        }
        #endregion

        #region Question 12 
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        #endregion
        static void Main(string[] args)
        {
            #region Question 01

            // 01. One-Dimensional Array

            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine(prices[1]);

            #endregion

            #region Question 02
            // 02. Multidimensional Array

            int[,] shelfCopies =
            {
                { 3, 5 },
                { 1, 4 }
            };

            Console.WriteLine(shelfCopies[1, 0]);

            #endregion

            #region Question 03

            // 03. Method Without Parameters

            PrintWelcomeMessage();

            #endregion

            #region Question 04

            // 04. Method With Parameters
            PrintBookTitle("clean code");
            #endregion

            #region Question 05
            // 05. Pass By Value

            int pagesByVal = 400;  // stack frame => بيتخزن في local value 
            Console.WriteLine(pagesByVal);

            AddBonusPages(pagesByVal);// passing by value 

            Console.WriteLine(pagesByVal); // التغير محصلش في ,main stack frame => print "400" 

            #endregion

            #region Question 06

            // 06. Passing Arrays to Methods
            double[] w = { 25.5, 40.0 }; //Arrays == Referance

               ApplyDiscount(w);
            Console.WriteLine(w[0]);
            #endregion

            #region Question 07
            // 07. Pass By Reference (ref)


            int pagesByRef = 400;  
            Console.WriteLine(pagesByRef);

            AddBonusPages(ref pagesByRef);

            Console.WriteLine(pagesByRef);

            #endregion

            #region Question 08

            // 08. Replace Array Using ref
            double[] ReplaceArray1 = { 25.5, 40.0 };

            ReplaceArray(ref ReplaceArray1);
            Console.WriteLine(ReplaceArray1.Length);
            #endregion


            #region Question 09

            // 09. Out Parameter
            if (TryGetPrice("clean code", out double price))
            {
                Console.WriteLine(price);
            }
           else
            {
                Console.WriteLine("book not found");
            }
            #endregion

            #region Question 10 -11
            //10-11   Method
            PrintBookInfo("Clean Code");

            PrintBookInfo("Clean Code", 464);
            PrintBookInfo(pages: 464, title: "Clean Code");
            #endregion


            #region Question12

            PrintAllTitles("cs", "is", "ai");
            #endregion
        }
    }
}
