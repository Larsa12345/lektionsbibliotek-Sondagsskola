using System;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;

namespace Sondagsskola.Services;

public sealed class FileValidationResult
{
    public bool IsValid { get; }
    public string? Reason { get; }
    public string? ErrorMessage { get; }

    private FileValidationResult(
        bool isValid,
        string? reason,
        string? errorMessage)
    {
        IsValid = isValid;
        Reason = reason;
        ErrorMessage = errorMessage;
    }

    public static FileValidationResult Valid() =>
        new(true, null, null);

    public static FileValidationResult Invalid(
        string reason,
        string errorMessage) =>
        new(false, reason, errorMessage); 

}

public sealed class LessonFileValidator
{
    public const long MaxFileSize = 100L * 1024L * 1024L;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".ppt",
            ".pptx"
        };

    private static readonly byte[] PdfSignature =
    {
        (byte)'%',
        (byte)'P',
        (byte)'D',
        (byte)'F',
        (byte)'-'
    };

    private static readonly byte[] PptSignature =
    {
    0xD0, 0xCF, 0x11, 0xE0,
    0xA1, 0xB1, 0x1A, 0xE1
    };

    public FileValidationResult Validate(
        string? clientFileName,
        Stream? stream)
    {
        if (string.IsNullOrWhiteSpace(clientFileName))
        {
            return FileValidationResult.Invalid(
                "missing_filename",
                "Ett filnamn måste anges.");
        }

        if (stream is null || !stream.CanRead)
        {
            return FileValidationResult.Invalid(
                "invalid_stream",
                "Filen kunde inte läsas.");
        }

        var extension = Path.GetExtension(clientFileName);

        if (!AllowedExtensions.Contains(extension))
        {
            return FileValidationResult.Invalid(
                "unsupported_extension",
                "Endast PDF-, PPT- och PPTX-filer är tillåtna.");
        }

        if (!stream.CanSeek)
        {
            return FileValidationResult.Invalid(
                "stream_not_seekable",
                "Filen kan inte valideras med denna strömtyp.");
        }

        long originalPosition = stream.Position;

        try
        {
           stream.Position = 0;

           if (stream.Length == 0)
           {
               return FileValidationResult.Invalid(
                   "empty_file",
                   "Filen får inte vara tom.");
           }
           
           if (stream.Length > MaxFileSize)
            {
                return FileValidationResult.Invalid(
                    "file_too_large",
                    "Filen får vara högst 100 MB.");
            }

            if (extension.Equals(
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                var signature = new byte[PdfSignature.Length];
                int totalRead = 0;

                while (totalRead < signature.Length)
                {
                    int bytesRead = stream.Read(
                        signature,
                        totalRead,
                        signature.Length - totalRead);

                    if (bytesRead == 0)
                    {
                        break;
                    }

                    totalRead += bytesRead;
                }

                if (totalRead != PdfSignature.Length)
                {
                    return FileValidationResult.Invalid(
                        "invalid_pdf_signature",
                        "Filen har ingen giltig PDF-signatur.");
                }

                for (int i = 0; i < PdfSignature.Length; i++)
                {
                    if (signature[i] != PdfSignature[i])
                    {
                        return FileValidationResult.Invalid(
                            "invalid_pdf_signature",
                            "Filen verkar inte vara en PDF-fil.");
                    }
                }
            }

            
            if (extension.Equals(
                ".ppt",
                StringComparison.OrdinalIgnoreCase))
            {
                var signature = new byte[PptSignature.Length];
                int totalRead = 0;

                while (totalRead < signature.Length)
                {
                    int bytesRead = stream.Read(
                        signature,
                        totalRead,
                        signature.Length - totalRead);

                    if (bytesRead == 0)
                    {
                        break;
                    }

                    totalRead += bytesRead;
                }

                if (totalRead != PptSignature.Length)
                {
                    return FileValidationResult.Invalid(
                        "invalid_ppt_signature",
                        "Filen har ingen giltig PPT-signatur.");
                }

                for (int i = 0; i < PptSignature.Length; i++)
                {
                    if (signature[i] != PptSignature[i])
                    {
                        return FileValidationResult.Invalid(
                            "invalid_ppt_signature",
                            "Filen verkar inte vara en PowerPoint PPT-fil.");
                    }
                }
            }

            if (extension.Equals(
                ".pptx",
                StringComparison.OrdinalIgnoreCase))
            {
                if (!HasValidPptxStructure(stream))
                {
                    return FileValidationResult.Invalid(
                        "invalid_pptx_structure",
                        "Filen verkar inte vara en giltig PPTX-fil.");
                }
            }

            return FileValidationResult.Valid();


        }
        catch (IOException)
        {
            return FileValidationResult.Invalid(
                "file_read_error",
                "Det gick inte att läsa filen.");
        }
        finally
        {
            try
            {
                if (stream.CanSeek)
                {
                    stream.Position = originalPosition;
                }
            }
            catch (IOException)
            {
                // Återställning av strömmens position misslyckades.
            }
            catch (ObjectDisposedException)
            {
                // Strömmen har redan stängts.
            }
        }

    }

    
    private static bool HasValidPptxStructure(Stream stream)
    {
        try
        {
            stream.Position = 0;

            using var archive = new ZipArchive(
                stream,
                ZipArchiveMode.Read,
                leaveOpen: true);

            bool hasContentTypes = archive.GetEntry(
                "[Content_Types].xml") is not null;

            bool hasPresentation = archive.GetEntry(
                "ppt/presentation.xml") is not null;

            return hasContentTypes && hasPresentation;
        }
        catch (InvalidDataException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }

}


    
    