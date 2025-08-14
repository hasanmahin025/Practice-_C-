using System;
class Program
{
    static void Main(string[] args)
    {
      Random random = new Random();

      bool PlayAgain = true;
      int min = 1;
      int max = 10;
      int guess;
      int number;
      int guesess = 1;
      string s;
      while(PlayAgain)
      {
         guess = 0;
         number = 0;
         number = random.Next(min , max + 1);
         while(number != guess)
         {
              Console.WriteLine($"Plaese Guess a Number Between: {min} - {max}");
              guess = Convert.ToInt32(Console.ReadLine());
             // Console.WriteLine($"The Guess Number is: {guess}");

              if(guess > number)
              {
                Console.WriteLine($"{guess} Number is to High");
              }
              else if(guess < number)
              {
                Console.WriteLine($"{guess} Number is To Low");
              }
              else
              {
                Console.WriteLine($"The Guess Number: {number}");
                Console.WriteLine("You Win!");
                Console.WriteLine($"Guess: {guesess}");
              }
              guesess++;
            
         }
        
        Console.WriteLine("Would You Like to Play again (Y/N): ");
        s = Console.ReadLine();
        if(s == "y")
        {
            PlayAgain = true;
        }
        else
        {
            PlayAgain = false;
        }
        Console.WriteLine("Thanks For Playing Again!");
   
      }
       
       
    }
}