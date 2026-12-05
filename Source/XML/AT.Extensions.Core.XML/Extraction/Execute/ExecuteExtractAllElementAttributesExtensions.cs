using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractAllElementAttributesExtensions
    {
    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XDocument source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XElement source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XNode source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XContainer source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XmlDocument source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XmlElement source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this XmlNode source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this string source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this StringBuilder source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this char[] source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this byte[] source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this Stream source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this MemoryStream source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this TextReader source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this FileInfo source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this Uri source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this HttpResponseMessage source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this HttpContent source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this DirectoryInfo source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this JsonDocument source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractAllElementAttributes(this object source, string attributeName)
        {
        return ExecuteExtractAllElementAttributesPrivate(source, attributeName);
    }

    private static IEnumerable<XAttribute> ExecuteExtractAllElementAttributesPrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).SelectMany(__LocalFunction1);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            IEnumerable<XAttribute> __LocalFunction1(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractAllElementAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractAllElementAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractAllElementAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractAllElementAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractAllElementAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractAllElementAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractAllElementAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractAllElementAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractAllElementAttributes could not complete the requested XML operation.", exception);
        }
    }
}