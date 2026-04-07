
using ConsoleImageView.MyLib;

int screenWidth = Console.WindowWidth;
int screenHeight = Console.WindowHeight;

if(args.Length > 0)
{
    if (File.Exists(args[0]))
    {
        await MyImage.StartBufferModeColorSixLabors(screenWidth, screenHeight, args[0]);
        //await ShowImage(args[0]);
        return;
    }
}

string[] menuItems = new string[]
{
        "Main Menu",
        "1. Show file names",
        "Q. Exit"
};

Console.CursorVisible = false;

var list = new List<string>();
while (true)
{
    MyUIHelper.BuildMenu(5, 5, 40, 6, menuItems);
    var getSelection = Console.ReadKey(); // Wait for user input before closing the console
    if (getSelection.Key == ConsoleKey.D1)
    {
        list = await ShowMyFiles(10, 10, 30, 10, screenWidth, screenHeight);
    }
    else if (getSelection.Key == ConsoleKey.Q || getSelection.Key == ConsoleKey.X)
    {
        break;
    }
}

static async Task<List<string>> ShowMyFiles(int x, int y, int width, int height, int screenWidth, int screenHeight)
{
    var extensions = new[] { ".png", ".jpg", ".jpeg" };
    var files = Directory.EnumerateFiles(Directory.GetCurrentDirectory() + "/images/", "*.*")
                         .Where(f => extensions.Contains(Path.GetExtension(f).ToLower())).ToList();
    Console.WriteLine($"Found {files.Count} image(s) in the directory.");
    if(files.Count == 0)
    {
        Console.WriteLine("No files found");
    }

    string[] subItems = new string[]
    {
        "Draw Type",
        "1. Gray Scale",
        "2. Ascii",
        "3. Color",
        "4. Six Labor Lib",
        "0. Exit"
    };


    var list = new List<string>();
    list.Add("Select one from below to show");
    int i = 0;
    foreach (var item in files)
    {
        list.Add($"{++i} {item}");
    }
    list.Add("Q/X. Exit");
    var listArry = list.ToArray();
    while (true)
    {
        MyUIHelper.BuildMenu(x, y, width, height, listArry);

        var getSelection = Console.ReadKey(); // Wait for user input before closing the console
        MyUIHelper.ClearBox(x, y, width, height);
        MyUIHelper.DrawBox(x, y, width, height);
        if (getSelection.Key >= ConsoleKey.D0 && getSelection.Key <= ConsoleKey.D9)
        {
            screenWidth = Console.WindowWidth;
            screenHeight = Console.WindowHeight;

            var choice = await QuickMenuSelector(x + 4, y + 4, width, height, subItems);
            int selected = (int)(getSelection.Key - 48) - 1; // -1 since array start at zero
            switch(choice)
            {
                case 1:
                    await MyImage.StartBufferModeGrayScale(screenWidth, screenHeight, files[selected]);
                    break;
                case 2:
                    await MyImage.StartBufferModeAsciiArt(screenWidth, screenHeight, files[selected]);
                    break;
                case 3:
                    await MyImage.StartBufferModeColor(screenWidth, screenHeight, files[selected]);
                    break;
                case 4:
                    await MyImage.StartBufferModeColorSixLabors(screenWidth, screenHeight, files[selected]);
                    break;
            }
        }
        if (getSelection.Key == ConsoleKey.Q || getSelection.Key == ConsoleKey.X)
        {
            break;
        }
        MyUIHelper.WriteAt("            Press any key to continue! ", 0, 0);
        Console.ReadKey(); // Wait for user input before closing the console
    }
    MyUIHelper.ClearBox(x, y, width, height); 
    return files;
}

static async Task<int> QuickMenuSelector(int x, int y, int width, int height, string[] menu)
{  
    while (true)
    {
        MyUIHelper.BuildMenu(x, y, width, height, menu);
        MyUIHelper.WriteAt("Select Option! ", 0, 0);
        var getSelection = Console.ReadKey(); // Wait for user input before closing the console
        MyUIHelper.ClearBox(x, y, width, height);
        MyUIHelper.DrawBox(x, y, width, height);
        if (getSelection.Key >= ConsoleKey.D0 && getSelection.Key <= ConsoleKey.D9)
        {
            return getSelection.KeyChar - '0';
        }
        Console.ReadKey(); // Wait for user input before closing the console
    }
}