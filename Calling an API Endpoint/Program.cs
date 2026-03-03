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
        Console.Write("Please insert a name ");
        string name = Console.ReadLine().ToLower();

        
        Console.Write("Please insert 2nd name ");
        string name2 = Console.ReadLine().ToLower();


        Console.Write("Please insert 3rd name ");
        string name3 = Console.ReadLine().ToLower();


        string apiURL;
            apiURL = $"https://api.agify.io?name[]={name}&name[]={name2}&name[]={name3}";

        try
        {
            using (HttpClient client = new HttpClient())
            {
                //

                HttpResponseMessage response = await client.GetAsync(apiURL);

                response.EnsureSuccessStatusCode();

                string content = await response.Content.ReadAsStringAsync();
                List<Person> Listperson = JsonSerializer.Deserialize<List<Person>>(content)!;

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
    }
}