using Google.GenAI;
using Google.GenAI.Types;
using System.Security.Cryptography.X509Certificates;
internal class Program
{

    //I am adding this and making this an async and adding the Task keyword.
    // The variables is
    private static async Task Main(string[] args)
    {
        //variable declaration

        string apiKey = "PASTE YOUR API KEY REFERENCE HERE I SUGGEST KEEPING IT A SECRET WHEN DEPLOYING"; //I will paste this somewhere later.

        //declaring the client
        var client = new Client(apiKey: apiKey);
        try
        {
            var response = await client.Models.GenerateContentAsync(

                //older versions don't work at the moment. 
            model: "gemini-3-flash-preview", contents: "why is Blessing Mbalaka awesome?");

            Console.WriteLine(response.Candidates[0].Content.Parts[0].Text);


        }


        catch (Google.GenAI.ClientError ex)
        {
            Console.WriteLine($"The model is experiencing demand spikes. {ex}");
        }

    }
}