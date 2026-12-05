using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByPatternAndNameExtensions
    {
    public static XDocument RemoveElementByPatternAndName(this XDocument source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this XElement source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this XNode source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this XContainer source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this XmlDocument source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this XmlElement source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this XmlNode source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this string source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this StringBuilder source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this char[] source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this byte[] source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this Stream source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this MemoryStream source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this TextReader source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this FileInfo source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this Uri source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this HttpResponseMessage source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this HttpContent source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this DirectoryInfo source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this JsonDocument source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    public static XDocument RemoveElementByPatternAndName(this object source, string elementName, string pattern)
        {
        return RemoveElementByPatternAndNamePrivate(source, elementName, pattern);
    }

    private static XDocument RemoveElementByPatternAndNamePrivate(object? __xmlSource, string elementName, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName && Regex.IsMatch(e.Value, pattern, RegexOptions.CultureInvariant);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByPatternAndName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByPatternAndName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByPatternAndName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByPatternAndName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByPatternAndName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByPatternAndName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByPatternAndName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByPatternAndName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByPatternAndName could not complete the requested XML operation.", exception);
        }
    }
}