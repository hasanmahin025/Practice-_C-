using System; // Console.WriteLine er jnno

public class HeadMaster{
  
  /*
     class or blue print
     that provide object;
  */

  private static readonly Lazy <HeadMaster> _instance =  new Lazy <HeadMaster> (() => new HeadMaster());
  /*
    private-> baire thek access kora jabe nah.
    static -> class run er pore 1 ta matro instance share hobe
    readonly -> shudhu ekbar set hobe , pore r Channge hobe nah
    Lazy<HeadMaster> -> object takhon e create hobe jakhon sotti dorkar hobe
    ()=> new HeadMaster() -> jodi Dorkar hoi takhon e new HeadMaster() create hobe. 
  */
  private HeadMaster(){}
/*
    Constructor private kora jate baire thek kew access korte nah pare.
    singleton rules enforce korar jnno jodi nah thakto takhon multiple object 
    banano jeto abd single ton vegghe jeto
*/
 public static HeadMaster Instance => _instance.Value;

   public void announce(string message)
   {
    Console.WriteLine($"Announcement: {message}");
   }
}

class Program{
    static void Main()
    {
        HeadMaster h1 = HeadMaster.Instance;
        HeadMaster h2 = HeadMaster.Instance;

        h1.announce("This is Holiday");
        h2.announce("hi, I am the Head Maser");

        Console.WriteLine(h1 == h2);
    }
}