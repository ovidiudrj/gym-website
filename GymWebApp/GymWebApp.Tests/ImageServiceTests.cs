using GymWebApp.Services;
using Microsoft.AspNetCore.Http;

namespace GymWebApp.Tests
{
    public class ImageServiceTests
    {
        private readonly ImageService _service = new ImageService(null!);

        private static IFormFile FakeFile(string fileName, long length)
        {
            return new FormFile(new MemoryStream(), 0, length, "photo", fileName);
        }

        [Fact]
        public void Validate_EmptyFile_ReturnsError()
        {
            var result = _service.Validate(FakeFile("poza.jpg", 0));

            Assert.Equal("The file is empty.", result);
        }

        [Fact]
        public void Validate_FileOver12MB_ReturnsError()
        {
            var result = _service.Validate(FakeFile("poza.jpg", 13 * 1024 * 1024));

            Assert.Equal("The image must be smaller than 12 MB.", result);
        }

        [Fact]
        public void Validate_ForbiddenExtension_ReturnsError()
        {
            var result = _service.Validate(FakeFile("virus.exe", 1000));

            Assert.Equal("Only .jpg, .jpeg, .png and .webp files are allowed.", result);
        }

        [Fact]
        public void Validate_ValidJpg_ReturnsNull()
        {
            var result = _service.Validate(FakeFile("poza.jpg", 1000));

            Assert.Null(result);
        }
    }
}