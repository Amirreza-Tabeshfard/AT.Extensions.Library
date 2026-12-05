using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithBase64ContentExtensions
    {
    public static XElement CreateElementWithBase64Content(this byte[] value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this MemoryStream value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this Stream value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this FileInfo value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this string value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this StringBuilder value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this XDocument value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this XElement value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this XmlDocument value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this XmlNode value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    public static XElement CreateElementWithBase64Content(this object value, string elementName = "value")
        {
        return CreateElementWithBase64ContentPrivate(value, elementName);
    }

    private static XElement CreateElementWithBase64ContentPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var value = __xmlSource as byte[];
            if (value is null)
                {
                if (__xmlSource is Stream __stream)
                    {
                    using var __memory = new MemoryStream();
                    __stream.CopyTo(__memory);
                    value = __memory.ToArray();
                }
                else if (__xmlSource is FileInfo __file) value = File.ReadAllBytes(__file.FullName);
                else value = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(__xmlSource));
            }
            ArgumentNullException.ThrowIfNull(value); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(value); return new XElement(elementName, Convert.ToBase64String(value));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithBase64Content was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithBase64Content is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithBase64Content.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithBase64Content.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithBase64Content.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithBase64Content completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithBase64Content.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithBase64Content could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithBase64Content could not complete the requested XML operation.", exception);
        }
    }
}