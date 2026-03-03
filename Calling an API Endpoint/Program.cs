using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using human;

class Calling_an_API_EndPoint
{
    static async Task Main(string[] argos)
    {
        Person person1 = new Person();
        Person person2 = new Person();
        Person person3 = new Person();
        Console.Write("Please insert a name ");
        string name = Console.ReadLine().ToLower();


        Console.Write("Please insert 2nd name ");
        string name2 = Console.ReadLine().ToLower();


        Console.Write("Please insert 3rd name ");
        string name3 = Console.ReadLine().ToLower();


        Console.WriteLine("");

        string apiURL;
        apiURL = $"https://api.agify.io?name[]={name}&name[]={name2}&name[]={name3}";

        try
        {
            using (HttpClient client = new HttpClient())
            {
                //returns the output of the names that are inputed

                HttpResponseMessage response = await client.GetAsync(apiURL);

                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                List<Person> Listperson = JsonSerializer.Deserialize<List<Person>>(content)!;

                person1 = Listperson[0];
                person2 = Listperson[1];
                person3 = Listperson[2];
                for (int i = 0; i < Listperson.Count; i++)
                {
                    Console.WriteLine($"{Listperson[i]}");
                }
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"error:{ex}");
        }


        int OldestAge = Math.Max(person1.age ?? 0, Math.Max(person2.age ?? 0, person3.age ?? 0));


        Console.WriteLine("");


        if (OldestAge == person1.age)
        {
            Console.WriteLine($"the oldest is {person1}");
        }
        else if (OldestAge == person2.age)
        {
            Console.WriteLine($"the oldest is {person2}");
        }
        else if (OldestAge == person3.age)
        {
            Console.WriteLine($"the oldest is {person3}");
        }
    }
}