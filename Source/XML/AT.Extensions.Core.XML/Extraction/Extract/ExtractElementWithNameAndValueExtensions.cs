using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementWithNameAndValueExtensions
    {
    public static string? ExtractElementWithNameAndValue(this XDocument source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this XElement source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this XNode source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this XContainer source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this XmlDocument source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this XmlElement source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this XmlNode source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this string source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this StringBuilder source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this char[] source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this byte[] source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this Stream source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this MemoryStream source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this TextReader source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this FileInfo source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this Uri source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this HttpResponseMessage source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this HttpContent source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this DirectoryInfo source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this JsonDocument source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    public static string? ExtractElementWithNameAndValue(this object source, string value)
        {
        return ExtractElementWithNameAndValuePrivate(source, value);
    }

    private static string? ExtractElementWithNameAndValuePrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Select(__LocalFunction1).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String __LocalFunction1(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementWithNameAndValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementWithNameAndValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementWithNameAndValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementWithNameAndValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementWithNameAndValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementWithNameAndValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementWithNameAndValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementWithNameAndValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementWithNameAndValue could not complete the requested XML operation.", exception);
        }
    }
}