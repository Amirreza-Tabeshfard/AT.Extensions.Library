using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToStackExtensions
    {
    public static Stack<XElement> ConvertXmlToStack(this object source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XDocument source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XElement source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XNode source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XContainer source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XmlDocument source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XmlElement source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this XmlNode source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this string source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this StringBuilder source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this char[] source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this byte[] source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this Stream source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this MemoryStream source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this TextReader source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this FileInfo source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this DirectoryInfo source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this Uri source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this HttpResponseMessage source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this HttpContent source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this JsonDocument source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    public static Stack<XElement> ConvertXmlToStack(this IEnumerable<XElement> source)
        {
        return ConvertXmlToStackPrivate(source);
    }

    private static Stack<XElement> ConvertXmlToStackPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new Stack<XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().Reverse());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToStack was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToStack is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToStack.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToStack.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToStack.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToStack completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToStack.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToStack could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToStack could not complete the requested XML operation.", exception);
        }
    }
}