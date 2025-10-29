using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using UI;

namespace ObjectRecognition
{
    public class ObjectRec
    {
        private static string currentContextPath = "D:\\VSPrograms\\ObjectRecognition\\ImageDataLocal\\ContextInfo\\customContextFrame.bmp";

        private static bool findContext = false;

        public static double brightness = 0.0;
        public static double contrast = 0.0;

        public static double w = 0.0;
        public static double h = 0.0;

        public static int framesProcessed = 0;
        private static void clearPostImages()
        {
            string pathStart = "D:\\VSPrograms\\ObjectRecognition\\PostImages\\postBp";
            int i = 0;
            while(File.Exists(pathStart + i + ".bmp"))
            {
                File.Delete(pathStart + i + ".bmp");
                i++;
            }
        }
        private static Bitmap camOutputContext;
        private static Bitmap initializeBP(Bitmap bp)
        {
            DirectBitmap result = new DirectBitmap(bp, brightness, contrast);
            return result.toBitmap();
        }
        public static ImageBase processImage(Bitmap baseI, Bitmap context, out List<Point> borderPoints)
        {
            if (findContext)
            {
                camOutputContext = initializeBP(camOutputContext);
                camOutputContext.Save(currentContextPath);

                borderPoints = null;
                return null;
            }

            ImageBase baseImage = new ImageBase(baseI, context, brightness, contrast, true, 10);
            borderPoints = baseImage.getBorderPoints(Color.Red, false, out borderPoints);

            framesProcessed++;
            //Console.Clear();
            Console.WriteLine("FramesProcessed: " + framesProcessed);
            return baseImage;
        }
        public static List<PostImage> postImages = new List<PostImage>();
        public static Bitmap context;
        public static Bitmap[] frames = new Bitmap[3];
        public static Color borderColor = Color.Red;
        public static void Main()
        {
            Console.Clear();
            Console.WriteLine("Clearing Post Images... ");
            clearPostImages();
            Console.Clear();

            contrast = 5;
            brightness = 800;
            ImageBase.minimumSize = 180.0;

            Application.EnableVisualStyles();

            Bitmap temp;
            List<List<Point>> borderPointsCollection = new List<List<Point>>();
            if (findContext)
            {
                temp = (Bitmap)ScreenCapture.CaptureDesktop();//Get Image
                DirectBitmap t = new DirectBitmap(temp, brightness, contrast);
                temp = t.toBitmap();
                temp.Save(currentContextPath);
            }
            else
            {
                int bpNameCounter = 0;
                context = new Bitmap(currentContextPath);
                for (int i = 0; i < frames.Length; i++)
                {
                    Bitmap customFrame = (Bitmap)ScreenCapture.CaptureDesktop(); //Update Image
                    customFrame.Save("D:\\VSPrograms\\ObjectRecognition\\ImageDataLocal\\customFrame.bmp");
                    frames[i] = customFrame;
                    w = customFrame.Width; h = customFrame.Height;
                    List<Point> borderPoints;
                    processImage(new DirectBitmap(frames[i], brightness, contrast).toBitmap(), context, out borderPoints);
                    borderPointsCollection.Add(borderPoints);
                    //write out border points 
                    DirectBitmap dbp = new DirectBitmap(frames[i]);
                    Point point1;
                    Point point2;
                    double[,] borderPixInfo = new double[,]
                    {
                         {
                             Color.Red.R,
                             Color.Red.G,
                             Color.Red.B
                         },
                         {
                              0.0,
                              0.0,
                              0.0
                        }
                    };
                    for (int z = 0; (z + 3) < borderPoints.Count; z += 2)
                    {
                        point1 = borderPoints[z];
                        point2 = borderPoints[z + 1];
                        Bitmap postBp = new Bitmap(Math.Abs(point2.X - point1.X), Math.Abs(point2.Y - point1.Y));
                        Console.WriteLine(point1.X + " : " + point1.Y);
                        Console.WriteLine(point2.X + " : " + point2.Y);
                        for (int s = point1.X; s < point2.X; s++)
                        {
                            dbp.setPixelDirect(s, point1.Y, borderPixInfo);
                            dbp.setPixelDirect(s, point2.Y, borderPixInfo);
                        }
                        for (int d = point1.Y; d < point2.Y; d++)
                        {
                            dbp.setPixelDirect(point1.X, d, borderPixInfo);
                            dbp.setPixelDirect(point2.X, d, borderPixInfo);
                        }
                        for (int c = point1.X; c < point2.X; c++)
                        {
                            for (int d = point1.Y; d < point2.Y; d++)
                            {
                                postBp.SetPixel(c - point1.X, d - point1.Y,
                                    frames[i].GetPixel(c, d));
                            }
                        }
                        string savePath = "D:\\VSPrograms\\ObjectRecognition\\PostImages\\postBp" + bpNameCounter + ".bmp";
                        postBp.Save(savePath);
                        bpNameCounter++;
                    }

                    frames[i] = dbp.toBitmap();
                    frames[i].Save("D:\\VSPrograms\\ObjectRecognition\\ImageDataLocal\\ContextInfo\\picBoxLocation" + i + ".bmp");
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                UI.Form1 display = new UI.Form1();
                display.setPostBpNames("D:\\VSPrograms\\ObjectRecognition\\PostImages\\postBp", bpNameCounter);
                display.setHighlightedBitmapPath("D:\\VSPrograms\\ObjectRecognition\\SavedImages\\hImage.bmp");
                display.Show();
                Application.Run(display);
            }
        }
    }
    public class ScreenCapture
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        public static extern IntPtr GetDesktopWindow();

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowRect(IntPtr hWnd, ref Rect rect);

        public static Image CaptureDesktop()
        {
            return CaptureWindow(GetDesktopWindow());
        }

        public static Bitmap CaptureActiveWindow()
        {
            return CaptureWindow(GetForegroundWindow());
        }

        public static Bitmap CaptureWindow(IntPtr handle)
        {
            var rect = new Rect();
            GetWindowRect(handle, ref rect);
            var bounds = new Rectangle(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
            var result = new Bitmap(bounds.Width, bounds.Height);

            using (var graphics = Graphics.FromImage(result))
            {
                graphics.CopyFromScreen(new Point(bounds.Left, bounds.Top), Point.Empty, bounds.Size);
            }

            return result;
        }
    }
}