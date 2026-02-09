


        // //1
        //     int a;
        //     int even=0, odd=0, digit=0, sum=0;
        //     a = Convert.ToInt32(Console.ReadLine());
        //     for(int i=a; i>0; i/=10)
        //     {   
        //         sum+=i%10;
        //         digit++;
        //       if((i%10)%2==0) even++;
        //       if((i%10)%2!=0) odd++;  
        //     }
        //     Console.WriteLine("Even:"+even);
        //     Console.WriteLine("Odd:"+odd);
        //     Console.WriteLine("Digit:"+digit);
        //     Console.WriteLine("Sum:"+sum);






        //     2

        //     int jam(int a, int b)
        // {
        // return a + b;
        // }

        //     int tarh(int a, int b)
        // {
        // return a - b;
        // }

        //     int zarb(int a, int b)
        // {
        // return a * b;
        // }

        //     int taqsim(int a, int b)
        // {
        // return a / b;
        // }

        //     int a = Convert.ToInt32(Console.Read());
        //     int b = Convert.ToInt32(Console.Read());

        //     System.Console.WriteLine($"Add:{jam(a,b)}");
        //     System.Console.WriteLine($"Subtract:{tarh(a,b)}");
        //     System.Console.WriteLine($"Multiply:{zarb(a,b)}");
        //     System.Console.WriteLine($"Division:{taqsim(a,b)}");





        // 3

        // int n = Convert.ToInt32(Console.ReadLine());

        // int min = 9;
        // int max = 0;

        // while (n > 0)
        // {
        //     int d = n % 10;

        //     if (d < min) min = d;
        //     if (d > max) max = d;

        //     n = n / 10;
        // }

        // Console.WriteLine(min + " + " + max + " = " + (min + max));









        //     4


        //         int Pow(int a, int b)
        // {
        //         int sum = 1;
        //         for (int i = 0; i < b; i++)
        //     {
        //         sum *= a;
        //     }
        //         return sum;
        // }
    

        //         System.Console.Write("x = ");
        //         int a = Convert.ToInt32(Console.ReadLine());
            
        //         System.Console.Write("y = ");
        //         int b = Convert.ToInt32(Console.ReadLine());
            
        //         int sum = Pow(a, b);
        //         System.Console.WriteLine(sum);





    //         5


    //         void Swap(ref int x, ref int y)
    // {
    //         int nek = x;
    //         x = y;
    //         y = nek;
    // }

            

    //         System.Console.Write("x = ");
    //         int x = Convert.ToInt32(Console.ReadLine());
        
    //         System.Console.Write("y = ");
    //         int y = Convert.ToInt32(Console.ReadLine());
       
    //         System.Console.WriteLine($"x = {x}");
    //         System.Console.WriteLine($"y = {y}");

    //         Swap(ref x, ref y);

    //         System.Console.WriteLine($"x = {x}");
    //         System.Console.WriteLine($"y = {y}");




        


//         6

//          void Divisors(int x)
// {
//          for(int i = 1; i <= x ; i++)
//     {
//          if(x % i == 0)
//          {
//          System.Console.Write(i + " ");   
//          }
//     }
// }

//          int x = Convert.ToInt32(Console.ReadLine());
//          Divisors(x);





    //     8

    //     int nek(int a, int b, int c, int d)
    // {     
    //         int min = a;

    //         if(b < min) min = b;
    //         if(c < min) min = c;
    //         if(d < min) min = d;
        
    //         return min;
    // }


    //     int a = Convert.ToInt32(Console.ReadLine());
    //     int b = Convert.ToInt32(Console.ReadLine());
    //     int c = Convert.ToInt32(Console.ReadLine());
    //     int d = Convert.ToInt32(Console.ReadLine());

    //     int mayda = nek(a, b, c, d);
    //     System.Console.WriteLine(mayda);






    //   9

    //     int nek(int a, int b)
    // {     
    //         int min = a;

    //         if(b < min) min = b;        
    //         return min;
    // }


    //     int a = Convert.ToInt32(Console.ReadLine());
    //     int b = Convert.ToInt32(Console.ReadLine());
    //     int mayda = nek(a, b);
    //     System.Console.WriteLine(mayda);

    
    
    
    
    
    
    //     10
    
    //     int nek(int a, int b)
    // {     
    //         int max = a;

    //         if(b > max) max = b;        
    //         return max;
    // }


    //     int a = Convert.ToInt32(Console.ReadLine());
    //     int b = Convert.ToInt32(Console.ReadLine());
    //     int kalon = nek(a, b);
    //     System.Console.WriteLine(kalon);




