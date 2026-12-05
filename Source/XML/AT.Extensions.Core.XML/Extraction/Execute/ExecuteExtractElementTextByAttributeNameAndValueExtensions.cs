using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementTextByAttributeNameAndValueExtensions
    {
    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XDocument source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XElement source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XNode source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XContainer source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XmlDocument source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XmlElement source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this XmlNode source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this string source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this StringBuilder source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this char[] source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this byte[] source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this Stream source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this MemoryStream source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this TextReader source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this FileInfo source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this Uri source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this HttpResponseMessage source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this HttpContent source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this DirectoryInfo source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this JsonDocument source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    public static string? ExecuteExtractElementTextByAttributeNameAndValue(this object source, string attributeName, string value)
        {
        return ExecuteExtractElementTextByAttributeNameAndValuePrivate(source, attributeName, value);
    }

    private static string? ExecuteExtractElementTextByAttributeNameAndValuePrivate(object? __xmlSource, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String __LocalFunction2(XElement e)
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
            throw new InvalidOperationException("A required argument for ExecuteExtractElementTextByAttributeNameAndValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementTextByAttributeNameAndValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementTextByAttributeNameAndValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementTextByAttributeNameAndValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementTextByAttributeNameAndValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementTextByAttributeNameAndValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementTextByAttributeNameAndValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementTextByAttributeNameAndValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementTextByAttributeNameAndValue could not complete the requested XML operation.", exception);
        }
    }
}