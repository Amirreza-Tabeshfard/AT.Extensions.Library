using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Boundary.BuildXML;

public static class BuildXmlFromBase64Extensions
{
    public static XmlDocument BuildXmlFromBase64(this String input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this Byte[] input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this Stream input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this MemoryStream input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this FileStream input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this FileInfo input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this Uri input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this StringBuilder input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this TextReader input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this XmlReader input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this XmlDocument input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this XDocument input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this XElement input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this StreamReader input)
    {
        return InternalBuild(input);
    }

    public static XmlDocument BuildXmlFromBase64(this HttpContent input)
    {
        return InternalBuild(input);
    }

    private static XmlDocument InternalBuild(Object source)
    {
        try
        {
            if (source is null)
                throw new ArgumentNullException(nameof(source), "Input source cannot be null.");

            var base64 = String.Empty;
            if (source is String stringSource)
                base64 = stringSource;
            else if (source is Byte[] bytes)
                base64 = Convert.ToBase64String(bytes);
            else if (source is MemoryStream memoryStream)
                base64 = Convert.ToBase64String(memoryStream.ToArray());
            else if (source is FileStream fileStream)
            {
                using var memory = new MemoryStream();
                fileStream.CopyTo(memory);
                base64 = Convert.ToBase64String(memory.ToArray());
            }
            else if (source is Stream stream)
            {
                using var memory = new MemoryStream();
                stream.CopyTo(memory);
                base64 = Convert.ToBase64String(memory.ToArray());
            }
            else if (source is FileInfo fileInfo)
                base64 = Convert.ToBase64String(File.ReadAllBytes(fileInfo.FullName));
            else if (source is Uri uri)
            {
                if (!File.Exists(uri.LocalPath))
                    throw new FileNotFoundException("The file specified by the Uri was not found.", uri.LocalPath);
                base64 = Convert.ToBase64String(File.ReadAllBytes(uri.LocalPath));
            }
            else if (source is StringBuilder stringBuilder)
                base64 = stringBuilder.ToString();
            else if (source is TextReader textReader)
                base64 = textReader.ReadToEnd();
            else if (source is XmlReader xmlReader)
                base64 = xmlReader.ReadOuterXml();
            else if (source is XmlDocument xmlDocument)
                base64 = xmlDocument.OuterXml;
            else if (source is XDocument xmlLinqDocument)
                base64 = xmlLinqDocument.ToString(SaveOptions.DisableFormatting);
            else if (source is XElement xmlElement)
                base64 = xmlElement.ToString(SaveOptions.DisableFormatting);
            else if (source is HttpContent httpContent)
                base64 = httpContent.ReadAsStringAsync().GetAwaiter().GetResult();
            else
                throw new NotSupportedException($"The provided input type '{source.GetType().FullName}' is not supported.");

            if (String.IsNullOrWhiteSpace(base64))
                throw new InvalidOperationException("Resolved Base64 content is empty.");

            var xmlBytes = Array.Empty<Byte>();

            try
            {
                xmlBytes = Convert.FromBase64String(base64);
            }
            catch (FormatException)
            {
                throw new FormatException("Input content is not a valid Base64 String.");
            }

            var xmlString = Encoding.UTF8.GetString(xmlBytes);

            if (String.IsNullOrWhiteSpace(xmlString))
                throw new InvalidOperationException("Decoded XML content is empty.");

            var doc = new XmlDocument
            {
                PreserveWhitespace = false
            };

            doc.LoadXml(xmlString);
            return doc;
        }
        catch (DecoderFallbackException ex) when (ex.Source is not null && ex.Source.Equals("System.Text.Encoding", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("UTF8 decoding failed while converting Base64 content to XML.", ex);
        }
        catch (FileNotFoundException ex) when (ex.Source is not null && ex.Source.Equals("System.IO.File", StringComparison.Ordinal))
        {
            throw new FileNotFoundException("Referenced file could not be located on disk.", ex);
        }
        catch (FormatException ex) when (ex.Source is not null && ex.Source.Equals("System.Convert", StringComparison.Ordinal))
        {
            throw new FormatException("Provided input is not valid Base64 encoded content.", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Net.Http", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("HTTP content could not be read synchronously.", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Xml", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("XML parsing failed due to malformed XML structure.", ex);
        }
        catch (IOException ex) when (ex.Source is not null && ex.Source.Equals("System.IO", StringComparison.Ordinal))
        {
            throw new IOException("Stream or file IO operation failed while resolving Base64 input.", ex);
        }
        catch (NotSupportedException ex) when (ex.Source is not null && ex.Source.Equals("Boundary.XmlBoundaryExtensions", StringComparison.Ordinal))
        {
            throw new NotSupportedException("The provided reference type is not supported by BuildXmlFromBase64.", ex);
        }
        catch (ObjectDisposedException ex) when (ex.Source is not null && ex.Source.Equals("System.IO", StringComparison.Ordinal))
        {
            throw new ObjectDisposedException(ex.ObjectName, "The provided stream or reader was already disposed.");
        }
        catch (UnauthorizedAccessException ex) when (ex.Source is not null && ex.Source.Equals("System.IO.File", StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("Access to the specified file path was denied.", ex);
        }
        catch (XmlException ex) when (ex.Source is not null && ex.Source.Equals("System.Xml", StringComparison.Ordinal))
        {
            throw new XmlException("Decoded content is not valid XML.", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("BuildXmlFromBase64 failed due to an unexpected runtime error.", ex);
        }
    }
}