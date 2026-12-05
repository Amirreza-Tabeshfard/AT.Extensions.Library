using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Boundary.BuildXML;

public static class BuildXmlFromBytesExtensions
{
    public static XDocument BuildXmlFromBytes(this Byte[] data)
    {
        return BuildInternal(data);
    }

    public static XDocument BuildXmlFromBytes(this MemoryStream stream)
    {
        return BuildInternal(stream);
    }

    public static XDocument BuildXmlFromBytes(this Stream stream)
    {
        return BuildInternal(stream);
    }

    public static XDocument BuildXmlFromBytes(this String input)
    {
        return BuildInternal(input);
    }

    public static XDocument BuildXmlFromBytes(this FileInfo file)
    {
        return BuildInternal(file);
    }

    public static XDocument BuildXmlFromBytes(this Uri uri)
    {
        return BuildInternal(uri);
    }

    public static XDocument BuildXmlFromBytes(this XmlDocument document)
    {
        return BuildInternal(document);
    }

    public static XDocument BuildXmlFromBytes(this XDocument document)
    {
        return BuildInternal(document);
    }

    public static XDocument BuildXmlFromBytes(this XElement element)
    {
        return BuildInternal(element);
    }

    public static XDocument BuildXmlFromBytes(this StringBuilder builder)
    {
        return BuildInternal(builder);
    }

    public static XDocument BuildXmlFromBytes(this TextReader reader)
    {
        return BuildInternal(reader);
    }

    public static XDocument BuildXmlFromBytes(this BinaryReader reader)
    {
        return BuildInternal(reader);
    }

    public static XDocument BuildXmlFromBytes(this XmlReader reader)
    {
        return BuildInternal(reader);
    }

    public static XDocument BuildXmlFromBytes(this HttpResponseMessage response)
    {
        return BuildInternal(response);
    }

    public static XDocument BuildXmlFromBytes(this IEnumerable<Byte[]> chunks)
    {
        return BuildInternal(chunks);
    }

    private static XDocument BuildInternal(object? source)
    {
        try
        {
            if (source is null)
                throw new ArgumentNullException(nameof(source), "The XML byte source cannot be null.");

            var bytes = Array.Empty<Byte>();

            if (source is Byte[] byteArray)
                bytes = byteArray;
            else if (source is MemoryStream memoryStream)
                bytes = memoryStream.ToArray();
            else if (source is Stream stream)
            {
                using var output = new MemoryStream();
                stream.CopyTo(output);
                bytes = output.ToArray();
            }
            else if (source is String input)
            {
                if (String.IsNullOrWhiteSpace(input))
                    throw new ArgumentException("The XML string cannot be empty.", nameof(source));

                bytes = File.Exists(input) ? File.ReadAllBytes(input) : Encoding.UTF8.GetBytes(input);
            }
            else if (source is FileInfo file)
            {
                if (!file.Exists)
                    throw new FileNotFoundException("The XML file was not found.", file.FullName);

                bytes = File.ReadAllBytes(file.FullName);
            }
            else if (source is Uri uri)
            {
                if (!uri.IsAbsoluteUri || !uri.IsFile)
                    throw new ArgumentException("Only absolute file URIs are supported.", nameof(source));

                bytes = File.ReadAllBytes(uri.LocalPath);
            }
            else if (source is XmlDocument xmlDocument)
                bytes = Encoding.UTF8.GetBytes(xmlDocument.OuterXml);
            else if (source is XDocument xDocument)
                bytes = Encoding.UTF8.GetBytes(xDocument.ToString(SaveOptions.DisableFormatting));
            else if (source is XElement xElement)
                bytes = Encoding.UTF8.GetBytes(xElement.ToString(SaveOptions.DisableFormatting));
            else if (source is StringBuilder stringBuilder)
                bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
            else if (source is TextReader textReader)
                bytes = Encoding.UTF8.GetBytes(textReader.ReadToEnd());
            else if (source is BinaryReader binaryReader)
            {
                using var output = new MemoryStream();
                var buffer = new Byte[81920];
                var read = 0;
                while ((read = binaryReader.BaseStream.Read(buffer, 0, buffer.Length)) > 0)
                    output.Write(buffer, 0, read);
                bytes = output.ToArray();
            }
            else if (source is XmlReader xmlReader)
            {
                var document = XDocument.Load(xmlReader);
                bytes = Encoding.UTF8.GetBytes(document.ToString(SaveOptions.DisableFormatting));
            }
            else if (source is HttpResponseMessage response)
            {
                response.EnsureSuccessStatusCode();
                bytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            }
            else if (source is IEnumerable<Byte[]> chunks)
            {
                using var output = new MemoryStream();
                foreach (var chunk in chunks)
                {
                    if (chunk is null)
                        continue;
                    output.Write(chunk, 0, chunk.Length);
                }
                bytes = output.ToArray();
            }
            else
                throw new NotSupportedException("The supplied source type cannot be converted to XML bytes.");

            if (bytes.Length == 0)
                throw new InvalidOperationException("The XML byte source resolved to an empty payload.");

            using var inputStream = new MemoryStream(bytes, writable: false);
            return XDocument.Load(inputStream);
        }
        catch (ArgumentNullException ex) when (ex.ParamName is not null && ex.ParamName.Equals("source", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The XML byte source is required.", ex);
        }
        catch (ArgumentException ex) when (ex.ParamName is not null && ex.ParamName.Equals("source", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The XML byte source has an invalid value.", ex);
        }
        catch (XmlException ex) when (ex.Source is not null && ex.Source.Equals("System.Xml", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The supplied bytes do not contain a well-formed XML document.", ex);
        }
        catch (UnauthorizedAccessException ex) when (!String.IsNullOrWhiteSpace(ex.Message))
        {
            throw new InvalidOperationException("Access to the XML byte source was denied.", ex);
        }
        catch (FileNotFoundException ex) when (ex.FileName is not null)
        {
            throw new InvalidOperationException("The requested XML file does not exist.", ex);
        }
        catch (IOException ex) when (!String.IsNullOrWhiteSpace(ex.Message))
        {
            throw new InvalidOperationException("An I/O failure occurred while reading XML bytes.", ex);
        }
        catch (ObjectDisposedException ex) when (ex.ObjectName is not null || ex.Source is not null)
        {
            throw new InvalidOperationException("The XML byte source has already been disposed.", ex);
        }
        catch (InvalidOperationException ex) when (!String.IsNullOrWhiteSpace(ex.Message))
        {
            throw new InvalidOperationException("The XML byte source could not be processed.", ex);
        }
        catch (NotSupportedException ex) when (!String.IsNullOrWhiteSpace(ex.Message))
        {
            throw new InvalidOperationException("The supplied XML byte source type or operation is not supported.", ex);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException && ex is not StackOverflowException)
        {
            throw new InvalidOperationException("An unexpected failure occurred while building the XML document from bytes.", ex);
        }
    }
}