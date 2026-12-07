using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        char choice;

        do
        {
            ShowMenu();
            string input = Console.ReadLine() ?? "";
            choice = ' ';
            if (input.Length == 1)
                choice = char.ToUpper(input[0]);

            if (choice == 'P')
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("[] - the list is empty");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        Console.Write(numbers[i] + " ");
                    }
                    Console.WriteLine("]");
                }
            }
            else if (choice == 'A')
            {
                Console.Write("Enter an integer to add: ");
                if (int.TryParse(Console.ReadLine(), out int num))
                {
                    if (numbers.Contains(num))
                    {
                        // Bounus 
                        Console.WriteLine($"{num} already exists, duplicates are not allowed");
                    }
                    else
                    {
                        numbers.Add(num);
                        Console.WriteLine($"{num} added");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid number, nothing was added");
                }
            }
            else if (choice == 'M')
            {
                if (numbers.Count == 0)
                {
                    
                    Console.WriteLine("Unable to calculate the mean ");
                }
                else
                {
                    int sum = 0;
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        sum += numbers[i];
                    }
                    double mean = (double)sum / numbers.Count;
                    Console.WriteLine($"The mean is {mean}");
                }
            }
            else if (choice == 'S')
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("The Smallest Number Is Not Found  - list is empty");
                }
                else
                {
                    int smallest = numbers[0];
                    for (int i = 1; i < numbers.Count; i++)
                    {
                        if (numbers[i] < smallest)
                            smallest = numbers[i];
                    }
                    Console.WriteLine($"The smallest number is {smallest}");
                }
            }
            else if (choice == 'L')
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("The Largest Number Is Not Found  - list is empty");
                }
                else
                {
                    int largest = numbers[0];
                    for (int i = 1; i < numbers.Count; i++)
                    {
                        if (numbers[i] > largest)
                            largest = numbers[i];

                        Console.WriteLine($"The Largest Number Is {largest}");
                    }
                }
            }
            else if (choice == 'F')
            {
                Console.Write("Enter a number to search for: ");
                if (int.TryParse(Console.ReadLine(), out int target))
                {
                    int foundIndex = -1;
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] == target)
                        {
                            foundIndex = i;
                            break;
                        }
                    }

                    if (foundIndex != -1)
                        Console.WriteLine($"{target} found at index {foundIndex}");
                    else
                        Console.WriteLine($"{target} not found in the list");
                }
                else
                {
                    Console.WriteLine("Invalid number");
                }
            }
            else if (choice == 'R')
            {
                Console.Write("Enter a number to remove: ");
                if (int.TryParse(Console.ReadLine(), out int toRemove))
                {
                    int removeIndex = -1;
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] == toRemove)
                        {
                            removeIndex = i;
                            break;
                        }
                    }

                    if (removeIndex != -1)
                    {
                        numbers.RemoveAt(removeIndex);
                        Console.WriteLine($"{toRemove} removed");
                    }
                    else
                    {
                        Console.WriteLine($"{toRemove} not found in the list");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid number");
                }
            }
            else if (choice == 'O')
            {
                if (numbers.Count == 0)
                {
                    Console.WriteLine("list is empty");
                }
                else
                {
                    
                    for (int i = 0; i < numbers.Count - 1; i++)
                    {
                        for (int j = 0; j < numbers.Count - 1 - i; j++)
                        {
                            if (numbers[j] > numbers[j + 1])
                            {
                                int temp = numbers[j];
                                numbers[j] = numbers[j + 1];
                                numbers[j + 1] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List sorted");
                }
            }
            else if (choice == 'C')
            {
                numbers.Clear();
                Console.WriteLine("List cleared");
            }
            else if (choice == 'Q')
            {
                Console.WriteLine("Goodbye");
            }
            else
            {
                Console.WriteLine("Unknown selection, please try again");
            }
        } while (choice != 'Q');
        Console.ReadLine();
    }

    static void ShowMenu()
    {
        
        Console.WriteLine("P - Print numbers");
        Console.WriteLine("A - Add a number");
        Console.WriteLine("M - Display mean of the numbers");
        Console.WriteLine("S - Display the smallest number");
        Console.WriteLine("L - Display the largest number");
        Console.WriteLine("F - Find a number");
        Console.WriteLine("R - Remove a number ---> (Bonus)");
        Console.WriteLine("O - Order (sort) the list ---> (Bonus)");
        Console.WriteLine("C - Clear the list");
        Console.WriteLine("Q - Quit");
        Console.WriteLine("-----------------------");
        Console.Write("Enter your choice: ");
    }
}