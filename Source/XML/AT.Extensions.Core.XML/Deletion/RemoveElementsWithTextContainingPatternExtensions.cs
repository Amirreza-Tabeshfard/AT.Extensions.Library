using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsWithTextContainingPatternExtensions
    {
    public static XDocument RemoveElementsWithTextContainingPattern(this XDocument source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this XElement source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this XNode source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this XContainer source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this XmlDocument source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this XmlElement source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this XmlNode source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this string source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this StringBuilder source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this char[] source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this byte[] source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this Stream source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this MemoryStream source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this TextReader source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this FileInfo source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this Uri source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this HttpResponseMessage source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this HttpContent source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this DirectoryInfo source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this JsonDocument source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementsWithTextContainingPattern(this object source, string pattern)
        {
        return RemoveElementsWithTextContainingPatternPrivate(source, pattern);
    }

    private static XDocument RemoveElementsWithTextContainingPatternPrivate(object? __xmlSource, string pattern)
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
            throw new InvalidOperationException("A required argument for RemoveElementsWithTextContainingPattern was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsWithTextContainingPattern is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsWithTextContainingPattern.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsWithTextContainingPattern.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsWithTextContainingPattern.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsWithTextContainingPattern completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsWithTextContainingPattern.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsWithTextContainingPattern could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsWithTextContainingPattern could not complete the requested XML operation.", exception);
        }
    }
}