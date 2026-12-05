using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractMultipleChildElementValuesByNameExtensions
    {
    public static string? ExecuteExtractMultipleChildElementValuesByName(this XDocument source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this XElement source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this XNode source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this XContainer source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this XmlDocument source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this XmlElement source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this XmlNode source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this string source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this StringBuilder source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this char[] source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this byte[] source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this Stream source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this MemoryStream source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this TextReader source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this FileInfo source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this Uri source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this HttpResponseMessage source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this HttpContent source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this DirectoryInfo source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this JsonDocument source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    public static string? ExecuteExtractMultipleChildElementValuesByName(this object source, string elementName, string value)
        {
        return ExecuteExtractMultipleChildElementValuesByNamePrivate(source, elementName, value);
    }

    private static string? ExecuteExtractMultipleChildElementValuesByNamePrivate(object? __xmlSource, string elementName, string value)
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
            return e.Name.LocalName == elementName;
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
            throw new InvalidOperationException("A required argument for ExecuteExtractMultipleChildElementValuesByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractMultipleChildElementValuesByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractMultipleChildElementValuesByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractMultipleChildElementValuesByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractMultipleChildElementValuesByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractMultipleChildElementValuesByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractMultipleChildElementValuesByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractMultipleChildElementValuesByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractMultipleChildElementValuesByName could not complete the requested XML operation.", exception);
        }
    }
}