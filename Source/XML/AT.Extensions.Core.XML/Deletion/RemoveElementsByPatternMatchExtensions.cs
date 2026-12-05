using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByPatternMatchExtensions
    {
    public static XDocument RemoveElementsByPatternMatch(this XDocument source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this XElement source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this XNode source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this XContainer source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this XmlDocument source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this XmlElement source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this XmlNode source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this string source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this StringBuilder source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this char[] source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this byte[] source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this Stream source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this MemoryStream source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this TextReader source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this FileInfo source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this Uri source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this HttpResponseMessage source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this HttpContent source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this DirectoryInfo source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this JsonDocument source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    public static XDocument RemoveElementsByPatternMatch(this object source, string pattern)
        {
        return RemoveElementsByPatternMatchPrivate(source, pattern);
    }

    private static XDocument RemoveElementsByPatternMatchPrivate(object? __xmlSource, string pattern)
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
            return Regex.IsMatch(e.Value, pattern, RegexOptions.CultureInvariant);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByPatternMatch was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByPatternMatch is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByPatternMatch.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByPatternMatch.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByPatternMatch.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByPatternMatch completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByPatternMatch.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByPatternMatch could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByPatternMatch could not complete the requested XML operation.", exception);
        }
    }
}