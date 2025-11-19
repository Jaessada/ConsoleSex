namespace ConsoleSex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "";
            int height = 0;
            string sex = "";
            int weight = 0;
            while (true)
            {


                while (true)
                {
                    Console.Write("Please enter your full name (eng): ");
                    name = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(name))
                        break;

                    Console.WriteLine("Error: Name cannot be empty. Please try again.");
                }

                while (true)
                {
                    Console.Write("Please input Sex (M/F) : ");
                    sex = Console.ReadLine();

                    if (sex.ToLower == "M" || sex.ToLower == "F")
                        break;

                    Console.WriteLine("Error: Invalid choice. ");
                }

                Console.WriteLine("Hello, welcome " + name + "");
                
                while (true)
                {
                    Console.Write("Please enter your height (cm): ");
                    string inputHeight = Console.ReadLine();

                    if ( height > 0)
                        break;

                    Console.WriteLine("Error: Height must be a positive number. Please try again.");
                }

                if (sex.ToLower == "M")
                {
                    weight = height - 100;
                    Console.WriteLine("Gender: Male");
                }
                else
                {
                    weight = height - 110;
                    Console.WriteLine("Gender: Female");
                }

                Console.WriteLine("Your ideal weight is " + weight);

                
               
            }
        }
    }
}
