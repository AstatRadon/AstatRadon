using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Streams;

namespace AstatRadon.Desktop.Services;

public sealed class AvatarStore(string dataDirectory)
{
	private const uint MaxDimension = 4096u;

	private const uint PreviewDimension = 512u;

	private readonly string folder = Path.Combine(dataDirectory, "Avatars");

	public async Task SaveAsync(string accountId, StorageFile source, CancellationToken ct = default(CancellationToken))
	{
		if (!Path.GetExtension(source.Name).Equals(".png", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(source.Name).Equals(".jpg", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(source.Name).Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Выберите изображение PNG или JPG.");
		}
		ulong size = (await source.GetBasicPropertiesAsync()).Size;
		if ((size > 10485760 || size == 0L) ? true : false)
		{
			throw new ArgumentException("Размер изображения должен быть не больше 10 МБ.");
		}
		using IRandomAccessStream input = await source.OpenAsync(FileAccessMode.Read);
		BitmapDecoder bitmapDecoder = await BitmapDecoder.CreateAsync(input);
		if (bitmapDecoder.PixelWidth == 0 || bitmapDecoder.PixelHeight == 0 || bitmapDecoder.PixelWidth > 4096 || bitmapDecoder.PixelHeight > 4096)
		{
			throw new ArgumentException("Размер изображения не должен превышать 4096 × 4096 пикселей.");
		}
		double num = Math.Min(1.0, 512.0 / (double)Math.Max(bitmapDecoder.PixelWidth, bitmapDecoder.PixelHeight));
		BitmapTransform transform = new BitmapTransform
		{
			ScaledWidth = (uint)Math.Max(1.0, Math.Round((double)bitmapDecoder.PixelWidth * num)),
			ScaledHeight = (uint)Math.Max(1.0, Math.Round((double)bitmapDecoder.PixelHeight * num))
		};
		using SoftwareBitmap bitmap = await bitmapDecoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, transform, ExifOrientationMode.RespectExifOrientation, ColorManagementMode.DoNotColorManage);
		using InMemoryRandomAccessStream encoded = new InMemoryRandomAccessStream();
		BitmapEncoder bitmapEncoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, encoded);
		bitmapEncoder.SetSoftwareBitmap(bitmap);
		await bitmapEncoder.FlushAsync();
		size = encoded.Size;
		if ((size > 8388608 || size == 0L) ? true : false)
		{
			throw new InvalidDataException("Не удалось подготовить изображение аватара.");
		}
		encoded.Seek(0uL);
		using DataReader reader = new DataReader(encoded.GetInputStreamAt(0uL));
		await reader.LoadAsync((uint)encoded.Size);
		byte[] array = new byte[(uint)encoded.Size];
		reader.ReadBytes(array);
		Directory.CreateDirectory(folder);
		string path = GetPath(accountId);
		string temp = path + ".tmp";
		await File.WriteAllBytesAsync(temp, array, ct);
		File.Move(temp, path, overwrite: true);
	}

	public async Task<BitmapImage?> LoadAsync(string accountId, CancellationToken ct = default(CancellationToken))
	{
		ct.ThrowIfCancellationRequested();
		string path = GetPath(accountId);
		if (!File.Exists(path))
		{
			return null;
		}
		using IRandomAccessStream stream = await (await StorageFile.GetFileFromPathAsync(path)).OpenAsync(FileAccessMode.Read);
		BitmapImage image = new BitmapImage
		{
			DecodePixelWidth = 512
		};
		await image.SetSourceAsync(stream);
		return image;
	}

	public Task RemoveAsync(string accountId, CancellationToken ct = default(CancellationToken))
	{
		ct.ThrowIfCancellationRequested();
		string path = GetPath(accountId);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		return Task.CompletedTask;
	}

	private string GetPath(string accountId)
	{
		if (string.IsNullOrWhiteSpace(accountId))
		{
			throw new ArgumentException("Сначала войдите в аккаунт.");
		}
		string text = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(accountId)));
		return Path.Combine(folder, text + ".png");
	}
}
