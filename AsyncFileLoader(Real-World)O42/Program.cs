using System;
using System.IO;
using System.Reflection.PortableExecutable;

class Program
{
    public static async Task Main()
    {
        Console.WriteLine("Hi Mr. Jensen");
        Console.WriteLine("Loading character file info...");
        

        string fileName = "character.txt";
        string content = "Name: Arin Class: Mage Level: 14";
        File.WriteAllText(fileName, content);
        
        string CharacterInfoString = await LoadCharacter();
        Console.WriteLine(CharacterInfoString);
    }

    static async Task<string> LoadCharacter()
    {
        //string CharacterInfoString;
        await Task.Delay(4500);
        string CharacterInfoString;
        CharacterInfoString = await File.ReadAllTextAsync("character.txt");
        //I learned that you can still tack on a "stringname = " in front
        //of 'await Filesomething"  await doesnt have to be in the front 
        return CharacterInfoString;

    }

/* public static Task<string> FileCreatorMethod()
    {
           string fileName = "character.txt";
        string content = "Name: Arin Class: Mage Level: 14";
    } */

}