using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementIfMatchesPatternExtensions
    {
    public static XDocument RemoveElementIfMatchesPattern(this XDocument source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this XElement source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this XNode source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this XContainer source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this XmlDocument source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this XmlElement source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this XmlNode source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this string source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this StringBuilder source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this char[] source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this byte[] source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this Stream source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this MemoryStream source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this TextReader source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this FileInfo source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this Uri source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this HttpResponseMessage source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this HttpContent source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this DirectoryInfo source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this JsonDocument source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchesPattern(this object source, string pattern)
        {
        return RemoveElementIfMatchesPatternPrivate(source, pattern);
    }

    private static XDocument RemoveElementIfMatchesPatternPrivate(object? __xmlSource, string pattern)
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
            throw new InvalidOperationException("A required argument for RemoveElementIfMatchesPattern was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementIfMatchesPattern is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementIfMatchesPattern.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementIfMatchesPattern.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementIfMatchesPattern.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementIfMatchesPattern completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementIfMatchesPattern.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementIfMatchesPattern could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementIfMatchesPattern could not complete the requested XML operation.", exception);
        }
    }
}