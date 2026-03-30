
using ConsoleImageView.MyLib;

if(args.Length > 0)
{
    if (File.Exists(args[0]))
    {
        await ShowImage(args[0]);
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
        list = await ShowMyFiles(10, 10, 30, 10);
    }
    else if (getSelection.Key == ConsoleKey.Q || getSelection.Key == ConsoleKey.X)
    {
        break;
    }
}

static async Task<List<string>> ShowMyFiles(int x, int y, int width, int height)
{
    var extensions = new[] { ".png", ".jpg", ".jpeg" };
    var files = Directory.EnumerateFiles(Directory.GetCurrentDirectory() + "/images/", "*.*")
                         .Where(f => extensions.Contains(Path.GetExtension(f).ToLower())).ToList();
    Console.WriteLine($"Found {files.Count} image(s) in the directory.");
    if(files.Count == 0)
    {
        Console.WriteLine("No files found");
    }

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
            int selected = (int)(getSelection.Key - 48) - 1; // -1 since array start at zero
            await ShowImage(files[selected]);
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

static async Task ShowImage(string v)
{
    var screenWidth = Console.WindowWidth;
    var screenHeight = Console.WindowHeight;
    await MyImage.StartBufferMode(screenWidth, screenHeight, v);

    //throw new NotImplementedException();
}