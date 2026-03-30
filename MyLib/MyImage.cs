using ConsoleImageView.MyLib;
using System.Drawing;

namespace ConsoleImageView.MyLib
{
    public static class MyImage
    {
        const string ramp = " .:-'\"^*+!i|=?X08&WM#@";

        static string[] grayFade12 =
        {
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;15m",  // Pure White
            "\u001b[38;5;255m", // Grey 93%
            "\u001b[38;5;252m", // Grey 82%
            "\u001b[38;5;250m", // Grey 74%
            "\u001b[38;5;248m", // Grey 66%
            "\u001b[38;5;246m", // Grey 58%
            "\u001b[38;5;244m", // Grey 50%
            "\u001b[38;5;242m", // Grey 42%
            "\u001b[38;5;240m", // Grey 35%
            "\u001b[38;5;238m", // Grey 27%
            "\u001b[38;5;235m", // Grey 15%
            "\u001b[38;5;232m"  // Near Black
        };

        public static async Task StartBufferMode(int screenWidth, int screenHeight, string fileName)
        {
            var myBuffer = new MyBuffer(screenWidth, screenHeight);
            myBuffer.Clear();
            Console.CursorVisible = false;
            if (!File.Exists(fileName)) return;

            ReadFromFile(fileName, screenWidth, screenHeight, myBuffer);
            myBuffer.Render();
        }

        public static void ReadFromFile(string fileName, int screenWidth, int screenHeight, MyBuffer myBuffer)
        {
            var orig = new Bitmap(fileName);

            var newSize = new System.Drawing.Size(screenWidth, screenHeight);
            var bmp = new Bitmap(orig, newSize);

            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color pixelColor = bmp.GetPixel(x, y);

                    /// https://youtu.be/55iwMYv8tGI?si=EPAr3KRPTH81nHqz
                    int brightness = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11);
                    int index = (brightness * (ramp.Length - 1)) / 255;

                    //char asciiChar = ramp[index];                    // Process the pixel (e.g., change color, check values)
                    //myBuffer.SetChar(x, y, asciiChar, "");

                    int colorIndex = (brightness * (grayFade12.Length - 1)) / 255;
                    string colorCode = grayFade12[grayFade12.Length - 1 - colorIndex];
                    myBuffer.SetChar(x, y, 'o', colorCode);
                }
            }
        }

    }

}

///// https://youtu.be/55iwMYv8tGI?si=EPAr3KRPTH81nHqz
//int brightness = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11);
//int index = (brightness * (ramp.Length - 1)) / 255;

//char asciiChar = ramp[index];                    // Process the pixel (e.g., change color, check values)
//myBuffer.SetChar(i, j, asciiChar, "");

//int colorIndex = (brightness * (grayFade12.Length - 1)) / 255;
//string colorCode = grayFade12[grayFade12.Length - 1 - colorIndex];
//myBuffer.SetChar(i, j, 'o', colorCode);