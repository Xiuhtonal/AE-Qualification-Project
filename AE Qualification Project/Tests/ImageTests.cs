using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using Allure.NUnit;
using OpenCvSharp;

namespace AE_Qualification_Project.Tests
{
    [Parallelizable]
    [AllureNUnit]
    public class ImageTests
    {
        [TestCase("Screenshot 1.png", "Screenshot 1 - Copy.png")]
        [TestCase("Screenshot 1.png", "Screenshot 2.png")]
        [TestCase("Screenshot 1.png", "Screenshot 3.png")]
        [TestCase("Card 1.jpg", "Card 2.jpg")]
        [AllureName("Test Image Comparison")]
        public void TestImageComparison(string expectedImagePath, string actualImagePath)
        {
            var imageDiferrence = CompareImages(expectedImagePath, actualImagePath);

            AllureApi.Step("Assert Image Values Match", () =>
            {
                Assert.That(imageDiferrence, Is.LessThan(100));
            });
        }

        [AllureStep("Compare images")]
        public static double CompareImages(string path1, string path2)
        {
            var resourcesFolder = "C:/Users/x.martinez/source/repos/AE Qualification Project/AE Qualification Project/Resources/";
            path1 = $"{resourcesFolder}{path1}";
            path2 = $"{resourcesFolder}{path2}";
            using var image1 = Cv2.ImRead(path1, ImreadModes.Color);
            using var image2 = Cv2.ImRead(path2, ImreadModes.Color);
            using var differenceMat = new Mat();
            var clonedImage = image1.Clone();
            double finalMse = 0.0;

            AllureApi.Step("Compare The Images", () =>
            {
                //if (image1.Size() != image2.Size())
                //{
                //    Cv2.Resize(image2, image2, image1.Size());
                //}
                Cv2.Absdiff(image1, image2, differenceMat);

                using Mat grayDifference = new();
                //differenceMat.ConvertTo(differenceMat, MatType.CV_32F);

                Scalar differenceSum = Cv2.Sum(differenceMat.Mul(differenceMat));
                finalMse = differenceSum.Val0 / (image1.Rows * image1.Cols);

                Cv2.CvtColor(differenceMat, grayDifference, ColorConversionCodes.BGR2GRAY);

                using Mat binaryDifference = new();
                Cv2.Threshold(grayDifference, binaryDifference, 50, 55, ThresholdTypes.Binary);

                Cv2.FindContours(
                        binaryDifference,
                        out Point[][] contours,
                        out _,
                        RetrievalModes.External,
                        ContourApproximationModes.ApproxSimple);

                // Step 5 — Draw rectangles
                foreach (var contour in contours)
                {
                    var rect =
                        Cv2.BoundingRect(contour);

                    if (rect.Width < 10 ||
                        rect.Height < 10)
                    {
                        continue;
                    }

                    Cv2.Rectangle(
                        image2,
                        rect,
                        Scalar.Red,
                        3);
                }

                Cv2.ImWrite("Differences.png", image2);
            });

            return finalMse;
        }
    }
}
