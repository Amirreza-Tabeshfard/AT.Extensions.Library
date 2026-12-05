using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractMultipleChildElementsExtensions
    {
    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XDocument source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XElement source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XNode source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XContainer source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XmlDocument source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XmlElement source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this XmlNode source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this string source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this StringBuilder source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this char[] source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this byte[] source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this Stream source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this MemoryStream source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this TextReader source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this FileInfo source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this Uri source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this HttpResponseMessage source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this HttpContent source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this DirectoryInfo source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this JsonDocument source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExecuteExtractMultipleChildElements(this object source)
        {
        return ExecuteExtractMultipleChildElementsPrivate(source);
    }

    private static IEnumerable<XElement> ExecuteExtractMultipleChildElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractMultipleChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractMultipleChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractMultipleChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractMultipleChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractMultipleChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractMultipleChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractMultipleChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractMultipleChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractMultipleChildElements could not complete the requested XML operation.", exception);
        }
    }
}