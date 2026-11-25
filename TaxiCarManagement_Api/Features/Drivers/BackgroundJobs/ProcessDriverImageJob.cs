using Hangfire;
using SixLabors.ImageSharp;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Features.Notifications;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.Services;
using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Features.Drivers.BackgroundJobs;

public interface IProcessDriverImageJob
{
    Task Execute(Guid id, byte[] imageBytes);
}

[AutomaticRetry(Attempts = 3)]
public class ProcessDriverImageJob(
    IConfiguration configuration,
    IUnitOfWork unitOfWork, IPublishNotification publishService)
    : IProcessDriverImageJob
{
    public async Task Execute(Guid id, byte[] imageBytes)
    {
        var driver = await unitOfWork
            .GetRepository<Driver>()
            .GetByIdAsync(id);

        if (driver is null)
            return;

        try
        {


            if (driver.ImageProcessingStatus == DriverImageProcessingStatus.Processing)
                throw new ApplicationException("سائق تحت معالجة صورة اخرى ");

            if (driver.Image != null && driver.Image.ImageHash
                .SequenceEqual(HashingService.Hashing(imageBytes)))
                return;

            driver.StartImageProcessing();

            await unitOfWork.CommitAsync();
        }
        catch (System.Exception)
        {
            return;
        }

        try
        {
            var rootPath = configuration.GetValue<string>("ImageStorePath");

            if (string.IsNullOrWhiteSpace(rootPath))
                throw new InvalidOperationException("لم يتم تعين مسار للصور");

            if (imageBytes == null || imageBytes.Count() == 0)
                throw new ApplicationException("لم يتم تحميل الصورة");

            var processedImages = await ResizeImageService.ProcessAsync(
                imageBytes,
                new System.Drawing.Size(640, 480),
                new System.Drawing.Size(96, 96));

            var driverFolder = Path.Combine(rootPath, id.ToString());

            Directory.CreateDirectory(driverFolder);

            await SaveImages(id, imageBytes, driver, processedImages, driverFolder);

            driver.CompleteImageProcessing();

            await unitOfWork.CommitAsync();

            await publishService.Publish(Guid.Empty, "ImageProcessCompleted", new
            {
                Title = "اكتمال معالجة الصورة",
                Body = $"تم اكتمال معالجة صورة لسائق {driver.PersonalInfo?.FullName}",
            });
        }
        catch (Exception ex)
        {
            driver.FailImageProcessing(ex.Message);
            await unitOfWork.CommitAsync();
        }
    }

    private static async Task SaveImages(
        Guid id,
        byte[] imageBytes,
        Driver driver,
        ResizeImageService.DriverImageResizingDto processedImages,
        string driverFolder)
    {
        var profileFileName = $"{id}_profile.jpg";
        var avatarFileName = $"{id}_avatar.jpg";

        var profileFullPath = Path.Combine(driverFolder, profileFileName);
        var avatarFullPath = Path.Combine(driverFolder, avatarFileName);

        await File.WriteAllBytesAsync(
            profileFullPath,
            processedImages.Profile);

        await File.WriteAllBytesAsync(
            avatarFullPath,
            processedImages.Avatar);


        driver.SetImage(new DriverImage(
            profileFullPath,
            avatarFullPath,
            HashingService.Hashing(imageBytes)));
    }
}