using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace AT.Extensions.Core.XML.Infrastructure;

internal static class XmlExtensionRuntime
    {
    private static readonly HttpClient HttpClient = new();

    internal static XDocument ToDocument(object? source, LoadOptions options = LoadOptions.PreserveWhitespace)
        {
            if (source is null)
            throw new ArgumentNullException(nameof(source));

        if (source is XDocument document)
            return new XDocument(document);
            if (source is XElement element)
            return new XDocument(new XElement(element));
            if (source is XmlDocument xmlDocument)
            return Parse(xmlDocument.OuterXml, options);
            if (source is XmlElement xmlElement)
            return Parse(xmlElement.OuterXml, options);
            if (source is XmlAttribute xmlAttribute)
            return Parse("<root " + xmlAttribute.Name + "=\"" + EscapeAttribute(xmlAttribute.Value) + "\" />", options);
            if (source is XmlNode xmlNode)
            return Parse(xmlNode.OuterXml, options);
            if (source is XmlReader xmlReader)
            return XDocument.Load(xmlReader, options);
            if (source is TextReader textReader)
            return XDocument.Load(textReader, options);
            if (source is Stream stream)
            return LoadStream(stream, options);
        if (source is Byte[] bytes)
            {
            using var memory = new MemoryStream(bytes, writable: false);
            return LoadStream(memory, options);
        }
            if (source is Char[] characters)
            return Parse(new String(characters), options);
            if (source is StringBuilder builder)
            return Parse(builder.ToString(), options);
        if (source is FileInfo file)
            {
                if (!file.Exists)
                throw new FileNotFoundException("The XML file was not found.", file.FullName);
            return XDocument.Load(file.FullName, options);
        }
        if (source is DirectoryInfo directory)
            {
                if (!directory.Exists)
                throw new DirectoryNotFoundException(directory.FullName);
            var xmlFiles = directory.EnumerateFiles("*.xml", SearchOption.TopDirectoryOnly).ToList();
            for (var leftIndex = 0; leftIndex < xmlFiles.Count - 1; leftIndex++)
                {
                for (var rightIndex = leftIndex + 1; rightIndex < xmlFiles.Count; rightIndex++)
                    {
                        if (StringComparer.OrdinalIgnoreCase.Compare(xmlFiles[leftIndex].Name, xmlFiles[rightIndex].Name) <= 0)
                        continue;
                    var temporaryFile = xmlFiles[leftIndex];
                    xmlFiles[leftIndex] = xmlFiles[rightIndex];
                    xmlFiles[rightIndex] = temporaryFile;
                }
            }
                if (xmlFiles.Count == 0)
                throw new FileNotFoundException("The directory does not contain an XML file.", directory.FullName);
            return XDocument.Load(xmlFiles[0].FullName, options);
        }
        if (source is Uri uri)
            {
                if (!uri.IsAbsoluteUri)
                throw new ArgumentException("The URI must be absolute.", nameof(source));
                if (uri.IsFile)
                return XDocument.Load(uri.LocalPath, options);
            var response = HttpClient.GetStringAsync(uri).GetAwaiter().GetResult();
            return Parse(response, options);
        }
        if (source is HttpResponseMessage responseMessage)
            {
            responseMessage.EnsureSuccessStatusCode();
            return Parse(responseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult(), options);
        }
            if (source is HttpContent content)
            return Parse(content.ReadAsStringAsync().GetAwaiter().GetResult(), options);
        if (source is String text)
            {
                if (File.Exists(text))
                return XDocument.Load(text, options);
            return Parse(text, options);
        }
        if (source is IEnumerable<XElement> elements)
            {
            var root = new XElement("root");
                foreach (var currentElement in elements)
                    if (currentElement is not null)
            root.Add(new XElement(currentElement));
            return new XDocument(root);
        }

        var xmlText = source.ToString();
            if (xmlText is null)
            throw new InvalidOperationException("The source cannot be converted to XML text.");
        return Parse(xmlText, options);
    }

    internal static string ToXmlString(object? source)
        {
            if (source is null)
            throw new ArgumentNullException(nameof(source));
            if (source is String text)
            return text;
            if (source is StringBuilder builder)
            return builder.ToString();
            if (source is Char[] characters)
            return new String(characters);
            if (source is XDocument document)
            return document.ToString(SaveOptions.DisableFormatting);
            if (source is XElement element)
            return element.ToString(SaveOptions.DisableFormatting);
            if (source is XAttribute attribute)
            return attribute.ToString();
            if (source is XmlDocument xmlDocument)
            return xmlDocument.OuterXml;
            if (source is XmlNode node)
            return node.OuterXml;
            if (source is Byte[] bytes)
            return Encoding.UTF8.GetString(bytes);
            if (source is FileInfo file && file.Exists)
            return File.ReadAllText(file.FullName);
            if (source is TextReader reader)
            return reader.ReadToEnd();
            if (source is Stream stream)
            return ReadStream(stream);
            if (source is Uri uri)
            return ToDocument(uri).ToString(SaveOptions.DisableFormatting);
        return ToDocument(source).ToString(SaveOptions.DisableFormatting);
    }

    internal static XElement FromObject(object? value, string elementName)
        {
            if (String.IsNullOrWhiteSpace(elementName))
            throw new ArgumentException("An XML element name is required.", nameof(elementName));
        if (value is XElement element)
            {
            var result = new XElement(elementName);
                foreach (var node in element.Nodes())
                result.Add(CloneNode(node));
            return result;
        }
            if (value is XDocument document)
            return new XElement(elementName, document.Root is null ? null : new XElement(document.Root));
            if (value is null)
            return new XElement(elementName);
        var json = JsonSerializer.SerializeToElement(value, value.GetType());
        return FromJsonElement(json, elementName);
    }

    private static XElement FromJsonElement(JsonElement value, string elementName)
        {
        if (value.ValueKind == JsonValueKind.Object)
            {
            var element = new XElement(elementName);
                foreach (var property in value.EnumerateObject())
                element.Add(FromJsonElement(property.Value, XmlConvert.EncodeLocalName(property.Name)));
            return element;
        }
        if (value.ValueKind == JsonValueKind.Array)
            {
            var element = new XElement(elementName);
                foreach (var item in value.EnumerateArray())
                element.Add(FromJsonElement(item, "item"));
            return element;
        }
            if (value.ValueKind == JsonValueKind.String)
            return new XElement(elementName, value.GetString());
            if (value.ValueKind == JsonValueKind.Number)
            return new XElement(elementName, value.GetRawText());
            if (value.ValueKind == JsonValueKind.True)
            return new XElement(elementName, "true");
            if (value.ValueKind == JsonValueKind.False)
            return new XElement(elementName, "false");
            if (value.ValueKind == JsonValueKind.Null || value.ValueKind == JsonValueKind.Undefined)
            return new XElement(elementName);
        return new XElement(elementName, value.GetRawText());
    }

    internal static string ValueOf(object? source)
        {
            if (source is null)
            return String.Empty;
            if (source is XAttribute attribute)
            return attribute.Value;
            if (source is XElement element)
            return element.Value;
            if (source is XDocument document)
            return document.Root?.Value ?? String.Empty;
            if (source is XNode node)
            return node.ToString(SaveOptions.DisableFormatting);
            if (source is XmlAttribute xmlAttribute)
            return xmlAttribute.Value;
            if (source is XmlNode xmlNode)
            return xmlNode.InnerText ?? xmlNode.Value ?? String.Empty;
        return source.ToString() ?? String.Empty;
    }

    internal static IEnumerable<XElement> AllElements(XContainer source)
        {
        ArgumentNullException.ThrowIfNull(source);
        return source is XElement element ? element.DescendantsAndSelf() : source.Descendants();
    }

    internal static IEnumerable<XElement> SelectElements(
        XContainer source,
        string? elementName = null,
        string? attributeName = null,
        string? value = null,
        Func<XElement, bool>? predicate = null)
        {
        var results = new List<XElement>();
        foreach (var element in AllElements(source))
            {
                if (!String.IsNullOrWhiteSpace(elementName) && !String.Equals(element.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase))
                continue;
                if (!String.IsNullOrWhiteSpace(attributeName) && element.Attribute(attributeName) is null)
                continue;
                if (value is not null && !String.Equals(element.Value, value, StringComparison.Ordinal))
                continue;
                if (predicate is not null && !predicate(element))
                continue;
            results.Add(element);
        }
        return results;
    }

    internal static XElement? FindElement(XContainer source, string? name = null, string? value = null, int? index = null)
        {
        var currentIndex = 0;
        foreach (var element in AllElements(source))
            {
                if (!String.IsNullOrWhiteSpace(name) && !String.Equals(element.Name.LocalName, name, StringComparison.OrdinalIgnoreCase))
                continue;
                if (value is not null && !String.Equals(element.Value, value, StringComparison.Ordinal))
                continue;
            if (index.HasValue && currentIndex != index.Value)
                {
                currentIndex++;
                continue;
            }
            return element;
        }
        return null;
    }

    internal static XDocument Merge(XDocument source, IEnumerable<XDocument> documents, bool distinct = false, Func<XElement, bool>? predicate = null)
        {
        ArgumentNullException.ThrowIfNull(source);
        var result = new XDocument(source);
        var root = result.Root ?? throw new InvalidOperationException("The source XML document has no root element.");
            if (documents is null)
            return result;
        foreach (var document in documents)
            {
                if (document?.Root is null)
                continue;
                foreach (var attribute in document.Root.Attributes())
                    if (root.Attribute(attribute.Name) is null)
            root.Add(new XAttribute(attribute));
            foreach (var node in document.Root.Nodes())
                {
                    if (node is XElement element && predicate is not null && !predicate(element))
                    continue;
                    if (distinct && ContainsDeepEqualNode(root, node))
                    continue;
                root.Add(CloneNode(node));
            }
        }
        return result;
    }

    private static bool ContainsDeepEqualNode(XContainer container, XNode candidate)
        {
            foreach (var node in container.Nodes())
                if (XNode.DeepEquals(node, candidate))
        return true;
        return false;
    }

    internal static bool ValidateSchema(XDocument document, XmlSchemaSet schemas)
        {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(schemas);
        var errors = false;
        void HandleSchemaValidation(object? sender, ValidationEventArgs args)
            {
            errors = true;
        }
        document.Validate(schemas, HandleSchemaValidation, true);
        return !errors;
    }

    internal static byte[] EncryptedBytes(object source)
        {
        ArgumentNullException.ThrowIfNull(source);
            if (source is Byte[] bytes)
            return bytes.ToArray();
            if (source is MemoryStream memory)
            return memory.ToArray();
            if (source is Stream stream)
            return ReadBytes(stream);

        var text = String.Empty;
            if (source is XDocument document)
            text = document.Root?.Value ?? String.Empty;
            else if (source is XElement element)
            text = element.Value;
            else if (source is XmlDocument xmlDocument)
            text = xmlDocument.DocumentElement?.InnerText ?? String.Empty;
            else if (source is XmlNode xmlNode)
            text = xmlNode.InnerText ?? xmlNode.Value ?? String.Empty;
            else if (source is String value)
            text = value;
            else
            text = ValueOf(source);

        text = text.Trim();
        if (text.StartsWith("<", StringComparison.Ordinal))
            {
            try
                {
                text = ToDocument(text).Root?.Value.Trim() ?? text;
            }
            catch (Exception ex) when (ex is XmlException || ex is ArgumentException || ex is InvalidOperationException)
            {
            }
        }
        try
            {
            return Convert.FromBase64String(text);
        }
        catch (FormatException)
        {
        }
        if (text.Length > 0 && text.Length % 2 == 0)
            {
            var isHex = true;
            foreach (var character in text)
                {
                if (!Uri.IsHexDigit(character))
                    {
                    isHex = false;
                    break;
                }
            }
            if (isHex)
                {
                try
                    {
                    return Convert.FromHexString(text);
                }
                catch (FormatException)
                {
                }
            }
        }
        return Encoding.UTF8.GetBytes(text);
    }

    internal static byte[] ToBytes(object? source)
        {
            if (source is null)
            throw new ArgumentNullException(nameof(source));
            if (source is Byte[] bytes)
            return bytes.ToArray();
            if (source is MemoryStream memory)
            return memory.ToArray();
            if (source is Stream stream)
            return ReadBytes(stream);
            if (source is FileInfo file && file.Exists)
            return File.ReadAllBytes(file.FullName);
        if (source is String text)
            {
                if (IsBase64(text))
                return Convert.FromBase64String(text);
            return Encoding.UTF8.GetBytes(text);
        }
        return Encoding.UTF8.GetBytes(ToXmlString(source));
    }

    internal static byte[] DecompressAuto(byte[] input)
        {
        ArgumentNullException.ThrowIfNull(input);
        foreach (var algorithm in new[] { "gzip", "brotli", "deflate" })
            {
            try { return Decompress(input, algorithm); }
            catch (InvalidDataException) { }
            catch (IOException) { }
        }
        return input.ToArray();
    }

    internal static byte[] Compress(byte[] input, string algorithm)
        {
        ArgumentNullException.ThrowIfNull(input);
            if (String.IsNullOrWhiteSpace(algorithm))
            throw new ArgumentException("A compression algorithm is required.", nameof(algorithm));
        using var output = new MemoryStream();
        var compressor = CreateCompressor(output, algorithm);
        using (compressor)
            {
            compressor.Write(input, 0, input.Length);
        }
        return output.ToArray();
    }

    internal static byte[] Decompress(byte[] input, string algorithm)
        {
        ArgumentNullException.ThrowIfNull(input);
            if (String.IsNullOrWhiteSpace(algorithm))
            throw new ArgumentException("A decompression algorithm is required.", nameof(algorithm));
        using var source = new MemoryStream(input, writable: false);
        var decompressor = CreateDecompressor(source, algorithm);
            using (decompressor)
        using (var output = new MemoryStream())
            {
            decompressor.CopyTo(output);
            return output.ToArray();
        }
    }

    private static Stream CreateCompressor(Stream output, string algorithm)
        {
        var normalizedAlgorithm = algorithm.ToLowerInvariant();
            if (normalizedAlgorithm == "gzip")
            return new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true);
            if (normalizedAlgorithm == "deflate")
            return new DeflateStream(output, CompressionLevel.Optimal, leaveOpen: true);
            if (normalizedAlgorithm == "brotli")
            return new BrotliStream(output, CompressionLevel.Optimal, leaveOpen: true);
        throw new NotSupportedException($"The '{algorithm}' compression algorithm is not available in the base .NET runtime.");
    }

    private static Stream CreateDecompressor(Stream source, string algorithm)
        {
        var normalizedAlgorithm = algorithm.ToLowerInvariant();
            if (normalizedAlgorithm == "gzip")
            return new GZipStream(source, CompressionMode.Decompress);
            if (normalizedAlgorithm == "deflate")
            return new DeflateStream(source, CompressionMode.Decompress);
            if (normalizedAlgorithm == "brotli")
            return new BrotliStream(source, CompressionMode.Decompress);
        throw new NotSupportedException($"The '{algorithm}' decompression algorithm requires a compatible provider.");
    }

    internal static byte[] EncryptAes(byte[] plainText, string key)
        {
        ArgumentNullException.ThrowIfNull(plainText);
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("A non-empty key is required.", nameof(key));
        using var aes = Aes.Create();
        aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes(key));
        aes.GenerateIV();
        using var encryptor = aes.CreateEncryptor();
        using var output = new MemoryStream();
        output.Write(aes.IV, 0, aes.IV.Length);
        using (var crypto = new CryptoStream(output, encryptor, CryptoStreamMode.Write, leaveOpen: true))
            {
            crypto.Write(plainText, 0, plainText.Length);
            crypto.FlushFinalBlock();
        }
        return output.ToArray();
    }

    internal static byte[] DecryptAes(byte[] cipherText, string key)
        {
        ArgumentNullException.ThrowIfNull(cipherText);
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("A non-empty key is required.", nameof(key));
            if (cipherText.Length < 16)
            throw new CryptographicException("The encrypted payload is too short to contain an AES initialization vector.");
        using var aes = Aes.Create();
        aes.Key = SHA256.HashData(Encoding.UTF8.GetBytes(key));
        aes.IV = cipherText.Take(16).ToArray();
        using var decryptor = aes.CreateDecryptor();
        using var input = new MemoryStream(cipherText, 16, cipherText.Length - 16, writable: false);
        using var crypto = new CryptoStream(input, decryptor, CryptoStreamMode.Read);
        using var output = new MemoryStream();
        crypto.CopyTo(output);
        return output.ToArray();
    }

    internal static byte[] Hmac(byte[] data, string key)
        {
        ArgumentNullException.ThrowIfNull(data);
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("A non-empty key is required.", nameof(key));
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        return hmac.ComputeHash(data);
    }

    internal static bool FixedTimeEquals(byte[] left, byte[] right)
        {
        return left is not null && right is not null && left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }

    internal static XDocument Normalize(XDocument source, bool removeWhitespace = true, bool removeComments = false)
        {
        ArgumentNullException.ThrowIfNull(source);
        var result = new XDocument(source);
        if (removeComments)
            {
            var comments = result.DescendantNodes().OfType<XComment>().ToList();
                foreach (var comment in comments)
        comment.Remove();
        }
        if (removeWhitespace)
            {
            var textNodes = result.DescendantNodes().OfType<XText>().ToList();
                foreach (var text in textNodes)
                    if (String.IsNullOrWhiteSpace(text.Value))
        text.Remove();
        }
        return result;
    }

    internal static XNode CloneNode(XNode node)
        {
        ArgumentNullException.ThrowIfNull(node);
            if (node is XElement element)
            return new XElement(element);
            if (node is XCData cdata)
            return new XCData(cdata.Value);
            if (node is XText text)
            return new XText(text.Value);
            if (node is XComment comment)
            return new XComment(comment.Value);
            if (node is XProcessingInstruction instruction)
            return new XProcessingInstruction(instruction.Target, instruction.Data);
            if (node is XDocumentType type)
            return new XDocumentType(type.Name, type.PublicId, type.SystemId, type.InternalSubset);
        return XElement.Parse(node.ToString(SaveOptions.DisableFormatting));
    }

    internal static string EscapeAttribute(string value)
        {
        return value.Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace("\r", "&#xD;", StringComparison.Ordinal)
    .Replace("\n", "&#xA;", StringComparison.Ordinal);
    }

    private static XDocument Parse(string xml, LoadOptions options)
        {
        if (string.IsNullOrWhiteSpace(xml)) throw new ArgumentException("XML content cannot be empty or whitespace.", nameof(xml));
        var settings = new XmlReaderSettings
            {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = false,
            IgnoreWhitespace = false,
            CloseInput = true
        };
        using var textReader = new StringReader(xml);
        using var reader = XmlReader.Create(textReader, settings);
        return XDocument.Load(reader, options);
    }

    private static XDocument LoadStream(Stream stream, LoadOptions options)
        {
        ArgumentNullException.ThrowIfNull(stream);
        var originalPosition = stream.CanSeek ? stream.Position : (long?)null;
        try
            {
            var settings = new XmlReaderSettings
                {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                CloseInput = false
            };
            using var reader = XmlReader.Create(stream, settings);
            return XDocument.Load(reader, options);
        }
        finally
            {
                if (originalPosition.HasValue && stream.CanSeek)
        stream.Position = originalPosition.Value;
        }
    }

    private static byte[] ReadBytes(Stream stream)
        {
        ArgumentNullException.ThrowIfNull(stream);
        var originalPosition = stream.CanSeek ? stream.Position : (long?)null;
        try
            {
            using var output = new MemoryStream();
            stream.CopyTo(output);
            return output.ToArray();
        }
        finally
            {
                if (originalPosition.HasValue && stream.CanSeek)
        stream.Position = originalPosition.Value;
        }
    }

    private static bool IsBase64(string value)
        {
        if (string.IsNullOrWhiteSpace(value)) return false;
        try { _ = Convert.FromBase64String(value); return true; }
        catch (FormatException) { return false; }
    }

    private static string ReadStream(Stream stream)
        {
        ArgumentNullException.ThrowIfNull(stream);
        var originalPosition = stream.CanSeek ? stream.Position : (long?)null;
        try
            {
            using var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, leaveOpen: true);
            return reader.ReadToEnd();
        }
        finally
            {
                if (originalPosition.HasValue && stream.CanSeek)
        stream.Position = originalPosition.Value;
        }
    }
}