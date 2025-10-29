using Emgu.CV.Features2D;
using Emgu.CV.ML;
using Emgu.CV.Rapid;
using System.Drawing;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;
using System.Xml.XPath;
using MathNet.Numerics;
using MathNet.Numerics.Distributions;

namespace ObjectRecognition
{
    public class DirectBitmap
    {
        private int w; private int h;
        private double[,,,] contents;
        private double brightness; 
        private double contrast;
        public DirectBitmap(Bitmap bp, double brightness, double contrast)
        {
            this.brightness = brightness;
            this.contrast = contrast;

            if(bp == null)
            {
                bp = new Bitmap("D:\\VSPrograms\\ObjectRecognition\\ImageDataLocal\\customFrame.bmp");
            }

            contrast = Math.Abs(contrast);
            w = bp.Width; h = bp.Height;
            contents = new double[w,h,2, 3];
            int i; int j;
            int indexOfHighest;
            double luminance;
            double sum;
            double[] rgb;
            double[] ratio;
            
            Color c;
            for(i = 0; i < w; i++)
            {
                for(j = 0; j < h; j++)
                {
                    //Get RGB From Btimap At (i,j)
                    c = bp.GetPixel(i, j);
                    rgb = new double[] 
                    {   
                        (double)c.R,
                        (double)c.G,
                        (double)c.B
                    };
                    //Apply Contrast
                    indexOfHighest = getIndexOfHighest(rgb);
                    rgb[indexOfHighest] += contrast;
                    if (rgb[indexOfHighest] > 255)
                    {
                        rgb[indexOfHighest] = 255.0;
                    }
                    sum = rgb[0] + rgb[1] + rgb[2];
                    ratio = new double[]
                    {
                        (sum/rgb[0]),
                        (sum/rgb[1]),
                        (sum/rgb[2])
                    };
                    //Luminance 
                    luminance = sum / brightness;
                    
                    rgb[0] *= luminance;
                    rgb[1] *= luminance;
                    rgb[2] *= luminance;

                    //RGB 
                    contents[i, j, 0, 0] = rgb[0];
                    contents[i, j, 0, 1] = rgb[1];
                    contents[i, j ,0, 2] = rgb[2];
                    //Ratio R:G:B
                    contents[i, j, 1, 0] = ratio[0];
                    contents[i, j, 1, 1] = ratio[1];
                    contents[i, j, 1, 2] = ratio[2]; 
                }
            }
        }
        public DirectBitmap(Bitmap bp)
        {
            w = bp.Width; h = bp.Height;
            contents = new double[w, h, 2, 3];
            int i; int j;
            double[] rgb;
            double[] ratio;
            Color c;
            for(i = 0; i < w; i++)
            {
                for(j = 0; j < h; j++)
                {
                    c = bp.GetPixel(i, j);
                    rgb = new double[]
                    {
                        (double)c.R,
                        (double)c.G,
                        (double)c.B
                    };
                    double sum = rgb[0] + rgb[1] + rgb[2];
                    ratio = new double[]
                    {
                        (sum/rgb[0]),
                        (sum/rgb[1]),
                        (sum/rgb[2])
                    };

                    //RGB
                    contents[i, j, 0, 0] = rgb[0];
                    contents[i, j, 0, 1] = rgb[1];
                    contents[i, j, 0, 2] = rgb[2];
                    //Ratio R:G:B
                    contents[i, j, 1, 0] = ratio[0];
                    contents[i, j, 1, 1] = ratio[1];
                    contents[i, j, 1, 2] = ratio[2];
                }
            }
        }
        public DirectBitmap(double[,,,] contents)
        {
            this.contents = contents;
            this.w = contents.GetLength(0);
            this.h = contents.GetLength(1);
        }
        public double[,,,] getContents()
        {
            return contents;
        }
        public Color getPixel(int x, int y)
        {
            int[] checkedRGB = new int[3];
            checkedRGB[0] = (int)Math.Floor(contents[x, y, 0, 0]);
            if (checkedRGB[0] > 255)
            {
                checkedRGB[0] = 255;
            }
            if (checkedRGB[0] < 1)
            {
                checkedRGB[0] = 1;
            }
            checkedRGB[1] = (int)Math.Floor(contents[x, y, 0, 1]);
            if (checkedRGB[1] > 255)
            {
                checkedRGB[1] = 255;
            }
            if (checkedRGB[1] < 1)
            {
                checkedRGB[1] = 1;
            }
            checkedRGB[2] = (int)Math.Floor(contents[x, y, 0, 2]);
            if (checkedRGB[2] > 255)
            {
                checkedRGB[2] = 255;
            }
            if (checkedRGB[2] < 1)
            {
                checkedRGB[2] = 1;
            }
            return Color.FromArgb(
                255,
                checkedRGB[0],
                checkedRGB[1],
                checkedRGB[2]
                );
        }
        public double[,] getPixelDirect(int x, int y)
        {
            return new double[,]
            {
                //RGB
                {
                    contents[x, y, 0, 0], contents[x, y, 0, 1], contents[x, y, 0, 2]
                },
                //Ratio R:G:B
                {
                    contents[x, y, 1, 0], contents[x, y, 1, 1], contents[x, y, 1, 2]
                }
            };
        }
        public void setPixel(int x, int y, Color c)
        {
            //Calculate DirectBitmap Pixel Data From Color
            //NOTE: will re-apply brightness and contrast,
            //so if a pixel is being prcessed more than once,
            //the brightness and contrast will be incorrect,
            //use setPixelDirect for unchanged values
            double[] rgb = new double[] 
            { 
                (double)c.R,
                (double)c.G,
                (double)c.B
            };
            double sum = rgb[0] + rgb[1] + rgb[2];
            double[] ratio = new double[]
            {
                (sum / rgb[0]),
                (sum / rgb[1]),
                (sum / rgb[2])
            };
            double luminance = sum/brightness;
    
            rgb[0] *= luminance;
            rgb[1] *= luminance;
            rgb[2] *= luminance;

            //Set Pixel Data To Contents
            contents[x, y, 0, 0] = rgb[0];
            contents[x, y, 0, 1] = rgb[1];
            contents[x, y, 0, 2] = rgb[2];

            contents[x, y, 1, 0] = ratio[0];
            contents[x, y, 1, 1] = ratio[1];
            contents[x, y, 1, 2] = ratio[2];
        }
        public void setPixelDirect(int x, int y, double[,] pixelInfo)
        {
            //Set RGB
            contents[x, y, 0, 0] = pixelInfo[0, 0];
            contents[x, y, 0, 1] = pixelInfo[0, 1];
            contents[x, y, 0, 2] = pixelInfo[0, 2];

            //Set Ratio R:G:B
            contents[x, y, 1, 0] = pixelInfo[1, 0];
            contents[x, y, 1, 1] = pixelInfo[1, 1];
            contents[x, y, 1, 2] = pixelInfo[1, 2];
        }
        public Bitmap toBitmap()
        {
            Bitmap result;
            try
            {
                result = new Bitmap(w, h);
            }
            catch
            {
                Console.WriteLine("No Segments Found");
                return null;
            }
            Color c;
            int[] checkedRGB = new int[3];
            for(int i = 0; i < w; i++)
            {
                for(int j = 0; j < h; j++)
                {
                    checkedRGB[0] = (int)Math.Floor(contents[i, j, 0, 0]);
                    if (checkedRGB[0] > 255)
                    {
                        checkedRGB[0] = 255;
                    }
                    if (checkedRGB[0] < 1)
                    {
                        checkedRGB[0] = 1;
                    }
                    checkedRGB[1] = (int)Math.Floor(contents[i, j, 0, 1]);
                    if (checkedRGB[1] > 255)
                    {
                        checkedRGB[1] = 255;
                    }
                    if (checkedRGB[1] < 1)
                    {
                        checkedRGB[1] = 1;
                    }
                    checkedRGB[2] = (int)Math.Floor(contents[i, j, 0, 2]);
                    if (checkedRGB[2] > 255)
                    { 
                        checkedRGB[2] = 255;
                    }
                    if (checkedRGB[2] < 1)
                    {
                        checkedRGB[2] = 1;
                    }
                    c = Color.FromArgb(
                        255,
                        checkedRGB[0],
                        checkedRGB[1],
                        checkedRGB[2]
                        );
                        result.SetPixel(i, j, c);
                }
            }
            return result;
        }
        public void setWidth(int width)
        {
            w = width;
        }
        public void setHeight(int height)
        {
            h = height;
        }
        public int getWidth()
        {
            return w;
        }
        public int getHeight() 
        {
            return h;
        }
        private int getIndexOfHighest(double[] arr)
        {
            int result = 0;
            double highest = arr[result];
            int i; 
            for(i = 1; i < arr.Length; i++)
            {
                if (arr[i] > highest)
                {
                    result = i;
                    highest = arr[i];
                }
            }
            return result;
        }
        public string[,] generateIDS(int roundto, bool truncate)
        {
            string[,] result = new string[w, h];
            int i; int j;
            string iD;
            for(i = 0; i < w; i++)
            {
                for(j = 0; j < h; j++)
                {
                    if (truncate)
                    {
                        iD = Math.Truncate(Math.Round(contents[i, j, 1, 0] * roundto)) + ":" +
                             Math.Truncate(Math.Round(contents[i, j, 1, 1] * roundto)) + ":" +
                             Math.Truncate(Math.Round(contents[i, j, 1, 2] * roundto));
                    }
                    else
                    {
                        iD = contents[i, j, 1, 0] + ":" + contents[i, j, 1, 1] + ":" + contents[i, j, 1, 2];
                    }
                    result[i,j] = iD;
                }
            }
            return result;
        }
    }
    public class ImageBase
    {
        public static double minimumSize = 100.0;
        public double brightness;
        public double contrast;

        private DirectBitmap mainDbp; //Bitmap being altered durring Image Processing
        private DirectBitmap imageDbp; //Base Bitmap of Image
        private DirectBitmap contextDbp; //context of image bmp 
        private double[,,,] contents;

        private int w;
        private int h;
        public void setMainDbp(DirectBitmap dBp)
        {
            mainDbp = dBp;
            w = mainDbp.getWidth();
            h = mainDbp.getHeight();
        }
        public double[,,,] getMainContents()
        {
            return mainDbp.getContents();
        }
        public DirectBitmap getMainDbp()
        {
            return mainDbp;
        }
        private int roundToEx;
        private bool truncateEX;
        private DirectBitmap hDirectBp;
        public DirectBitmap getHighlightedImage()
        {
            if(hDirectBp == null)
            {
                highlightImage(roundToEx, truncateEX, out hDirectBp);
            }
            return hDirectBp;
        }
        public ImageBase(string imagePath, string contextPath, double brightness, double contrast, bool truncate, int roundTo)
        {
            this.brightness = brightness;
            this.contrast = contrast;
            roundToEx = roundTo;
            truncateEX = truncate;

            imageDbp = new DirectBitmap(new Bitmap(imagePath), brightness, contrast);
            Console.WriteLine(imagePath);
            contextDbp = new DirectBitmap(new Bitmap(contextPath), brightness, contrast);
            Console.WriteLine(contextPath);

            w = imageDbp.getWidth();
            h = imageDbp.getHeight();
            //highlight imageBmp 
            highlightImage(roundTo, truncate, out hDirectBp);
            hDirectBp.toBitmap().Save("D:\\VSPrograms\\ObjectRecognition\\SavedImages\\hImage.bmp");
        }
        public ImageBase(Bitmap imageBmp, Bitmap contextBmp, double brightness, double contrast, bool truncate, int roundTo)
        {
            this.brightness = brightness;
            this.contrast = contrast;
            roundToEx = roundTo;
            truncateEX = truncate;
           
            imageDbp = new DirectBitmap(imageBmp, brightness, contrast);
            contextDbp = new DirectBitmap(contextBmp, brightness, contrast); 

            w = imageBmp.Width;
            h = imageBmp.Height;

            //highlight imageBmp 
            calcStatVals(contextDbp);
            calcStatVals(imageDbp);
            highlightImage(roundTo, truncate, out hDirectBp);
            calcStatVals(hDirectBp);
            hDirectBp.toBitmap().Save("D:\\VSPrograms\\ObjectRecognition\\SavedImages\\hImage.bmp");
        }
        private void calcStatVals(DirectBitmap directBitmap)
        {
            Color c;
            double rm = 0.0;
            double gm = 0.0;
            double bm = 0.0;
            for (int i = 0; i < w; i++)
            {
                for (int k = 0; k < h; k++)
                {
                    c = directBitmap.getPixel(i, k);
                    rm += c.R;
                    gm += c.G;
                    bm += c.B;
                }
            }
            rm /= (w * h);
            gm /= (w * h);
            bm /= (w * h);
            double rs = 0.0;
            double gs = 0.0;
            double bs = 0.0;
            for (int i = 0; i < w; i++)
            {
                for (int k = 0; k < h; k++)
                { 
                    c = directBitmap.getPixel(i, k);
                    rs += Math.Pow(c.R - rm, 2.0);
                    gs += Math.Pow(c.G - gm, 2.0);
                    bs += Math.Pow(c.B - bm, 2.0);
                }
            }
            rs = Math.Sqrt(rs / ((w * h) - 1.0));
            gs = Math.Sqrt(gs / ((w *  h) - 1.0));
            bs = Math.Sqrt(bs / ((w * h) - 1.0));
            //INVNORM WORKING :)) (I think)
            double invNormR = MathNet.Numerics.Distributions.InverseGaussian.InvCDF(rm, rs, 0.30);
            double invNormG = MathNet.Numerics.Distributions.InverseGaussian.InvCDF(gm, gs, 0.30);
            double invNormB = MathNet.Numerics.Distributions.InverseGaussian.InvCDF(bm, bs, 0.30);
            Console.WriteLine("InverseNorm(r): " + invNormR);
            Console.WriteLine("InverseNorm(g): " + invNormG);
            Console.WriteLine("InverseNorm(b): " + invNormB);
            Console.WriteLine("STANDARD - DEVIATION: " + rs + " : " +  gs + " : " + bs);
            Console.WriteLine("MEAN: " + rm + " : " + gs + " : " + bs);
        }
        private void highlightImage(int roundTo, bool truncate, out DirectBitmap highlightedImage)
        {
            mainDbp = new DirectBitmap(new Bitmap(w, h), brightness, contrast);
            string[,] imageIds = imageDbp.generateIDS(roundTo, truncate);
            string[,] contextIds = contextDbp.generateIDS(roundTo, truncate);
            double[,] pixelImage;
            double[,] pixelContext;

            int x;
            int y;
            for (x = 0; x < w; x++)
            {
                for (y = 0; y < h; y++)
                {
                    //Convert Ratio To ID 
                    pixelImage = imageDbp.getPixelDirect(x, y);
                    //Compare IDs 
                    if (imageIds[x, y].Equals(contextIds[x, y]))
                    {
                        mainDbp.setPixel(x, y, Color.Coral);
                    }
                    else
                    {
                        mainDbp.setPixelDirect(x, y, pixelImage);
                        //Console.WriteLine(imageIds[x,y] + " : " + contextIds[x,y]);
                    }
                }
            }
            highlightedImage = mainDbp;
            contents = mainDbp.getContents();
        }
        private Color coralPostHighlight;
        private double[,] coralDirectPostHighlight;
        private void initializeCoralPostHighlight()
        {
            Bitmap b = new Bitmap(1, 1);
            b.SetPixel(0, 0, Color.Coral);
            DirectBitmap t = new DirectBitmap(b, brightness, contrast);
            coralDirectPostHighlight = t.getPixelDirect(0, 0);
            coralPostHighlight = t.getPixel(0, 0);
        }
        private bool isCoral(int x, int y, double[,,,] contents)
        {
            if(contents[x, y, 0, 0] != coralDirectPostHighlight[0, 0] &&
               contents[x, y, 0, 1] != coralDirectPostHighlight[0, 1] &&
               contents[x, y, 0, 2] != coralDirectPostHighlight[0, 2])
            {
                return false;
            }
            return true;
        }
        private Point[] concatPoints = new Point[2];
        public List<Point> getBorderPoints(Color borderColor, bool outToFrames, out List<Point> borderPoints)
        {
            //image must be processed before bordering 
            initializeCoralPostHighlight();

            borderPoints = new List<Point>();
            double[,,,] contents = mainDbp.getContents();
            double[,] c;
            Point tempPointTL;
            Point tempPointBR = new Point();
            int i;
            int j;
            int iL;
            int jL;
            bool concat(Point p1, Point p2, out Point[] bPoints)
            {
                if (concatPoints[0] == Point.Empty)
                {
                    concatPoints[0] = p1;
                }
                if (concatPoints[1].X == (p2.X - 1))
                {
                    concatPoints[1] = p2;
                    bPoints = null;
                    return true;
                }
                else
                {
                    bPoints = new Point[]
                    {
                            concatPoints[0],
                            concatPoints[1]
                    };
                    concatPoints = new Point[]
                    {
                            Point.Empty,
                            Point.Empty
                    };
                    return false;
                }
            }
            bool notExcluded(int a, int b, int aL, int bL)
            {
                if(((a-1) == aL && 
                   (b-1) == bL) ||
                   a == aL || 
                   b == bL)
                {
                    return false;
                }
                return true;
            }
            Point tLConst = new Point(0,0);
            Point bRLast = new Point(1,1);
            double y = 0.0;
            double yLast;
            double deltaY = -1.0;
            double deltaYL;
            double concatCounter = 1.0;
            int counter = 0;
            iL = -1;
            jL = -1;
            for (i = 0; i < w; i++)
            {
                for (j = 0; j < h; j++)
                {
                    if (notExcluded(i, j, iL, jL))
                    {
                        if (!isCoral(i, j, contents))
                        {
                            iL = i; jL = j;
                            //start diagonal until coral pix is found
                            int dI = i;
                            int dJ = j;

                            tempPointTL = new Point(i, j);
                            while (!isCoral(dI, dJ, contents) &&
                                   (dI + 1.0) < w &&
                                   (dJ + 1.0) < h)
                            {
                                dI++;
                                dJ++;
                            }
                            bRLast = tempPointBR;
                            tempPointBR = new Point(dI, dJ);

                            yLast = y;
                            y = tempPointBR.Y - tempPointTL.Y;
                            
                            //Console.WriteLine(y + "-Last " + yLast);


                            Console.WriteLine("BR: " + tempPointBR.X + " : " + tempPointBR.Y);
                            Console.WriteLine("TL: " + tLConst.X + " : " + tLConst.Y);

                            deltaYL = deltaY;
                            deltaY = y - yLast;
                           
                            if (tLConst.X == 0 && tLConst.Y == 0)
                            {
                                tLConst = tempPointTL;
                            }
                            if (Math.Abs(deltaY) != Math.Abs(deltaYL) && (concatCounter % 2.0) != 0.0)
                            {
                                counter++;
                                if(counter > 0)
                                {
                                    tLConst = tempPointTL;
                                    concatCounter++;
                                    counter = 0;
                                }
                            }
                            if(Math.Abs(deltaY) != Math.Abs(deltaYL) && (concatCounter % 2.0) == 0.0)
                            {
                                if (((tempPointBR.X - tLConst.X) * (tempPointBR.Y - tLConst.Y)) > 40.0 || concatCounter == 2.0)
                                {
                                    borderPoints.Add(tLConst);
                                    borderPoints.Add(tempPointBR);
                                }
                                Console.WriteLine("DeltaY " + Math.Abs(deltaY));
                                concatCounter++;
                            }
                            //Console.WriteLine("DeltaY " +  Math.Abs(deltaY));
                        }
                    }
                }
            }
            return borderPoints;
        }
        public double[] getCoralPercentTableCol()
        {
            double[] result = new double[w];
            int i;
            int j;
            double coralDensity;
            Bitmap bp = new Bitmap(1, 1);
            bp.SetPixel(0, 0, Color.Coral);
            DirectBitmap coraldbp = new DirectBitmap(bp, brightness, contrast);
            Color coral = coraldbp.getPixel(0, 0);
            coralPostHighlight = coral;
            bp.Dispose();
            for (i = 0; i < w; i++)
            {
                coralDensity = 0.0;
                for (j = 0; j < h; j++)
                {
                    if (mainDbp.getPixel(i, j).Equals(coral))
                    {
                        coralDensity += 1.0;
                    }
                }
                result[i] = coralDensity/h;
            }
            return result;
        }
        public double[] getCoralPercentTableRow()
        {
            double[] result = new double[h];
            int i;
            int j;
            double coralDensity;
            Bitmap bp = new Bitmap(1, 1);
            bp.SetPixel(0, 0, Color.Coral);
            DirectBitmap coraldbp = new DirectBitmap(bp, brightness, contrast);
            Color coral = coraldbp.getPixel(0, 0);
            bp.Dispose();
            for (i = 0; i < h; i++)
            {
                coralDensity = 0.0;
                for (j = 0; j < w; j++)
                {
                    if (mainDbp.getPixel(j, i).Equals(coral))
                    {
                        coralDensity += 1.0;
                    }
                }
                result[i] = coralDensity / w;
            }
            return result;

        }
        public bool isSim(double[,] a, double[,] b)
        {
            //compares 2 pixels and returns the result of the comparision between their ratios
            if (a[1,0] == b[1,0] &&
                a[1,1] == b[1,1] &&
                a[1,2] == b[1, 2])
            {
                return true;
            }
            return false;
        }
        public int getWidth()
        {
            return w;
        }
        public int getHeight()
        {
            return h;
        }
        public void setBaseImage(Bitmap imageBase)
        {
            imageDbp = new DirectBitmap(imageBase, brightness, contrast);
        }
        public void setContextImage(Bitmap contextImage)
        {
            contextDbp = new DirectBitmap(contextImage, brightness, contrast);
        }
        public void saveImage(string path)
        {
            Bitmap mainBp = mainDbp.toBitmap();
            mainBp.Save(path);
        }
    }
    public class PostImage
    {
        public string path;
        public Bitmap bp;
        public Point topLeft;
        public Point bottomRight;
        public int width;
        public int height;
        public int size;
        public PostImage(string path, Bitmap bp, Point topLeft, Point bottomRight)
        {
            this.path = path;
            this.bp = bp;
            this.topLeft = topLeft;
            this.bottomRight = bottomRight;
            width = bottomRight.X - topLeft.X; 
            height = bottomRight.Y - topLeft.Y;
            size = width * height;
        }
    }
}