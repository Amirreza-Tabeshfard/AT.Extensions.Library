using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Boundary.BuildXML;

public static class BuildXmlFromApiResponseExtensions
{
    public static XDocument BuildXmlFromApiResponse(this String input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this StringBuilder input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this Stream input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this TextReader input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this XmlDocument input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this XDocument input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this Byte[] input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this MemoryStream input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this Uri input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this HttpResponseMessage input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this FileInfo input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this DirectoryInfo input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this XmlReader input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this XElement input)
    {
        return Synchronize(input);
    }

    public static XDocument BuildXmlFromApiResponse(this Object input)
    {
        return Synchronize(input);
    }

    private static XDocument ConvertInsideBoundary(Object boundary)
    {
        try
        {
            if (boundary is XDocument xmlDocument)
                return xmlDocument;
            if (boundary is XElement xmlElement)
                return new XDocument(xmlElement);
            if (boundary is XmlDocument xmlDomDocument)
                return XDocument.Parse(xmlDomDocument.OuterXml);
            if (boundary is XmlReader xmlReader)
                return XDocument.Load(xmlReader);
            if (boundary is String xmlText)
                return XDocument.Parse(xmlText);
            if (boundary is StringBuilder xmlBuilder)
                return XDocument.Parse(xmlBuilder.ToString());
            if (boundary is Byte[] xmlBytes)
                return XDocument.Parse(Encoding.UTF8.GetString(xmlBytes));
            if (boundary is Stream xmlStream)
            {
                using var reader = new StreamReader(xmlStream, leaveOpen: true);
                return XDocument.Parse(reader.ReadToEnd());
            }
            if (boundary is TextReader textReader)
                return XDocument.Parse(textReader.ReadToEnd());
            if (boundary is FileInfo fileInfo)
            {
                if (!fileInfo.Exists)
                    throw new FileNotFoundException("Specified file does not exist.", fileInfo.FullName);
                return XDocument.Load(fileInfo.FullName);
            }
            if (boundary is DirectoryInfo)
                throw new InvalidOperationException("DirectoryInfo cannot be converted to XML. A file path is required.");
            if (boundary is Uri uri)
            {
                if (!uri.IsAbsoluteUri)
                    throw new InvalidOperationException("URI must be absolute.");
                return XDocument.Load(uri.AbsoluteUri);
            }
            if (boundary is HttpResponseMessage response)
            {
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"HTTP request failed with status code {response.StatusCode}.");
                var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                return XDocument.Parse(content);
            }
            throw new NotSupportedException($"Type '{boundary.GetType().FullName}' is not supported for XML conversion.");
        }
        catch (ArgumentException ex) when (ex.ParamName is not null && ex.ParamName.Equals("boundary"))
        {
            throw new InvalidOperationException("The boundary argument is invalid.", ex);
        }
        catch (ArgumentNullException ex) when (ex.ParamName is not null && ex.ParamName.Equals("boundary"))
        {
            throw new InvalidOperationException("The boundary argument was null.", ex);
        }
        catch (DecoderFallbackException ex) when (ex.Source is not null && ex.Source.Equals("System.Text"))
        {
            throw new InvalidOperationException("Byte decoding failed while converting UTF8 content.", ex);
        }
        catch (FileNotFoundException ex) when (ex.Source is not null && ex.Source.Equals("System.IO.FileSystem"))
        {
            throw new InvalidOperationException("The specified XML file could not be found.", ex);
        }
        catch (HttpRequestException ex) when (ex.Source is not null && ex.Source.Equals("System.Net.Http"))
        {
            throw new InvalidOperationException("HTTP transport layer failed while retrieving XML content.", ex);
        }
        catch (IOException ex) when (ex.Source is not null && ex.Source.Equals("System.IO"))
        {
            throw new InvalidOperationException("Low-level I/O error occurred while reading XML data.", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Xml"))
        {
            throw new InvalidOperationException("XML subsystem entered an invalid operational state.", ex);
        }
        catch (NotSupportedException ex) when (ex.Source is not null && ex.Source.Equals("System.Private.CoreLib"))
        {
            throw new InvalidOperationException("The provided boundary type is not supported for XML conversion.", ex);
        }
        catch (ObjectDisposedException ex) when (ex.Source is not null && ex.Source.Equals("System.IO"))
        {
            throw new InvalidOperationException("A stream or reader was already disposed during XML processing.", ex);
        }
        catch (UnauthorizedAccessException ex) when (ex.Source is not null && ex.Source.Equals("System.IO.FileSystem"))
        {
            throw new InvalidOperationException("Access to the XML source was denied by the operating system.", ex);
        }
        catch (XmlException ex) when (ex.Source is not null && ex.Source.Equals("System.Xml"))
        {
            throw new InvalidOperationException("The input payload is not a well-formed XML document.", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Unexpected error occurred during XML synchronization boundary.", ex);
        }
    }

    private static XDocument Synchronize(Object boundary)
    {
        if (boundary is null)
            throw new ArgumentNullException(nameof(boundary), "Boundary input cannot be null.");

        return ConvertInsideBoundary(boundary);
    }
}