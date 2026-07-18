namespace task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            char choice;

            do // عملتها عشان لو المستخدم دخل حرف غلط يفضل يطلب منه يدخل حرف تاني
            {
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean");
                Console.WriteLine("S - Display smallest");
                Console.WriteLine("L - Display largest");
                Console.WriteLine("F - Find a number");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToChar(Console.ReadLine().ToUpper()); //عشان ياخد الاحرف كبيره
                //ممكن  حضرتك تفهمني ليه الكود ده مش شغال معايا
                //هو ظاهر ان في غلط بس انا معرفش ليه بس بحث و طلع الكود دهchoice = Char.ToUpper(Console.ReadLine()[0]);  "


                switch (choice) // عشان يختار المستخدم ايه من القائمه
                {
                    case 'P':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[ "); // خلتها قوس واحد عشان يبين للمستخدم ان فيه ارقام 

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                Console.Write(numbers[i] + " ");
                            }

                            Console.WriteLine("]");
                        }

                        break;

                    case 'A':

                        Console.Write("Enter a number: ");
                        int num = Convert.ToInt32(Console.ReadLine());

                        numbers.Add(num);

                        Console.WriteLine($"{num} added");

                        break;

                    case 'M':

                        if (numbers.Count == 0) // عشان لو المستخدم دخل حرف M و مفيش ارقام في القائمه يطلعله رساله انه مفيش بيانات
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            int sum = 0;

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                sum += numbers[i];
                            }

                            double mean = (double)sum / numbers.Count; // عشان لو المستخدم دخل ارقام كبيره وطلعله رقم عشري

                            Console.WriteLine($"The mean is {mean}");
                        }

                        break;

                    case 'S':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers[0];

                            for (int i = 1; i < numbers.Count; i++) // عشان يقارن اول رقم مع باقي الارقام ويطلع اصغر رقم
                            {
                                if (numbers[i] < smallest)
                                {
                                    smallest = numbers[i];
                                }
                            }

                            Console.WriteLine($"The smallest number is {smallest}");
                        }

                        break;

                    case 'L':

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers[0];

                            for (int i = 1; i < numbers.Count; i++) // عشان يقارن اول رقم مع باقي الارقام ويطلع اكبر رقم
                            {
                                if (numbers[i] > largest)
                                {
                                    largest = numbers[i];
                                }
                            }

                            Console.WriteLine($"The largest number is {largest}");
                        }

                        break;

                    case 'F': // عشان لو المستخدم دخل حرف F و مفيش ارقام في القائمه يطلعله رساله انه مفيش بيانات

                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("The list is empty");
                        }
                        else
                        {
                            Console.Write("Enter the number to search: ");
                            int search = Convert.ToInt32(Console.ReadLine());

                            bool found = false;

                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == search)
                                {
                                    Console.WriteLine($"Number found at index {i}");
                                    found = true;
                                    break;
                                }
                            }

                            if (found == false)
                            {
                                Console.WriteLine("Number not found");
                            }
                        }

                        break;

                    case 'C':

                        // عشان لو المستخدم دخل حرف C و مفيش ارقام في القائمه يطلعله رساله انه مفيش بيانات
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("The list is empty");
                        }
                        else
                        {
                            numbers.Clear();
                            Console.WriteLine("The list has been cleared");
                        }

                        break;

                    case 'Q':

                        Console.WriteLine("Goodbye");

                        break;

                    default:

                        Console.WriteLine("Unknown selection, please try again"); // عشان لو المستخدم دخل حرف غلط يطلعله رساله انه غلط و يطلب منه يدخل حرف تاني

                        break;

                }

            } while (choice != 'Q');
        }
    }


    //هو انا كده خلصت اللي مطلوب و عملت الحاجات اللي عليها بونص هو في حاجات غلط
    //مستنيه راي حضرتك و كمان الحاجات اللي هصلحها 
     //لان بجد حاسه ان الموضوع صعب اوي 





                