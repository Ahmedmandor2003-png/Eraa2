namespace Challenge2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           double cost = 2.50;
           int length = Convert.ToInt32(Console.ReadLine());
           int width = Convert.ToInt32(Console.ReadLine());
           int height = Convert.ToInt32(Console.ReadLine());
           int volume = length * width * height;

            if (volume < 100)
            {
                Console.WriteLine($"The volume is {volume} and the cost is {cost}");   
                
            }
            else if(volume > 100)
            {
                Console.WriteLine($"Cost {cost * 0.1 + cost}");
            }

             else if (volume > 500)
            {
                Console.WriteLine($"Cost {cost * 0.25 + cost}");
            }
           
        }
    }
}
