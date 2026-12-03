namespace Lab08.Data;

public class ImageService(IWebHostEnvironment environment)
{
    private const long MaxBytes = 2 * 1024 * 1024;
    private const string UrlPrefix = "/images/products/";
    private string Folder => Path.Combine(environment.WebRootPath, "images", "products");

    // Accept PNG/JPEG only; verify both extension and file signature.
    public string? Save(IFormFile? image)
    {
        if (image is null) return null;
        if (image.Length <= 0 || image.Length > MaxBytes)
            throw new ArgumentException("Choose an image smaller than 2 MB.");

        string ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (ext is not (".png" or ".jpg" or ".jpeg"))
            throw new ArgumentException("Only PNG and JPEG images are allowed.");

        using var input = image.OpenReadStream();
        byte[] header = new byte[8];
        if (image.Length < header.Length)
            throw new ArgumentException("Invalid image file.");
        input.ReadExactly(header);
        bool png = header.AsSpan().SequenceEqual(new byte[] {137,80,78,71,13,10,26,10});
        bool jpg = header[0] == 255 && header[1] == 216 && header[2] == 255;
        if ((ext == ".png" && !png) || (ext != ".png" && !jpg))
            throw new ArgumentException("The file does not match its image type.");

        Directory.CreateDirectory(Folder);
        string fileName = Guid.NewGuid().ToString("N") + (png ? ".png" : ".jpg");
        string path = Path.Combine(Folder, fileName);
        try
        {
            using var output = new FileStream(path, FileMode.CreateNew);
            output.Write(header);
            input.CopyTo(output);
        }
        catch
        {
            if (File.Exists(path)) File.Delete(path);
            throw;
        }
        return UrlPrefix + fileName;
    }

    public void Delete(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith(UrlPrefix, StringComparison.Ordinal))
            return;
        string name = url[UrlPrefix.Length..];
        if (name != Path.GetFileName(name)) return;
        string ext = Path.GetExtension(name);
        if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _) ||
            ext is not (".png" or ".jpg")) return;
        string path = Path.Combine(Folder, name);
        if (File.Exists(path)) File.Delete(path);
    }
}
