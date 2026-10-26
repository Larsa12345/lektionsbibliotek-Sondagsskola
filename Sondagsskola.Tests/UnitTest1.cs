
using System.IO;
using Sondagsskola.Services;
using Xunit;

namespace Sondagsskola.Tests;

public class LessonFileValidatorTests
{
    [Fact]
    public void Validate_UnsupportedExtension_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream(
            new byte[] { 1, 2, 3 });

        // Act
        var result = validator.Validate(
            "malware.exe",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(
            "unsupported_extension",
            result.Reason);
    }

    
    [Fact]
    public void Validate_EmptyFile_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream();

        // Act
        var result = validator.Validate(
            "lesson.pdf",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal("empty_file", result.Reason);
    }

    
    [Fact]
    public void Validate_FileTooLarge_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream();
        stream.SetLength(LessonFileValidator.MaxFileSize + 1);

        // Act
        var result = validator.Validate(
            "lesson.pdf",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal("file_too_large", result.Reason);
    }

    
    [Fact]
    public void Validate_InvalidPdfSignature_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream(
            new byte[] { 1, 2, 3, 4, 5 });

        // Act
        var result = validator.Validate(
            "lesson.pdf",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(
            "invalid_pdf_signature",
            result.Reason);
    }

    
    [Fact]
    public void Validate_ValidPdfSignature_ReturnsValid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream(
            new byte[]
            {
                (byte)'%',
                (byte)'P',
                (byte)'D',
                (byte)'F',
                (byte)'-',
                (byte)'1',
                (byte)'.',
                (byte)'7'
            });

        // Act
        var result = validator.Validate(
            "lesson.pdf",
            stream);

        // Assert
        Assert.True(result.IsValid);
        Assert.Null(result.Reason);
    }

    
    [Fact]
    public void Validate_InvalidPptSignature_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream(
            new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });

        // Act
        var result = validator.Validate(
            "lesson.ppt",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(
            "invalid_ppt_signature",
            result.Reason);
    }

    
    [Fact]
    public void Validate_InvalidPptxStructure_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes(
                "This is not a PowerPoint file"));

        // Act
        var result = validator.Validate(
            "lesson.pptx",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(
            "invalid_pptx_structure",
            result.Reason);
    }

    
    [Fact]
    public void Validate_ZipWithoutPresentation_ReturnsInvalid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream();

        using (var archive = new System.IO.Compression.ZipArchive(
            stream,
            System.IO.Compression.ZipArchiveMode.Create,
            leaveOpen: true))
        {
            var entry = archive.CreateEntry("notes.txt");

            using var writer = new StreamWriter(entry.Open());
            writer.Write("Not a presentation");
        }

        stream.Position = 0;

        // Act
        var result = validator.Validate(
            "lesson.pptx",
            stream);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(
            "invalid_pptx_structure",
            result.Reason);
    }

    
    [Fact]
    public void Validate_ValidPptxStructure_ReturnsValid()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream();

        using (var archive = new System.IO.Compression.ZipArchive(
            stream,
            System.IO.Compression.ZipArchiveMode.Create,
            leaveOpen: true))
        {
            var contentTypes = archive.CreateEntry(
                "[Content_Types].xml");

            using (var writer = new StreamWriter(
                contentTypes.Open()))
            {
                writer.Write(
                    "<?xml version=\"1.0\"?>" +
                    "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                    "</Types>");
            }

            var presentation = archive.CreateEntry(
                "ppt/presentation.xml");

            using (var writer = new StreamWriter(
                presentation.Open()))
            {
                writer.Write(
                    "<?xml version=\"1.0\"?>" +
                    "<p:presentation xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\" />");
            }
        }

        stream.Position = 0;

        // Act
        var result = validator.Validate(
            "lesson.pptx",
            stream);

        // Assert
        Assert.True(result.IsValid);
        Assert.Null(result.Reason);
    }

    
    [Fact]
    public void Validate_RestoresOriginalStreamPosition()
    {
        // Arrange
        var validator = new LessonFileValidator();

        using var stream = new MemoryStream(
            new byte[]
            {
                (byte)'%',
                (byte)'P',
                (byte)'D',
                (byte)'F',
                (byte)'-',
                (byte)'1'
            });

        stream.Position = 2;

        // Act
        var result = validator.Validate(
            "lesson.pdf",
            stream);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(2, stream.Position);
    }



}
