using ConsoleImageView.MyLib;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Drawing;
using System.IO.Pipelines;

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

        public static async Task StartBufferModeColor(int screenWidth, int screenHeight, string fileName)
        {
            var myBuffer = new MyBuffer(screenWidth, screenHeight);
            myBuffer.Clear();
            Console.CursorVisible = false;
            if (!File.Exists(fileName)) return;

            ReadFromFileColor(fileName, screenWidth, screenHeight, myBuffer);
            myBuffer.Render();
        }

        public static async Task StartBufferModeColorSixLabors(int screenWidth, int screenHeight, string fileName)
        {
            var myBuffer = new MyBuffer(screenWidth, screenHeight);
            myBuffer.Clear();
            Console.CursorVisible = false;
            if (!File.Exists(fileName)) return;

            ReadFromFileSixLabors(fileName, screenWidth, screenHeight, myBuffer);
            myBuffer.Render();
        }

        public static async Task StartBufferModeAsciiArt(int screenWidth, int screenHeight, string fileName)
        {
            var myBuffer = new MyBuffer(screenWidth, screenHeight);
            myBuffer.Clear();
            Console.CursorVisible = false;
            if (!File.Exists(fileName)) return;

            ReadFromFileAscii(fileName, screenWidth, screenHeight, myBuffer);
            myBuffer.Render();
        }

        public static async Task StartBufferModeGrayScale(int screenWidth, int screenHeight, string fileName)
        {
            var myBuffer = new MyBuffer(screenWidth, screenHeight);
            myBuffer.Clear();
            Console.CursorVisible = false;
            if (!File.Exists(fileName)) return;

            ReadFromFileGrayScale(fileName, screenWidth, screenHeight, myBuffer);
            myBuffer.Render();
        }

        public static void ReadFromFileGrayScale(string fileName, int screenWidth, int screenHeight, MyBuffer myBuffer)
        {
            var orig = new Bitmap(fileName);

            var newSize = new System.Drawing.Size(screenWidth, screenHeight);
            var bmp = new Bitmap(orig, newSize);

            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    System.Drawing.Color pixelColor = bmp.GetPixel(x, y);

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
        public static void ReadFromFileColor(string fileName, int screenWidth, int screenHeight, MyBuffer myBuffer)
        {
            var orig = new Bitmap(fileName);

            var newSize = new System.Drawing.Size(screenWidth, screenHeight);
            var bmp = new Bitmap(orig, newSize);

            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    System.Drawing.Color pixel = bmp.GetPixel(x, y);

                    //string colorCode = $"\u001b[38;2;{pixel.R};{pixel.G};{pixel.B}m";

                    int r = (pixel.R * 5) / 255;
                    int g = (pixel.G * 5) / 255;
                    int b = (pixel.B * 5) / 255;

                    int index = 16 + (36 * r) + (6 * g) + b;
                    string colorCode = $"\u001b[38;5;{index}m";

                    myBuffer.SetChar(x, y, 'o', colorCode);
                }
            }
        }

        public static void ReadFromFileSixLabors(string fileName, int screenWidth, int screenHeight, MyBuffer myBuffer)
        {
            if (!File.Exists(fileName)) return;
            using Image<Rgba32> image = SixLabors.ImageSharp.Image.Load<Rgba32>(fileName);
            image.Mutate(x => x.Resize(screenWidth, screenHeight));


            image.ProcessPixelRows(accessor =>
            {
                for (int y = 0; y < accessor.Height; y++)
                {
                    Span<Rgba32> pixelRow = accessor.GetRowSpan(y);

                    for (int x = 0; x < pixelRow.Length; x++)
                    {
                        Rgba32 pixelColor = pixelRow[x];
                        //int brightness = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11);
                        //int index = (brightness * (ramp.Length - 1)) / 255;
                        //char asciiChar = ramp[index];
                        //int colorIndex = (brightness * (grayFade12.Length - 1)) / 255;
                        //string colorCode = grayFade12[grayFade12.Length - 1 - colorIndex];
                        string colorCode = $"\u001b[38;2;{pixelColor.R};{pixelColor.G};{pixelColor.B}m";
                        
                        myBuffer.SetChar(x, y, 'O', colorCode);
                    }
                }
            });
        }

        public static void ReadFromFileAscii(string fileName, int screenWidth, int screenHeight, MyBuffer myBuffer)
        {
            var orig = new Bitmap(fileName);

            var newSize = new System.Drawing.Size(screenWidth, screenHeight);
            var bmp = new Bitmap(orig, newSize);

            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    System.Drawing.Color pixelColor = bmp.GetPixel(x, y);

                    /// https://youtu.be/55iwMYv8tGI?si=EPAr3KRPTH81nHqz
                    int brightness = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11);
                    int index = (brightness * (ramp.Length - 1)) / 255;

                    char asciiChar = ramp[index];                    
                    myBuffer.SetChar(x, y, asciiChar, "");

                    //int colorIndex = (brightness * (grayFade12.Length - 1)) / 255;
                    //string colorCode = grayFade12[grayFade12.Length - 1 - colorIndex];
                    //myBuffer.SetChar(x, y, 'o', colorCode);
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