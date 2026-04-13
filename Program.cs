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

        string apiKey = "Feel free to add you key here"; //I will paste this somewhere later.

        //declaring the client
        var client = new Client(apiKey: apiKey);



        // Define a response schema

        /*
         * 
         * okay in the Schema you will encounter an error, as I did becuase the Type reference
         * in the documentation is clashing with the GoogleAI namespace Types, so just specify as I did below.
         * i.e Google.GenAI.Types.Type.String not just Type =Types...This will give you stress.
         * 
         * 
         * 
         * 
         * 
         * Below I am basically define the fields and system prompt (Parts} and the order, the code
         * is actually very simple, just read it slowly.
         * The config parameter at bottom is only change from conventional prompt script.the config takes the Schema info.
         */




        Schema countryInfo = new()
        {
            Properties = new Dictionary<string, Schema> {
          {
            "name", new Schema { Type = Google.GenAI.Types.Type.String, Title = "Name" }
          },
          {
            "population", new Schema { Type = Google.GenAI.Types.Type.String, Title = "Population" }
          },
          {
            "capital", new Schema { Type = Google.GenAI.Types.Type.String, Title = "Capital" }
          },
          {
            "language", new Schema { Type = Google.GenAI.Types.Type.String, Title = "Language" }
          }
    },
            PropertyOrdering = ["name", "population", "capital", "language"],
            Required = ["name", "population", "capital", "language"],
            Title = "CountryInfo",
            Type = Google.GenAI.Types.Type.Object
        };



        // Define a generation config

        //The config bject containing all the fields, headers, 
        GenerateContentConfig config = new()
        {
            ResponseSchema = countryInfo,
            ResponseMimeType = "application/json",
            SystemInstruction = new Content
            {
                Parts = [
                      new Part {Text = "Only answer questions on countries. For everything else, say I don't know."}
                ]
            },
            MaxOutputTokens = 1024,
            Temperature = 0.1,
            TopP = 0.8,
            TopK = 40,
        };

        



        try
        {
            var response = await client.Models.GenerateContentAsync(

                //older versions don't work at the moment. 
                //contents is the prompt 
                //config is referencing the config class...
            model: "gemini-3-flash-preview", contents: "Tell me about South Africa", config:config);

            Console.WriteLine(response.Candidates[0].Content.Parts[0].Text);


        }


        catch (Google.GenAI.ClientError ex)
        {
            Console.WriteLine($"The model is experiencing demand spikes. {ex}");
        }

    }
}